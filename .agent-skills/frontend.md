# .agent-skills/frontend.md — VueJS 3 + Tailwind v4 · Windows

## Stack

VueJS 3 · Vite 6 · Tailwind CSS v4 · Pinia · Vue Router 4 · Axios · Leaflet

---

## Pinia Store — Template chuẩn

```js
// src/stores/room.store.js
import { defineStore } from "pinia";
import { ref, computed } from "vue";
import * as roomApi from "@/api/room.api";

export const useRoomStore = defineStore("room", () => {
  // State
  const rooms = ref([]);
  const currentRoom = ref(null);
  const total = ref(0);
  const loading = ref(false);
  const error = ref(null);

  // Getters
  const availableRooms = computed(() =>
    rooms.value.filter((r) => r.status === "Available"),
  );

  // Actions
  async function fetchRooms(filters = {}) {
    loading.value = true;
    error.value = null;
    try {
      const res = await roomApi.getAll(filters);
      rooms.value = res.items;
      total.value = res.total;
    } catch (e) {
      error.value = e.message || "Lỗi tải danh sách phòng";
    } finally {
      loading.value = false;
    }
  }

  async function fetchById(id) {
    loading.value = true;
    try {
      currentRoom.value = await roomApi.getById(id);
    } catch (e) {
      error.value = e.message;
    } finally {
      loading.value = false;
    }
  }

  async function createRoom(dto) {
    const room = await roomApi.create(dto);
    rooms.value.unshift(room);
    return room;
  }

  return {
    rooms,
    currentRoom,
    total,
    loading,
    error,
    availableRooms,
    fetchRooms,
    fetchById,
    createRoom,
  };
});
```

---

## API module — Template chuẩn

```js
// src/api/room.api.js
import api from "@/api/axios.config";

export const getAll = (params) => api.get("/rooms", { params });

export const getById = (id) => api.get(`/rooms/${id}`);

export const create = (dto) => api.post("/rooms", dto);

export const update = (id, dto) => api.put(`/rooms/${id}`, dto);

export const updateStatus = (id, status) =>
  api.patch(`/rooms/${id}/status`, { status });

export const remove = (id) => api.delete(`/rooms/${id}`);
```

---

## Vue Router — Cấu hình đầy đủ

```js
// src/router/index.js
import { createRouter, createWebHashHistory } from "vue-router";
import { useAuthStore } from "@/stores/auth.store";

const routes = [
  // Auth
  {
    path: "/login",
    component: () => import("@/views/auth/LoginView.vue"),
    meta: { requiresAuth: false },
  },
  {
    path: "/register",
    component: () => import("@/views/auth/RegisterView.vue"),
    meta: { requiresAuth: false },
  },

  // Tenant
  {
    path: "/",
    component: () => import("@/views/tenant/HomeView.vue"),
    meta: { requiresAuth: false },
  },
  {
    path: "/rooms/:id",
    component: () => import("@/views/tenant/RoomDetailView.vue"),
    meta: { requiresAuth: false },
  },
  {
    path: "/roommates",
    component: () => import("@/views/tenant/RoommateView.vue"),
    meta: { requiresAuth: true, role: "Tenant" },
  },
  {
    path: "/my-invoices",
    component: () => import("@/views/tenant/InvoiceView.vue"),
    meta: { requiresAuth: true, role: "Tenant" },
  },
  {
    path: "/tickets",
    component: () => import("@/views/tenant/TicketView.vue"),
    meta: { requiresAuth: true, role: "Tenant" },
  },

  // Landlord
  {
    path: "/dashboard",
    component: () => import("@/views/landlord/DashboardView.vue"),
    meta: { requiresAuth: true, role: "Landlord" },
  },
  {
    path: "/properties",
    component: () => import("@/views/landlord/PropertiesView.vue"),
    meta: { requiresAuth: true, role: "Landlord" },
  },
  {
    path: "/manage-rooms",
    component: () => import("@/views/landlord/RoomsView.vue"),
    meta: { requiresAuth: true, role: "Landlord" },
  },
  {
    path: "/tenants",
    component: () => import("@/views/landlord/TenantsView.vue"),
    meta: { requiresAuth: true, role: "Landlord" },
  },
  {
    path: "/meters",
    component: () => import("@/views/landlord/MeterView.vue"),
    meta: { requiresAuth: true, role: "Landlord" },
  },
  {
    path: "/invoices",
    component: () => import("@/views/landlord/InvoicesView.vue"),
    meta: { requiresAuth: true, role: "Landlord" },
  },
  {
    path: "/reports",
    component: () => import("@/views/landlord/ReportsView.vue"),
    meta: { requiresAuth: true, role: "Landlord" },
  },

  { path: "/:pathMatch(.*)*", redirect: "/" },
];

const router = createRouter({
  history: createWebHashHistory(), // Hash mode — deploy dễ hơn
  routes,
  scrollBehavior: () => ({ top: 0 }),
});

// Route Guard
router.beforeEach((to) => {
  const auth = useAuthStore();

  if (to.meta.requiresAuth && !auth.isLoggedIn) {
    return { path: "/login", query: { redirect: to.fullPath } };
  }
  if (to.meta.role && auth.user?.role !== to.meta.role) {
    return auth.user?.role === "Landlord" ? "/dashboard" : "/";
  }
});

export default router;
```

