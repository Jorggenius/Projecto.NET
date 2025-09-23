import { Component, OnInit } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { ProductsService } from '../../services/products.service';
import { ProductCreate, ProductRead, ProductUpdate } from '../../models/product.model';

@Component({
  selector: 'app-product-form',
  templateUrl: './product-form.component.html',
  styleUrls: ['./product-form.component.scss']
})
export class ProductFormComponent implements OnInit {
  id?: number;
  title = 'Nuevo producto';
  error?: string;

  constructor(
    private fb: FormBuilder,
    private route: ActivatedRoute,
    private router: Router,
    private api: ProductsService,
  ) {}

  form = this.fb.group({
    name: ['', [Validators.required, Validators.maxLength(120)]],
    description: [''],
    price: [0, [Validators.required, Validators.min(0.01)]],
    stock: [0, [Validators.required, Validators.min(0)]],
    active: [true],
  });

  

  ngOnInit(): void {
    const p = this.route.snapshot.paramMap.get('id');
    if (p) {
      this.id = +p;
      this.title = 'Editar producto';
      this.api.getById(this.id).subscribe({
        next: (res: ProductRead) => this.form.patchValue(res),
        error: _ => this.error = 'No se pudo cargar el producto',
      });
    }
  }

  save(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    const v = this.form.getRawValue();

    if (this.id) {
      const dto: ProductUpdate = v as ProductUpdate;
      this.api.update(this.id, dto).subscribe({
        next: () => this.router.navigate(['/products']),
        error: _ => this.error = 'Error actualizando',
      });
    } else {
      const dto: ProductCreate = {
        name: v.name!,
        description: v.description ?? '',
        price: v.price!,
        stock: v.stock!,
      };
      this.api.create(dto).subscribe({
        next: () => this.router.navigate(['/products']),
        error: _ => this.error = 'Error creando',
      });
    }
  }

  cancel() { this.router.navigate(['/products']); }
}
