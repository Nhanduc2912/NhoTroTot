<template>
  <div class="min-h-screen flex items-center justify-center bg-gray-50 py-12 px-4 sm:px-6 lg:px-8">
    <div class="max-w-md w-full space-y-8 bg-white p-8 rounded-xl shadow-md border border-gray-100">
      <div>
        <h2 class="mt-2 text-center text-3xl font-extrabold text-gray-900">
          Đăng ký tài khoản
        </h2>
      </div>
      <form class="mt-8 space-y-6" @submit.prevent="handleRegister">
        <div v-if="error" class="bg-red-50 border border-red-200 text-red-600 px-4 py-3 rounded-lg text-sm">
          {{ error }}
        </div>
        
        <div class="rounded-md shadow-sm space-y-4">
          <div>
            <label for="fullName" class="block text-sm font-medium text-gray-700">Họ và tên</label>
            <input id="fullName" name="fullName" type="text" required v-model="form.fullName"
              class="mt-1 appearance-none relative block w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-primary focus:border-primary sm:text-sm"
              placeholder="Nhập họ và tên" />
          </div>
          <div>
            <label for="email" class="block text-sm font-medium text-gray-700">Email</label>
            <input id="email" name="email" type="email" autocomplete="email" required v-model="form.email"
              class="mt-1 appearance-none relative block w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-primary focus:border-primary sm:text-sm"
              placeholder="Nhập email" />
          </div>
          <div>
            <label for="password" class="block text-sm font-medium text-gray-700">Mật khẩu</label>
            <input id="password" name="password" type="password" required v-model="form.password" minlength="6"
              class="mt-1 appearance-none relative block w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-primary focus:border-primary sm:text-sm"
              placeholder="Ít nhất 6 ký tự" />
          </div>
          <div>
            <label for="role" class="block text-sm font-medium text-gray-700">Vai trò</label>
            <select id="role" name="role" required v-model="form.role"
              class="mt-1 block w-full pl-3 pr-10 py-2 text-base border-gray-300 focus:outline-none focus:ring-primary focus:border-primary sm:text-sm rounded-md">
              <option value="Tenant">Người thuê (Tìm phòng)</option>
              <option value="Landlord">Chủ trọ (Cho thuê phòng)</option>
            </select>
          </div>
        </div>

        <div>
          <button type="submit" :disabled="loading"
            class="group relative w-full flex justify-center py-2.5 px-4 border border-transparent text-sm font-medium rounded-md text-white bg-primary hover:bg-primary-hover focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-primary disabled:opacity-50">
            <span v-if="loading" class="animate-spin rounded-full h-4 w-4 border-2 border-white border-t-transparent mr-2"></span>
            Đăng ký
          </button>
        </div>
      </form>

      <div class="text-center text-sm text-gray-600 mt-4">
        Đã có tài khoản?
        <router-link to="/login" class="font-medium text-primary hover:text-primary-hover">
          Đăng nhập
        </router-link>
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
