<template>
  <div class="min-h-screen bg-gray-50 pb-12">
    <!-- Navbar placeholder -->
    <header class="bg-white shadow-sm sticky top-0 z-10">
       <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-4 flex justify-between items-center">
          <h1 class="text-xl font-bold text-primary">NhàTrọ Tốt</h1>
          <nav class="flex gap-4">
             <router-link to="/" class="text-gray-600 hover:text-primary">Tìm phòng</router-link>
             <router-link to="/roommates" class="text-primary font-medium">Ghép phòng</router-link>
          </nav>
       </div>
    </header>

    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 mt-8">
        <div class="flex justify-between items-center mb-6">
           <h2 class="text-2xl font-bold text-gray-900">Tìm Bạn Ghép Phòng</h2>
           <button @click="openProfileModal" class="bg-white border border-primary text-primary px-4 py-2 rounded-lg font-medium hover:bg-blue-50">
               {{ myProfile ? 'Sửa hồ sơ của tôi' : 'Tạo hồ sơ ghép phòng' }}
           </button>
        </div>

        <div class="mb-8">
            <h3 class="text-lg font-bold text-gray-800 mb-4 flex items-center gap-2">
                <svg xmlns="http://www.w3.org/2000/svg" class="h-5 w-5 text-amber-500" viewBox="0 0 20 20" fill="currentColor">
                  <path fill-rule="evenodd" d="M11.3 1.046A1 1 0 0112 2v5h4a1 1 0 01.82 1.573l-7 10A1 1 0 018 18v-5H4a1 1 0 01-.82-1.573l7-10a1 1 0 011.12-.38z" clip-rule="evenodd" />
                </svg>
                Gợi ý từ AI (Độ tương thích cao nhất)
            </h3>
            
            <div v-if="loading" class="flex justify-center py-10">
                <div class="animate-spin rounded-full h-8 w-8 border-4 border-primary border-t-transparent"></div>
            </div>
            <div v-else-if="!myProfile" class="bg-blue-50 text-blue-800 p-6 rounded-xl border border-blue-100 text-center">
                Vui lòng tạo hồ sơ của bạn để AI có thể gợi ý người phù hợp nhất!
                <br>
                <button @click="openProfileModal" class="mt-3 bg-primary text-white px-4 py-2 rounded-lg font-medium">Tạo hồ sơ ngay</button>
            </div>
            <div v-else-if="matches.length === 0" class="text-gray-500 italic">
                Chưa tìm thấy người phù hợp cao.
            </div>
            <div v-else class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
                <!-- Match Cards -->
                <div v-for="match in matches" :key="match.profileId" class="bg-white rounded-xl shadow-sm border border-amber-200 overflow-hidden relative">
                     <div class="absolute top-0 right-0 bg-amber-100 text-amber-800 font-bold px-3 py-1 rounded-bl-lg text-sm border-b border-l border-amber-200">
                         Tương thích {{ Math.round(match.similarityScore * 100) }}%
                     </div>
                     <div class="p-5">
                         <div class="flex items-center gap-3 mb-4">
                             <div class="w-12 h-12 bg-gray-200 rounded-full flex items-center justify-center text-xl">👤</div>
                             <div>
                                 <div class="font-bold text-gray-900">{{ match.tenantName }}</div>
                                 <div class="text-xs text-gray-500">{{ match.genderPreference === 'male' ? 'Nam' : match.genderPreference === 'female' ? 'Nữ' : 'Bất kỳ' }}</div>
                             </div>
                         </div>
                         <p class="text-sm text-gray-600 mb-4 line-clamp-2">{{ match.bio || 'Chưa có giới thiệu.' }}</p>
                         <div class="space-y-1 text-sm text-gray-700">
                             <div class="flex justify-between"><span class="text-gray-500">Ngân sách:</span> <b>{{ formatVND(match.budget) }}</b></div>
                             <div class="flex justify-between"><span class="text-gray-500">Giờ ngủ:</span> <span>{{ match.sleepTime }}h</span></div>
                             <div class="flex justify-between"><span class="text-gray-500">Sạch sẽ:</span> <span>{{ match.cleanlinessScore }}/5</span></div>
                         </div>
                         <button class="w-full mt-4 bg-gray-100 text-gray-800 py-2 rounded font-medium hover:bg-gray-200">Liên hệ</button>
                     </div>
                </div>
            </div>
        </div>
        
        <hr class="my-8">

        <div>
            <h3 class="text-lg font-bold text-gray-800 mb-4">Tất cả người đang tìm ghép phòng</h3>
            <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
                <!-- All Profiles Cards -->
                <div v-for="profile in profiles" :key="profile.id" class="bg-white rounded-xl shadow-sm border border-gray-200 p-5 hover:shadow-md">
                     <div class="flex items-center gap-3 mb-3">
                         <div class="w-10 h-10 bg-gray-100 rounded-full flex items-center justify-center text-gray-400">👤</div>
                         <div>
                             <div class="font-bold text-gray-900 text-sm">{{ profile.tenantName }}</div>
                             <div class="text-xs text-primary font-medium">Tìm ở: {{ profile.preferredDistrict || 'Bất kỳ' }}</div>
                         </div>
                     </div>
                     <div class="text-sm text-gray-700 mb-2">Ngân sách: <span class="font-bold text-green-600">{{ formatVND(profile.budget) }}</span></div>
                     <p class="text-sm text-gray-500 line-clamp-2">{{ profile.bio }}</p>
                </div>
            </div>
        </div>
    </div>

    <!-- Profile Modal -->
    <div v-if="showModal" class="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4">
      <div class="bg-white rounded-xl shadow-lg p-6 max-w-2xl w-full max-h-[90vh] overflow-y-auto">
        <h2 class="text-xl font-bold mb-4">{{ myProfile ? 'Sửa hồ sơ' : 'Tạo hồ sơ ghép phòng' }}</h2>
        <form @submit.prevent="submitProfile" class="space-y-4">
            
            <div class="grid grid-cols-2 gap-4">
                <div>
                    <label class="block text-sm font-medium text-gray-700">Ngân sách (VND)</label>
                    <input type="number" v-model="form.budget" required class="mt-1 block w-full border border-gray-300 rounded-lg px-3 py-2" />
                </div>
                <div>
                    <label class="block text-sm font-medium text-gray-700">Quận mong muốn</label>
                    <input type="text" v-model="form.preferredDistrict" placeholder="VD: Quận 7" class="mt-1 block w-full border border-gray-300 rounded-lg px-3 py-2" />
                </div>
            </div>

            <div class="grid grid-cols-3 gap-4">
                <div>
                    <label class="block text-sm font-medium text-gray-700">Giờ ngủ (0-23)</label>
                    <input type="number" min="0" max="23" v-model="form.sleepTime" required class="mt-1 block w-full border border-gray-300 rounded-lg px-3 py-2" />
                </div>
                <div>
                    <label class="block text-sm font-medium text-gray-700">Sạch sẽ (1-5)</label>
                    <input type="number" min="1" max="5" v-model="form.cleanlinessScore" required class="mt-1 block w-full border border-gray-300 rounded-lg px-3 py-2" />
                </div>
                <div>
                    <label class="block text-sm font-medium text-gray-700">Chịu ồn (1-5)</label>
                    <input type="number" min="1" max="5" v-model="form.noiseTolerance" required class="mt-1 block w-full border border-gray-300 rounded-lg px-3 py-2" />
                </div>
            </div>

            <div class="flex gap-6 mt-2">
                <label class="flex items-center gap-2 text-sm text-gray-700">
                    <input type="checkbox" v-model="form.hasPet" class="rounded text-primary focus:ring-primary h-4 w-4">
                    Có thú cưng
                </label>
                <label class="flex items-center gap-2 text-sm text-gray-700">
                    <input type="checkbox" v-model="form.smokingAllowed" class="rounded text-primary focus:ring-primary h-4 w-4">
                    Hút thuốc
                </label>
            </div>

            <div>
                <label class="block text-sm font-medium text-gray-700">Yêu cầu giới tính bạn ghép</label>
                <select v-model="form.genderPreference" class="mt-1 block w-full border border-gray-300 rounded-lg px-3 py-2">
                    <option value="any">Không quan trọng</option>
                    <option value="male">Nam</option>
                    <option value="female">Nữ</option>
                </select>
            </div>

            <div>
                <label class="block text-sm font-medium text-gray-700">Giới thiệu bản thân</label>
                <textarea v-model="form.bio" rows="3" class="mt-1 block w-full border border-gray-300 rounded-lg px-3 py-2" placeholder="Vài dòng giới thiệu..."></textarea>
            </div>

            <div class="flex items-center gap-2 mt-2">
                 <input type="checkbox" v-model="form.isActive" id="isActive" class="rounded text-primary focus:ring-primary h-4 w-4">
                 <label for="isActive" class="text-sm font-medium text-gray-700">Hiển thị hồ sơ công khai (Đang tìm phòng)</label>
            </div>

            <div class="flex justify-end gap-3 mt-6">
                <button type="button" @click="showModal = false" class="px-4 py-2 border border-gray-300 rounded-lg text-gray-700 hover:bg-gray-50">Hủy</button>
                <button type="submit" :disabled="submitting" class="px-4 py-2 bg-primary text-white rounded-lg hover:bg-primary-hover disabled:opacity-50">
                    Lưu hồ sơ
                </button>
            </div>
        </form>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue';
