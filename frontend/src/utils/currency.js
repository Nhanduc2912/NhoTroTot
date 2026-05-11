export const formatVND = (amount) =>
  new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(amount || 0)

export const parseVND = (str) => parseInt(str.replace(/[^\d]/g, '')) || 0
