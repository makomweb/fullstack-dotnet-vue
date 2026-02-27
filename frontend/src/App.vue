<template>
  <div id="app" class="min-h-screen bg-gradient-to-br from-slate-900 via-purple-900 to-slate-900 p-4 md:p-8">
    <div class="max-w-4xl mx-auto">
      <main class="space-y-6">
        <!-- Health Status Section -->
        <section class="bg-white rounded-xl shadow-lg overflow-hidden">
          <div class="px-6 py-4 border-b border-slate-200">
            <h2 class="text-xl font-bold text-slate-900">API Status</h2>
          </div>
          <div class="p-6">
            <div v-if="health" class="bg-green-50 border border-green-200 rounded-lg p-4">
              <p class="text-green-800 font-semibold">✅ Backend is running</p>
              <p class="text-green-600 text-sm mt-1">{{ health.timestamp }}</p>
            </div>
            <div v-else-if="loadingHealth" class="bg-blue-50 border border-blue-200 rounded-lg p-4">
              <p class="text-blue-800 font-semibold">⏳ Checking backend...</p>
            </div>
            <div v-else class="bg-red-50 border border-red-200 rounded-lg p-4">
              <p class="text-red-800 font-semibold">✗ Backend is not reachable</p>
            </div>
          </div>
        </section>

        <!-- Weather Card Section -->
        <section class="bg-white rounded-xl shadow-lg overflow-hidden">
          <div class="px-6 py-4 border-b border-slate-200">
            <h2 class="text-xl font-bold text-slate-900">Weather</h2>
          </div>
          <div class="p-6">
            <WeatherCard />
          </div>
        </section>
      </main>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import WeatherCard from '@/components/WeatherCard.vue'

interface HealthResponse {
  status: string
  timestamp: string
}

const health = ref<HealthResponse | null>(null)
const loadingHealth = ref(true)

const fetchHealth = async () => {
  try {
    const response = await fetch('/api/health')
    if (response.ok) {
      health.value = await response.json()
    }
  } catch (error) {
    console.error('Health check failed:', error)
  } finally {
    loadingHealth.value = false
  }
}

onMounted(() => {
  fetchHealth()
})
</script>
