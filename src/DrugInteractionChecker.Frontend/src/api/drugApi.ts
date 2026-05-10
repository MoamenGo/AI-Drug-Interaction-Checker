import axios from 'axios';
import type {
  DrugSearchResult,
  InteractionCheckRequest,
  InteractionCheckResponse,
  LoginRequest,
  LoginResponse,
  RegisterRequest,
  Patient,
  DashboardStats,
  PaginatedResponse,
} from '../types';

const api = axios.create({
  baseURL: import.meta.env.VITE_API_URL || 'http://localhost:5000',
  headers: {
    'Content-Type': 'application/json',
  },
});

// Attach JWT token to every request
api.interceptors.request.use((config) => {
  const token = localStorage.getItem('token');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

// 401 interceptor → redirect to login
api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      localStorage.removeItem('token');
      localStorage.removeItem('user');
      window.location.href = '/login';
    }
    return Promise.reject(error);
  }
);

// Auth
export const login = (data: LoginRequest) =>
  api.post<LoginResponse>('/api/auth/login', data);

export const register = (data: RegisterRequest) =>
  api.post('/api/auth/register', data);

// Drugs
export const searchDrugs = (query: string) =>
  api.get<DrugSearchResult[]>('/api/drugs/search', { params: { query } });

export const checkInteraction = (data: InteractionCheckRequest) =>
  api.post<InteractionCheckResponse>('/api/drugs/check', data);

export const getInteractionHistory = (page = 1, pageSize = 10) =>
  api.get<PaginatedResponse<InteractionCheckResponse>>('/api/drugs/history', {
    params: { page, pageSize },
  });

export const getDashboard = () =>
  api.get<DashboardStats>('/api/drugs/dashboard');

// Patients
export const getPatients = (page = 1, pageSize = 10) =>
  api.get<PaginatedResponse<Patient>>('/api/patients', {
    params: { page, pageSize },
  });

export const getPatient = (id: string) =>
  api.get(`/api/patients/${id}`);

export const createPatient = (data: { fullName: string; dateOfBirth: string; medicalRecordNumber?: string }) =>
  api.post('/api/patients', data);

// Reports
export const downloadReport = (interactionId: string) =>
  api.get(`/api/reports/interaction/${interactionId}`, {
    responseType: 'blob',
  });

export default api;
