import { useState } from 'react'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { useAuth } from '../context/AuthContext'
import { getMyLeaveRequests, getAllLeaveRequests, createLeaveRequest, reviewLeaveRequest } from '../api/leaveRequests'
import type { LeaveType } from '../types'

const statusColors: Record<string, string> = {
  Pending: 'bg-amber-100 text-amber-700',
  Approved: 'bg-green-100 text-green-700',
  Rejected: 'bg-red-100 text-red-700',
  Cancelled: 'bg-gray-100 text-gray-500',
}

export default function LeaveRequestsPage() {
  const { user } = useAuth()
  const qc = useQueryClient()
  const isManagerOrAdmin = user?.role === 'Admin' || user?.role === 'Manager'

  const { data: requests, isLoading } = useQuery({
    queryKey: ['leave-requests'],
    queryFn: isManagerOrAdmin ? getAllLeaveRequests : getMyLeaveRequests,
  })

  const [showForm, setShowForm] = useState(false)
  const [form, setForm] = useState({ leaveType: 'Annual' as LeaveType, startDate: '', endDate: '', reason: '' })

  const createMutation = useMutation({
    mutationFn: createLeaveRequest,
    onSuccess: () => { qc.invalidateQueries({ queryKey: ['leave-requests'] }); setShowForm(false) },
  })

  const reviewMutation = useMutation({
    mutationFn: ({ id, status }: { id: number; status: 'Approved' | 'Rejected' }) =>
      reviewLeaveRequest(id, status),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['leave-requests'] }),
  })

  return (
    <div className="p-8">
      <div className="flex justify-between items-center mb-6">
        <h2 className="text-2xl font-bold text-slate-800">Leave Requests</h2>
        <button
          onClick={() => setShowForm(!showForm)}
          className="px-4 py-2 bg-blue-600 text-white text-sm font-medium rounded-lg hover:bg-blue-700 transition-colors"
        >
          + New Request
        </button>
      </div>

      {showForm && (
        <div className="bg-white border border-slate-100 rounded-xl shadow-sm p-6 mb-6">
          <h3 className="font-semibold text-slate-800 mb-4">Submit Leave Request</h3>
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="block text-sm font-medium text-slate-700 mb-1">Leave Type</label>
              <select
                value={form.leaveType}
                onChange={(e) => setForm({ ...form, leaveType: e.target.value as LeaveType })}
                className="w-full px-3 py-2 border border-slate-300 rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
              >
                {['Annual', 'Sick', 'Casual', 'Unpaid'].map((t) => <option key={t}>{t}</option>)}
              </select>
            </div>
            <div>
              <label className="block text-sm font-medium text-slate-700 mb-1">Reason</label>
              <input
                value={form.reason}
                onChange={(e) => setForm({ ...form, reason: e.target.value })}
                className="w-full px-3 py-2 border border-slate-300 rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                placeholder="Brief reason..."
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-slate-700 mb-1">Start Date</label>
              <input type="date" value={form.startDate} onChange={(e) => setForm({ ...form, startDate: e.target.value })}
                className="w-full px-3 py-2 border border-slate-300 rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-blue-500" />
            </div>
            <div>
              <label className="block text-sm font-medium text-slate-700 mb-1">End Date</label>
              <input type="date" value={form.endDate} onChange={(e) => setForm({ ...form, endDate: e.target.value })}
                className="w-full px-3 py-2 border border-slate-300 rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-blue-500" />
            </div>
          </div>
          <div className="flex gap-3 mt-4">
            <button
              onClick={() => createMutation.mutate(form)}
              disabled={createMutation.isPending}
              className="px-4 py-2 bg-blue-600 text-white text-sm font-medium rounded-lg hover:bg-blue-700 disabled:opacity-60 transition-colors"
            >
              {createMutation.isPending ? 'Submitting...' : 'Submit'}
            </button>
            <button onClick={() => setShowForm(false)} className="px-4 py-2 text-slate-600 text-sm hover:bg-slate-100 rounded-lg transition-colors">
              Cancel
            </button>
          </div>
        </div>
      )}

      {isLoading ? (
        <div className="flex items-center justify-center h-48 text-slate-400">Loading...</div>
      ) : (
        <div className="bg-white rounded-xl shadow-sm border border-slate-100 overflow-hidden">
          <table className="w-full">
            <thead>
              <tr className="bg-slate-50 border-b border-slate-100">
                {(isManagerOrAdmin ? ['Employee', 'Type', 'Dates', 'Days', 'Status', 'Actions'] : ['Type', 'Dates', 'Days', 'Status']).map((h) => (
                  <th key={h} className="text-left px-6 py-3 text-xs font-semibold text-slate-500 uppercase tracking-wider">{h}</th>
                ))}
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-50">
              {requests?.map((r) => (
                <tr key={r.id} className="hover:bg-slate-50 transition-colors">
                  {isManagerOrAdmin && <td className="px-6 py-4 font-medium text-slate-700">{r.employeeName}</td>}
                  <td className="px-6 py-4 text-slate-600 text-sm">{r.leaveType}</td>
                  <td className="px-6 py-4 text-slate-500 text-sm">
                    {new Date(r.startDate).toLocaleDateString()} — {new Date(r.endDate).toLocaleDateString()}
                  </td>
                  <td className="px-6 py-4 text-slate-600 text-sm">{r.totalDays}d</td>
                  <td className="px-6 py-4">
                    <span className={`text-xs px-2 py-1 rounded-full font-medium ${statusColors[r.status]}`}>{r.status}</span>
                  </td>
                  {isManagerOrAdmin && (
                    <td className="px-6 py-4">
                      {r.status === 'Pending' && (
                        <div className="flex gap-2">
                          <button
                            onClick={() => reviewMutation.mutate({ id: r.id, status: 'Approved' })}
                            className="text-xs px-2 py-1 bg-green-600 text-white rounded hover:bg-green-700 transition-colors"
                          >Approve</button>
                          <button
                            onClick={() => reviewMutation.mutate({ id: r.id, status: 'Rejected' })}
                            className="text-xs px-2 py-1 bg-red-600 text-white rounded hover:bg-red-700 transition-colors"
                          >Reject</button>
                        </div>
                      )}
                    </td>
                  )}
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  )
}
