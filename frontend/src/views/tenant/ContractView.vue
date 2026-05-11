<template>
  <div class="p-6">
    <div class="flex justify-between items-center mb-6">
      <h1 class="text-2xl font-bold text-gray-800">Hợp đồng của tôi</h1>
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
    <div v-else-if="contracts.length === 0" class="text-center py-20 text-gray-400">
      <span class="text-5xl">📄</span>
      <p class="mt-3">Bạn chưa thuê phòng nào</p>
    </div>

    <!-- Data -->
    <div v-else class="grid grid-cols-1 md:grid-cols-2 gap-6">
      <div v-for="contract in contracts" :key="contract.id" class="bg-white rounded-xl shadow-sm border border-gray-200 p-5 hover:shadow-md transition-shadow relative overflow-hidden">
        
        <div class="absolute top-2 right-2">
            <span v-if="contract.status === 'Active'" class="bg-green-100 text-green-700 text-xs font-medium px-2.5 py-1 rounded-full shadow-sm">Đang thuê</span>
            <span v-else class="bg-red-100 text-red-700 text-xs font-medium px-2.5 py-1 rounded-full shadow-sm">Đã thanh lý</span>
        </div>

        <h3 class="text-xl font-bold text-gray-900 mb-1">Phòng {{ contract.roomNumber }}</h3>
        <p class="text-gray-500 text-sm mb-4">{{ contract.propertyName }}</p>

        <div class="space-y-2 text-sm text-gray-700">
            <div class="flex justify-between">
                <span class="text-gray-500">Tiền cọc:</span>
                <span class="font-bold">{{ formatVND(contract.depositAmount) }}</span>
            </div>
            <div class="flex justify-between">
                <span class="text-gray-500">Ngày bắt đầu:</span>
                <span class="font-medium">{{ formatDate(contract.startDate) }}</span>
            </div>
            <div class="flex justify-between" v-if="contract.endDate">
                <span class="text-gray-500">Ngày kết thúc:</span>
                <span class="font-medium">{{ formatDate(contract.endDate) }}</span>
            </div>
        </div>

      </div>
    </div>
  </div>
</template>

<script setup>
import { onMounted } from 'vue';
import { useContractStore } from '@/stores/contract.store';
import { storeToRefs } from 'pinia';
import { formatVND } from '@/utils/currency';
import { formatDate } from '@/utils/date';

const store = useContractStore();
const { contracts, loading, error } = storeToRefs(store);

onMounted(() => {
  store.fetchContracts();
});
</script>
