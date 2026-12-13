import axios from 'axios';

const api = axios.create({
  baseURL: '/api',
  headers: {
    'Content-Type': 'application/json'
  }
});

api.interceptors.request.use((config) => {
  const token = localStorage.getItem('govbalance_token');
  if (token && config.headers) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

api.interceptors.response.use(
  (response) => response,
  async (error) => {
    if (error.response?.status === 401) {
      const refreshToken = localStorage.getItem('govbalance_refresh_token');
      if (refreshToken && !error.config._retry) {
        error.config._retry = true;
        try {
          const res = await axios.post('/api/auth/refresh', { refreshToken });
          localStorage.setItem('govbalance_token', res.data.accessToken);
          localStorage.setItem('govbalance_refresh_token', res.data.refreshToken);
          error.config.headers.Authorization = `Bearer ${res.data.accessToken}`;
          return api(error.config);
        } catch {
          localStorage.removeItem('govbalance_token');
          localStorage.removeItem('govbalance_refresh_token');
          localStorage.removeItem('govbalance_user');
          window.location.href = '/login';
        }
      } else {
        localStorage.removeItem('govbalance_token');
        localStorage.removeItem('govbalance_refresh_token');
        localStorage.removeItem('govbalance_user');
        window.location.href = '/login';
      }
    }
    return Promise.reject(error);
  }
);

export default api;
