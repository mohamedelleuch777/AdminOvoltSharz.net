import axios, { AxiosResponse } from 'axios';

// Types
export interface ApiResponse<T = any> {
  ok: boolean;
  data?: T;
  error?: {
    code: string;
    message: string;
    details?: any;
    traceId?: string;
  };
  meta?: {
    page: number;
    perPage: number;
    total: number;
    totalPages: number;
  };
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  accessToken: string;
  refreshToken: string;
  expiresIn: number;
  user: User;
  permissions: Record<string, string[]>;
}

export interface User {
  id: string;
  name: string;
  email: string;
  role: string;
  brandAccess: string[];
  permissions: Record<string, string[]>;
  lastLogin?: string;
  status: string;
  createdAt: string;
}

// API Configuration
const API_BASE_URL = import.meta.env.VITE_API_URL || 'http://localhost:5054';

// Create axios instance
const api = axios.create({
  baseURL: `${API_BASE_URL}/api/admin/v1`,
  headers: {
    'Content-Type': 'application/json',
  },
});

// Token management
export const TokenService = {
  getToken: () => localStorage.getItem('admin_token'),
  setToken: (token: string) => localStorage.setItem('admin_token', token),
  removeToken: () => localStorage.removeItem('admin_token'),
  getRefreshToken: () => localStorage.getItem('admin_refresh_token'),
  setRefreshToken: (token: string) => localStorage.setItem('admin_refresh_token', token),
  removeRefreshToken: () => localStorage.removeItem('admin_refresh_token'),
};

// Request interceptor to add auth token
api.interceptors.request.use(
  (config) => {
    const token = TokenService.getToken();
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
  },
  (error) => Promise.reject(error)
);

// Response interceptor to handle token expiration
api.interceptors.response.use(
  (response) => response,
  async (error) => {
    if (error.response?.status === 401) {
      TokenService.removeToken();
      TokenService.removeRefreshToken();
      // Redirect to login
      if (window.location.pathname !== '/login') {
        window.location.href = '/login';
      }
    }
    return Promise.reject(error);
  }
);

// Auth API
export const AuthAPI = {
  login: (data: LoginRequest): Promise<AxiosResponse<ApiResponse<LoginResponse>>> =>
    api.post('/auth/login', data),

  logout: (): Promise<AxiosResponse<ApiResponse<any>>> =>
    api.post('/auth/logout'),

  getProfile: (): Promise<AxiosResponse<ApiResponse<User>>> =>
    api.get('/auth/profile'),

  updateProfile: (data: { name: string; email: string; preferences?: any }): Promise<AxiosResponse<ApiResponse<User>>> =>
    api.put('/auth/profile', data),

  changePassword: (data: { currentPassword: string; newPassword: string }): Promise<AxiosResponse<ApiResponse<any>>> =>
    api.post('/auth/change-password', data),
};

// Dashboard API
export const DashboardAPI = {
  getSummary: (brand?: string): Promise<AxiosResponse<ApiResponse<any>>> =>
    api.get('/dashboard/summary', { params: { brand } }),

  getStats: (params: { range?: string; type?: string; brand?: string }): Promise<AxiosResponse<ApiResponse<any>>> =>
    api.get('/dashboard/stats', { params }),

  getCrossBrandSummary: (): Promise<AxiosResponse<ApiResponse<any>>> =>
    api.get('/analytics/cross-brand-summary'),
};

// Forms API
export const FormsAPI = {
  getSubmissions: (params: { 
    type?: string; 
    status?: string; 
    page?: number; 
    assignee?: string;
    brand?: string;
  }): Promise<AxiosResponse<ApiResponse<any[]>>> =>
    api.get('/forms', { params }),

  getSubmission: (id: string): Promise<AxiosResponse<ApiResponse<any>>> =>
    api.get(`/forms/${id}`),

  updateStatus: (id: string, data: { 
    status: string; 
    notes?: string; 
    assigneeId?: string;
  }): Promise<AxiosResponse<ApiResponse<any>>> =>
    api.put(`/forms/${id}/status`, data),

  assignForm: (id: string, data: { assigneeId: string; priority?: string }): Promise<AxiosResponse<ApiResponse<any>>> =>
    api.post(`/forms/${id}/assign`, data),

  addNote: (id: string, data: { note: string; private?: boolean }): Promise<AxiosResponse<ApiResponse<any>>> =>
    api.post(`/forms/${id}/notes`, data),

  bulkAction: (data: { formIds: string[]; action: string; assigneeId?: string }): Promise<AxiosResponse<ApiResponse<any>>> =>
    api.post('/forms/bulk-action', data),

  exportForms: (params: { 
    type?: string; 
    from?: string; 
    to?: string; 
    format?: string;
    brand?: string;
  }): Promise<AxiosResponse<ApiResponse<any>>> =>
    api.get('/forms/export', { params }),
};

