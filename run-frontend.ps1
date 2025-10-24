# Script para executar o frontend
Write-Host "Iniciando Product Catalog Frontend..." -ForegroundColor Green

# Navegar para a pasta do frontend
Set-Location "frontend"

# Instalar dependências
Write-Host "Instalando dependências..." -ForegroundColor Yellow
npm install

# Executar o frontend
Write-Host "Executando frontend..." -ForegroundColor Yellow
Write-Host "Frontend estará disponível em: http://localhost:4200" -ForegroundColor Cyan

ng serve
