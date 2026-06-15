import api from './client'
import type { LeaveRequest, LeaveStatus, LeaveType, ApiResponse } from '../types'

export const getMyLeaveRequests = () =>
  api.get<ApiResponse<LeaveRequest[]>>('/leaverequests/my').then((r) => r.data.data!)

export const getAllLeaveRequests = () =>
  api.get<ApiResponse<LeaveRequest[]>>('/leaverequests').then((r) => r.data.data!)

export const getPendingLeaveRequests = () =>
  api.get<ApiResponse<LeaveRequest[]>>('/leaverequests/pending').then((r) => r.data.data!)

export const createLeaveRequest = (data: { leaveType: LeaveType; startDate: string; endDate: string; reason: string }) =>
  api.post<ApiResponse<LeaveRequest>>('/leaverequests', data).then((r) => r.data.data!)

export const reviewLeaveRequest = (id: number, status: LeaveStatus, reviewerComment?: string) =>
  api.put<ApiResponse<LeaveRequest>>(`/leaverequests/${id}/review`, { status, reviewerComment }).then((r) => r.data.data!)

export const cancelLeaveRequest = (id: number) =>
  api.put(`/leaverequests/${id}/cancel`)
