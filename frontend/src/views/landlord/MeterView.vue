<template>
  <div class="p-6">
    <div class="flex justify-between items-center mb-6">
      <h1 class="text-2xl font-bold text-gray-800">Ghi chỉ số Điện/Nước</h1>
    </div>

    <!-- Form Chọn Phòng -->
    <div class="bg-white rounded-xl shadow-sm border border-gray-200 p-5 mb-6">
      <div class="flex gap-4 items-end">
        <div class="flex-1">
          <label class="block text-sm font-medium text-gray-700 mb-1">Chọn phòng để ghi chỉ số</label>
          <select v-model="selectedRoomId" @change="loadMeters" class="w-full border border-gray-300 rounded-lg px-3 py-2">
             <option value="" disabled>-- Chọn phòng --</option>
             <option v-for="room in availableRooms" :key="room.id" :value="room.id">
               {{ room.propertyName }} - Phòng {{ room.roomNumber }}
             </option>
          </select>
        </div>
      </div>
    </div>

    <div v-if="selectedRoomId" class="grid grid-cols-1 lg:grid-cols-2 gap-6">
        <!-- Form Ghi Mới -->
        <div class="bg-white rounded-xl shadow-sm border border-gray-200 p-5">
            <h3 class="text-lg font-bold text-gray-900 mb-4">Nhập chỉ số tháng này</h3>
            <form @submit.prevent="submitMeter" class="space-y-4">
                <div>
                    <label class="block text-sm font-medium text-gray-700 mb-2">AI Nhận diện (Tùy chọn)</label>
                    <OcrUploader @result="handleOcrResult" @error="handleOcrError" />
                    <div v-if="ocrMessage" :class="ocrIsError ? 'text-red-500' : 'text-blue-600'" class="text-sm mt-2 text-center font-medium">
                       {{ ocrMessage }}
                    </div>
                </div>

                <div>
                    <label class="block text-sm font-medium text-gray-700">Ngày ghi</label>
                    <input type="date" v-model="form.readingDate" required class="mt-1 block w-full border border-gray-300 rounded-lg px-3 py-2" />
                </div>
                <div class="grid grid-cols-2 gap-4">
                    <div>
                        <label class="block text-sm font-medium text-gray-700">Điện cũ</label>
                        <input type="number" step="0.1" v-model="form.electricOld" required class="mt-1 block w-full border border-gray-300 rounded-lg px-3 py-2" />
                    </div>
                    <div>
                        <label class="block text-sm font-medium text-gray-700">Điện mới <span v-if="isOcrActive" class="text-xs text-blue-500">(AI)</span></label>
                        <input type="number" step="0.1" v-model="form.electricNew" required class="mt-1 block w-full border border-gray-300 rounded-lg px-3 py-2" :class="{'border-blue-300 bg-blue-50': isOcrActive}" />
                    </div>
                </div>
                <div class="grid grid-cols-2 gap-4">
                    <div>
                        <label class="block text-sm font-medium text-gray-700">Nước cũ</label>
                        <input type="number" step="0.1" v-model="form.waterOld" required class="mt-1 block w-full border border-gray-300 rounded-lg px-3 py-2" />
                    </div>
                    <div>
                        <label class="block text-sm font-medium text-gray-700">Nước mới</label>
                        <input type="number" step="0.1" v-model="form.waterNew" required class="mt-1 block w-full border border-gray-300 rounded-lg px-3 py-2" />
                    </div>
                </div>
                <div class="flex justify-end mt-4">
                    <button type="submit" :disabled="submitting" class="px-6 py-2 bg-primary text-white rounded-lg hover:bg-primary-hover disabled:opacity-50 font-medium w-full">Lưu chỉ số</button>
                </div>
            </form>
        </div>

        <!-- Lịch sử -->
        <div class="bg-white rounded-xl shadow-sm border border-gray-200 p-5">
            <h3 class="text-lg font-bold text-gray-900 mb-4">Lịch sử ghi chỉ số</h3>
            
            <div v-if="meterStore.loading" class="flex justify-center py-10">
                <div class="animate-spin rounded-full h-8 w-8 border-4 border-primary border-t-transparent"></div>
            </div>
            
            <div v-else-if="meterStore.meters.length === 0" class="text-center py-10 text-gray-400">
                Chưa có dữ liệu cho phòng này.
            </div>

            <div v-else class="space-y-4 max-h-[400px] overflow-y-auto pr-2">
                <div v-for="meter in meterStore.meters" :key="meter.id" class="border border-gray-200 rounded-lg p-3">
                    <div class="flex justify-between items-center mb-2">
                        <span class="font-medium text-gray-900">{{ formatDate(meter.readingDate) }}</span>
                        <button @click="generateInvoice(meter.id)" class="text-xs bg-emerald-100 text-emerald-700 px-2 py-1 rounded hover:bg-emerald-200">Tạo hóa đơn</button>
                    </div>
                    <div class="grid grid-cols-2 text-sm text-gray-600 gap-2">
                        <div>⚡ Điện: {{ meter.electricOld }} → {{ meter.electricNew }}</div>
                        <div>💧 Nước: {{ meter.waterOld }} → {{ meter.waterNew }}</div>
                    </div>
                </div>
            </div>
        </div>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted, computed } from 'vue';
