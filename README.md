# Product Catalog

A simple full-stack application for managing products with CRUD operations.

## Features

### User Interface
- **Product List** - View all products
- **Add Product** - Create new products
- **Edit Product** - Modify existing products
- **Delete Product** - Remove products

### API Endpoints
- `GET /api/products` - List products
- `GET /api/products/{id}` - Get product by ID
- `POST /api/products` - Create product
- `PUT /api/products/{id}` - Update product
- `DELETE /api/products/{id}` - Delete product

## Sample Data
The system comes with sample products:
- Dell Inspiron 15 Notebook
- Samsung Galaxy A54 Smartphone
- Office Chair
- LG 24" Monitor
- Logitech Mouse

## 🏗️ Arquitetura

### Backend (.NET 6)
- **API RESTful** com Entity Framework
- **Banco em memória** para simplicidade
- **Clean Architecture** com separação de responsabilidades
- **CQRS** com MediatR
- **Validação** com FluentValidation
- **Logging** com Serilog
- **Resilience** com Polly (Circuit Breaker + Retry)

### Frontend (Angular 15)
- **PO UI** (Portinari UI) para componentes
- **Formulários reativos** com validação
- **RxJS** para programação reativa
- **Consumo de API** com HttpClient

## 🛠️ Tecnologias Utilizadas

### Backend
- .NET 8
- Entity Framework Core 8
- MediatR
- FluentValidation
- Serilog
- Swagger/OpenAPI

### Frontend
- Angular 15
- PO UI (Portinari UI)
- RxJS
- TypeScript
- SCSS


## 🚀 Como Executar

### Pré-requisitos
- .NET 8 SDK
- Node.js 16+
- Angular CLI 15

### Backend

1. Navegue até a pasta do backend:
```bash
cd backend
```

2. Restaure as dependências:
```bash
dotnet restore
```

3. Execute a API:
```bash
dotnet run --project ProductCatalog.API
```

A API estará disponível em:
- **Swagger**: https://localhost:51446/swagger/index.html

### Frontend

1. Navegue até a pasta do frontend:
```bash
cd frontend
```

2. Instale as dependências:
```bash
npm install
```

3. Execute a aplicação:
```bash
ng serve
```

A aplicação estará disponível em: http://localhost:4200


## 🔧 Endpoints da API

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| GET | `/api/products` | Lista todos os produtos |
| GET | `/api/products/{id}` | Busca produto por ID |
| POST | `/api/products` | Cria novo produto |
| PUT | `/api/products/{id}` | Atualiza produto |
| DELETE | `/api/products/{id}` | Remove produto (soft delete) |


## 🎨 Interface

A interface foi desenvolvida com **PO UI (Portinari UI)**, oferecendo:
- Design system consistente
- Componentes acessíveis
- Responsividade
- Tema moderno

### Componentes Principais
- **Lista de Produtos**: Tabela com ações de editar/excluir
- **Formulário**: Criação e edição de produtos
- **Navegação**: Menu lateral com breadcrumbs
- **Loading**: Estados de carregamento

## 🧪 Testes

### Backend
```bash
cd backend
dotnet test
```

### Frontend
```bash
cd frontend
ng test
```

## 🐳 Docker

Para executar com Docker:

```bash
# Backend
docker build -t product-catalog-api ./backend/ProductCatalog.API
docker run -p 7000:7000 product-catalog-api

# Frontend
docker build -t product-catalog-frontend ./frontend
docker run -p 4200:4200 product-catalog-frontend
```


## 📝 Licença

Este projeto foi desenvolvido para fins de avaliação técnica.