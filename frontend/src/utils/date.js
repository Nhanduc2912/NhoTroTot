const VN_TZ = 'Asia/Ho_Chi_Minh'

export const formatDate = (iso) => {
  if (!iso) return '—'
  return new Intl.DateTimeFormat('vi-VN', {
    day: '2-digit', month: '2-digit', year: 'numeric', timeZone: VN_TZ
  }).format(new Date(iso))
}

export const formatMonthYear = (month, year) => `Tháng ${month}/${year}`
export const currentMonthYear = () => {
  const now = new Date()
  return { month: now.getMonth() + 1, year: now.getFullYear() }
}
