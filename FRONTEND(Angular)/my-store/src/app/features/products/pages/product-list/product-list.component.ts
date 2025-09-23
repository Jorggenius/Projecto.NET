import { Component, OnInit } from '@angular/core';
import { ProductsService } from '../../services/products.service';
import { ProductRead } from '../../models/product.model';
import { Router } from '@angular/router';

@Component({
  selector: 'app-product-list',
  templateUrl: './product-list.component.html',
  styleUrls: ['./product-list.component.scss']
})
export class ProductListComponent implements OnInit {
  displayed = ['id','name','price','stock','active','actions'];
  data: ProductRead[] = [];

  page = 1;
  size = 10;
  total = 0;
  totalPages = 0;

  loading = false;
  error?: string;

  constructor(private api: ProductsService, private router: Router) {}

  ngOnInit(): void { this.load(); }

  load(): void {
    this.loading = true; this.error = undefined;
    this.api.getPaged(this.page, this.size).subscribe({
      next: res => {
        this.data = res.items;
        this.total = res.total;
        this.totalPages = res.totalPages;
        this.loading = false;
      },
      error: _ => { this.error = 'Error cargando productos'; this.loading = false; }
    });
  }

  prev() { if (this.page > 1) { this.page--; this.load(); } }
  next() { if (this.page < this.totalPages) { this.page++; this.load(); } }
  changeSize(v: string) { this.size = +v; this.page = 1; this.load(); }

  add() { this.router.navigate(['/products/new']); }
  edit(p: ProductRead) { this.router.navigate(['/products', p.id]); }

  remove(p: ProductRead) {
    if (!confirm(`¿Eliminar "${p.name}"?`)) return;
    this.api.delete(p.id).subscribe({
      next: () => this.load(),
      error: _ => this.error = 'No se pudo eliminar'
    });
  }
}
