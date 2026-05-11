import api from '@/api/axios.config';

export const create = (dto) => api.post('/meters', dto);
export const getByRoom = (roomId) => api.get(`/meters/room/${roomId}`);
export const uploadOcr = (file) => {
    const formData = new FormData();
    formData.append('file', file);
    return api.post('/meters/ocr', formData, {
        headers: {
            'Content-Type': 'multipart/form-data'
        }
    });
};
