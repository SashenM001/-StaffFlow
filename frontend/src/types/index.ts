export type Role = 'Admin' | 'Manager' | 'Employee'
export type LeaveType = 'Annual' | 'Sick' | 'Casual' | 'Unpaid'
export type LeaveStatus = 'Pending' | 'Approved' | 'Rejected' | 'Cancelled'

export interface Employee {
  id: number
  firstName: string
  lastName: string
  email: string
  phone: string
  position: string
  role: Role
  departmentId: number
  departmentName: string
  joinedAt: string
  isActive: boolean
}

export interface Department {
  id: number
  name: string
  description?: string
  employeeCount: number
}

export interface LeaveRequest {
  id: number
  leaveType: LeaveType
  startDate: string
  endDate: string
  totalDays: number
  reason: string
  status: LeaveStatus
  reviewerComment?: string
  createdAt: string
  reviewedAt?: string
  employeeId: number
  employeeName: string
  reviewedByName?: string
}

export interface AuthResponse {
  token: string
  email: string
  fullName: string
  role: Role
  employeeId: number
}

export interface ApiResponse<T> {
  success: boolean
  data?: T
  message?: string
  errors: string[]
}
