import api from '@/api/axios.config';

export const getRevenue = (year, propertyId) => api.get('/reports/revenue', { params: { year, propertyId } });
export const getOccupancy = (propertyId) => api.get('/reports/occupancy', { params: { propertyId } });
export const getDebt = () => api.get('/reports/debt');
export const getOverview = () => api.get('/reports/overview');