// Products API (Sharz)
export const ProductsAPI = {
  getProducts: (params: { 
    category?: string; 
    segment?: string; 
    status?: string; 
    page?: number;
  }): Promise<AxiosResponse<ApiResponse<any[]>>> =>
    api.get('/products', { params }),

  getProduct: (id: string): Promise<AxiosResponse<ApiResponse<any>>> =>
    api.get(`/products/${id}`),

  createProduct: (data: any): Promise<AxiosResponse<ApiResponse<any>>> =>
    api.post('/products', data),

  updateProduct: (id: string, data: any): Promise<AxiosResponse<ApiResponse<any>>> =>
    api.put(`/products/${id}`, data),

  deleteProduct: (id: string): Promise<AxiosResponse<ApiResponse<any>>> =>
    api.delete(`/products/${id}`),

  updateStatus: (id: string, data: { status: string }): Promise<AxiosResponse<ApiResponse<any>>> =>
    api.put(`/products/${id}/status`, data),

  bulkUpdate: (data: { productIds: string[]; updates: any }): Promise<AxiosResponse<ApiResponse<any>>> =>
    api.post('/products/bulk-update', data),

  importProducts: (data: FormData): Promise<AxiosResponse<ApiResponse<any>>> =>
    api.post('/products/import', data, {
      headers: { 'Content-Type': 'multipart/form-data' }
    }),

  exportProducts: (params: { format?: string }): Promise<AxiosResponse<ApiResponse<any>>> =>
    api.get('/products/export', { params }),
};

// Stations API
export const StationsAPI = {
  getStations: (params: { 
    page?: number; 
    search?: string; 
    status?: string; 
    city?: string;
    brandVisibility?: string;
  }): Promise<AxiosResponse<ApiResponse<any[]>>> =>
    api.get('/stations', { params }),

  getStation: (id: string): Promise<AxiosResponse<ApiResponse<any>>> =>
    api.get(`/stations/${id}`),

  createStation: (data: any): Promise<AxiosResponse<ApiResponse<any>>> =>
    api.post('/stations', data),

  updateStation: (id: string, data: any): Promise<AxiosResponse<ApiResponse<any>>> =>
    api.put(`/stations/${id}`, data),

  deleteStation: (id: string): Promise<AxiosResponse<ApiResponse<any>>> =>
    api.delete(`/stations/${id}`),

  updateStatus: (id: string, data: { status: string; reason?: string; estimatedFixTime?: string }): Promise<AxiosResponse<ApiResponse<any>>> =>
    api.put(`/stations/${id}/status`, data),

  updateBrandVisibility: (id: string, data: { visibleOn: string[] }): Promise<AxiosResponse<ApiResponse<any>>> =>
    api.put(`/stations/${id}/brand-visibility`, data),

  bulkUpdate: (data: { stationIds: string[]; updates: any }): Promise<AxiosResponse<ApiResponse<any>>> =>
    api.post('/stations/bulk-update', data),

  importStations: (data: FormData): Promise<AxiosResponse<ApiResponse<any>>> =>
    api.post('/stations/import', data, {
      headers: { 'Content-Type': 'multipart/form-data' }
    }),

  exportStations: (params: { format?: string; brand?: string }): Promise<AxiosResponse<ApiResponse<any>>> =>
    api.get('/stations/export', { params }),
};

// Users API
export const UsersAPI = {
  getUsers: (params: { 
    role?: string; 
    status?: string; 
    page?: number;
    brandAccess?: string;
  }): Promise<AxiosResponse<ApiResponse<User[]>>> =>
    api.get('/users', { params }),

  getUser: (id: string): Promise<AxiosResponse<ApiResponse<User>>> =>
    api.get(`/users/${id}`),

  createUser: (data: any): Promise<AxiosResponse<ApiResponse<User>>> =>
    api.post('/users', data),

  updateUser: (id: string, data: any): Promise<AxiosResponse<ApiResponse<User>>> =>
    api.put(`/users/${id}`, data),

  deleteUser: (id: string): Promise<AxiosResponse<ApiResponse<any>>> =>
    api.delete(`/users/${id}`),

  updateStatus: (id: string, data: { status: string }): Promise<AxiosResponse<ApiResponse<any>>> =>
    api.put(`/users/${id}/status`, data),

  updateRole: (id: string, data: { role: string; permissions: string[]; brandAccess: string[] }): Promise<AxiosResponse<ApiResponse<any>>> =>
    api.put(`/users/${id}/role`, data),

  resetPassword: (id: string): Promise<AxiosResponse<ApiResponse<any>>> =>
    api.post(`/users/${id}/reset-password`),
};

// Combined API object
const API = {
  auth: {
    login: AuthAPI.login,
    logout: AuthAPI.logout,
    profile: AuthAPI.getProfile,
    updateProfile: AuthAPI.updateProfile,
    changePassword: AuthAPI.changePassword,
  },
  dashboard: {
    summary: DashboardAPI.getSummary,
    stats: DashboardAPI.getStats,
    crossBrandSummary: DashboardAPI.getCrossBrandSummary,
  },
  forms: FormsAPI,
  products: ProductsAPI,
  stations: StationsAPI,
  users: UsersAPI,
};

export default API;