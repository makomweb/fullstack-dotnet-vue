<script setup lang="ts">
import { onMounted, computed } from 'vue'
import Card from '@/components/ui/Card.vue'
import CardContent from '@/components/ui/CardContent.vue'
import { useWeather } from '@/composables/useWeather'

const { loading, error, weather, fetchCurrentWeather, refreshWeather } = useWeather()

const getWeatherIcon = (icon: string): string => {
  const iconMap: { [key: string]: string } = {
    '01d': '☀️',
    '01n': '🌙',
    '02d': '⛅',
    '02n': '☁️',
    '03d': '☁️',
    '03n': '☁️',
    '04d': '☁️',
    '04n': '☁️',
    '09d': '🌧️',
    '09n': '🌧️',
    '10d': '🌦️',
    '10n': '🌧️',
    '11d': '⛈️',
    '11n': '⛈️',
    '13d': '❄️',
    '13n': '❄️',
    '50d': '🌫️',
    '50n': '🌫️',
  }
  return iconMap[icon] || '🌡️'
}

const getGradientClass = computed(() => {
  if (!weather.value) return 'from-blue-400 to-cyan-400'
  
  const main = weather.value.main.toLowerCase()
  const desc = weather.value.description.toLowerCase()
  
  if (main.includes('clear')) return 'from-amber-400 to-orange-500'
  if (main.includes('cloud')) return 'from-slate-400 to-slate-500'
  if (main.includes('rain') || main.includes('drizzle')) return 'from-slate-500 to-blue-600'
  if (main.includes('thunder')) return 'from-slate-700 to-purple-900'
  if (main.includes('snow')) return 'from-blue-300 to-cyan-300'
  if (main.includes('mist') || main.includes('fog')) return 'from-slate-300 to-slate-400'
  
  return 'from-blue-400 to-cyan-500'
})

onMounted(() => {
  fetchCurrentWeather()
})
</script>

