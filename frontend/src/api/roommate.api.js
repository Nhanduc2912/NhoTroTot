import api from '@/api/axios.config';

export const getAllProfiles = (params) => api.get('/roommates', { params });
export const getMyProfile = () => api.get('/roommates/profile');
export const saveProfile = (dto) => api.post('/roommates/profile', dto);
export const getMatches = () => api.get('/roommates/matches');
