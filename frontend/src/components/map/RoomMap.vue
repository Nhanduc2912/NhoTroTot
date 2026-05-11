<template>
  <div ref="mapEl" class="h-96 w-full rounded-xl z-0"></div>
</template>

<script setup>
import { ref, onMounted, onUnmounted, watch } from "vue";
import { formatVND } from "@/utils/currency";

const props = defineProps({ rooms: Array });
const mapEl = ref(null);
let map = null;
let markerLayerGroup = null;

const addMarkers = (L) => {
  if (!map || !props.rooms) return;
  
  if (markerLayerGroup) {
      markerLayerGroup.clearLayers();
  } else {
      markerLayerGroup = L.layerGroup().addTo(map);
  }

  props.rooms.forEach((room) => {
    if (!room.lat || !room.lng) return;
    L.marker([room.lat, room.lng])
      .addTo(markerLayerGroup)
      .bindPopup(
        `<b>Phòng ${room.roomNumber}</b><br>${formatVND(room.monthlyRent)}/tháng`
      );
  });
};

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

  map = L.map(mapEl.value).setView([10.8231, 106.6297], 12);
  L.tileLayer("https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png", {
    attribution: "© OpenStreetMap",
  }).addTo(map);

  addMarkers(L);

  watch(() => props.rooms, () => {
      addMarkers(L);
  }, { deep: true });
});

onUnmounted(() => map?.remove());
</script>
