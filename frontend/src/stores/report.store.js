import { defineStore } from 'pinia';
import { ref } from 'vue';
import * as reportApi from '@/api/report.api';

export const useReportStore = defineStore('report', () => {
  const overview = ref(null);
  const revenue = ref(null);
  const occupancy = ref(null);
  const debts = ref([]);
  
  const loading = ref(false);
  const error = ref(null);

  async function fetchOverview() {
    loading.value = true;
    try {
      overview.value = await reportApi.getOverview();
    } catch (e) {
      error.value = e.message || 'Lỗi tải tổng quan';
    } finally {
      loading.value = false;
    }
  }

  async function fetchRevenue(year, propertyId = null) {
    loading.value = true;
    try {
      revenue.value = await reportApi.getRevenue(year, propertyId);
    } catch (e) {
      error.value = e.message || 'Lỗi tải báo cáo doanh thu';
    } finally {
      loading.value = false;
    }
  }

  async function fetchOccupancy(propertyId = null) {
    loading.value = true;
    try {
      occupancy.value = await reportApi.getOccupancy(propertyId);
    } catch (e) {
      error.value = e.message || 'Lỗi tải báo cáo phòng trống';
    } finally {
      loading.value = false;
    }
  }

  async function fetchDebts() {
    loading.value = true;
    try {
      debts.value = await reportApi.getDebt();
    } catch (e) {
      error.value = e.message || 'Lỗi tải danh sách nợ';
    } finally {
      loading.value = false;
    }
  }

  return { overview, revenue, occupancy, debts, loading, error, fetchOverview, fetchRevenue, fetchOccupancy, fetchDebts };
});
