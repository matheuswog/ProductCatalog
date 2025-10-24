import { Component } from '@angular/core';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.scss']
})
export class AppComponent {
  title = 'Catálogo de Produtos';
  
  menuItems = [
    { label: 'Produtos', link: '/products', icon: 'po-icon po-icon-products' },
    { label: 'Adicionar Produto', link: '/products/new', icon: 'po-icon po-icon-plus' }
  ];
}
