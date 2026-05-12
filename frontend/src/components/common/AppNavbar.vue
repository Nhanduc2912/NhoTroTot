<template>
  <header class="bg-white/80 backdrop-blur-md shadow-sm sticky top-0 z-50 border-b border-gray-100 transition-all duration-300">
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
      <div class="flex justify-between items-center h-16">
        
        <!-- Logo -->
        <div class="flex-shrink-0 flex items-center cursor-pointer" @click="$router.push('/')">
          <div class="w-8 h-8 rounded-lg bg-gradient-to-br from-primary to-blue-400 flex items-center justify-center mr-2 shadow-lg shadow-blue-500/30">
            <svg class="w-5 h-5 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 12l2-2m0 0l7-7 7 7M5 10v10a1 1 0 001 1h3m10-11l2 2m-2-2v10a1 1 0 01-1 1h-3m-6 0a1 1 0 001-1v-4a1 1 0 011-1h2a1 1 0 011 1v4a1 1 0 001 1m-6 0h6"></path></svg>
          </div>
          <span class="text-xl font-extrabold text-gray-900 tracking-tight">NhàTrọ<span class="text-primary">Tốt</span></span>
        </div>

        <!-- Navigation -->
        <nav class="hidden md:flex space-x-8">
          <router-link to="/" class="text-gray-600 hover:text-primary px-3 py-2 text-sm font-medium transition-colors" active-class="text-primary font-semibold">Tìm phòng</router-link>
          <router-link v-if="auth.isTenant" to="/roommates" class="text-gray-600 hover:text-primary px-3 py-2 text-sm font-medium transition-colors" active-class="text-primary font-semibold">Ghép phòng</router-link>
        </nav>

        <!-- User Actions -->
        <div class="flex items-center space-x-4">
          <template v-if="!auth.isLoggedIn">
            <router-link to="/login" class="text-gray-600 hover:text-primary text-sm font-medium transition-colors">Đăng nhập</router-link>
            <router-link to="/register" class="bg-primary text-white px-5 py-2 rounded-full text-sm font-medium hover:bg-blue-700 hover:shadow-lg hover:shadow-blue-500/30 transition-all duration-300 transform hover:-translate-y-0.5">Đăng ký</router-link>
          </template>
          <template v-else>
            <div class="flex items-center space-x-3">
              <span class="text-sm font-medium text-gray-700 hidden sm:block">Chào, {{ auth.user?.fullName || 'User' }}</span>
              <button @click="handleLogout" class="text-sm font-medium text-red-500 hover:text-red-700 transition-colors">Đăng xuất</button>
            </div>
          </template>
        </div>

      </div>
    </div>
  </header>
</template>

<script setup>
import { useAuthStore } from '@/stores/auth.store';
import { useRouter } from 'vue-router';

const auth = useAuthStore();
const router = useRouter();

const handleLogout = () => {
  auth.logout();
};
</script>
