import {
  Component,
  OnInit,
  inject,
  signal
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Observable, forkJoin, finalize } from 'rxjs';

import { environment } from '../../../../environments/environment';

import { AuthService } from '../../../core/services/auth.service';
import { ProductService } from '../../../core/services/product.service';
import { CategoryService } from '../../../core/services/category.service';
import { BrandService } from '../../../core/services/brand.service';
import { ColorService } from '../../../core/services/color.service';
import { MaterialService } from '../../../core/services/material.service';

import {
  Product,
  ProductRequest,
  ProductImage,
  ProductSpecification,
  ProductSpecificationRequest
} from '../../../core/models/product.model';

import { CategoryTree } from '../../../core/models/category.model';
import { Brand } from '../../../core/models/brand.model';
import { Color } from '../../../core/models/color.model';
import { Material } from '../../../core/models/material.model';

@Component({
  selector: 'app-products',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule
  ],
  templateUrl: './products.html',
  styleUrl: './products.scss'
})
export class Products implements OnInit {

  private readonly authService = inject(AuthService);
  private readonly productService = inject(ProductService);
  private readonly categoryService = inject(CategoryService);
  private readonly brandService = inject(BrandService);
  private readonly colorService = inject(ColorService);
  private readonly materialService = inject(MaterialService);

  readonly isAdmin = this.authService.isAdmin;

  // ========================================
  // State
  // ========================================

  readonly products = signal<Product[]>([]);

  readonly categories = signal<{
    id: number;
    name: string;
  }[]>([]);

  readonly brands = signal<Brand[]>([]);
  readonly colors = signal<Color[]>([]);
  readonly materials = signal<Material[]>([]);

  readonly isLoading = signal(false);
  readonly isSaving = signal(false);
  readonly isLoadingEditor = signal(false);
  readonly isLoadingLookups = signal(true);

  readonly errorMessage = signal<string | null>(null);
  readonly successMessage = signal<string | null>(null);

  readonly formOpen = signal(false);
  readonly selectedProduct = signal<Product | null>(null);

  // ========================================
  // Filters & Pagination
  // ========================================

  search = '';
  categoryFilter: number | null = null;

  readonly pageNumber = signal(1);
  readonly pageSize = 10;
  readonly totalPages = signal(1);
  readonly totalCount = signal(0);

  // ========================================
  // Product Form
  // ========================================

  form: ProductRequest = this.emptyProduct();

  // ========================================
  // Image Form
  // ========================================

  selectedFile: File | null = null;

  imageAltText = '';
  imageIsPrimary = false;
  imageSortOrder = 0;

  editingImageId: number | null = null;

  // ========================================
  // Specification Form
  // ========================================

  specificationForm: ProductSpecificationRequest =
    this.emptySpecification();

  editingSpecificationId: number | null = null;

  // ========================================
  // Lifecycle
  // ========================================

  ngOnInit(): void {

    this.loadLookups();
    this.loadProducts();

  }

  // ========================================
  // Reference Data
  // ========================================

  loadLookups(): void {

    this.isLoadingLookups.set(true);

    forkJoin({

      categories: this.categoryService.getTree(),
      brands: this.brandService.getAll(),
      colors: this.colorService.getAll(),
      materials: this.materialService.getAll()

    })
      .pipe(
        finalize(() => this.isLoadingLookups.set(false))
      )
      .subscribe({

        next: result => {

          this.categories.set(
            this.flattenCategories(result.categories)
          );

          this.brands.set(result.brands);
          this.colors.set(result.colors);
          this.materials.set(result.materials);

        },

        error: error => this.showError(error)

      });

  }

  private flattenCategories(
    categories: CategoryTree[],
    level: number = 0
  ): { id: number; name: string }[] {

    return categories.flatMap(category => [

      {
        id: category.id,
        name: `${'— '.repeat(level)}${category.name}`
      },

      ...this.flattenCategories(
        category.children ?? [],
        level + 1
      )

    ]);

  }

  // ========================================
  // Product List
  // ========================================

  loadProducts(): void {

    this.isLoading.set(true);

    this.productService.getAdminProducts({

      pageNumber: this.pageNumber(),
      pageSize: this.pageSize,
      search: this.search.trim() || undefined,
      categoryId: this.categoryFilter ?? undefined,
      sortBy: 'newest'

    })
      .pipe(
        finalize(() => this.isLoading.set(false))
      )
      .subscribe({

        next: result => {

          this.products.set(result.items);
          this.totalCount.set(result.totalCount);
          this.totalPages.set(
            Math.max(1, result.totalPages)
          );

        },

        error: error => this.showError(error)

      });

  }

  applyFilters(): void {

    this.pageNumber.set(1);
    this.loadProducts();

  }

  resetFilters(): void {

    this.search = '';
    this.categoryFilter = null;

    this.applyFilters();

  }

  changePage(page: number): void {

    if (
      page < 1 ||
      page > this.totalPages() ||
      this.isLoading()
    ) {
      return;
    }

    this.pageNumber.set(page);
    this.loadProducts();

  }

