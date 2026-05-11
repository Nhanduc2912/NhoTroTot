import api from '@/api/axios.config';

export const login = (dto) => api.post('/auth/login', dto);
export const register = (dto) => api.post('/auth/register', dto);
export const getMe = () => api.get('/auth/me');