import { useRoommateStore } from '@/stores/roommate.store';
import { storeToRefs } from 'pinia';
import { formatVND } from '@/utils/currency';

const store = useRoommateStore();
const { profiles, matches, myProfile, loading } = storeToRefs(store);

const showModal = ref(false);
const submitting = ref(false);

const form = reactive({
  budget: 2000000,
  preferredDistrict: '',
  moveInDate: null,
  sleepTime: 23,
  cleanlinessScore: 4,
  noiseTolerance: 3,
  hasPet: false,
  smokingAllowed: false,
  genderPreference: 'any',
  bio: '',
  isActive: true
});

onMounted(async () => {
    await store.fetchMyProfile();
    await store.fetchAllProfiles();
    if (myProfile.value && myProfile.value.isActive) {
        await store.fetchMatches();
    }
});

const openProfileModal = () => {
    if (myProfile.value) {
        Object.assign(form, myProfile.value);
    } else {
        // Reset defaults
        Object.assign(form, { budget: 2000000, preferredDistrict: '', moveInDate: null, sleepTime: 23, cleanlinessScore: 4, noiseTolerance: 3, hasPet: false, smokingAllowed: false, genderPreference: 'any', bio: '', isActive: true });
    }
    showModal.value = true;
};

const submitProfile = async () => {
    submitting.value = true;
    try {
        await store.saveProfile(form);
        showModal.value = false;
        alert('Lưu hồ sơ thành công!');
        if (form.isActive) {
            await store.fetchMatches();
        } else {
            matches.value = [];
        }
        await store.fetchAllProfiles();
    } catch (err) {
        alert(err.message || 'Có lỗi xảy ra');
    } finally {
        submitting.value = false;
    }
};
</script>
