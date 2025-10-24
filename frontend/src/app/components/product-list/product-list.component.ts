import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { ProductService } from '../../services/product.service';
import { Product } from '../../models/product.model';

@Component({
  selector: 'app-product-list',
  templateUrl: './product-list.component.html',
  styleUrls: ['./product-list.component.scss']
})
export class ProductListComponent implements OnInit {
  products: Product[] = [];
  loading = false;
  
  breadcrumb = [
    { label: 'Home', link: '/' },
    { label: 'Products' }
  ];

  tableProperties = [
    { property: 'name', label: 'Name', type: 'string' },
    { property: 'description', label: 'Description', type: 'string' },
    { property: 'price', label: 'Price', type: 'currency' },
    { property: 'stock', label: 'Stock', type: 'number' },
    { property: 'category', label: 'Category', type: 'string' },
    { property: 'actions', label: 'Actions', type: 'string' }
  ];

  constructor(
    private productService: ProductService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.loadProducts();
  }

  loadProducts(): void {
    this.loading = true;
    this.productService.getProducts().subscribe({
      next: (products) => {
        this.products = products;
        this.loading = false;
      },
      error: (error) => {
        console.error('Error loading products:', error);
        this.loading = false;
      }
    });
  }

  editProduct(product: Product): void {
    this.router.navigate(['/products/edit', product.id]);
  }

  deleteProduct(product: Product): void {
    if (confirm(`Are you sure you want to delete "${product.name}"?`)) {
      this.productService.deleteProduct(product.id).subscribe({
        next: () => {
          alert('Product deleted successfully!');
          this.loadProducts();
        },
        error: (error) => {
          console.error('Error deleting product:', error);
          alert('Error deleting product. Please try again.');
        }
      });
    }
  }

  addProduct(): void {
    this.router.navigate(['/products/new']);
  }
}
