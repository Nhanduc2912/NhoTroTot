<template>
  <div class="min-h-screen flex bg-gray-50">
    <!-- Left side: Image/Branding -->
    <div class="hidden lg:flex lg:w-1/2 relative bg-primary overflow-hidden items-center justify-center">
      <div class="absolute inset-0 bg-gradient-to-br from-blue-600 to-indigo-900 opacity-90"></div>
      <div class="relative z-10 p-12 text-center text-white flex flex-col items-center">
        <div class="w-20 h-20 bg-white/20 backdrop-blur-md rounded-2xl flex items-center justify-center mb-6 shadow-xl border border-white/20">
          <svg class="w-10 h-10 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 12l2-2m0 0l7-7 7 7M5 10v10a1 1 0 001 1h3m10-11l2 2m-2-2v10a1 1 0 01-1 1h-3m-6 0a1 1 0 001-1v-4a1 1 0 011-1h2a1 1 0 011 1v4a1 1 0 001 1m-6 0h6"></path></svg>
        </div>
        <h1 class="text-4xl font-extrabold mb-4">NhàTrọ Tốt</h1>
        <p class="text-xl text-blue-100 max-w-md">Nền tảng tìm kiếm và quản lý phòng trọ thông minh, an toàn và tiện lợi nhất.</p>
      </div>
    </div>

    <!-- Right side: Form -->
    <div class="flex-1 flex items-center justify-center py-12 px-4 sm:px-6 lg:px-8 bg-white shadow-2xl relative z-20 rounded-l-3xl lg:-ml-6">
      <div class="max-w-md w-full space-y-8">
        <div>
          <h2 class="mt-2 text-3xl font-extrabold text-gray-900 tracking-tight">Chào mừng trở lại!</h2>
          <p class="mt-2 text-sm text-gray-500">Vui lòng đăng nhập để tiếp tục</p>
        </div>
        
        <form class="mt-8 space-y-6" @submit.prevent="handleLogin">
          <div v-if="error" class="bg-red-50 border border-red-200 text-red-600 px-4 py-3 rounded-xl text-sm flex items-center gap-2">
            <svg class="w-5 h-5 flex-shrink-0" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4m0 4h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z"></path></svg>
            {{ error }}
          </div>
          
          <div class="space-y-5">
            <div>
              <label for="email-address" class="block text-sm font-medium text-gray-700 mb-1">Email</label>
              <input id="email-address" name="email" type="email" autocomplete="email" required v-model="email"
                class="appearance-none block w-full px-4 py-3 border border-gray-200 rounded-xl bg-gray-50 text-gray-900 focus:outline-none focus:ring-2 focus:ring-primary/50 focus:border-primary focus:bg-white transition-all sm:text-sm"
                placeholder="Nhập email của bạn" />
            </div>
            <div>
              <div class="flex justify-between items-center mb-1">
                <label for="password" class="block text-sm font-medium text-gray-700">Mật khẩu</label>
                <a href="#" class="text-sm font-medium text-primary hover:text-blue-700">Quên mật khẩu?</a>
              </div>
              <input id="password" name="password" type="password" autocomplete="current-password" required v-model="password"
                class="appearance-none block w-full px-4 py-3 border border-gray-200 rounded-xl bg-gray-50 text-gray-900 focus:outline-none focus:ring-2 focus:ring-primary/50 focus:border-primary focus:bg-white transition-all sm:text-sm"
                placeholder="Nhập mật khẩu" />
            </div>
          </div>

          <div>
            <button type="submit" :disabled="loading"
              class="group relative w-full flex justify-center py-3 px-4 border border-transparent text-sm font-bold rounded-xl text-white bg-primary hover:bg-blue-700 hover:shadow-lg hover:shadow-blue-500/30 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-primary disabled:opacity-50 transition-all transform hover:-translate-y-0.5">
              <span v-if="loading" class="animate-spin rounded-full h-5 w-5 border-2 border-white border-t-transparent mr-2"></span>
              Đăng nhập
            </button>
          </div>
        </form>

        <div class="text-center text-sm text-gray-600 mt-6">
          Chưa có tài khoản?
          <router-link to="/register" class="font-bold text-primary hover:text-blue-700 transition-colors">
            Đăng ký ngay
          </router-link>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue';
import { useAuthStore } from '@/stores/auth.store';

const email = ref('');
const password = ref('');
const error = ref('');
const loading = ref(false);
const authStore = useAuthStore();

const handleLogin = async () => {
  error.value = '';
  loading.value = true;
  try {
    await authStore.login(email.value, password.value);
  } catch (err) {
    error.value = err.message || 'Lỗi đăng nhập. Vui lòng thử lại.';
  } finally {
    loading.value = false;
  }
};
</script>
