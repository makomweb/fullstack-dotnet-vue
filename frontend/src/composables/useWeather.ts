import { ref } from 'vue'

export interface WeatherData {
  temp: number
  feels_like: number
  humidity: number
  pressure: number
  wind_speed: number | string
  description: string
  main: string
  icon: string
}

export function useWeather() {
  const loading = ref(false)
  const error = ref<string | null>(null)
  const weather = ref<WeatherData | null>(null)
  const location = ref<{ lat: number; lon: number } | null>(null)

  const getGeolocation = (): Promise<{ latitude: number; longitude: number }> => {
    return new Promise((resolve, reject) => {
      if (!navigator.geolocation) {
        reject(new Error('Geolocation is not supported by this browser'))
        return
      }

      navigator.geolocation.getCurrentPosition(
        (position) => {
          resolve({
            latitude: position.coords.latitude,
            longitude: position.coords.longitude,
          })
        },
        (err) => {
          reject(new Error(`Geolocation error: ${err.message}`))
        }
      )
    })
  }

  const fetchCurrentWeather = async () => {
    loading.value = true
    error.value = null

    try {
      const geo = await getGeolocation()
      location.value = { lat: geo.latitude, lon: geo.longitude }

      // Use relative URL to leverage Vite proxy configuration
      const response = await fetch(
        `/api/weather/current?latitude=${geo.latitude}&longitude=${geo.longitude}`
      )

      if (!response.ok) {
        throw new Error(`Failed to fetch weather data (status: ${response.status})`)
      }

      const data = await response.json()

      weather.value = {
        temp: Math.round(data.main.temp),
        feels_like: Math.round(data.main.feels_like),
        humidity: data.main.humidity,
        pressure: data.main.pressure,
        wind_speed: (data.wind.speed * 3.6).toFixed(1), // Convert m/s to km/h
        description: data.weather[0].description,
        main: data.weather[0].main,
        icon: data.weather[0].icon,
      }
    } catch (err) {
      error.value = err instanceof Error ? err.message : 'Unknown error occurred'
    } finally {
      loading.value = false
    }
  }

  const refreshWeather = () => {
    fetchCurrentWeather()
  }

  return {
    loading,
    error,
    weather,
    location,
    fetchCurrentWeather,
    refreshWeather,
  }
}
