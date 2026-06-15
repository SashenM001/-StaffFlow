import { useQuery } from '@tanstack/react-query'
import { getEmployees } from '../api/employees'

const roleColors: Record<string, string> = {
  Admin: 'bg-red-100 text-red-700',
  Manager: 'bg-blue-100 text-blue-700',
  Employee: 'bg-green-100 text-green-700',
}

export default function EmployeesPage() {
  const { data: employees, isLoading } = useQuery({ queryKey: ['employees'], queryFn: getEmployees })

  return (
    <div className="p-8">
      <div className="flex justify-between items-center mb-6">
        <h2 className="text-2xl font-bold text-slate-800">Employees</h2>
        <span className="text-sm text-slate-500">{employees?.length ?? 0} total</span>
      </div>

      {isLoading ? (
        <div className="flex items-center justify-center h-48 text-slate-400">Loading...</div>
      ) : (
        <div className="bg-white rounded-xl shadow-sm border border-slate-100 overflow-hidden">
          <table className="w-full">
            <thead>
              <tr className="bg-slate-50 border-b border-slate-100">
                {['Name', 'Email', 'Position', 'Department', 'Role', 'Status'].map((h) => (
                  <th key={h} className="text-left px-6 py-3 text-xs font-semibold text-slate-500 uppercase tracking-wider">
                    {h}
                  </th>
                ))}
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-50">
              {employees?.map((emp) => (
                <tr key={emp.id} className="hover:bg-slate-50 transition-colors">
                  <td className="px-6 py-4">
                    <p className="font-medium text-slate-800">{emp.firstName} {emp.lastName}</p>
                  </td>
                  <td className="px-6 py-4 text-slate-500 text-sm">{emp.email}</td>
                  <td className="px-6 py-4 text-slate-600 text-sm">{emp.position}</td>
                  <td className="px-6 py-4 text-slate-600 text-sm">{emp.departmentName}</td>
                  <td className="px-6 py-4">
                    <span className={`text-xs px-2 py-1 rounded-full font-medium ${roleColors[emp.role]}`}>
                      {emp.role}
                    </span>
                  </td>
                  <td className="px-6 py-4">
                    <span className={`text-xs px-2 py-1 rounded-full font-medium ${emp.isActive ? 'bg-green-100 text-green-700' : 'bg-gray-100 text-gray-500'}`}>
                      {emp.isActive ? 'Active' : 'Inactive'}
                    </span>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  )
}
