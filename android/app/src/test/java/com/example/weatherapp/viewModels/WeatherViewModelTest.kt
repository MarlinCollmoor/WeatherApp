package com.example.weatherapp.viewModels

import com.example.weatherapp.data.CityCreateRepository
import com.example.weatherapp.data.CityDeleteRepository
import com.example.weatherapp.data.CityGetAllRepository
import com.example.weatherapp.data.CitySelectRepository
import com.example.weatherapp.data.WeatherEntryGetCurrentRepository
import com.example.weatherapp.data.models.WeatherEntry
import com.example.weatherapp.models.City
import io.mockk.coEvery
import io.mockk.mockk
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.ExperimentalCoroutinesApi
import kotlinx.coroutines.test.UnconfinedTestDispatcher
import kotlinx.coroutines.test.resetMain
import kotlinx.coroutines.test.runTest
import kotlinx.coroutines.test.setMain
import org.junit.After
import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertNull
import org.junit.Assert.assertTrue
import org.junit.Before
import org.junit.Test

@OptIn(ExperimentalCoroutinesApi::class)
class WeatherViewModelTest {

    private val testDispatcher = UnconfinedTestDispatcher()

    private lateinit var cityCreateRepository: CityCreateRepository
    private lateinit var cityGetAllRepository: CityGetAllRepository
    private lateinit var citySelectRepository: CitySelectRepository
    private lateinit var weatherEntryGetCurrentRepository: WeatherEntryGetCurrentRepository
    private lateinit var cityDeleteRepository: CityDeleteRepository

    private lateinit var viewModel: WeatherViewModel

    private val testCity = City(id = "1", name = "Berlin", latitude = 52.52, longitude = 13.405, isSelected = true)
    private val testCity2 = City(id = "2", name = "Munich", latitude = 48.14, longitude = 11.58, isSelected = false)
    private val testWeatherEntry = WeatherEntry(
        id = "w1",
        cityId = "1",
        temperatureInCelsius = 20.0,
        windSpeedInKilometersPerHour = 15.0,
        humidityInPercent = 65.0,
        precipitationProbabilityInPercent = 30.0,
        retrievedAtUtc = "2026-03-22T12:00:00Z"
    )

    @Before
    fun setup() {
        Dispatchers.setMain(testDispatcher)
        cityCreateRepository = mockk()
        cityGetAllRepository = mockk()
        citySelectRepository = mockk()
        weatherEntryGetCurrentRepository = mockk()
        cityDeleteRepository = mockk()
    }

    @After
    fun tearDown() {
        Dispatchers.resetMain()
    }

    private fun createViewModel(): WeatherViewModel {
        return WeatherViewModel(
            cityCreateRepository,
            cityGetAllRepository,
            citySelectRepository,
            weatherEntryGetCurrentRepository,
            cityDeleteRepository
        )
    }

    @Test
    fun `init loads cities and weather on creation`() = runTest {
        coEvery { cityGetAllRepository.getAllCities() } returns Result.success(listOf(testCity))
        coEvery { weatherEntryGetCurrentRepository.getCurrentWeather() } returns Result.success(testWeatherEntry)

        viewModel = createViewModel()

        val state = viewModel.uiState.value
        assertEquals(listOf(testCity), state.cities)
        assertEquals(testCity, state.selectedCity)
        assertEquals(testWeatherEntry, state.currentWeather)
        assertFalse(state.isLoading)
        assertNull(state.error)
    }

    @Test
    fun `getAllCities sets error on failure`() = runTest {
        coEvery { cityGetAllRepository.getAllCities() } returns Result.failure(Exception("Network error"))
        coEvery { weatherEntryGetCurrentRepository.getCurrentWeather() } returns Result.success(null)

        viewModel = createViewModel()
        viewModel.getAllCities()

        val state = viewModel.uiState.value
        assertTrue(state.error!!.contains("Network error"))
        assertFalse(state.isLoading)
    }

    @Test
    fun `getAllCities selects the city marked as selected`() = runTest {
        val cities = listOf(
            testCity.copy(isSelected = false),
            testCity2.copy(isSelected = true)
        )
        coEvery { cityGetAllRepository.getAllCities() } returns Result.success(cities)
        coEvery { weatherEntryGetCurrentRepository.getCurrentWeather() } returns Result.success(null)

        viewModel = createViewModel()

        assertEquals(testCity2.copy(isSelected = true), viewModel.uiState.value.selectedCity)
    }

