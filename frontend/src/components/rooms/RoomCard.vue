<template>
  <div class="bg-white rounded-xl border border-gray-200 shadow-sm overflow-hidden hover:shadow-md transition-shadow">
    <div class="h-48 bg-gray-200 relative">
      <img v-if="room.images && room.images.length > 0" :src="room.images[0]" class="w-full h-full object-cover" />
      <div v-else class="flex items-center justify-center h-full text-gray-400">
        No image
      </div>
      <div class="absolute top-2 right-2">
        <span v-if="room.status === 'Available'" class="bg-emerald-100 text-emerald-700 text-xs font-medium px-2.5 py-1 rounded-full shadow-sm">Còn trống</span>
        <span v-else-if="room.status === 'Occupied'" class="bg-blue-100 text-blue-700 text-xs font-medium px-2.5 py-1 rounded-full shadow-sm">Đang thuê</span>
        <span v-else class="bg-amber-100 text-amber-700 text-xs font-medium px-2.5 py-1 rounded-full shadow-sm">Đang sửa</span>
      </div>
    </div>
    <div class="p-4">
      <div class="text-xs text-gray-500 mb-1 truncate">{{ room.propertyName }} • {{ room.district }}</div>
      <h3 class="text-lg font-bold text-gray-900 mb-2">Phòng {{ room.roomNumber }}</h3>
      <div class="text-primary font-bold text-xl mb-3">{{ formatVND(room.monthlyRent) }}<span class="text-sm text-gray-500 font-normal">/tháng</span></div>
      
      <div class="flex flex-wrap gap-2 text-sm text-gray-600 mb-4">
        <span class="bg-gray-100 px-2 py-1 rounded">Tầng {{ room.floor }}</span>
        <span class="bg-gray-100 px-2 py-1 rounded">{{ room.area }} m²</span>
        <span class="bg-gray-100 px-2 py-1 rounded">Tối đa {{ room.maxOccupancy }} người</span>
      </div>

      <div class="flex gap-2 mt-4" v-if="isLandlord">
        <button @click="$emit('edit', room)" class="flex-1 bg-gray-50 border border-gray-200 text-gray-700 px-4 py-2 rounded-lg hover:bg-gray-100 transition-colors text-sm font-medium">Sửa</button>
      </div>
      <div class="mt-4" v-else>
         <router-link :to="`/rooms/${room.id}`" class="block w-full text-center bg-primary text-white px-4 py-2 rounded-lg hover:bg-primary-hover transition-colors font-medium">Xem chi tiết</router-link>
      </div>
    </div>
  </div>
</template>

<script setup>
import { formatVND } from '@/utils/currency';

defineProps({
  room: { type: Object, required: true },
  isLandlord: { type: Boolean, default: false }
});

defineEmits(['edit']);
</script>
