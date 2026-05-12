import api from '@/api/axios.config';

export const getAll = () => api.get('/tickets');
export const create = (dto) => api.post('/tickets', dto);
export const updateStatus = (id, status) => api.patch(`/tickets/${id}/status`, { status });
