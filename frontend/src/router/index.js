import { createRouter, createWebHashHistory } from 'vue-router';
import { useAuthStore } from '@/stores/auth.store';

const routes = [
  { path: '/login', component: () => import('@/views/auth/LoginView.vue'), meta: { requiresAuth: false } },
  { path: '/register', component: () => import('@/views/auth/RegisterView.vue'), meta: { requiresAuth: false } },
  // Placeholders
  { path: '/', component: { template: '<div>Trang chủ Tenant (Đang cập nhật)</div>' }, meta: { requiresAuth: false } },
  { path: '/dashboard', component: { template: '<div>Dashboard Chủ trọ (Đang cập nhật)</div>' }, meta: { requiresAuth: true, role: 'Landlord' } },
  { path: '/:pathMatch(.*)*', redirect: '/' }
];

const router = createRouter({
  history: createWebHashHistory(),
  routes,
  scrollBehavior: () => ({ top: 0 }),
});

router.beforeEach((to) => {
  const auth = useAuthStore();
  if (to.meta.requiresAuth && !auth.isLoggedIn) {
    return { path: '/login', query: { redirect: to.fullPath } };
  }
  if (to.meta.role && auth.user?.role !== to.meta.role) {
    return auth.user?.role === 'Landlord' ? '/dashboard' : '/';
  }
});

export default router;
