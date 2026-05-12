<template>
  <div class="p-6">
    <div class="flex justify-between items-center mb-6">
      <h1 class="text-2xl font-bold text-gray-800">Quản lý Báo hỏng</h1>
    </div>

    <!-- Loading -->
    <div v-if="loading" class="flex justify-center py-20">
      <div class="animate-spin rounded-full h-10 w-10 border-4 border-primary border-t-transparent"></div>
    </div>

    <!-- Data -->
    <div v-else class="bg-white rounded-xl shadow-sm border border-gray-200 overflow-hidden">
      <table class="min-w-full divide-y divide-gray-200">
        <thead class="bg-gray-50">
          <tr>
            <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Thông tin</th>
            <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Tiêu đề</th>
            <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Ưu tiên</th>
            <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Trạng thái</th>
            <th class="px-6 py-3 text-right text-xs font-medium text-gray-500 uppercase tracking-wider">Cập nhật</th>
          </tr>
        </thead>
        <tbody class="bg-white divide-y divide-gray-200">
          <tr v-for="ticket in tickets" :key="ticket.id">
            <td class="px-6 py-4 whitespace-nowrap text-sm">
                <div class="font-medium text-gray-900">Phòng {{ ticket.roomNumber }}</div>
                <div class="text-gray-500">{{ ticket.reporterName }}</div>
            </td>
            <td class="px-6 py-4 text-sm text-gray-900">
                <div class="font-bold">{{ ticket.title }}</div>
                <div class="text-xs text-gray-500 line-clamp-1">{{ ticket.description }}</div>
            </td>
            <td class="px-6 py-4 whitespace-nowrap">
                 <span :class="getPriorityClass(ticket.priority)" class="px-2 py-1 rounded text-xs font-medium">
                     {{ ticket.priority }}
                 </span>
            </td>
            <td class="px-6 py-4 whitespace-nowrap">
                <select :value="ticket.status" @change="updateStatus(ticket.id, $event.target.value)" 
                        class="text-xs border border-gray-300 rounded p-1">
                    <option value="Open">Chờ xử lý</option>
                    <option value="InProgress">Đang sửa</option>
                    <option value="Resolved">Đã xong</option>
                    <option value="Closed">Đóng</option>
                </select>
            </td>
            <td class="px-6 py-4 whitespace-nowrap text-right text-xs text-gray-400">
                {{ formatDate(ticket.createdAt) }}
            </td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>
</template>

<script setup>
import { onMounted } from 'vue';
import { useTicketStore } from '@/stores/ticket.store';
import { storeToRefs } from 'pinia';
import { formatDate } from '@/utils/date';

const store = useTicketStore();
const { tickets, loading } = storeToRefs(store);

onMounted(() => {
  store.fetchTickets();
});

const updateStatus = async (id, status) => {
    try {
        await store.updateTicketStatus(id, status);
    } catch (err) {
        alert(err.message);
    }
};

const getPriorityClass = (priority) => {
    if (priority === 'Critical') return 'bg-red-600 text-white';
    if (priority === 'High') return 'bg-orange-100 text-orange-600';
    if (priority === 'Medium') return 'bg-blue-100 text-blue-600';
    return 'bg-gray-100 text-gray-600';
};
</script>
