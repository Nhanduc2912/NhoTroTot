import { defineStore } from 'pinia';
import { ref } from 'vue';
import * as roommateApi from '@/api/roommate.api';

export const useRoommateStore = defineStore('roommate', () => {
  const profiles = ref([]);
  const myProfile = ref(null);
  const matches = ref([]);
  const loading = ref(false);
  const error = ref(null);

  async function fetchAllProfiles(filters = {}) {
    loading.value = true;
    try {
      profiles.value = await roommateApi.getAllProfiles(filters);
    } catch (e) {
      error.value = e.message || 'Lỗi tải danh sách tìm bạn ghép';
    } finally {
      loading.value = false;
    }
  }

  async function fetchMyProfile() {
    loading.value = true;
    try {
      myProfile.value = await roommateApi.getMyProfile();
    } catch (e) {
      // Ignore 404
      if (e.message !== 'Chưa có hồ sơ.') {
          error.value = e.message;
      } else {
          myProfile.value = null;
      }
    } finally {
      loading.value = false;
    }
  }

  async function saveProfile(dto) {
    loading.value = true;
    try {
      myProfile.value = await roommateApi.saveProfile(dto);
      return myProfile.value;
    } catch (e) {
      throw e;
    } finally {
      loading.value = false;
    }
  }

  async function fetchMatches() {
    loading.value = true;
    try {
      matches.value = await roommateApi.getMatches();
    } catch (e) {
      error.value = e.message || 'Lỗi tìm người ghép phù hợp';
    } finally {
      loading.value = false;
    }
  }

  return { profiles, myProfile, matches, loading, error, fetchAllProfiles, fetchMyProfile, saveProfile, fetchMatches };
});
