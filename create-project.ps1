# Script para criar a estrutura completa do projeto Product Catalog

Write-Host "🚀 Criando estrutura do projeto Product Catalog..." -ForegroundColor Green

# Criar estrutura de diretórios
$directories = @(
    "backend\ProductCatalog.API",
    "backend\ProductCatalog.Application\Common\Interfaces",
    "backend\ProductCatalog.Application\Common\Behaviors",
    "backend\ProductCatalog.Application\Products\Commands\CreateProduct",
    "backend\ProductCatalog.Application\Products\Commands\UpdateProduct",
    "backend\ProductCatalog.Application\Products\Commands\DeleteProduct",
    "backend\ProductCatalog.Application\Products\Queries\GetProducts",
    "backend\ProductCatalog.Application\Products\Queries\GetProductById",
    "backend\ProductCatalog.Domain\Entities",
    "backend\ProductCatalog.Domain\Interfaces",
    "backend\ProductCatalog.Infrastructure\Persistence",
    "backend\ProductCatalog.Infrastructure\Services",
    "backend\ProductCatalog.Tests\Application\Products\Commands\CreateProduct",
    "backend\ProductCatalog.Tests\Application\Products\Queries\GetProducts",
    "frontend\src\app\components\product-list",
    "frontend\src\app\components\product-form",
    "frontend\src\app\services",
    "frontend\src\app\models",
    "frontend\src\assets"
)

foreach ($dir in $directories) {
    New-Item -ItemType Directory -Path $dir -Force | Out-Null
    Write-Host "✅ Criado diretório: $dir" -ForegroundColor Yellow
}

Write-Host "🎉 Estrutura criada com sucesso!" -ForegroundColor Green
Write-Host "📁 Projeto localizado em: $(Get-Location)" -ForegroundColor Cyan
