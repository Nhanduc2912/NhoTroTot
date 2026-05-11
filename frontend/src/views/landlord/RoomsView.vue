<template>
  <div class="p-6">
    <div class="flex justify-between items-center mb-6">
      <h1 class="text-2xl font-bold text-gray-800">Quản lý Phòng</h1>
      <button @click="openCreateModal" class="bg-primary text-white px-4 py-2 rounded-lg hover:bg-primary-hover transition-colors font-medium">
        + Thêm phòng
      </button>
    </div>

    <!-- Filter (Simple) -->
    <div class="mb-6 flex gap-4">
      <select v-model="filterStatus" @change="fetchData" class="border border-gray-300 rounded-lg px-3 py-2">
        <option value="">Tất cả trạng thái</option>
        <option value="Available">Còn trống</option>
        <option value="Occupied">Đang thuê</option>
        <option value="Maintenance">Đang sửa</option>
      </select>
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
    <div v-else-if="rooms.length === 0" class="text-center py-20 text-gray-400">
      <span class="text-5xl">🏠</span>
      <p class="mt-3">Chưa có phòng nào</p>
    </div>

    <!-- Data -->
    <div v-else class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
      <RoomCard v-for="room in rooms" :key="room.id" :room="room" :is-landlord="true" @edit="openEditModal" />
    </div>

    <!-- Modal Form -->
    <div v-if="showModal" class="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4">
      <div class="bg-white rounded-xl shadow-lg p-6 max-w-2xl w-full max-h-[90vh] overflow-y-auto">
        <h2 class="text-xl font-bold mb-4">{{ isEditing ? 'Sửa phòng' : 'Thêm phòng' }}</h2>
        <form @submit.prevent="submitForm" class="space-y-4">
          <div v-if="!isEditing">
            <label class="block text-sm font-medium text-gray-700">Khu trọ</label>
            <select v-model="form.propertyId" required class="mt-1 block w-full border border-gray-300 rounded-lg px-3 py-2">
              <option value="" disabled>Chọn khu trọ</option>
              <option v-for="p in propertyStore.properties" :key="p.id" :value="p.id">{{ p.name }}</option>
            </select>
          </div>
          <div class="grid grid-cols-2 gap-4">
            <div>
              <label class="block text-sm font-medium text-gray-700">Số phòng</label>
              <input v-model="form.roomNumber" required class="mt-1 block w-full border border-gray-300 rounded-lg px-3 py-2" />
            </div>
            <div>
              <label class="block text-sm font-medium text-gray-700">Tầng</label>
              <input type="number" v-model="form.floor" required class="mt-1 block w-full border border-gray-300 rounded-lg px-3 py-2" />
            </div>
             <div>
              <label class="block text-sm font-medium text-gray-700">Diện tích (m2)</label>
              <input type="number" step="0.1" v-model="form.area" required class="mt-1 block w-full border border-gray-300 rounded-lg px-3 py-2" />
            </div>
             <div>
              <label class="block text-sm font-medium text-gray-700">Tối đa (người)</label>
              <input type="number" v-model="form.maxOccupancy" required class="mt-1 block w-full border border-gray-300 rounded-lg px-3 py-2" />
            </div>
          </div>
          
          <div class="grid grid-cols-2 gap-4">
            <div>
              <label class="block text-sm font-medium text-gray-700">Giá thuê/tháng</label>
              <input type="number" v-model="form.monthlyRent" required class="mt-1 block w-full border border-gray-300 rounded-lg px-3 py-2" />
            </div>
            <div>
              <label class="block text-sm font-medium text-gray-700">Giá điện</label>
              <input type="number" v-model="form.electricPrice" required class="mt-1 block w-full border border-gray-300 rounded-lg px-3 py-2" />
            </div>
            <div>
              <label class="block text-sm font-medium text-gray-700">Giá nước</label>
              <input type="number" v-model="form.waterPrice" required class="mt-1 block w-full border border-gray-300 rounded-lg px-3 py-2" />
            </div>
            <div>
              <label class="block text-sm font-medium text-gray-700">Giá Wifi</label>
              <input type="number" v-model="form.wifiPrice" required class="mt-1 block w-full border border-gray-300 rounded-lg px-3 py-2" />
            </div>
            <div>
              <label class="block text-sm font-medium text-gray-700">Tiền rác</label>
              <input type="number" v-model="form.garbagePrice" required class="mt-1 block w-full border border-gray-300 rounded-lg px-3 py-2" />
            </div>
          </div>

          <div class="flex justify-end gap-3 mt-6">
            <button type="button" @click="showModal = false" class="px-4 py-2 border border-gray-300 rounded-lg text-gray-700">Hủy</button>
            <button type="submit" :disabled="submitting" class="px-4 py-2 bg-primary text-white rounded-lg hover:bg-primary-hover disabled:opacity-50">Lưu</button>
          </div>
        </form>
      </div>
    </div>

  </div>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue';
import { useRoomStore } from '@/stores/room.store';
import { usePropertyStore } from '@/stores/property.store';
import { storeToRefs } from 'pinia';
import RoomCard from '@/components/rooms/RoomCard.vue';

const store = useRoomStore();
const propertyStore = usePropertyStore();
const { rooms, loading, error } = storeToRefs(store);

const filterStatus = ref('');
const showModal = ref(false);
const isEditing = ref(false);
const submitting = ref(false);
const editId = ref(null);

const form = reactive({
  propertyId: '',
  roomNumber: '',
  floor: 1,
  area: 20,
  monthlyRent: 3000000,
  electricPrice: 3500,
  waterPrice: 20000,
  wifiPrice: 100000,
  garbagePrice: 50000,
  maxOccupancy: 2,
  images: []
});

const fetchData = () => {
  store.fetchRoomsByLandlord({ status: filterStatus.value });
};

onMounted(() => {
  fetchData();
  propertyStore.fetchProperties();
});

const openCreateModal = () => {
  isEditing.value = false;
  Object.assign(form, { propertyId: '', roomNumber: '', floor: 1, area: 20, monthlyRent: 3000000, electricPrice: 3500, waterPrice: 20000, wifiPrice: 100000, garbagePrice: 50000, maxOccupancy: 2, images: [] });
  showModal.value = true;
};

const openEditModal = (room) => {
  isEditing.value = true;
  editId.value = room.id;
  Object.assign(form, room);
  showModal.value = true;
};

const submitForm = async () => {
  submitting.value = true;
  try {
    if (isEditing.value) {
      await store.updateRoom(editId.value, form);
    } else {
      await store.createRoom(form);
    }
    showModal.value = false;
  } catch (err) {
    alert(err.message || 'Có lỗi xảy ra');
  } finally {
    submitting.value = false;
  }
};
</script>
