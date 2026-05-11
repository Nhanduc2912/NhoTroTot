<template>
  <div class="border-2 border-dashed border-gray-300 rounded-xl p-4 text-center hover:bg-gray-50 transition-colors relative cursor-pointer"
       @click="triggerFileInput"
       @dragover.prevent="dragOver = true"
       @dragleave.prevent="dragOver = false"
       @drop.prevent="handleDrop"
       :class="{ 'bg-blue-50 border-blue-300': dragOver }">
    
    <input type="file" ref="fileInput" @change="handleFileChange" accept="image/jpeg, image/png, image/jpg" class="hidden" />

    <div v-if="loading" class="flex flex-col items-center justify-center py-4">
      <div class="animate-spin rounded-full h-8 w-8 border-4 border-primary border-t-transparent mb-2"></div>
      <span class="text-sm text-gray-500">AI đang phân tích ảnh...</span>
    </div>

    <div v-else-if="previewUrl" class="flex flex-col items-center">
       <img :src="previewUrl" class="h-32 object-contain rounded mb-2" />
       <button @click.stop="clearImage" class="text-xs text-red-500 hover:text-red-700 underline">Xóa ảnh</button>
    </div>

    <div v-else class="flex flex-col items-center py-4">
      <svg class="w-10 h-10 text-gray-400 mb-2" fill="none" stroke="currentColor" viewBox="0 0 24 24" xmlns="http://www.w3.org/2000/svg"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 9a2 2 0 012-2h.93a2 2 0 001.664-.89l.812-1.22A2 2 0 0110.07 4h3.86a2 2 0 011.664.89l.812 1.22A2 2 0 0018.07 7H19a2 2 0 012 2v9a2 2 0 01-2 2H5a2 2 0 01-2-2V9z"></path><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 13a3 3 0 11-6 0 3 3 0 016 0z"></path></svg>
      <p class="text-sm font-medium text-gray-700">Chụp hoặc tải ảnh đồng hồ</p>
      <p class="text-xs text-gray-500 mt-1">Dùng AI tự động nhận diện chữ số</p>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue';
import * as meterApi from '@/api/meter.api';

const emit = defineEmits(['result', 'error']);

const fileInput = ref(null);
const loading = ref(false);
const previewUrl = ref(null);
const dragOver = ref(false);

const triggerFileInput = () => {
    if (!loading.value) fileInput.value.click();
};

const handleFileChange = (e) => {
    const file = e.target.files[0];
    if (file) processFile(file);
};

const handleDrop = (e) => {
    dragOver.value = false;
    const file = e.dataTransfer.files[0];
    if (file) processFile(file);
};

const clearImage = () => {
    previewUrl.value = null;
    if (fileInput.value) fileInput.value.value = '';
};

const processFile = async (file) => {
    if (!file.type.startsWith('image/')) {
        emit('error', 'Vui lòng chọn file ảnh (JPG/PNG)');
        return;
    }

    previewUrl.value = URL.createObjectURL(file);
    loading.value = true;
    
    try {
        const result = await meterApi.uploadOcr(file);
        // AI returns { reading, confidence, message }
        emit('result', result);
    } catch (err) {
        emit('error', err.message || 'Lỗi nhận diện OCR');
        clearImage();
    } finally {
        loading.value = false;
    }
};
</script>
