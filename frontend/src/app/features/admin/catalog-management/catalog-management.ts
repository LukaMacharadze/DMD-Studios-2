import {
  Component,
  inject,
  signal,
  computed,
  OnInit,
  DestroyRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

import { CatalogManagementService } from '../../../core/services/catalog-management.service';
import { AuthService } from '../../../core/services/auth.service';

import {
  CatalogEntity,
  CatalogItem,
  CatalogRequest,
  CatalogForm
} from '../../../core/models/catalog-management.model';

@Component({
  selector: 'app-catalog-management',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule
  ],
  templateUrl: './catalog-management.html',
  styleUrl: './catalog-management.scss'
})
export class CatalogManagement implements OnInit {

  private readonly service = inject(CatalogManagementService);
  private readonly authService = inject(AuthService);
  private readonly route = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);

  readonly isAdmin = this.authService.isAdmin;

  readonly entity = signal<CatalogEntity>('categories');

  readonly items = signal<CatalogItem[]>([]);

  readonly loading = signal(false);
  readonly saving = signal(false);

  readonly error = signal('');
  readonly success = signal('');

  readonly search = signal('');

  readonly formOpen = signal(false);
  readonly editingId = signal<number | null>(null);

  private loadVersion = 0;

  form: CatalogForm = this.createEmptyForm();

  readonly title = computed(() => {

    const titles: Record<CatalogEntity, string> = {
      categories: 'Categories',
      brands: 'Brands',
      colors: 'Colors',
      materials: 'Materials'
    };

    return titles[this.entity()];

  });

  readonly singular = computed(() => {

    const names: Record<CatalogEntity, string> = {
      categories: 'category',
      brands: 'brand',
      colors: 'color',
      materials: 'material'
    };

    return names[this.entity()];

  });

  readonly hasSlug = computed(() =>
    this.entity() === 'categories' ||
    this.entity() === 'brands'
  );

  readonly hasDescription = computed(() =>
    this.entity() !== 'colors'
  );

  readonly filteredItems = computed(() => {

    const search = this.search().trim().toLowerCase();

    if (!search) {
      return this.items();
    }

    return this.items().filter(item =>
      item.name.toLowerCase().includes(search) ||
      (item.slug ?? '').toLowerCase().includes(search) ||
      (item.hexCode ?? '').toLowerCase().includes(search)
    );

  });

  readonly parentOptions = computed(() => {

    const editingId = this.editingId();
    const items = this.items();

    if (editingId === null) {
      return items;
    }

    const excluded = new Set<number>([editingId]);

    let changed = true;

    while (changed) {

      changed = false;

      for (const item of items) {

        if (
          item.parentId != null &&
          excluded.has(item.parentId) &&
          !excluded.has(item.id)
        ) {

          excluded.add(item.id);
          changed = true;

        }

      }

    }

    return items.filter(item => !excluded.has(item.id));

  });

  ngOnInit(): void {

    this.route.data
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(data => {

        this.entity.set(
          data['entity'] as CatalogEntity
        );

        this.search.set('');
        this.success.set('');
        this.items.set([]);

        this.closeForm();
        this.loadItems();

      });

  }

  loadItems(): void {

    const version = ++this.loadVersion;

    this.loading.set(true);
    this.error.set('');

    this.service.getAll(this.entity())
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({

        next: items => {

          if (version !== this.loadVersion) {
            return;
          }

          this.items.set(items);
          this.loading.set(false);

        },

        error: err => {

          if (version !== this.loadVersion) {
            return;
          }

          this.error.set(
            this.getErrorMessage(err)
          );

          this.loading.set(false);

        }

      });

  }

  openCreate(): void {

    this.editingId.set(null);
    this.form = this.createEmptyForm();

    this.error.set('');
    this.success.set('');

    this.formOpen.set(true);

  }

  openEdit(item: CatalogItem): void {

    this.editingId.set(item.id);

    this.form = {
      name: item.name,
      slug: item.slug ?? '',
      description: item.description ?? '',
      imageUrl: item.imageUrl ?? '',
      logoUrl: item.logoUrl ?? '',
      parentId: item.parentId ?? null,
      hexCode: item.hexCode ?? '#000000',
      isActive: item.isActive
    };

    this.error.set('');
    this.success.set('');

    this.formOpen.set(true);

  }

  closeForm(): void {

    this.formOpen.set(false);
    this.editingId.set(null);
    this.form = this.createEmptyForm();

  }

  generateSlug(): void {

    this.form.slug = this.form.name
      .trim()
      .toLowerCase()
      .normalize('NFD')
      .replace(/[\u0300-\u036f]/g, '')
      .replace(/[^a-z0-9]+/g, '-')
      .replace(/^-+|-+$/g, '');

  }

  save(): void {

    if (this.saving()) {
      return;
    }

    this.error.set('');
    this.success.set('');

    if (!this.form.name.trim()) {

      this.error.set('Name is required.');
      return;

    }

    if (this.hasSlug() && !this.form.slug.trim()) {

      this.generateSlug();

      if (!this.form.slug.trim()) {

        this.error.set('Slug is required.');
        return;

      }

    }

    if (
      this.entity() === 'colors' &&
      !/^#[0-9A-Fa-f]{6}$/.test(this.form.hexCode)
    ) {

      this.error.set('Enter a valid HEX color.');
      return;

    }

    const entity = this.entity();
    const request = this.buildRequest();
    const id = this.editingId();

    this.saving.set(true);

    const operation = id === null
      ? this.service.create(entity, request)
      : this.service.update(entity, id, request);

    operation
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({

        next: () => {

          this.saving.set(false);

          if (this.entity() !== entity) {
            return;
          }

          this.closeForm();

          this.success.set(
            id === null
              ? 'Item created successfully.'
              : 'Item updated successfully.'
          );

          this.loadItems();

        },

        error: err => {

          this.saving.set(false);

          if (this.entity() === entity) {
            this.error.set(this.getErrorMessage(err));
          }

        }

      });

  }

  deleteItem(item: CatalogItem): void {

    if (!this.isAdmin() || this.saving()) {
      return;
    }

    if (!confirm(`Delete "${item.name}"?`)) {
      return;
    }

    const entity = this.entity();

    this.error.set('');
    this.success.set('');
    this.saving.set(true);

    this.service.delete(entity, item.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({

        next: () => {

          this.saving.set(false);

          if (this.entity() !== entity) {
            return;
          }

          if (this.editingId() === item.id) {
            this.closeForm();
          }

          this.success.set('Item deleted successfully.');

          this.loadItems();

        },

        error: err => {

          this.saving.set(false);

          if (this.entity() === entity) {
            this.error.set(this.getErrorMessage(err));
          }

        }

      });

  }

  private buildRequest(): CatalogRequest {

    const name = this.form.name.trim();
    const isActive = this.form.isActive;

    switch (this.entity()) {

      case 'categories':
        return {
          name,
          slug: this.form.slug.trim(),
          description: this.form.description.trim() || null,
          imageUrl: this.form.imageUrl.trim() || null,
          parentId: this.form.parentId,
          isActive
        };

      case 'brands':
        return {
          name,
          slug: this.form.slug.trim(),
          description: this.form.description.trim() || null,
          logoUrl: this.form.logoUrl.trim() || null,
          isActive
        };

      case 'colors':
        return {
          name,
          hexCode: this.form.hexCode,
          isActive
        };

      case 'materials':
        return {
          name,
          description: this.form.description.trim() || null,
          isActive
        };

    }

  }

  private createEmptyForm(): CatalogForm {

    return {
      name: '',
      slug: '',
      description: '',
      imageUrl: '',
      logoUrl: '',
      parentId: null,
      hexCode: '#000000',
      isActive: true
    };

  }

  private getErrorMessage(err: any): string {

    const validationErrors = err?.error?.errors;

    if (validationErrors) {

      return Object.values(validationErrors)
        .flat()
        .join(' ');

    }

    return err?.error?.detail
      || err?.error?.message
      || err?.error?.title
      || 'Something went wrong. Please try again.';

  }

}