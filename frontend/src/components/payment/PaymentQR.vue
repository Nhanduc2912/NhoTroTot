<template>
  <div class="bg-white rounded-xl border border-gray-200 p-6 text-center space-y-4">
    <!-- QR Code -->
    <img
      :src="payment.qrImageUrl"
      alt="QR thanh toán"
      class="mx-auto w-52 h-52 rounded-lg border object-contain"
    />

    <!-- Thông tin CK -->
    <div class="bg-gray-50 rounded-lg p-4 text-left space-y-2 text-sm">
      <div class="flex justify-between">
        <span class="text-gray-500">Ngân hàng</span>
        <span class="font-medium">{{ payment.bankName }}</span>
      </div>
      <div class="flex justify-between">
        <span class="text-gray-500">Số tài khoản</span>
        <span class="font-medium font-mono">{{ payment.accountNumber }}</span>
      </div>
      <div class="flex justify-between">
        <span class="text-gray-500">Số tiền</span>
        <span class="font-bold text-blue-600">{{
          formatVND(payment.amount)
        }}</span>
      </div>
      <div class="flex justify-between">
        <span class="text-gray-500">Nội dung CK</span>
        <span class="font-medium font-mono text-red-600">{{
          payment.content
        }}</span>
      </div>
    </div>

    <!-- Trạng thái -->
    <div
      v-if="paid"
      class="bg-emerald-50 border border-emerald-200 rounded-lg p-4 text-emerald-700 font-medium"
    >
      ✅ Thanh toán thành công!
    </div>
    <div
      v-else
      class="flex items-center justify-center gap-2 text-gray-500 text-sm"
    >
      <div
        class="animate-spin rounded-full h-4 w-4 border-2 border-blue-500 border-t-transparent"
      ></div>
      Đang chờ xác nhận ({{ countdown }}s)...
    </div>
    
    <div class="text-xs text-gray-400 mt-2">
      (Sau khi chuyển khoản, vui lòng đợi ít phút để hệ thống xác nhận)
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, onUnmounted } from "vue";
import { formatVND } from "@/utils/currency";
import * as paymentApi from "@/api/payment.api";

const props = defineProps({
  payment: { type: Object, required: true },
  invoiceId: { type: Number, required: true },
});
const emit = defineEmits(["paid"]);

const paid = ref(false);
const countdown = ref(300); // 5 phút timeout cho mỗi lần quét
let interval = null;
let countdownInterval = null;

onMounted(() => {
  // Polling check status
  interval = setInterval(async () => {
    try {
      const res = await paymentApi.checkStatus(props.invoiceId);
      if (res.status === "Paid" || res.status === "PartialPaid") {
        paid.value = true;
        clearInterval(interval);
        clearInterval(countdownInterval);
        emit("paid");
      }
    } catch {
      /* bỏ qua lỗi mạng tạm thời */
    }
  }, 3000);

  // Coundown hiển thị
  countdownInterval = setInterval(() => {
    if (countdown.value > 0) {
      countdown.value--;
    } else {
      clearInterval(interval);
      clearInterval(countdownInterval);
      // Có thể emit event timeout để cha tắt popup
    }
  }, 1000);
});

onUnmounted(() => {
  clearInterval(interval);
  clearInterval(countdownInterval);
});
</script>
