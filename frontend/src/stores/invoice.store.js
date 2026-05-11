import { defineStore } from 'pinia';
import { ref } from 'vue';
import * as invoiceApi from '@/api/invoice.api';

export const useInvoiceStore = defineStore('invoice', () => {
  const invoices = ref([]);
  const loading = ref(false);
  const error = ref(null);

  async function fetchInvoices() {
    loading.value = true;
    error.value = null;
    try {
      invoices.value = await invoiceApi.getAll();
    } catch (e) {
      error.value = e.message || 'Lỗi tải danh sách hóa đơn';
    } finally {
      loading.value = false;
    }
  }

  async function generateInvoice(meterId) {
    loading.value = true;
    try {
      const invoice = await invoiceApi.generate(meterId);
      invoices.value.unshift(invoice);
      return invoice;
    } catch (e) {
      throw e;
    } finally {
      loading.value = false;
    }
  }

  return { invoices, loading, error, fetchInvoices, generateInvoice };
});
