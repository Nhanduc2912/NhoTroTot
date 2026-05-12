<template>
  <div class="bg-gray-50 pb-16">
    <!-- Hero Section -->
    <div class="relative bg-primary overflow-hidden">
      <div class="absolute inset-0 bg-gradient-to-r from-blue-600 to-indigo-700 opacity-90"></div>
      <div class="relative max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-16 text-center lg:py-24">
        <h1 class="text-4xl font-extrabold tracking-tight text-white sm:text-5xl lg:text-6xl">
          Tìm phòng trọ ưng ý, <span class="text-blue-200">nhanh chóng & dễ dàng</span>
        </h1>
        <p class="mt-4 max-w-2xl mx-auto text-xl text-blue-100">
          Nền tảng kết nối trực tiếp giữa chủ trọ và người thuê. Đảm bảo thông tin minh bạch, chính xác.
        </p>
      </div>
    </div>

    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 -mt-10 relative z-10">
      
      <!-- Filters -->
      <div class="bg-white p-6 rounded-2xl shadow-xl shadow-gray-200/50 border border-gray-100 mb-10 flex flex-wrap gap-5 items-end transform transition-all">
         <div class="flex-1 min-w-[200px]">
            <label class="block text-sm font-semibold text-gray-700 mb-2">📍 Khu vực (Quận/Huyện)</label>
            <div class="relative">
              <select v-model="filters.district" class="w-full appearance-none bg-gray-50 border border-gray-200 rounded-xl px-4 py-3 text-gray-700 focus:outline-none focus:ring-2 focus:ring-primary/50 focus:border-primary transition-all">
                 <option value="">Tất cả khu vực</option>
                 <option value="Quận 1">Quận 1</option>
                 <option value="Quận 3">Quận 3</option>
                 <option value="Quận 7">Quận 7</option>
                 <option value="Quận 10">Quận 10</option>
                 <option value="Bình Thạnh">Bình Thạnh</option>
                 <option value="Thủ Đức">Thủ Đức</option>
              </select>
              <div class="pointer-events-none absolute inset-y-0 right-0 flex items-center px-4 text-gray-500">
                <svg class="h-4 w-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 9l-7 7-7-7"></path></svg>
              </div>
            </div>
         </div>
         <div class="flex-1 min-w-[200px]">
            <label class="block text-sm font-semibold text-gray-700 mb-2">💰 Mức giá tối đa (VNĐ)</label>
            <input type="number" step="500000" v-model="filters.maxPrice" placeholder="Ví dụ: 5000000" class="w-full bg-gray-50 border border-gray-200 rounded-xl px-4 py-3 text-gray-700 focus:outline-none focus:ring-2 focus:ring-primary/50 focus:border-primary transition-all" />
         </div>
         <div class="w-full sm:w-auto">
            <button @click="applyFilters" class="w-full sm:w-auto bg-primary text-white px-8 py-3 rounded-xl hover:bg-blue-700 hover:shadow-lg hover:shadow-blue-500/30 transition-all duration-300 font-semibold flex items-center justify-center gap-2">
               <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z"></path></svg>
               Tìm kiếm
            </button>
         </div>
      </div>

      <div class="flex flex-col lg:flex-row gap-8">
         <!-- Room List -->
         <div class="flex-1">
            <div class="flex justify-between items-end mb-6 border-b border-gray-200 pb-4">
               <h2 class="text-2xl font-bold text-gray-900 tracking-tight">Phòng trống nổi bật</h2>
               <span class="text-sm font-medium bg-blue-50 text-primary px-3 py-1 rounded-full border border-blue-100">{{ total }} phòng</span>
            </div>

            <!-- Loading -->
            <div v-if="loading" class="flex justify-center py-20">
              <div class="animate-spin rounded-full h-12 w-12 border-4 border-gray-200 border-t-primary"></div>
            </div>

            <!-- Error -->
            <div v-else-if="error" class="bg-red-50 border border-red-200 rounded-xl p-5 text-red-700 flex items-center gap-3">
              <svg class="w-6 h-6 flex-shrink-0" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4m0 4h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z"></path></svg>
              <span class="font-medium">{{ error }}</span>
            </div>

            <!-- Empty -->
            <div v-else-if="rooms.length === 0" class="text-center py-20 bg-white rounded-2xl border border-gray-100 shadow-sm">
              <div class="w-20 h-20 bg-gray-50 rounded-full flex items-center justify-center mx-auto mb-4">
                <span class="text-4xl">🔍</span>
              </div>
              <h3 class="text-lg font-bold text-gray-900 mb-1">Không tìm thấy phòng</h3>
              <p class="text-gray-500">Hãy thử thay đổi điều kiện tìm kiếm của bạn.</p>
            </div>

            <!-- Data -->
            <div v-else class="grid grid-cols-1 md:grid-cols-2 gap-6">
              <RoomCard v-for="room in rooms" :key="room.id" :room="room" :is-landlord="false" class="h-full" />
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
