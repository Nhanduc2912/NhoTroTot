<template>
  <div class="p-6">
    <div class="flex justify-between items-center mb-6">
      <h1 class="text-2xl font-bold text-gray-800">Quản lý Khu trọ</h1>
      <button @click="openCreateModal" class="bg-primary text-white px-4 py-2 rounded-lg hover:bg-primary-hover transition-colors font-medium">
        + Thêm khu trọ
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
    <div v-else-if="properties.length === 0" class="text-center py-20 text-gray-400">
      <span class="text-5xl">🏢</span>
      <p class="mt-3">Bạn chưa có khu trọ nào</p>
      <button @click="openCreateModal" class="mt-4 text-primary hover:underline">Tạo ngay</button>
    </div>

    <!-- Data -->
    <div v-else class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
      <div v-for="property in properties" :key="property.id" class="bg-white rounded-xl border border-gray-200 shadow-sm p-5 hover:shadow-md transition-shadow">
        <h3 class="text-xl font-bold text-gray-900 mb-2">{{ property.name }}</h3>
        <p class="text-gray-600 text-sm mb-4">{{ property.address }}, {{ property.district }}, {{ property.city }}</p>
        <div class="flex justify-between items-center text-sm">
          <span class="text-gray-500">Số phòng: <span class="font-bold text-gray-900">{{ property.roomCount }}</span></span>
          <div class="flex gap-2">
             <button @click="openEditModal(property)" class="text-primary hover:underline font-medium">Sửa</button>
          </div>
        </div>
      </div>
    </div>

    <!-- Modal Form (Basic Implementation) -->
    <div v-if="showModal" class="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4">
      <div class="bg-white rounded-xl shadow-lg p-6 max-w-md w-full">
        <h2 class="text-xl font-bold mb-4">{{ isEditing ? 'Sửa khu trọ' : 'Thêm khu trọ' }}</h2>
        <form @submit.prevent="submitForm" class="space-y-4">
          <div>
            <label class="block text-sm font-medium text-gray-700">Tên khu trọ</label>
            <input v-model="form.name" required class="mt-1 block w-full border border-gray-300 rounded-lg px-3 py-2" />
          </div>
          <div>
            <label class="block text-sm font-medium text-gray-700">Địa chỉ</label>
            <input v-model="form.address" required class="mt-1 block w-full border border-gray-300 rounded-lg px-3 py-2" />
          </div>
          <div class="grid grid-cols-2 gap-4">
             <div>
                <label class="block text-sm font-medium text-gray-700">Quận/Huyện</label>
                <input v-model="form.district" required class="mt-1 block w-full border border-gray-300 rounded-lg px-3 py-2" />
             </div>
             <div>
                <label class="block text-sm font-medium text-gray-700">Thành phố</label>
                <input v-model="form.city" required class="mt-1 block w-full border border-gray-300 rounded-lg px-3 py-2" />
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
import { usePropertyStore } from '@/stores/property.store';
import { storeToRefs } from 'pinia';

const store = usePropertyStore();
const { properties, loading, error } = storeToRefs(store);

const showModal = ref(false);
const isEditing = ref(false);
const submitting = ref(false);
const editId = ref(null);

const form = reactive({
  name: '',
  address: '',
  district: '',
  city: 'Hồ Chí Minh',
  lat: 10.8231,
  lng: 106.6297,
  description: ''
});

onMounted(() => {
  store.fetchProperties();
});

const openCreateModal = () => {
  isEditing.value = false;
  Object.assign(form, { name: '', address: '', district: '', city: 'Hồ Chí Minh', lat: 10.8231, lng: 106.6297, description: '' });
  showModal.value = true;
};

const openEditModal = (property) => {
  isEditing.value = true;
  editId.value = property.id;
  Object.assign(form, property);
  showModal.value = true;
};

const submitForm = async () => {
  submitting.value = true;
  try {
    if (isEditing.value) {
      await store.updateProperty(editId.value, form);
    } else {
      await store.createProperty(form);
    }
    showModal.value = false;
  } catch (err) {
    alert(err.message || 'Có lỗi xảy ra');
  } finally {
    submitting.value = false;
  }
};
</script>
