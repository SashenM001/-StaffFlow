import { useQuery } from '@tanstack/react-query'
import { useAuth } from '../context/AuthContext'
import { getEmployees } from '../api/employees'
import { getPendingLeaveRequests } from '../api/leaveRequests'

export default function DashboardPage() {
  const { user } = useAuth()
  const { data: employees } = useQuery({ queryKey: ['employees'], queryFn: getEmployees })
  const { data: pending } = useQuery({ queryKey: ['pending-leaves'], queryFn: getPendingLeaveRequests })

  const stats = [
    { label: 'Total Employees', value: employees?.length ?? '—', color: 'bg-blue-500' },
    { label: 'Active Employees', value: employees?.filter(e => e.isActive).length ?? '—', color: 'bg-green-500' },
    { label: 'Pending Leave Requests', value: pending?.length ?? '—', color: 'bg-amber-500' },
    { label: 'Departments', value: new Set(employees?.map(e => e.departmentId)).size || '—', color: 'bg-purple-500' },
  ]

  return (
    <div className="p-8">
      <div className="mb-8">
        <h2 className="text-2xl font-bold text-slate-800">Welcome back, {user?.fullName?.split(' ')[0]}</h2>
        <p className="text-slate-500 mt-1">Here's what's happening at your company today.</p>
      </div>

      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-6 mb-10">
        {stats.map((s) => (
          <div key={s.label} className="bg-white rounded-xl shadow-sm border border-slate-100 p-6">
            <div className={`w-10 h-10 ${s.color} rounded-lg mb-4`} />
            <p className="text-3xl font-bold text-slate-800">{s.value}</p>
            <p className="text-slate-500 text-sm mt-1">{s.label}</p>
          </div>
        ))}
      </div>

      {pending && pending.length > 0 && (
        <div className="bg-white rounded-xl shadow-sm border border-slate-100 p-6">
          <h3 className="font-semibold text-slate-800 mb-4">Pending Leave Requests</h3>
          <div className="space-y-3">
            {pending.slice(0, 5).map((r) => (
              <div key={r.id} className="flex items-center justify-between py-2 border-b border-slate-50 last:border-0">
                <div>
                  <p className="font-medium text-slate-700">{r.employeeName}</p>
                  <p className="text-sm text-slate-400">{r.leaveType} — {r.totalDays} day(s)</p>
                </div>
                <span className="text-xs bg-amber-100 text-amber-700 px-2 py-1 rounded-full font-medium">Pending</span>
              </div>
            ))}
          </div>
        </div>
      )}
    </div>
  )
}
