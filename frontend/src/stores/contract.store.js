import { defineStore } from 'pinia';
import { ref } from 'vue';
import * as contractApi from '@/api/contract.api';

export const useContractStore = defineStore('contract', () => {
  const contracts = ref([]);
  const currentContract = ref(null);
  const loading = ref(false);
  const error = ref(null);

  async function fetchContracts() {
    loading.value = true;
    error.value = null;
    try {
      contracts.value = await contractApi.getAll();
    } catch (e) {
      error.value = e.message || 'Lỗi tải danh sách hợp đồng';
    } finally {
      loading.value = false;
    }
  }

  async function fetchById(id) {
    loading.value = true;
    error.value = null;
    try {
      currentContract.value = await contractApi.getById(id);
    } catch (e) {
      error.value = e.message || 'Lỗi tải chi tiết hợp đồng';
    } finally {
      loading.value = false;
    }
  }

  async function createContract(dto) {
    loading.value = true;
    try {
      const contract = await contractApi.create(dto);
      contracts.value.unshift(contract);
      return contract;
    } catch (e) {
      throw e;
    } finally {
      loading.value = false;
    }
  }

  async function terminateContract(id) {
    loading.value = true;
    try {
      await contractApi.terminate(id);
      const contract = contracts.value.find(c => c.id === id);
      if (contract) contract.status = 'Terminated';
    } catch (e) {
      throw e;
    } finally {
      loading.value = false;
    }
  }

  return {
    contracts,
    currentContract,
    loading,
    error,
    fetchContracts,
    fetchById,
    createContract,
    terminateContract
  };
});
