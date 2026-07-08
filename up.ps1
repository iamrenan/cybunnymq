$replicas = Get-Random -Minimum 2 -Maximum 6

Write-Host "Starting cybunnymq with $replicas carekeeper instance(s)..."

docker compose up --build --scale carekeeper=$replicas