  // ========================================
  // Create / Edit Product
  // ========================================

  openCreate(): void {

    this.clearMessages();

    this.selectedProduct.set(null);
    this.form = this.emptyProduct();

    this.resetImageForm();
    this.resetSpecificationForm();

    this.formOpen.set(true);

  }

  openEdit(product: Product): void {

    this.clearMessages();
    this.isLoadingEditor.set(true);

    this.productService.getAdminProductById(product.id)
      .pipe(
        finalize(() => this.isLoadingEditor.set(false))
      )
      .subscribe({

        next: result => {

          this.selectedProduct.set(result);

          this.form = {

            name: result.name,
            slug: result.slug,
            sku: result.sku,
            description: result.description,

            price: result.price,

            categoryId: result.categoryId,
            brandId: result.brandId,
            colorId: result.colorId,
            materialId: result.materialId,

            isActive: result.isActive,
            isFeatured: result.isFeatured

          };

          this.resetImageForm();
          this.resetSpecificationForm();

          this.formOpen.set(true);

        },

        error: error => this.showError(error)

      });

  }

  closeForm(): void {

    if (this.isSaving()) {
      return;
    }

    this.formOpen.set(false);
    this.selectedProduct.set(null);

    this.form = this.emptyProduct();

    this.resetImageForm();
    this.resetSpecificationForm();

  }

  generateSlug(): void {

    this.form.slug = this.form.name
      .trim()
      .toLowerCase()
      .normalize('NFKD')
      .replace(/[\u0300-\u036f]/g, '')
      .replace(/[^a-z0-9]+/g, '-')
      .replace(/^-+|-+$/g, '');

  }

  saveProduct(): void {

    if (this.isSaving()) {
      return;
    }

    this.clearMessages();

    const request: ProductRequest = {

      ...this.form,

      name: this.form.name.trim(),
      slug: this.form.slug.trim(),
      sku: this.form.sku.trim(),
      description: this.form.description.trim()

    };

    if (
      !request.name ||
      !request.slug ||
      !request.sku ||
      !request.description ||
      request.categoryId <= 0 ||
      !Number.isFinite(request.price) ||
      request.price <= 0
    ) {

      this.errorMessage.set(
        'Please complete all required product fields.'
      );

      return;

    }

    const product = this.selectedProduct();

    const operation = product

      ? this.productService.updateProduct(
          product.id,
          request
        )

      : this.productService.createProduct(request);

    this.isSaving.set(true);

    operation
      .pipe(
        finalize(() => this.isSaving.set(false))
      )
      .subscribe({

        next: result => {

          this.selectedProduct.set(result);

          this.successMessage.set(
            product
              ? 'Product updated successfully.'
              : 'Product created successfully.'
          );

          this.loadProducts();

        },

        error: error => this.showError(error)

      });

  }

  deleteProduct(product: Product): void {

    if (!this.isAdmin() || this.isSaving()) {
      return;
    }

    if (!confirm(`Delete "${product.name}"?`)) {
      return;
    }

    this.runAction(

      this.productService.deleteProduct(product.id),

      'Product deleted successfully.',

      () => {

        if (this.selectedProduct()?.id === product.id) {

          this.formOpen.set(false);
          this.selectedProduct.set(null);

        }

        if (
          this.products().length === 1 &&
          this.pageNumber() > 1
        ) {

          this.pageNumber.update(page => page - 1);

        }

        this.loadProducts();

      }

    );

  }

  // ========================================
  // Product Images
  // ========================================

  onFileSelected(event: Event): void {

    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];

    this.selectedFile = null;

    if (!file) {
      return;
    }

    if (file.size > 5 * 1024 * 1024) {

      this.errorMessage.set(
        'Image size must not exceed 5 MB.'
      );

      input.value = '';

      return;

    }

