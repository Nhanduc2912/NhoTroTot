import api from '@/api/axios.config';

export const getAll = (params) => api.get('/rooms', { params });
export const getAllByLandlord = (params) => api.get('/rooms/landlord', { params });
export const getById = (id) => api.get(`/rooms/${id}`);
export const create = (dto) => api.post('/rooms', dto);
export const update = (id, dto) => api.put(`/rooms/${id}`, dto);
export const updateStatus = (id, status) => api.patch(`/rooms/${id}/status`, { status });
export const remove = (id) => api.delete(`/rooms/${id}`);