    @Test
    fun `getAllCities with no selected city sets selectedCity to null`() = runTest {
        val cities = listOf(testCity.copy(isSelected = false), testCity2.copy(isSelected = false))
        coEvery { cityGetAllRepository.getAllCities() } returns Result.success(cities)
        coEvery { weatherEntryGetCurrentRepository.getCurrentWeather() } returns Result.success(null)

        viewModel = createViewModel()

        assertNull(viewModel.uiState.value.selectedCity)
    }

    @Test
    fun `getCurrentWeather updates weather on success`() = runTest {
        coEvery { cityGetAllRepository.getAllCities() } returns Result.success(emptyList())
        coEvery { weatherEntryGetCurrentRepository.getCurrentWeather() } returns Result.success(testWeatherEntry)

        viewModel = createViewModel()

        assertEquals(testWeatherEntry, viewModel.uiState.value.currentWeather)
        assertFalse(viewModel.uiState.value.isLoading)
    }

    @Test
    fun `getCurrentWeather sets error on failure`() = runTest {
        coEvery { cityGetAllRepository.getAllCities() } returns Result.success(emptyList())
        coEvery { weatherEntryGetCurrentRepository.getCurrentWeather() } returns Result.failure(Exception("Timeout"))

        viewModel = createViewModel()

        assertTrue(viewModel.uiState.value.error!!.contains("Timeout"))
    }

    @Test
    fun `addCity adds city to list and selects it on success`() = runTest {
        coEvery { cityGetAllRepository.getAllCities() } returns Result.success(listOf(testCity))
        coEvery { weatherEntryGetCurrentRepository.getCurrentWeather() } returns Result.success(testWeatherEntry)
        coEvery { cityCreateRepository.createCity(any()) } returns Result.success(testCity2)
        coEvery { citySelectRepository.selectCity(testCity2.id) } returns Result.success(Unit)

        viewModel = createViewModel()
        viewModel.addCity("Munich")

        val state = viewModel.uiState.value
        assertTrue(state.cities.any { it.id == testCity2.id })
        assertEquals(testCity2, state.selectedCity)
        assertFalse(state.isLoading)
    }

    @Test
    fun `addCity sets error on failure`() = runTest {
        coEvery { cityGetAllRepository.getAllCities() } returns Result.success(emptyList())
        coEvery { weatherEntryGetCurrentRepository.getCurrentWeather() } returns Result.success(null)
        coEvery { cityCreateRepository.createCity(any()) } returns Result.failure(Exception("Server error"))

        viewModel = createViewModel()
        viewModel.addCity("Invalid")

        val state = viewModel.uiState.value
        assertTrue(state.error!!.contains("Server error"))
        assertFalse(state.isLoading)
    }

    @Test
    fun `selectCity updates selectedCity and fetches weather on success`() = runTest {
        val cities = listOf(testCity, testCity2)
        coEvery { cityGetAllRepository.getAllCities() } returns Result.success(cities)
        coEvery { weatherEntryGetCurrentRepository.getCurrentWeather() } returns Result.success(testWeatherEntry)
        coEvery { citySelectRepository.selectCity(testCity2.id) } returns Result.success(Unit)

        viewModel = createViewModel()
        viewModel.selectCity(testCity2)

        val state = viewModel.uiState.value
        assertEquals(testCity2, state.selectedCity)
        assertFalse(state.isLoading)
    }

    @Test
    fun `selectCity sets error on failure`() = runTest {
        coEvery { cityGetAllRepository.getAllCities() } returns Result.success(listOf(testCity))
        coEvery { weatherEntryGetCurrentRepository.getCurrentWeather() } returns Result.success(null)
        coEvery { citySelectRepository.selectCity(testCity.id) } returns Result.failure(Exception("Connection refused"))

        viewModel = createViewModel()
        viewModel.selectCity(testCity)

        val state = viewModel.uiState.value
        assertTrue(state.error!!.contains("Connection refused"))
        assertFalse(state.isLoading)
    }