import { useRoomStore } from '@/stores/room.store';
import { useMeterStore } from '@/stores/meter.store';
import { useInvoiceStore } from '@/stores/invoice.store';
import { formatDate } from '@/utils/date';
import OcrUploader from '@/components/meter/OcrUploader.vue';

const roomStore = useRoomStore();
const meterStore = useMeterStore();
const invoiceStore = useInvoiceStore();

const selectedRoomId = ref('');
const submitting = ref(false);

const ocrMessage = ref('');
const ocrIsError = ref(false);
const isOcrActive = ref(false);

const availableRooms = computed(() => roomStore.rooms.filter(r => r.status === 'Occupied'));

const form = reactive({
  readingDate: new Date().toISOString().split('T')[0],
  electricOld: 0,
  electricNew: 0,
  waterOld: 0,
  waterNew: 0
});

onMounted(() => {
  // Fetch occupied rooms
  roomStore.fetchRoomsByLandlord({ status: 'Occupied' });
});

const loadMeters = async () => {
    if(!selectedRoomId.value) return;
    await meterStore.fetchByRoom(selectedRoomId.value);
    
    // Auto fill old readings from latest meter
    if (meterStore.meters.length > 0) {
        const latest = meterStore.meters[0];
        form.electricOld = latest.electricNew;
        form.waterOld = latest.waterNew;
    } else {
        form.electricOld = 0;
        form.waterOld = 0;
    }
    form.electricNew = form.electricOld;
    form.waterNew = form.waterOld;
    
    ocrMessage.value = '';
    isOcrActive.value = false;
};

const handleOcrResult = (result) => {
    isOcrActive.value = false;
    ocrIsError.value = false;

    if (result.message === 'failed' || !result.reading) {
        ocrIsError.value = true;
        ocrMessage.value = 'AI không thể nhận diện chữ số. Vui lòng nhập tay.';
    } else {
        form.electricNew = parseFloat(result.reading);
        isOcrActive.value = true;
        if (result.message === 'low_confidence') {
             ocrMessage.value = `AI nhận diện: ${result.reading} (Độ tin cậy thấp, vui lòng kiểm tra lại)`;
        } else {
             ocrMessage.value = `AI nhận diện thành công: ${result.reading} (${Math.round(result.confidence * 100)}%)`;
        }
    }
};

const handleOcrError = (err) => {
    ocrIsError.value = true;
    ocrMessage.value = err;
    isOcrActive.value = false;
};

const submitMeter = async () => {
    submitting.value = true;
    try {
        await meterStore.createMeter({
            roomId: selectedRoomId.value,
            ...form
        });
        alert('Ghi chỉ số thành công!');
        // Refresh form
        form.electricOld = form.electricNew;
        form.waterOld = form.waterNew;
        ocrMessage.value = '';
        isOcrActive.value = false;
    } catch (err) {
        alert(err.message || 'Có lỗi xảy ra');
    } finally {
        submitting.value = false;
    }
};

const generateInvoice = async (meterId) => {
    if(confirm('Bạn muốn tạo hóa đơn từ chỉ số này?')) {
        try {
            await invoiceStore.generateInvoice(meterId);
            alert('Tạo hóa đơn thành công!');
        } catch (err) {
            alert(err.message || 'Lỗi tạo hóa đơn');
        }
    }
}
</script>
