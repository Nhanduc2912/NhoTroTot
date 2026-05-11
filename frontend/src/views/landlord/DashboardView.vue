<template>
  <div class="p-6">
    <div class="flex justify-between items-center mb-6">
      <h1 class="text-2xl font-bold text-gray-800">Tổng quan</h1>
    </div>

    <div v-if="loading && !overview" class="flex justify-center py-20">
      <div class="animate-spin rounded-full h-10 w-10 border-4 border-primary border-t-transparent"></div>
    </div>

    <div v-else-if="overview" class="space-y-6">
      <!-- Top Cards -->
      <div class="grid grid-cols-1 md:grid-cols-2 xl:grid-cols-4 gap-6">
        <!-- Card 1 -->
        <div class="bg-white rounded-xl shadow-sm border border-gray-100 p-5 flex items-center gap-4">
           <div class="w-12 h-12 rounded-lg bg-blue-100 text-blue-600 flex items-center justify-center text-xl">
              🏢
           </div>
           <div>
              <div class="text-sm text-gray-500 font-medium">Tổng khu trọ / Phòng</div>
              <div class="text-2xl font-bold text-gray-900">{{ overview.totalProperties }} <span class="text-lg text-gray-400 font-normal">/ {{ overview.totalRooms }}</span></div>
           </div>
        </div>

        <!-- Card 2 -->
        <div class="bg-white rounded-xl shadow-sm border border-gray-100 p-5 flex items-center gap-4">
           <div class="w-12 h-12 rounded-lg bg-emerald-100 text-emerald-600 flex items-center justify-center text-xl">
              👥
           </div>
           <div>
              <div class="text-sm text-gray-500 font-medium">Khách đang thuê</div>
              <div class="text-2xl font-bold text-gray-900">{{ overview.totalTenants }} <span class="text-lg text-gray-400 font-normal">người</span></div>
           </div>
        </div>

        <!-- Card 3 -->
        <div class="bg-white rounded-xl shadow-sm border border-gray-100 p-5 flex items-center gap-4">
           <div class="w-12 h-12 rounded-lg bg-amber-100 text-amber-600 flex items-center justify-center text-xl">
              💰
           </div>
           <div>
              <div class="text-sm text-gray-500 font-medium">Doanh thu dự kiến (tháng này)</div>
              <div class="text-2xl font-bold text-amber-600">{{ formatVND(overview.monthlyExpectedRevenue) }}</div>
           </div>
        </div>

        <!-- Card 4 -->
        <div class="bg-white rounded-xl shadow-sm border border-gray-100 p-5 flex items-center gap-4">
           <div class="w-12 h-12 rounded-lg bg-green-100 text-green-600 flex items-center justify-center text-xl">
              ✅
           </div>
           <div>
              <div class="text-sm text-gray-500 font-medium">Đã thu (tháng này)</div>
              <div class="text-2xl font-bold text-green-600">{{ formatVND(overview.monthlyActualRevenue) }}</div>
           </div>
        </div>
      </div>

      <!-- Quick Actions & Alerts -->
      <div class="grid grid-cols-1 lg:grid-cols-2 gap-6">
          <div class="bg-white rounded-xl shadow-sm border border-gray-100 p-5">
              <h3 class="text-lg font-bold text-gray-800 mb-4">Tỷ lệ lấp đầy</h3>
              <div v-if="occupancy" class="flex flex-col items-center justify-center py-6">
                   <div class="text-5xl font-extrabold text-primary mb-2">{{ Math.round(occupancy.occupancyRate * 100) }}%</div>
                   <div class="text-gray-500 mb-6">Đã cho thuê {{ occupancy.occupiedRooms }}/{{ occupancy.totalRooms }} phòng</div>
                   
                   <div class="w-full space-y-3">
                       <div class="flex justify-between items-center text-sm">
                           <span class="flex items-center gap-2"><span class="w-3 h-3 rounded-full bg-green-500"></span>Đang thuê</span>
                           <span class="font-bold">{{ occupancy.occupiedRooms }} phòng</span>
                       </div>
                       <div class="flex justify-between items-center text-sm">
                           <span class="flex items-center gap-2"><span class="w-3 h-3 rounded-full bg-gray-300"></span>Còn trống</span>
                           <span class="font-bold">{{ occupancy.availableRooms }} phòng</span>
                       </div>
                       <div class="flex justify-between items-center text-sm">
                           <span class="flex items-center gap-2"><span class="w-3 h-3 rounded-full bg-amber-500"></span>Bảo trì</span>
                           <span class="font-bold">{{ occupancy.maintenanceRooms }} phòng</span>
                       </div>
                   </div>
              </div>
          </div>

          <div class="bg-white rounded-xl shadow-sm border border-gray-100 p-5">
              <h3 class="text-lg font-bold text-gray-800 mb-4">Phòng đang nợ tiền</h3>
              <div v-if="debts.length === 0" class="text-center py-10 text-green-600">
                  <div class="text-4xl mb-2">🎉</div>
                  Tuyệt vời! Không có phòng nào nợ tiền.
              </div>
              <div v-else class="space-y-3 max-h-[300px] overflow-y-auto pr-2">
                  <div v-for="debt in debts" :key="debt.invoiceId" class="border border-red-100 bg-red-50 p-3 rounded-lg flex justify-between items-center">
                      <div>
                          <div class="font-bold text-gray-900">Phòng {{ debt.roomNumber }} <span class="text-xs text-gray-500 font-normal">({{ debt.propertyName }})</span></div>
                          <div class="text-sm text-gray-600">{{ debt.tenantName }} - T{{ debt.month }}/{{ debt.year }}</div>
                      </div>
                      <div class="text-right">
                          <div class="font-bold text-red-600">{{ formatVND(debt.debtAmount) }}</div>
                      </div>
                  </div>
              </div>
          </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { onMounted } from 'vue';
import { useReportStore } from '@/stores/report.store';
import { storeToRefs } from 'pinia';
import { formatVND } from '@/utils/currency';

const store = useReportStore();
const { overview, occupancy, debts, loading } = storeToRefs(store);

onMounted(async () => {
  await Promise.all([
      store.fetchOverview(),
      store.fetchOccupancy(),
      store.fetchDebts()
  ]);
});
</script>
