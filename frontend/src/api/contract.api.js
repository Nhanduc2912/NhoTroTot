import api from '@/api/axios.config';

export const getAll = () => api.get('/contracts');
export const getById = (id) => api.get(`/contracts/${id}`);
export const create = (dto) => api.post('/contracts', dto);
export const terminate = (id) => api.patch(`/contracts/${id}/terminate`);
