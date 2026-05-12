<template>
  <div class="p-6">
    <div class="flex justify-between items-center mb-6">
      <h1 class="text-2xl font-bold text-gray-800">Báo hỏng & Sửa chữa</h1>
      <button @click="openCreateModal" class="bg-primary text-white px-4 py-2 rounded-lg font-medium hover:bg-primary-hover">
        + Gửi yêu cầu mới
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
    <div v-else-if="tickets.length === 0" class="text-center py-20 text-gray-400">
      <span class="text-5xl">🛠️</span>
      <p class="mt-3">Chưa có yêu cầu nào</p>
    </div>

    <!-- Data -->
    <div v-else class="space-y-4">
      <div v-for="ticket in tickets" :key="ticket.id" class="bg-white rounded-xl shadow-sm border border-gray-200 p-5 flex flex-col md:flex-row justify-between gap-4">
        <div class="flex-1">
          <div class="flex items-center gap-2 mb-2">
            <span :class="getPriorityClass(ticket.priority)" class="px-2 py-0.5 rounded-full text-[10px] font-bold uppercase tracking-wider">
               {{ ticket.priority }}
            </span>
            <span :class="getStatusClass(ticket.status)" class="px-2 py-0.5 rounded-full text-[10px] font-bold uppercase tracking-wider">
               {{ ticket.status }}
            </span>
          </div>
          <h3 class="text-lg font-bold text-gray-900">{{ ticket.title }}</h3>
          <p class="text-gray-600 text-sm mt-1">{{ ticket.description }}</p>
          <div class="text-xs text-gray-400 mt-3">
             Phòng {{ ticket.roomNumber }} • {{ formatDate(ticket.createdAt) }}
          </div>
        </div>
      </div>
    </div>

    <!-- Create Modal -->
    <div v-if="showModal" class="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4">
      <div class="bg-white rounded-xl shadow-lg p-6 max-w-md w-full">
        <h2 class="text-xl font-bold mb-4">Gửi yêu cầu sửa chữa</h2>
        <form @submit.prevent="submitTicket" class="space-y-4">
          <div>
            <label class="block text-sm font-medium text-gray-700">Phòng (Room ID)</label>
            <input type="number" v-model="form.roomId" required class="mt-1 block w-full border border-gray-300 rounded-lg px-3 py-2" />
          </div>
          <div>
            <label class="block text-sm font-medium text-gray-700">Tiêu đề</label>
            <input v-model="form.title" required placeholder="VD: Hỏng vòi nước" class="mt-1 block w-full border border-gray-300 rounded-lg px-3 py-2" />
          </div>
          <div>
            <label class="block text-sm font-medium text-gray-700">Mô tả chi tiết</label>
            <textarea v-model="form.description" rows="3" class="mt-1 block w-full border border-gray-300 rounded-lg px-3 py-2"></textarea>
          </div>
          <div>
            <label class="block text-sm font-medium text-gray-700">Mức độ ưu tiên</label>
            <select v-model="form.priority" class="mt-1 block w-full border border-gray-300 rounded-lg px-3 py-2">
                <option value="0">Thấp</option>
                <option value="1">Trung bình</option>
                <option value="2">Cao</option>
                <option value="3">Khẩn cấp</option>
            </select>
          </div>
          
          <div class="flex justify-end gap-3 mt-6">
            <button type="button" @click="showModal = false" class="px-4 py-2 border border-gray-300 rounded-lg text-gray-700">Hủy</button>
            <button type="submit" :disabled="submitting" class="px-4 py-2 bg-primary text-white rounded-lg hover:bg-primary-hover disabled:opacity-50">Gửi</button>
          </div>
        </form>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue';
import { useTicketStore } from '@/stores/ticket.store';
import { storeToRefs } from 'pinia';
import { formatDate } from '@/utils/date';

const store = useTicketStore();
const { tickets, loading, error } = storeToRefs(store);

const showModal = ref(false);
const submitting = ref(false);

const form = reactive({
  roomId: '',
  title: '',
  description: '',
  priority: '1'
});

onMounted(() => {
  store.fetchTickets();
});

const openCreateModal = () => {
  showModal.value = true;
};

const submitTicket = async () => {
  submitting.value = true;
  try {
    await store.createTicket({
        ...form,
        roomId: parseInt(form.roomId),
        priority: parseInt(form.priority)
    });
    showModal.value = false;
    alert('Gửi yêu cầu thành công!');
  } catch (err) {
    alert(err.message || 'Lỗi gửi yêu cầu');
  } finally {
    submitting.value = false;
  }
};

const getStatusClass = (status) => {
    if (status === 'Open') return 'bg-blue-100 text-blue-600';
    if (status === 'InProgress') return 'bg-amber-100 text-amber-600';
    if (status === 'Resolved') return 'bg-emerald-100 text-emerald-600';
    return 'bg-gray-100 text-gray-600';
};

const getPriorityClass = (priority) => {
    if (priority === 'Critical') return 'bg-red-600 text-white';
    if (priority === 'High') return 'bg-orange-100 text-orange-600';
    if (priority === 'Medium') return 'bg-blue-100 text-blue-600';
    return 'bg-gray-100 text-gray-600';
};
</script>
