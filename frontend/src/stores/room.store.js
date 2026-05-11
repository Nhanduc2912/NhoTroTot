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
      total.value = res.totalCount;
    } catch (e) {
      error.value = e.message || "Lỗi tải danh sách phòng";
    } finally {
      loading.value = false;
    }
  }

  async function fetchRoomsByLandlord(filters = {}) {
    loading.value = true;
    error.value = null;
    try {
      const res = await roomApi.getAllByLandlord(filters);
      rooms.value = res.items;
      total.value = res.totalCount;
    } catch (e) {
      error.value = e.message || "Lỗi tải danh sách phòng";
    } finally {
      loading.value = false;
    }
  }

  async function fetchById(id) {
    loading.value = true;
    error.value = null;
    try {
      currentRoom.value = await roomApi.getById(id);
    } catch (e) {
      error.value = e.message || "Lỗi tải chi tiết phòng";
    } finally {
      loading.value = false;
    }
  }

  async function createRoom(dto) {
    loading.value = true;
    try {
      const room = await roomApi.create(dto);
      rooms.value.unshift(room);
      return room;
    } catch (e) {
      throw e;
    } finally {
      loading.value = false;
    }
  }

  async function updateRoom(id, dto) {
    loading.value = true;
    try {
      const updated = await roomApi.update(id, dto);
      const index = rooms.value.findIndex(r => r.id === id);
      if (index !== -1) rooms.value[index] = updated;
      return updated;
    } catch (e) {
      throw e;
    } finally {
      loading.value = false;
    }
  }

  async function updateRoomStatus(id, status) {
    loading.value = true;
    try {
      await roomApi.updateStatus(id, status);
      const room = rooms.value.find(r => r.id === id);
      if (room) room.status = status;
    } catch (e) {
      throw e;
    } finally {
      loading.value = false;
    }
  }

  async function deleteRoom(id) {
    loading.value = true;
    try {
      await roomApi.remove(id);
      rooms.value = rooms.value.filter(r => r.id !== id);
    } catch (e) {
      throw e;
    } finally {
      loading.value = false;
    }
  }

  return {
    rooms,
    currentRoom,
    total,
    loading,
    error,
    availableRooms,
    fetchRooms,
    fetchRoomsByLandlord,
    fetchById,
    createRoom,
    updateRoom,
    updateRoomStatus,
    deleteRoom
  };
});