    @Test
    fun `deleteCity removes city from list on success`() = runTest {
        val cities = listOf(testCity, testCity2)
        coEvery { cityGetAllRepository.getAllCities() } returns Result.success(cities)
        coEvery { weatherEntryGetCurrentRepository.getCurrentWeather() } returns Result.success(testWeatherEntry)
        coEvery { cityDeleteRepository.deleteCity(testCity2.id) } returns Result.success(Unit)

        viewModel = createViewModel()
        viewModel.deleteCity(testCity2.id)

        val state = viewModel.uiState.value
        assertEquals(1, state.cities.size)
        assertFalse(state.cities.any { it.id == testCity2.id })
        // Selected city should remain unchanged since we deleted a non-selected city
        assertEquals(testCity, state.selectedCity)
        assertEquals(testWeatherEntry, state.currentWeather)
    }

    @Test
    fun `deleteCity clears selectedCity and weather when deleting selected city`() = runTest {
        val cities = listOf(testCity, testCity2)
        coEvery { cityGetAllRepository.getAllCities() } returns Result.success(cities)
        coEvery { weatherEntryGetCurrentRepository.getCurrentWeather() } returns Result.success(testWeatherEntry)
        coEvery { cityDeleteRepository.deleteCity(testCity.id) } returns Result.success(Unit)

        viewModel = createViewModel()
        viewModel.deleteCity(testCity.id)

        val state = viewModel.uiState.value
        assertNull(state.selectedCity)
        assertNull(state.currentWeather)
        assertFalse(state.cities.any { it.id == testCity.id })
    }

    @Test
    fun `deleteCity sets error on failure`() = runTest {
        coEvery { cityGetAllRepository.getAllCities() } returns Result.success(listOf(testCity))
        coEvery { weatherEntryGetCurrentRepository.getCurrentWeather() } returns Result.success(null)
        coEvery { cityDeleteRepository.deleteCity(testCity.id) } returns Result.failure(Exception("Not found"))

        viewModel = createViewModel()
        viewModel.deleteCity(testCity.id)

        assertTrue(viewModel.uiState.value.error!!.contains("Not found"))
    }

    @Test
    fun `openAddCityDialog sets showAddCityDialog to true`() = runTest {
        coEvery { cityGetAllRepository.getAllCities() } returns Result.success(emptyList())
        coEvery { weatherEntryGetCurrentRepository.getCurrentWeather() } returns Result.success(null)

        viewModel = createViewModel()
        viewModel.openAddCityDialog()

        assertTrue(viewModel.uiState.value.showAddCityDialog)
    }

    @Test
    fun `closeAddCityDialog sets showAddCityDialog to false`() = runTest {
        coEvery { cityGetAllRepository.getAllCities() } returns Result.success(emptyList())
        coEvery { weatherEntryGetCurrentRepository.getCurrentWeather() } returns Result.success(null)

        viewModel = createViewModel()
        viewModel.openAddCityDialog()
        viewModel.closeAddCityDialog()

        assertFalse(viewModel.uiState.value.showAddCityDialog)
    }

    @Test
    fun `selectCityToDelete sets cityToDelete`() = runTest {
        coEvery { cityGetAllRepository.getAllCities() } returns Result.success(emptyList())
        coEvery { weatherEntryGetCurrentRepository.getCurrentWeather() } returns Result.success(null)

        viewModel = createViewModel()
        viewModel.selectCityToDelete(testCity)

        assertEquals(testCity, viewModel.uiState.value.cityToDelete)
    }

    @Test
    fun `deselectCityToDelete clears cityToDelete`() = runTest {
        coEvery { cityGetAllRepository.getAllCities() } returns Result.success(emptyList())
        coEvery { weatherEntryGetCurrentRepository.getCurrentWeather() } returns Result.success(null)

        viewModel = createViewModel()
        viewModel.selectCityToDelete(testCity)
        viewModel.deselectCityToDelete()

        assertNull(viewModel.uiState.value.cityToDelete)
    }

    @Test
    fun `clearError sets error to null`() = runTest {
        coEvery { cityGetAllRepository.getAllCities() } returns Result.failure(Exception("error"))
        coEvery { weatherEntryGetCurrentRepository.getCurrentWeather() } returns Result.failure(Exception("error"))

        viewModel = createViewModel()
        assertTrue(viewModel.uiState.value.error != null)

        viewModel.clearError()
        assertNull(viewModel.uiState.value.error)
    }
}
