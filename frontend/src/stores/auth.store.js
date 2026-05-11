import { defineStore } from 'pinia';
import { ref, computed } from 'vue';
import * as authApi from '@/api/auth.api';
import router from '@/router';

export const useAuthStore = defineStore('auth', () => {
  const user = ref(JSON.parse(localStorage.getItem('user') || 'null'));
  const accessToken = ref(localStorage.getItem('accessToken') || null);

  const isLoggedIn = computed(() => !!accessToken.value);
  const isLandlord = computed(() => user.value?.role === 'Landlord');
  const isTenant = computed(() => user.value?.role === 'Tenant');

  async function login(email, password) {
    const res = await authApi.login({ email, password });
    accessToken.value = res.accessToken;
    user.value = res.user;
    localStorage.setItem('accessToken', res.accessToken);
    localStorage.setItem('user', JSON.stringify(res.user));
    router.push(res.user.role === 'Landlord' ? '/dashboard' : '/');
  }

  async function register(payload) {
    const res = await authApi.register(payload);
    accessToken.value = res.accessToken;
    user.value = res.user;
    localStorage.setItem('accessToken', res.accessToken);
    localStorage.setItem('user', JSON.stringify(res.user));
    router.push(res.user.role === 'Landlord' ? '/dashboard' : '/');
  }

  function logout() {
    accessToken.value = null;
    user.value = null;
    localStorage.removeItem('accessToken');
    localStorage.removeItem('user');
    router.push('/login');
  }

  return { user, accessToken, isLoggedIn, isLandlord, isTenant, login, register, logout };
});