<template>
  <div class="w-full flex justify-center">
    <Card class="w-full max-w-md overflow-hidden shadow-2xl hover:shadow-3xl transition-shadow duration-300">
      <!-- Gradient Background Header -->
      <div :class="`bg-gradient-to-br ${getGradientClass} h-32 relative overflow-hidden`">
        <div class="absolute inset-0 opacity-30">
          <div class="absolute top-2 right-10 w-32 h-32 bg-white rounded-full blur-2xl"></div>
          <div class="absolute -bottom-10 -left-10 w-40 h-40 bg-white rounded-full blur-3xl"></div>
        </div>
        <div class="relative h-full flex items-end p-6">
          <div>
            <h2 class="text-xl md:text-2xl font-bold text-white mb-1">Current Weather</h2>
            <p class="text-white/80 text-xs md:text-sm">Real-time weather data</p>
          </div>
          <button
            @click="refreshWeather"
            :disabled="loading"
            class="absolute top-4 right-4 p-3 rounded-full bg-white/20 hover:bg-white/30 disabled:opacity-50 transition-all duration-200 backdrop-blur-sm text-white text-lg hover:scale-110 transform"
            title="Refresh weather"
          >
            <span v-if="!loading">🔄</span>
            <span v-else class="inline-block animate-spin">⏳</span>
          </button>
        </div>
      </div>

      <CardContent class="p-6 md:p-8">
        <!-- Loading State -->
        <div v-if="loading" class="flex flex-col items-center justify-center py-16">
          <div class="mb-6 text-6xl animate-bounce">⏳</div>
          <p class="text-slate-600 font-medium">Fetching weather data...</p>
        </div>

        <!-- Error State -->
        <div v-else-if="error" class="bg-gradient-to-br from-red-50 to-pink-50 border border-red-200 rounded-2xl p-6 shadow-sm">
          <div class="flex items-start gap-3">
            <span class="text-3xl flex-shrink-0">⚠️</span>
            <div class="flex-1 min-w-0">
              <p class="text-red-900 font-bold text-lg">Error Loading Weather</p>
              <p class="text-red-700 text-sm mt-2 break-words">{{ error }}</p>
              <button
                @click="refreshWeather"
                class="mt-4 px-5 py-2 bg-gradient-to-r from-red-500 to-pink-500 text-white rounded-lg hover:from-red-600 hover:to-pink-600 transition-all duration-200 font-medium shadow-md hover:shadow-lg transform hover:scale-105"
              >
                Try Again
              </button>
            </div>
          </div>
        </div>

        <!-- Weather Content -->
        <div v-else-if="weather" class="space-y-6">
          <!-- Main Temperature Display -->
          <div class="bg-gradient-to-br from-slate-50 to-slate-100 rounded-3xl p-6 md:p-8 border border-slate-200 shadow-lg">
            <div class="flex flex-col sm:flex-row items-center gap-4 sm:gap-6">
              <div class="text-5xl md:text-6xl drop-shadow-lg animate-pulse flex-shrink-0">{{ getWeatherIcon(weather.icon) }}</div>
              <div class="text-center sm:text-left flex-1 min-w-0">
                <div class="text-4xl md:text-5xl font-black text-transparent bg-clip-text bg-gradient-to-r from-blue-600 to-cyan-600 break-words">
                  {{ weather.temp }}°C
                </div>
                <p class="text-base md:text-lg text-slate-600 capitalize font-medium mt-2">{{ weather.description }}</p>
              </div>
            </div>
          </div>

          <!-- Feels Like Banner -->
          <div class="bg-gradient-to-r from-indigo-500 via-purple-500 to-pink-500 rounded-2xl p-6 shadow-lg text-white">
            <p class="text-xs md:text-sm font-medium opacity-90 mb-1">FEELS LIKE</p>
            <p class="text-2xl md:text-3xl font-bold">{{ weather.feels_like }}°C</p>
          </div>

          <!-- Metadata Grid - Responsive 2x2 on mobile, adapts on larger screens -->
          <div class="grid grid-cols-2 gap-3 md:gap-4">
            <!-- Humidity -->
            <div class="bg-gradient-to-br from-cyan-50 to-blue-50 rounded-2xl p-4 md:p-6 border border-cyan-200 shadow-md hover:shadow-lg transition-shadow">
            <div class="flex items-center gap-2 mb-2">
                <span class="text-lg md:text-xl flex-shrink-0">💧</span>
                <p class="text-xs font-semibold text-slate-600 uppercase tracking-wide truncate">Humidity</p>
              </div>
              <p class="text-xl md:text-2xl font-bold text-cyan-700">{{ weather.humidity }}%</p>
            </div>

            <!-- Pressure -->
            <div class="bg-gradient-to-br from-amber-50 to-orange-50 rounded-2xl p-4 md:p-6 border border-amber-200 shadow-md hover:shadow-lg transition-shadow">
              <div class="flex items-center gap-2 mb-2">
                <span class="text-lg md:text-xl flex-shrink-0">🔽</span>
                <p class="text-xs font-semibold text-slate-600 uppercase tracking-wide truncate">Pressure</p>
              </div>
              <p class="text-xl md:text-2xl font-bold text-amber-700">{{ weather.pressure }}<span class="text-sm md:text-base"> hPa</span></p>
            </div>

            <!-- Wind Speed -->
            <div class="bg-gradient-to-br from-teal-50 to-emerald-50 rounded-2xl p-4 md:p-6 border border-teal-200 shadow-md hover:shadow-lg transition-shadow">
              <div class="flex items-center gap-2 mb-2">
                <span class="text-lg md:text-xl flex-shrink-0">💨</span>
                <p class="text-xs font-semibold text-slate-600 uppercase tracking-wide truncate">Wind</p>
              </div>
              <p class="text-xl md:text-2xl font-bold text-teal-700">{{ weather.wind_speed }}<span class="text-sm md:text-base"> km/h</span></p>
            </div>

            <!-- Condition -->
            <div class="bg-gradient-to-br from-violet-50 to-purple-50 rounded-2xl p-4 md:p-6 border border-violet-200 shadow-md hover:shadow-lg transition-shadow">
              <div class="flex items-center gap-2 mb-2">
                <span class="text-lg md:text-xl flex-shrink-0">🎯</span>
                <p class="text-xs font-semibold text-slate-600 uppercase tracking-wide truncate">Condition</p>
              </div>
              <p class="text-xl md:text-2xl font-bold text-violet-700 capitalize">{{ weather.main }}</p>
            </div>
          </div>

          <!-- Last Updated Footer -->
          <div class="flex justify-between items-center pt-4 border-t border-slate-200">
            <p class="text-xs text-slate-500">Last updated</p>
            <p class="text-xs font-semibold text-slate-600">{{ new Date().toLocaleTimeString() }}</p>
          </div>
        </div>

        <!-- No Data -->
        <div v-else class="text-center py-12">
          <p class="text-slate-500 text-lg">No weather data available</p>
        </div>
      </CardContent>
    </Card>
  </div>
</template>
