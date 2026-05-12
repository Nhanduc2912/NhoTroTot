import { createRouter, createWebHashHistory } from 'vue-router';
import { useAuthStore } from '@/stores/auth.store';

const routes = [
  { path: '/login', component: () => import('@/views/auth/LoginView.vue'), meta: { requiresAuth: false } },
  { path: '/register', component: () => import('@/views/auth/RegisterView.vue'), meta: { requiresAuth: false } },
  { path: '/', component: () => import('@/views/tenant/HomeView.vue'), meta: { requiresAuth: false } },
  { path: '/dashboard', component: () => import('@/views/landlord/DashboardView.vue'), meta: { requiresAuth: true, role: 'Landlord' } },
  { path: '/properties', component: () => import('@/views/landlord/PropertiesView.vue'), meta: { requiresAuth: true, role: 'Landlord' } },
  { path: '/manage-rooms', component: () => import('@/views/landlord/RoomsView.vue'), meta: { requiresAuth: true, role: 'Landlord' } },
  { path: '/tenants', component: () => import('@/views/landlord/TenantsView.vue'), meta: { requiresAuth: true, role: 'Landlord' } },
  { path: '/meters', component: () => import('@/views/landlord/MeterView.vue'), meta: { requiresAuth: true, role: 'Landlord' } },
  { path: '/invoices', component: () => import('@/views/landlord/InvoicesView.vue'), meta: { requiresAuth: true, role: 'Landlord' } },
  { path: '/invoices', component: () => import('@/views/landlord/InvoicesView.vue'), meta: { requiresAuth: true, role: 'Landlord' } },
  { path: '/manage-tickets', component: () => import('@/views/landlord/TicketsView.vue'), meta: { requiresAuth: true, role: 'Landlord' } },
  { path: '/my-contracts', component: () => import('@/views/tenant/ContractView.vue'), meta: { requiresAuth: true, role: 'Tenant' } },
  { path: '/my-invoices', component: () => import('@/views/tenant/InvoiceView.vue'), meta: { requiresAuth: true, role: 'Tenant' } },
  { path: '/roommates', component: () => import('@/views/tenant/RoommateView.vue'), meta: { requiresAuth: true, role: 'Tenant' } },
  { path: '/tickets', component: () => import('@/views/tenant/TicketView.vue'), meta: { requiresAuth: true, role: 'Tenant' } },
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
