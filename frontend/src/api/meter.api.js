import api from '@/api/axios.config';

export const create = (dto) => api.post('/meters', dto);
export const getByRoom = (roomId) => api.get(`/meters/room/${roomId}`);