---

## Auth Store

```js
// src/stores/auth.store.js
import { defineStore } from "pinia";
import { ref, computed } from "vue";
import * as authApi from "@/api/auth.api";
import router from "@/router";

export const useAuthStore = defineStore("auth", () => {
  const user = ref(JSON.parse(localStorage.getItem("user") || "null"));
  const accessToken = ref(localStorage.getItem("accessToken") || null);

  const isLoggedIn = computed(() => !!accessToken.value);
  const isLandlord = computed(() => user.value?.role === "Landlord");
  const isTenant = computed(() => user.value?.role === "Tenant");

  async function login(email, password) {
    const res = await authApi.login({ email, password });
    accessToken.value = res.accessToken;
    user.value = res.user;
    localStorage.setItem("accessToken", res.accessToken);
    localStorage.setItem("user", JSON.stringify(res.user));
    // Điều hướng theo role
    router.push(res.user.role === "Landlord" ? "/dashboard" : "/");
  }

  function logout() {
    accessToken.value = null;
    user.value = null;
    localStorage.removeItem("accessToken");
    localStorage.removeItem("user");
    router.push("/login");
  }

  return { user, accessToken, isLoggedIn, isLandlord, isTenant, login, logout };
});
```

---

## Component mẫu với loading + error + empty states

```vue
<!-- Mọi view phải có đủ 3 states này -->
<template>
  <div class="p-6">
    <h1 class="text-2xl font-bold text-gray-800 mb-6">Danh sách phòng</h1>

    <!-- Loading -->
    <div v-if="loading" class="flex justify-center py-20">
      <div
        class="animate-spin rounded-full h-10 w-10 border-4 border-primary border-t-transparent"
      ></div>
    </div>

    <!-- Error -->
    <div
      v-else-if="error"
      class="bg-red-50 border border-red-200 rounded-xl p-4 text-red-700"
    >
      {{ error }}
    </div>

    <!-- Empty -->
    <div v-else-if="rooms.length === 0" class="text-center py-20 text-gray-400">
      <span class="text-5xl">🏠</span>
      <p class="mt-3">Chưa có phòng nào</p>
    </div>

    <!-- Data -->
    <div v-else class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
      <RoomCard v-for="room in rooms" :key="room.id" :room="room" />
    </div>
  </div>
</template>

<script setup>
import { onMounted } from "vue";
import { useRoomStore } from "@/stores/room.store";
import { storeToRefs } from "pinia";
import RoomCard from "@/components/rooms/RoomCard.vue";

const store = useRoomStore();
const { rooms, loading, error } = storeToRefs(store);
onMounted(() => store.fetchRooms());
</script>
```

---

## Tailwind class conventions

