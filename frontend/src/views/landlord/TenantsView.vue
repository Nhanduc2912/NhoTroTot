<template>
  <div class="p-6">
    <div class="flex justify-between items-center mb-6">
      <h1 class="text-2xl font-bold text-gray-800">Quản lý Khách thuê & Hợp đồng</h1>
      <button @click="openCreateModal" class="bg-primary text-white px-4 py-2 rounded-lg hover:bg-primary-hover transition-colors font-medium">
        + Tạo Hợp Đồng Mới
      </button>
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
      <p class="mt-3">Chưa có hợp đồng nào</p>
    </div>

    <!-- Data -->
    <div v-else class="bg-white rounded-xl shadow-sm border border-gray-200 overflow-hidden">
      <table class="min-w-full divide-y divide-gray-200">
        <thead class="bg-gray-50">
          <tr>
            <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Phòng/Khu trọ</th>
            <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Khách thuê</th>
            <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Thời hạn</th>
            <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Tiền cọc</th>
            <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Trạng thái</th>
            <th class="px-6 py-3 text-right text-xs font-medium text-gray-500 uppercase tracking-wider">Thao tác</th>
          </tr>
        </thead>
        <tbody class="bg-white divide-y divide-gray-200">
          <tr v-for="contract in contracts" :key="contract.id">
            <td class="px-6 py-4 whitespace-nowrap">
              <div class="text-sm font-medium text-gray-900">Phòng {{ contract.roomNumber }}</div>
              <div class="text-sm text-gray-500">{{ contract.propertyName }}</div>
            </td>
            <td class="px-6 py-4 whitespace-nowrap">
              <div class="text-sm text-gray-900">{{ contract.tenantName }}</div>
              <div class="text-sm text-gray-500">{{ contract.tenantEmail }}</div>
            </td>
            <td class="px-6 py-4 whitespace-nowrap">
              <div class="text-sm text-gray-900">{{ formatDate(contract.startDate) }} - {{ formatDate(contract.endDate) }}</div>
            </td>
            <td class="px-6 py-4 whitespace-nowrap text-sm text-gray-900">
              {{ formatVND(contract.depositAmount) }}
            </td>
            <td class="px-6 py-4 whitespace-nowrap">
              <span v-if="contract.status === 'Active'" class="px-2 inline-flex text-xs leading-5 font-semibold rounded-full bg-green-100 text-green-800">
                Đang thuê
              </span>
              <span v-else-if="contract.status === 'Terminated'" class="px-2 inline-flex text-xs leading-5 font-semibold rounded-full bg-red-100 text-red-800">
                Đã thanh lý
              </span>
              <span v-else class="px-2 inline-flex text-xs leading-5 font-semibold rounded-full bg-gray-100 text-gray-800">
                {{ contract.status }}
              </span>
            </td>
            <td class="px-6 py-4 whitespace-nowrap text-right text-sm font-medium">
              <button v-if="contract.status === 'Active'" @click="handleTerminate(contract.id)" class="text-red-600 hover:text-red-900">Thanh lý</button>
            </td>
          </tr>
        </tbody>
      </table>
    </div>

    <!-- Modal Tạo HĐ -->
    <div v-if="showModal" class="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4">
      <div class="bg-white rounded-xl shadow-lg p-6 max-w-md w-full">
        <h2 class="text-xl font-bold mb-4">Tạo hợp đồng mới</h2>
        <form @submit.prevent="submitForm" class="space-y-4">
          <div>
            <label class="block text-sm font-medium text-gray-700">Room ID</label>
            <input type="number" v-model="form.roomId" required class="mt-1 block w-full border border-gray-300 rounded-lg px-3 py-2" />
          </div>
          <div>
            <label class="block text-sm font-medium text-gray-700">Tenant ID</label>
            <input type="number" v-model="form.tenantId" required class="mt-1 block w-full border border-gray-300 rounded-lg px-3 py-2" />
          </div>
          <div>
            <label class="block text-sm font-medium text-gray-700">Tiền cọc</label>
            <input type="number" v-model="form.depositAmount" required class="mt-1 block w-full border border-gray-300 rounded-lg px-3 py-2" />
          </div>
          <div>
            <label class="block text-sm font-medium text-gray-700">Ngày bắt đầu</label>
            <input type="date" v-model="form.startDate" required class="mt-1 block w-full border border-gray-300 rounded-lg px-3 py-2" />
          </div>
          
          <div class="flex justify-end gap-3 mt-6">
            <button type="button" @click="showModal = false" class="px-4 py-2 border border-gray-300 rounded-lg text-gray-700">Hủy</button>
            <button type="submit" :disabled="submitting" class="px-4 py-2 bg-primary text-white rounded-lg hover:bg-primary-hover disabled:opacity-50">Tạo</button>
          </div>
        </form>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue';
import { useContractStore } from '@/stores/contract.store';
import { storeToRefs } from 'pinia';
import { formatVND } from '@/utils/currency';
import { formatDate } from '@/utils/date';

const store = useContractStore();
const { contracts, loading, error } = storeToRefs(store);

const showModal = ref(false);
const submitting = ref(false);

const form = reactive({
  roomId: '',
  tenantId: '',
  depositAmount: '',
  startDate: new Date().toISOString().split('T')[0]
});

onMounted(() => {
  store.fetchContracts();
});

const openCreateModal = () => {
  showModal.value = true;
};

const handleTerminate = async (id) => {
  if (confirm('Bạn có chắc chắn muốn thanh lý hợp đồng này không?')) {
    try {
      await store.terminateContract(id);
    } catch (err) {
      alert(err.message);
    }
  }
};

const submitForm = async () => {
  submitting.value = true;
  try {
    const payload = {
      roomId: parseInt(form.roomId),
      tenantId: parseInt(form.tenantId),
      depositAmount: parseFloat(form.depositAmount),
      startDate: new Date(form.startDate).toISOString()
    };
    await store.createContract(payload);
    showModal.value = false;
  } catch (err) {
    alert(err.message || 'Lỗi tạo hợp đồng');
  } finally {
    submitting.value = false;
  }
};
</script>
