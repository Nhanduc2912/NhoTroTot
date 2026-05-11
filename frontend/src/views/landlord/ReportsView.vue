<template>
  <div class="p-6">
    <div class="flex justify-between items-center mb-6">
      <h1 class="text-2xl font-bold text-gray-800">Báo cáo Doanh thu</h1>
    </div>

    <!-- Filters -->
    <div class="bg-white rounded-xl shadow-sm border border-gray-200 p-5 mb-6 flex gap-4 items-end">
      <div>
        <label class="block text-sm font-medium text-gray-700 mb-1">Năm</label>
        <select v-model="selectedYear" @change="loadData" class="border border-gray-300 rounded-lg px-3 py-2 min-w-[120px]">
          <option :value="currentYear">{{ currentYear }}</option>
          <option :value="currentYear - 1">{{ currentYear - 1 }}</option>
          <option :value="currentYear - 2">{{ currentYear - 2 }}</option>
        </select>
      </div>
      <div>
        <label class="block text-sm font-medium text-gray-700 mb-1">Khu trọ</label>
        <select v-model="selectedPropertyId" @change="loadData" class="border border-gray-300 rounded-lg px-3 py-2 min-w-[200px]">
          <option value="">Tất cả khu trọ</option>
          <option v-for="p in propertyStore.properties" :key="p.id" :value="p.id">{{ p.name }}</option>
        </select>
      </div>
    </div>

    <!-- Loading -->
    <div v-if="loading && !revenue" class="flex justify-center py-20">
      <div class="animate-spin rounded-full h-10 w-10 border-4 border-primary border-t-transparent"></div>
    </div>

    <!-- Error -->
    <div v-else-if="error" class="bg-red-50 border border-red-200 rounded-xl p-4 text-red-700">
      {{ error }}
    </div>

    <div v-else-if="revenue" class="bg-white rounded-xl shadow-sm border border-gray-200 p-6">
        <div class="mb-6 flex justify-between items-center">
             <h3 class="text-lg font-bold text-gray-900">Biểu đồ doanh thu năm {{ revenue.year }}</h3>
             <div class="text-right">
                 <div class="text-sm text-gray-500">Tổng doanh thu</div>
                 <div class="text-2xl font-bold text-primary">{{ formatVND(revenue.totalRevenue) }}</div>
             </div>
        </div>
        
        <div class="h-[400px]">
             <canvas ref="chartCanvas"></canvas>
        </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, watch } from 'vue';
import { useReportStore } from '@/stores/report.store';
import { usePropertyStore } from '@/stores/property.store';
import { storeToRefs } from 'pinia';
import { formatVND } from '@/utils/currency';
import Chart from 'chart.js/auto';

const reportStore = useReportStore();
const propertyStore = usePropertyStore();
const { revenue, loading, error } = storeToRefs(reportStore);

const currentYear = new Date().getFullYear();
const selectedYear = ref(currentYear);
const selectedPropertyId = ref('');

const chartCanvas = ref(null);
let chartInstance = null;

const loadData = async () => {
    await reportStore.fetchRevenue(selectedYear.value, selectedPropertyId.value || null);
    renderChart();
};

const renderChart = () => {
    if (!chartCanvas.value || !revenue.value) return;

    if (chartInstance) {
        chartInstance.destroy();
    }

    const labels = revenue.value.monthlyRevenues.map(r => `Tháng ${r.month}`);
    const data = revenue.value.monthlyRevenues.map(r => r.revenue);

    chartInstance = new Chart(chartCanvas.value, {
        type: 'bar',
        data: {
            labels: labels,
            datasets: [{
                label: 'Doanh thu (VND)',
                data: data,
                backgroundColor: 'rgba(37, 99, 235, 0.8)', // primary
                borderColor: 'rgba(37, 99, 235, 1)',
                borderWidth: 1,
                borderRadius: 4
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: {
                legend: {
                    display: false
                },
                tooltip: {
                    callbacks: {
                        label: (context) => formatVND(context.raw)
                    }
                }
            },
            scales: {
                y: {
                    beginAtZero: true,
                    ticks: {
                        callback: (value) => {
                            if (value >= 1000000) return (value / 1000000) + ' Tr';
                            return value;
                        }
                    }
                }
            }
        }
    });
};

onMounted(async () => {
    await propertyStore.fetchProperties();
    await loadData();
});
</script>