```html
<!-- Layout -->
<div class="min-h-screen bg-gray-50">
  <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
    <!-- Card -->
    <div
      class="bg-white rounded-xl border border-gray-200 shadow-sm p-5 hover:shadow-md transition-shadow"
    >
      <!-- Buttons -->
      <button
        class="bg-blue-600 text-white px-4 py-2 rounded-lg hover:bg-blue-700 transition-colors font-medium"
      >
        <button
          class="border border-gray-300 text-gray-700 px-4 py-2 rounded-lg hover:bg-gray-50 transition-colors"
        >
          <button
            class="bg-red-600 text-white px-4 py-2 rounded-lg hover:bg-red-700 transition-colors"
          >
            <!-- Input -->
            <input
              class="w-full border border-gray-300 rounded-lg px-3 py-2 focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent"
            />

            <!-- Status badges -->
            <!-- Trống     -->
            <span
              class="bg-emerald-100 text-emerald-700 text-xs font-medium px-2.5 py-0.5 rounded-full"
              >Còn trống</span
            >
            <!-- Đang thuê -->
            <span
              class="bg-blue-100 text-blue-700 text-xs font-medium px-2.5 py-0.5 rounded-full"
              >Đang thuê</span
            >
            <!-- Sửa chữa -->
            <span
              class="bg-amber-100 text-amber-700 text-xs font-medium px-2.5 py-0.5 rounded-full"
              >Đang sửa</span
            >
            <!-- Nợ tiền  -->
            <span
              class="bg-red-100 text-red-700 text-xs font-medium px-2.5 py-0.5 rounded-full"
              >Chưa thanh toán</span
            >
            <!-- Đã trả   -->
            <span
              class="bg-green-100 text-green-700 text-xs font-medium px-2.5 py-0.5 rounded-full"
              >Đã thanh toán</span
            >

            <!-- Sidebar landlord: màu blue-600 -->
            <!-- Navbar tenant: màu emerald-600 -->
          </button>
        </button>
      </button>
    </div>
  </div>
</div>
```

---

## Leaflet Map (lazy load)

```vue
<!-- src/components/map/RoomMap.vue -->
<template>
  <div ref="mapEl" class="h-96 w-full rounded-xl z-0"></div>
</template>

<script setup>
import { ref, onMounted, onUnmounted, watch } from "vue";

const props = defineProps({ rooms: Array });
const mapEl = ref(null);
let map = null;

onMounted(async () => {
  const L = (await import("leaflet")).default;
  await import("leaflet/dist/leaflet.css");

  // Fix icon broken với Vite
  delete L.Icon.Default.prototype._getIconUrl;
  L.Icon.Default.mergeOptions({
    iconRetinaUrl:
      "https://unpkg.com/leaflet@1.9.4/dist/images/marker-icon-2x.png",
    iconUrl: "https://unpkg.com/leaflet@1.9.4/dist/images/marker-icon.png",
    shadowUrl: "https://unpkg.com/leaflet@1.9.4/dist/images/marker-shadow.png",
  });

  map = L.map(mapEl.value).setView([10.8231, 106.6297], 13);
  L.tileLayer("https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png", {
    attribution: "© OpenStreetMap",
  }).addTo(map);

  addMarkers(L);
});

function addMarkers(L) {
  if (!map || !props.rooms) return;
  props.rooms.forEach((room) => {
    if (!room.lat || !room.lng) return;
    L.marker([room.lat, room.lng])
      .addTo(map)
      .bindPopup(
        `<b>${room.roomNumber}</b><br>${formatVND(room.monthlyRent)}/tháng`,
      );
  });
}

onUnmounted(() => map?.remove());
</script>
```

---

## Checklist mọi view/component

- [ ] `<script setup>` (không Options API)
- [ ] Loading state với spinner
- [ ] Error state với message
- [ ] Empty state với icon + message
- [ ] Responsive (mobile-first)
- [ ] Số tiền qua `formatVND()`
- [ ] Ngày qua `formatDate()`
- [ ] Lazy import Leaflet (chỉ khi có map)
