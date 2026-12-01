port=5022

test_run() {
  latitude=32.0853
  longitude=34.7818
  forecast_days=${1:-4}
  url="http://localhost:${port}/WeatherForecast/GetWeatherForecast?latitude=${latitude}&longitude=${longitude}&forecastDays=${forecast_days}"
  #curl -s -i -X GET ${url}
  curl -s -X GET ${url} | jq '.'
}

test_400_run() {
  url="http://localhost:${port}/WeatherForecast/GetWeatherForecast"
  curl -s -i -X GET ${url}
}

test_run $@

#test_400_run

