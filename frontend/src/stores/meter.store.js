import { defineStore } from 'pinia';
import { ref } from 'vue';
import * as meterApi from '@/api/meter.api';

export const useMeterStore = defineStore('meter', () => {
  const meters = ref([]);
  const loading = ref(false);
  const error = ref(null);

  async function fetchByRoom(roomId) {
    loading.value = true;
    error.value = null;
    try {
      meters.value = await meterApi.getByRoom(roomId);
    } catch (e) {
      error.value = e.message || 'Lỗi tải lịch sử chỉ số';
    } finally {
      loading.value = false;
    }
  }

  async function createMeter(dto) {
    loading.value = true;
    try {
      const meter = await meterApi.create(dto);
      meters.value.unshift(meter);
      return meter;
    } catch (e) {
      throw e;
    } finally {
      loading.value = false;
    }
  }

  return { meters, loading, error, fetchByRoom, createMeter };
});
