import api from './client'
import type { Employee, ApiResponse } from '../types'

export const getEmployees = () =>
  api.get<ApiResponse<Employee[]>>('/employees').then((r) => r.data.data!)

export const getEmployee = (id: number) =>
  api.get<ApiResponse<Employee>>(`/employees/${id}`).then((r) => r.data.data!)

export const deleteEmployee = (id: number) =>
  api.delete(`/employees/${id}`)
