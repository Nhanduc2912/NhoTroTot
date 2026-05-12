import { defineStore } from 'pinia';
import { ref } from 'vue';
import * as ticketApi from '@/api/ticket.api';

export const useTicketStore = defineStore('ticket', () => {
  const tickets = ref([]);
  const loading = ref(false);
  const error = ref(null);

  async function fetchTickets() {
    loading.value = true;
    error.value = null;
    try {
      tickets.value = await ticketApi.getAll();
    } catch (e) {
      error.value = e.message || 'Lỗi tải danh sách báo hỏng';
    } finally {
      loading.value = false;
    }
  }

  async function createTicket(dto) {
    loading.value = true;
    try {
      const ticket = await ticketApi.create(dto);
      tickets.value.unshift(ticket);
      return ticket;
    } catch (e) {
      throw e;
    } finally {
      loading.value = false;
    }
  }

  async function updateTicketStatus(id, status) {
    loading.value = true;
    try {
      await ticketApi.updateStatus(id, status);
      const ticket = tickets.value.find(t => t.id === id);
      if (ticket) ticket.status = status;
    } catch (e) {
      throw e;
    } finally {
      loading.value = false;
    }
  }

  return { tickets, loading, error, fetchTickets, createTicket, updateTicketStatus };
});
