export interface DrugSearchResult {
  name: string;
  genericName: string | null;
  ndcCode: string | null;
  drugClass: string | null;
}

export interface InteractionCheckRequest {
  drug1: string;
  drug2: string;
  patientId?: string | null;
}

export interface InteractionCheckResponse {
  id: string;
  drug1: string;
  drug2: string;
  severity: 'None' | 'Mild' | 'Moderate' | 'Severe' | 'Critical';
  mechanism: string;
  recommendation: string;
  patientExplanation: string;
  references: string[];
  checkedAt: string;
  checkedBy: string | null;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  email: string;
  password: string;
  fullName: string;
  role: string;
}

export interface LoginResponse {
  token: string;
  email: string;
  fullName: string;
  role: string;
  expiresAt: string;
}

export interface Patient {
  id: string;
  fullName: string;
  dateOfBirth: string;
  medicalRecordNumber: string | null;
  createdAt: string;
}

export interface DashboardStats {
  totalChecksToday: number;
  criticalAlerts: number;
  uniqueDrugsChecked: number;
  recentInteractions: InteractionCheckResponse[];
}

export interface PaginatedResponse<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
}
