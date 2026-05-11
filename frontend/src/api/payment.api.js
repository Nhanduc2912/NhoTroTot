import api from '@/api/axios.config';

export const createPaymentInfo = (invoiceId) => api.post('/payments/create', { invoiceId });
export const checkStatus = (invoiceId) => api.get(`/payments/status/${invoiceId}`);
