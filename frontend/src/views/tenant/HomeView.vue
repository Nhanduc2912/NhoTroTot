<template>
  <div class="min-h-screen bg-gray-50 pb-12">
    <!-- Navbar placeholder -->
    <header class="bg-white shadow-sm sticky top-0 z-10">
       <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-4 flex justify-between items-center">
          <h1 class="text-xl font-bold text-primary">NhàTrọ Tốt</h1>
          <nav class="flex gap-4">
             <router-link to="/login" class="text-gray-600 hover:text-primary">Đăng nhập</router-link>
          </nav>
       </div>
    </header>

    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 mt-8">
      
      <!-- Filters & Map Toggle -->
      <div class="bg-white p-4 rounded-xl shadow-sm border border-gray-100 mb-6 flex flex-wrap gap-4 items-end">
         <div class="flex-1 min-w-[200px]">
            <label class="block text-sm font-medium text-gray-700 mb-1">Quận/Huyện</label>
            <select v-model="filters.district" class="w-full border border-gray-300 rounded-lg px-3 py-2">
               <option value="">Tất cả</option>
               <option value="Quận 1">Quận 1</option>
               <option value="Quận 3">Quận 3</option>
               <option value="Quận 7">Quận 7</option>
               <option value="Quận 10">Quận 10</option>
               <option value="Bình Thạnh">Bình Thạnh</option>
               <option value="Thủ Đức">Thủ Đức</option>
            </select>
         </div>
         <div class="flex-1 min-w-[200px]">
            <label class="block text-sm font-medium text-gray-700 mb-1">Giá tối đa</label>
            <input type="number" step="500000" v-model="filters.maxPrice" placeholder="Ví dụ: 5000000" class="w-full border border-gray-300 rounded-lg px-3 py-2" />
         </div>
         <div>
            <button @click="applyFilters" class="bg-primary text-white px-6 py-2 rounded-lg hover:bg-primary-hover transition-colors font-medium h-[42px]">
               Tìm kiếm
            </button>
         </div>
      </div>

      <div class="flex flex-col lg:flex-row gap-6">
         <!-- Room List -->
         <div class="flex-1">
            <div class="flex justify-between items-center mb-4">
               <h2 class="text-xl font-bold text-gray-800">Phòng trống nổi bật</h2>
               <span class="text-sm text-gray-500">{{ total }} phòng tìm thấy</span>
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
              <span class="text-5xl">🔍</span>
              <p class="mt-3">Không tìm thấy phòng phù hợp</p>
            </div>

            <!-- Data -->
            <div v-else class="grid grid-cols-1 md:grid-cols-2 gap-4">
              <RoomCard v-for="room in rooms" :key="room.id" :room="room" :is-landlord="false" />
            </div>
         </div>

         <!-- Map View -->
         <div class="w-full lg:w-1/3 xl:w-5/12 h-[600px] lg:sticky lg:top-24">
            <div class="bg-white p-2 rounded-xl shadow-sm border border-gray-100 h-full">
               <RoomMap :rooms="rooms" />
            </div>
         </div>
      </div>

    </div>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue';
import { useRoomStore } from '@/stores/room.store';
import { storeToRefs } from 'pinia';
import RoomCard from '@/components/rooms/RoomCard.vue';
import RoomMap from '@/components/map/RoomMap.vue';

const store = useRoomStore();
const { rooms, loading, error, total } = storeToRefs(store);

const filters = reactive({
  district: '',
  maxPrice: '',
  status: 'Available'
});

const applyFilters = () => {
  const query = { status: 'Available' };
  if (filters.district) query.district = filters.district;
  if (filters.maxPrice) query.maxPrice = filters.maxPrice;
  
  store.fetchRooms(query);
};

onMounted(() => {
  applyFilters();
});
</script>