    this.selectedFile = file;

  }

  saveImage(): void {

    const product = this.selectedProduct();

    if (!product || this.isSaving()) {
      return;
    }

    const request = {

      altText: this.imageAltText.trim() || null,
      isPrimary: this.imageIsPrimary,
      sortOrder: this.imageSortOrder

    };

    if (this.editingImageId !== null) {

      this.runAction(

        this.productService.updateImage(
          product.id,
          this.editingImageId,
          request
        ),

        'Image updated successfully.',

        () => {

          this.resetImageForm();
          this.refreshProductDetails();

        }

      );

      return;

    }

    if (!this.selectedFile) {

      this.errorMessage.set(
        'Please select an image file.'
      );

      return;

    }

    this.runAction(

      this.productService.uploadImage(product.id, {

        ...request,
        file: this.selectedFile

      }),

      'Image uploaded successfully.',

      () => {

        this.resetImageForm();
        this.refreshProductDetails();

      }

    );

  }

  editImage(image: ProductImage): void {

    this.editingImageId = image.id;

    this.imageAltText = image.altText ?? '';
    this.imageIsPrimary = image.isPrimary;
    this.imageSortOrder = image.sortOrder;

  }

  setPrimaryImage(image: ProductImage): void {

    const product = this.selectedProduct();

    if (!product) {
      return;
    }

    this.runAction(

      this.productService.setPrimaryImage(
        product.id,
        image.id
      ),

      'Primary image updated.',

      () => this.refreshProductDetails()

    );

  }

  deleteImage(image: ProductImage): void {

    const product = this.selectedProduct();

    if (!product || !confirm('Delete this image?')) {
      return;
    }

    this.runAction(

      this.productService.deleteImage(
        product.id,
        image.id
      ),

      'Image deleted successfully.',

      () => {

        this.resetImageForm();
        this.refreshProductDetails();

      }

    );

  }

  resetImageForm(): void {

    this.selectedFile = null;

    this.imageAltText = '';
    this.imageIsPrimary = false;
    this.imageSortOrder = 0;

    this.editingImageId = null;

  }

  // ========================================
  // Product Specifications
  // ========================================

  saveSpecification(): void {

    const product = this.selectedProduct();

    if (!product || this.isSaving()) {
      return;
    }

    const request: ProductSpecificationRequest = {

      name: this.specificationForm.name.trim(),
      value: this.specificationForm.value.trim(),
      unit: this.specificationForm.unit?.trim() || null,
      sortOrder: this.specificationForm.sortOrder

    };

    if (!request.name || !request.value) {

      this.errorMessage.set(
        'Specification name and value are required.'
      );

      return;

    }

    const operation = this.editingSpecificationId !== null

      ? this.productService.updateSpecification(
          product.id,
          this.editingSpecificationId,
          request
        )

      : this.productService.createSpecification(
          product.id,
          request
        );

    this.runAction(

      operation,

      'Specification saved successfully.',

      () => {

        this.resetSpecificationForm();
        this.refreshProductDetails();

      }

    );

  }

  editSpecification(
    specification: ProductSpecification
  ): void {

    this.editingSpecificationId = specification.id;

    this.specificationForm = {

      name: specification.name,
      value: specification.value,
      unit: specification.unit,
      sortOrder: specification.sortOrder

    };

  }

  deleteSpecification(
    specification: ProductSpecification
  ): void {

    const product = this.selectedProduct();

    if (
      !product ||
      !confirm('Delete this specification?')
    ) {
      return;
    }

    this.runAction(

      this.productService.deleteSpecification(
        product.id,
        specification.id
      ),

      'Specification deleted successfully.',

      () => {

        this.resetSpecificationForm();
        this.refreshProductDetails();

      }

    );

  }

  resetSpecificationForm(): void {

    this.editingSpecificationId = null;

    this.specificationForm =
      this.emptySpecification();

  }

  // ========================================
  // Refresh Product Details
  // ========================================

  private refreshProductDetails(): void {

    const product = this.selectedProduct();

    if (!product) {
      return;
    }

    this.isLoadingEditor.set(true);

    this.productService.getAdminProductById(product.id)
      .pipe(
        finalize(() => this.isLoadingEditor.set(false))
      )
      .subscribe({

        next: result => {

          this.selectedProduct.set(result);
          this.loadProducts();

        },

        error: error => this.showError(error)

      });

  }

  // ========================================
  // Helpers
  // ========================================

  getImageUrl(url: string | null): string {

    if (!url) {
      return '';
    }

    if (/^https?:\/\//i.test(url)) {
      return url;
    }

    return `${environment.baseUrl.replace(/\/$/, '')}/${url.replace(/^\//, '')}`;

  }

  private runAction<T>(
    operation: Observable<T>,
    message: string,
    onSuccess: () => void
  ): void {

    if (this.isSaving()) {
      return;
    }

    this.clearMessages();
    this.isSaving.set(true);

    operation
      .pipe(
        finalize(() => this.isSaving.set(false))
      )
      .subscribe({

        next: () => {

          this.successMessage.set(message);
          onSuccess();

        },

        error: error => this.showError(error)

      });

  }

  private emptyProduct(): ProductRequest {

    return {

      name: '',
      slug: '',
      sku: '',
      description: '',

      price: 0,

      categoryId: 0,
      brandId: null,
      materialId: null,
      colorId: null,

      isActive: true,
      isFeatured: false

    };

  }

  private emptySpecification(): ProductSpecificationRequest {

    return {

      name: '',
      value: '',
      unit: null,
      sortOrder: 0

    };

  }

  private clearMessages(): void {

    this.errorMessage.set(null);
    this.successMessage.set(null);

  }

  private showError(error: any): void {

    this.successMessage.set(null);

    const validationErrors = error.error?.errors;

    if (
      validationErrors &&
      typeof validationErrors === 'object'
    ) {

      const messages = Object.values(validationErrors)
        .flat()
        .filter(value => typeof value === 'string')
        .join(' ');

      if (messages) {

        this.errorMessage.set(messages);
        return;

      }

    }

    this.errorMessage.set(

      error.error?.detail ||
      error.error?.message ||
      'Something went wrong. Please try again.'

    );

  }

}