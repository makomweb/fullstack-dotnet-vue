<template>
  <div id="app" class="container">
    <header>
      <h1>Fullstack Demo</h1>
      <p>Vue.js 3 + .NET 8 + PostgreSQL</p>
    </header>

    <main>
      <section class="status">
        <h2>API Status</h2>
        <div v-if="health" class="status-box success">
          <p>✅ Backend is running</p>
          <p class="timestamp">{{ health.timestamp }}</p>
        </div>
        <div v-else-if="loading" class="status-box loading">
          <p>⏳ Checking backend...</p>
        </div>
        <div v-else class="status-box error">
          <p>✗ Backend is not reachable</p>
        </div>
      </section>

      <section class="weather">
        <h2>Weather Forecast</h2>
        <div v-if="loading" class="loading-text">Loading forecast...</div>
        <div v-else-if="forecast.length" class="forecast-grid">
          <div v-for="day in forecast" :key="day.date" class="forecast-card">
            <p class="date">{{ formatDate(day.date) }}</p>
            <p class="temp">{{ day.temperatureC }}°C</p>
            <p class="summary">{{ day.summary }}</p>
          </div>
        </div>
        <div v-else class="error-text">Failed to load forecast</div>
      </section>
    </main>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'

interface HealthResponse {
  status: string
  timestamp: string
}

interface WeatherDay {
  date: string
  temperatureC: number
  summary: string
}

const health = ref<HealthResponse | null>(null)
const forecast = ref<WeatherDay[]>([])
const loading = ref(true)

const formatDate = (dateStr: string): string => {
  const date = new Date(dateStr)
  return date.toLocaleDateString('en-US', { weekday: 'short', month: 'short', day: 'numeric' })
}

const fetchHealth = async () => {
  try {
    const response = await fetch('/api/health')
    if (response.ok) {
      health.value = await response.json()
    }
  } catch (error) {
    console.error('Health check failed:', error)
  }
}

const fetchWeather = async () => {
  try {
    const response = await fetch('/api/weather')
    if (response.ok) {
      forecast.value = await response.json()
    }
  } catch (error) {
    console.error('Weather fetch failed:', error)
  } finally {
    loading.value = false
  }
}

onMounted(() => {
  fetchHealth()
  fetchWeather()
})
</script>

<style scoped>
* {
  margin: 0;
  padding: 0;
  box-sizing: border-box;
}

#app {
  min-height: 100vh;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  padding: 2rem;
}

.container {
  max-width: 1200px;
  margin: 0 auto;
}

header {
  text-align: center;
  color: white;
  margin-bottom: 3rem;
}

header h1 {
  font-size: 3rem;
  margin-bottom: 0.5rem;
}

header p {
  font-size: 1.1rem;
  opacity: 0.9;
}

main {
  display: grid;
  gap: 2rem;
}

section {
  background: white;
  border-radius: 12px;
  padding: 2rem;
  box-shadow: 0 10px 30px rgba(0, 0, 0, 0.2);
}

h2 {
  color: #333;
  margin-bottom: 1.5rem;
  font-size: 1.8rem;
}

.status-box {
  padding: 1.5rem;
  border-radius: 8px;
  text-align: center;
}

.status-box.success {
  background: #d4edda;
  color: #155724;
}

.status-box.error {
  background: #f8d7da;
  color: #721c24;
}

.status-box.loading {
  background: #d1ecf1;
  color: #0c5460;
}

.timestamp {
  font-size: 0.9rem;
  margin-top: 0.5rem;
  opacity: 0.8;
}

.loading-text,
.error-text {
  text-align: center;
  padding: 1rem;
  color: #666;
}

.forecast-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(150px, 1fr));
  gap: 1rem;
}

.forecast-card {
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  color: white;
  padding: 1.5rem;
  border-radius: 8px;
  text-align: center;
}

.date {
  font-weight: bold;
  margin-bottom: 0.5rem;
}

.temp {
  font-size: 1.5rem;
  margin-bottom: 0.5rem;
}

.summary {
  font-size: 0.9rem;
  opacity: 0.9;
}

@media (max-width: 768px) {
  header h1 {
    font-size: 2rem;
  }

  section {
    padding: 1.5rem;
  }

  .forecast-grid {
    grid-template-columns: 1fr;
  }
}
</style>
