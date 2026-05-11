import api from '@/api/axios.config';

export const generate = (meterId) => api.post('/invoices/generate', { meterId });
export const getAll = () => api.get('/invoices');
export const getById = (id) => api.get(`/invoices/${id}`);
