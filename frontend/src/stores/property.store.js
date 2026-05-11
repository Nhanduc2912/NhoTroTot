import { defineStore } from 'pinia';
import { ref } from 'vue';
import * as propertyApi from '@/api/property.api';

export const usePropertyStore = defineStore('property', () => {
  const properties = ref([]);
  const currentProperty = ref(null);
  const loading = ref(false);
  const error = ref(null);

  async function fetchProperties() {
    loading.value = true;
    error.value = null;
    try {
      properties.value = await propertyApi.getAll();
    } catch (e) {
      error.value = e.message || 'Lỗi tải danh sách khu trọ';
    } finally {
      loading.value = false;
    }
  }

  async function fetchById(id) {
    loading.value = true;
    error.value = null;
    try {
      currentProperty.value = await propertyApi.getById(id);
    } catch (e) {
      error.value = e.message || 'Lỗi tải chi tiết khu trọ';
    } finally {
      loading.value = false;
    }
  }

  async function createProperty(dto) {
    loading.value = true;
    try {
      const property = await propertyApi.create(dto);
      properties.value.unshift(property);
      return property;
    } catch (e) {
      throw e;
    } finally {
      loading.value = false;
    }
  }

  async function updateProperty(id, dto) {
    loading.value = true;
    try {
      const updated = await propertyApi.update(id, dto);
      const index = properties.value.findIndex(p => p.id === id);
      if (index !== -1) properties.value[index] = updated;
      return updated;
    } catch (e) {
      throw e;
    } finally {
      loading.value = false;
    }
  }

  async function deleteProperty(id) {
    loading.value = true;
    try {
      await propertyApi.remove(id);
      properties.value = properties.value.filter(p => p.id !== id);
    } catch (e) {
      throw e;
    } finally {
      loading.value = false;
    }
  }

  return {
    properties,
    currentProperty,
    loading,
    error,
    fetchProperties,
    fetchById,
    createProperty,
    updateProperty,
    deleteProperty
  };
});
