import api from '@/api/axios.config';

export const getAll = () => api.get('/properties');
export const getById = (id) => api.get(`/properties/${id}`);
export const create = (dto) => api.post('/properties', dto);
export const update = (id, dto) => api.put(`/properties/${id}`, dto);
export const remove = (id) => api.delete(`/properties/${id}`);
