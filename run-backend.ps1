# Script para executar o backend
Write-Host "Iniciando Product Catalog API..." -ForegroundColor Green

# Navegar para a pasta do backend
Set-Location "backend"

# Restaurar dependências
Write-Host "Restaurando dependências..." -ForegroundColor Yellow
dotnet restore

# Executar a API
Write-Host "Executando API..." -ForegroundColor Yellow
Write-Host "API estará disponível em: https://localhost:7000" -ForegroundColor Cyan
Write-Host "Swagger: https://localhost:7000/swagger" -ForegroundColor Cyan

dotnet run --project ProductCatalog.API
