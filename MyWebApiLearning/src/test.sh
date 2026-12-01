port=5022

test_run() {
  latitude=32.0853
  longitude=34.7818
  url="http://localhost:${port}/WeatherForecast/GetWeatherForecast?latitude=${latitude}&longitude=${longitude}"
  curl -s -i -X GET ${url}
}

test_400_run() {
  url="http://localhost:${port}/WeatherForecast/GetWeatherForecast"
  curl -s -i -X GET ${url}
}

test_run

#test_400_run

