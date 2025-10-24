export interface Product {
  id: string;
  name: string;
  description?: string;
  price: number;
  stock: number;
  category?: string;
  createdAt: string;
  updatedAt: string;
  isActive: boolean;
}

export interface CreateProductRequest {
  name: string;
  description?: string;
  price: number;
  stock: number;
  category?: string;
}

export interface UpdateProductRequest {
  id: string;
  name: string;
  description?: string;
  price: number;
  stock: number;
  category?: string;
}
