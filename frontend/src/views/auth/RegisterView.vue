<template>
  <div class="min-h-screen flex bg-gray-50">
    <!-- Left side: Form -->
    <div class="flex-1 flex items-center justify-center py-12 px-4 sm:px-6 lg:px-8 bg-white shadow-2xl relative z-20 rounded-r-3xl lg:-mr-6">
      <div class="max-w-md w-full space-y-8">
        <div>
          <h2 class="mt-2 text-3xl font-extrabold text-gray-900 tracking-tight">Tạo tài khoản mới</h2>
          <p class="mt-2 text-sm text-gray-500">Tham gia cùng hàng ngàn người dùng khác</p>
        </div>
        
        <form class="mt-8 space-y-6" @submit.prevent="handleRegister">
          <div v-if="error" class="bg-red-50 border border-red-200 text-red-600 px-4 py-3 rounded-xl text-sm flex items-center gap-2">
            <svg class="w-5 h-5 flex-shrink-0" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4m0 4h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z"></path></svg>
            {{ error }}
          </div>
          
          <div class="space-y-4">
            <div>
              <label for="fullName" class="block text-sm font-medium text-gray-700 mb-1">Họ và tên</label>
              <input id="fullName" name="fullName" type="text" required v-model="form.fullName"
                class="appearance-none block w-full px-4 py-3 border border-gray-200 rounded-xl bg-gray-50 text-gray-900 focus:outline-none focus:ring-2 focus:ring-primary/50 focus:border-primary focus:bg-white transition-all sm:text-sm"
                placeholder="Nguyễn Văn A" />
            </div>
            <div>
              <label for="email" class="block text-sm font-medium text-gray-700 mb-1">Email</label>
              <input id="email" name="email" type="email" autocomplete="email" required v-model="form.email"
                class="appearance-none block w-full px-4 py-3 border border-gray-200 rounded-xl bg-gray-50 text-gray-900 focus:outline-none focus:ring-2 focus:ring-primary/50 focus:border-primary focus:bg-white transition-all sm:text-sm"
                placeholder="email@example.com" />
            </div>
            <div>
              <label for="password" class="block text-sm font-medium text-gray-700 mb-1">Mật khẩu</label>
              <input id="password" name="password" type="password" required v-model="form.password" minlength="6"
                class="appearance-none block w-full px-4 py-3 border border-gray-200 rounded-xl bg-gray-50 text-gray-900 focus:outline-none focus:ring-2 focus:ring-primary/50 focus:border-primary focus:bg-white transition-all sm:text-sm"
                placeholder="Ít nhất 6 ký tự" />
            </div>
            <div>
              <label for="role" class="block text-sm font-medium text-gray-700 mb-1">Bạn muốn sử dụng với vai trò?</label>
              <select id="role" name="role" required v-model="form.role"
                class="block w-full px-4 py-3 border border-gray-200 rounded-xl bg-gray-50 text-gray-900 focus:outline-none focus:ring-2 focus:ring-primary/50 focus:border-primary focus:bg-white transition-all sm:text-sm">
                <option value="Tenant">👤 Người thuê (Tìm phòng)</option>
                <option value="Landlord">🏠 Chủ trọ (Cho thuê phòng)</option>
              </select>
            </div>
          </div>

          <div>
            <button type="submit" :disabled="loading"
              class="group relative w-full flex justify-center py-3 px-4 border border-transparent text-sm font-bold rounded-xl text-white bg-primary hover:bg-blue-700 hover:shadow-lg hover:shadow-blue-500/30 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-primary disabled:opacity-50 transition-all transform hover:-translate-y-0.5">
              <span v-if="loading" class="animate-spin rounded-full h-5 w-5 border-2 border-white border-t-transparent mr-2"></span>
              Đăng ký tài khoản
            </button>
          </div>
        </form>

        <div class="text-center text-sm text-gray-600 mt-6">
          Đã có tài khoản?
          <router-link to="/login" class="font-bold text-primary hover:text-blue-700 transition-colors">
            Đăng nhập ngay
          </router-link>
        </div>
      </div>
    </div>

    <!-- Right side: Image/Branding -->
    <div class="hidden lg:flex lg:w-1/2 relative bg-primary overflow-hidden items-center justify-center">
      <div class="absolute inset-0 bg-gradient-to-tr from-indigo-900 to-blue-600 opacity-90"></div>
      <div class="relative z-10 p-12 text-center text-white flex flex-col items-center">
        <div class="w-20 h-20 bg-white/20 backdrop-blur-md rounded-2xl flex items-center justify-center mb-6 shadow-xl border border-white/20">
          <svg class="w-10 h-10 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M18 9v3m0 0v3m0-3h3m-3 0h-3m-2-5a4 4 0 11-8 0 4 4 0 018 0zM3 20a6 6 0 0112 0v1H3v-1z"></path></svg>
        </div>
        <h1 class="text-4xl font-extrabold mb-4">Tham gia cùng chúng tôi</h1>
        <p class="text-xl text-blue-100 max-w-md">Dễ dàng tìm kiếm phòng trọ lý tưởng hoặc đăng tin cho thuê phòng của bạn chỉ trong vài phút.</p>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive } from 'vue';
import { useAuthStore } from '@/stores/auth.store';

const form = reactive({
  fullName: '',
  email: '',
  password: '',
  role: 'Tenant'
});

const error = ref('');
const loading = ref(false);
const authStore = useAuthStore();

const handleRegister = async () => {
  error.value = '';
  loading.value = true;
  try {
    await authStore.register(form);
  } catch (err) {
    error.value = err.message || 'Lỗi đăng ký. Vui lòng thử lại.';
  } finally {
    loading.value = false;
  }
};
</script>
