<template>
  <div class="p-6">
    <div class="flex justify-between items-center mb-6">
      <h1 class="text-2xl font-bold text-gray-800">Hóa đơn của tôi</h1>
    </div>

    <!-- Loading -->
    <div v-if="loading" class="flex justify-center py-20">
      <div class="animate-spin rounded-full h-10 w-10 border-4 border-primary border-t-transparent"></div>
    </div>

    <!-- Error -->
    <div v-else-if="error" class="bg-red-50 border border-red-200 rounded-xl p-4 text-red-700">
      {{ error }}
    </div>

    <!-- Empty -->
    <div v-else-if="invoices.length === 0" class="text-center py-20 text-gray-400">
      <span class="text-5xl">🧾</span>
      <p class="mt-3">Bạn chưa có hóa đơn nào</p>
    </div>

    <!-- Data -->
    <div v-else class="grid grid-cols-1 md:grid-cols-2 gap-6">
      <div v-for="invoice in invoices" :key="invoice.id" class="bg-white rounded-xl shadow-sm border border-gray-200 p-5 hover:shadow-md transition-shadow relative overflow-hidden">
        
        <div class="absolute top-2 right-2">
            <span v-if="invoice.status === 'Paid'" class="bg-green-100 text-green-700 text-xs font-medium px-2.5 py-1 rounded-full shadow-sm">Đã thanh toán</span>
            <span v-else-if="invoice.status === 'PartialPaid'" class="bg-blue-100 text-blue-700 text-xs font-medium px-2.5 py-1 rounded-full shadow-sm">Thanh toán 1 phần</span>
            <span v-else class="bg-red-100 text-red-700 text-xs font-medium px-2.5 py-1 rounded-full shadow-sm">Chưa thanh toán</span>
        </div>

        <h3 class="text-xl font-bold text-gray-900 mb-1">Tháng {{ invoice.month }}/{{ invoice.year }}</h3>
        <p class="text-gray-500 text-sm mb-4">Phòng {{ invoice.roomNumber }}</p>

        <div class="space-y-2 text-sm text-gray-700 mb-4">
            <div class="flex justify-between border-b pb-1 border-dashed border-gray-200">
                <span class="text-gray-500">Tiền phòng:</span>
                <span>{{ formatVND(invoice.rentAmount) }}</span>
            </div>
            <div class="flex justify-between border-b pb-1 border-dashed border-gray-200">
                <span class="text-gray-500">Tiền điện:</span>
                <span>{{ formatVND(invoice.electricAmount) }}</span>
            </div>
            <div class="flex justify-between border-b pb-1 border-dashed border-gray-200">
                <span class="text-gray-500">Tiền nước:</span>
                <span>{{ formatVND(invoice.waterAmount) }}</span>
            </div>
            <div class="flex justify-between border-b pb-1 border-dashed border-gray-200" v-if="invoice.wifiAmount > 0">
                <span class="text-gray-500">Tiền Wifi:</span>
                <span>{{ formatVND(invoice.wifiAmount) }}</span>
            </div>
            <div class="flex justify-between border-b pb-1 border-dashed border-gray-200" v-if="invoice.garbageAmount > 0">
                <span class="text-gray-500">Tiền rác:</span>
                <span>{{ formatVND(invoice.garbageAmount) }}</span>
            </div>
            <div class="flex justify-between border-b pb-1 border-gray-300 font-bold text-base mt-2 pt-2">
                <span class="text-gray-900">TỔNG CỘNG:</span>
                <span class="text-primary">{{ formatVND(invoice.totalAmount) }}</span>
            </div>
            <div class="flex justify-between pt-1 font-bold text-sm">
                <span class="text-gray-500">Đã trả:</span>
                <span class="text-green-600">{{ formatVND(invoice.paidAmount) }}</span>
            </div>
            <div class="flex justify-between text-sm text-gray-500 mt-2">
                <span>Hạn chót:</span>
                <span class="font-medium text-red-500">{{ formatDate(invoice.dueDate) }}</span>
            </div>
        </div>

        <div v-if="invoice.status !== 'Paid'" class="mt-4">
            <button @click="openPaymentModal(invoice.id)" class="w-full bg-primary text-white py-2 rounded-lg font-medium hover:bg-primary-hover transition-colors">
                Thanh toán ngay
            </button>
        </div>

      </div>
    </div>

    <!-- Modal Thanh Toán -->
    <div v-if="showPaymentModal" class="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4">
      <div class="bg-white rounded-xl shadow-lg p-6 max-w-sm w-full relative">
        <button @click="closePaymentModal" class="absolute top-4 right-4 text-gray-400 hover:text-gray-600">
           <svg xmlns="http://www.w3.org/2000/svg" class="h-6 w-6" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" />
           </svg>
        </button>
        <h2 class="text-xl font-bold mb-4 text-center">Thanh toán SePay</h2>
        
        <div v-if="loadingPayment" class="flex justify-center py-10">
          <div class="animate-spin rounded-full h-8 w-8 border-4 border-primary border-t-transparent"></div>
        </div>
        
        <div v-else-if="paymentError" class="bg-red-50 text-red-600 p-4 rounded-lg text-sm text-center">
          {{ paymentError }}
        </div>

        <PaymentQR v-else-if="paymentData" :payment="paymentData" :invoice-id="selectedInvoiceId" @paid="handlePaidSuccess" />
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import { useInvoiceStore } from '@/stores/invoice.store';
import { storeToRefs } from 'pinia';
import { formatVND } from '@/utils/currency';
import { formatDate } from '@/utils/date';
import * as paymentApi from '@/api/payment.api';
import PaymentQR from '@/components/payment/PaymentQR.vue';

const store = useInvoiceStore();
const { invoices, loading, error } = storeToRefs(store);

const showPaymentModal = ref(false);
const selectedInvoiceId = ref(null);
const paymentData = ref(null);
const loadingPayment = ref(false);
const paymentError = ref(null);

onMounted(() => {
  store.fetchInvoices();
});

const openPaymentModal = async (invoiceId) => {
  selectedInvoiceId.value = invoiceId;
  showPaymentModal.value = true;
  loadingPayment.value = true;
  paymentError.value = null;
  paymentData.value = null;

  try {
    paymentData.value = await paymentApi.createPaymentInfo(invoiceId);
  } catch (err) {
    paymentError.value = err.message || 'Không thể tạo mã QR thanh toán';
  } finally {
    loadingPayment.value = false;
  }
};

const closePaymentModal = () => {
  showPaymentModal.value = false;
  paymentData.value = null;
};

const handlePaidSuccess = () => {
  setTimeout(() => {
    closePaymentModal();
    store.fetchInvoices(); // Refresh danh sách hóa đơn
  }, 2000); // Đóng popup sau 2 giây
};
</script>
