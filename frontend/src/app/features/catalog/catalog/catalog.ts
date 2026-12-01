import {
  Component,
  computed,
  DestroyRef,
  HostListener,
  inject,
  OnInit,
  signal
} from '@angular/core';

import {
  toObservable,
  takeUntilDestroyed
} from '@angular/core/rxjs-interop';

import {
  ActivatedRoute,
  Router,
  RouterLink,
  ParamMap,
  Params
} from '@angular/router';

import {
  forkJoin,
  distinctUntilChanged,
  switchMap,
  catchError,
  of,
  timer,
  tap,
  map
} from 'rxjs';

import {
  LucideAngularModule,
  ChevronRight,
  ChevronLeft,
  ChevronDown,
  Search,
  SlidersHorizontal,
  LayoutGrid,
  X,
  SearchX,
  CircleAlert,
  RefreshCw
} from 'lucide-angular';

import { CategoryService } from '../../../core/services/category.service';
import { BrandService } from '../../../core/services/brand.service';
import { MaterialService } from '../../../core/services/material.service';
import { ColorService } from '../../../core/services/color.service';
import { ProductService } from '../../../core/services/product.service';

import { CategoryTree } from '../../../core/models/category.model';
import { Brand } from '../../../core/models/brand.model';
import { Material } from '../../../core/models/material.model';
import { Color } from '../../../core/models/color.model';

import {
  Product,
  ProductQueryParams
} from '../../../core/models/product.model';

import { ProductCard } from '../../../shared/components/product-card/product-card';

type FilterSection = 'price' | 'brands' | 'materials' | 'colors';

type ProductSortOption = NonNullable<
  ProductQueryParams['sortBy']
>;

@Component({
  selector: 'app-catalog',
  imports: [
    RouterLink,
    LucideAngularModule,
    ProductCard
  ],
  templateUrl: './catalog.html',
  styleUrl: './catalog.scss'
})
export class Catalog implements OnInit {

  // ========================================
  // Services
  // ========================================

  private readonly categoryService = inject(CategoryService);
  private readonly brandService = inject(BrandService);
  private readonly materialService = inject(MaterialService);
  private readonly colorService = inject(ColorService);
  private readonly productService = inject(ProductService);

  private readonly destroyRef = inject(DestroyRef);

  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  // ========================================
  // Icons
  // ========================================

  readonly ChevronRightIcon = ChevronRight;
  readonly ChevronLeftIcon = ChevronLeft;
  readonly ChevronDownIcon = ChevronDown;
  readonly SearchIcon = Search;
  readonly FiltersIcon = SlidersHorizontal;
  readonly GridIcon = LayoutGrid;
  readonly CloseIcon = X;

  readonly SearchXIcon = SearchX;
  readonly ErrorIcon = CircleAlert;
  readonly RefreshIcon = RefreshCw;

  // ========================================
  // Page Content
  // ========================================

  readonly pageContent = {
    label: 'THE DMD COLLECTION',
    title: 'Considered',
    accentTitle: 'living.',
    description:
      'Discover thoughtfully designed furniture for every room. Timeless pieces that bring comfort, character and harmony to your home.'
  };

  // ========================================
  // Category State
  // ========================================

  readonly categories = signal<CategoryTree[]>([]);
  readonly isCategoriesLoading = signal(true);
  readonly categoriesError = signal<string | null>(null);

  readonly selectedCategoryId = signal<number | null>(null);

  readonly isCategoriesExpanded = signal(true);
  readonly expandedCategoryIds = signal<number[]>([]);

  // ========================================
  // Filter Data
  // ========================================

  readonly brands = signal<Brand[]>([]);
  readonly materials = signal<Material[]>([]);
  readonly colors = signal<Color[]>([]);

  readonly isFiltersLoading = signal(true);
  readonly filtersError = signal<string | null>(null);

  // ========================================
  // Search State
  // ========================================

  readonly searchTerm = signal<string>('');

  readonly hasSearchTerm = computed(
    () => this.searchTerm().trim().length > 0
  );

  // ========================================
  // Product State
  // ========================================

  readonly products = signal<Product[]>([]);
  readonly isProductsLoading = signal(true);
  readonly productsError = signal<string | null>(null);

  private readonly retryTrigger = signal(0);

  readonly isEmptyState = computed(() =>
    !this.isProductsLoading() &&
    !this.productsError() &&
    !this.priceError() &&
    this.products().length === 0
  );

  readonly isErrorState = computed(() =>
    !this.isProductsLoading() &&
    this.productsError() !== null
  );

  // ========================================
  // Pagination State
  // ========================================

  readonly totalProducts = signal(0);
  readonly currentPage = signal(1);
  readonly pageSize = signal(12);
  readonly totalPages = signal(0);

  readonly hasPreviousPage = computed(
    () => this.currentPage() > 1
  );

  readonly hasNextPage = computed(
    () => this.currentPage() < this.totalPages()
  );

  readonly firstVisibleProduct = computed(() => {

    if (this.totalProducts() === 0) {
      return 0;
    }

    return (
      (this.currentPage() - 1) * this.pageSize()
    ) + 1;

  });

  readonly lastVisibleProduct = computed(() => {

    return Math.min(
      this.currentPage() * this.pageSize(),
      this.totalProducts()
    );

  });

  readonly visiblePages = computed(() => {

    const total = this.totalPages();
    const current = this.currentPage();
    const maxVisible = 5;

    if (total <= 0) {
      return [];
    }

    let start = Math.max(
      1,
      current - Math.floor(maxVisible / 2)
    );

    const end = Math.min(
      total,
      start + maxVisible - 1
    );

    start = Math.max(
      1,
      end - maxVisible + 1
    );

    return Array.from(
      { length: end - start + 1 },
      (_, index) => start + index
    );

  });

  // ========================================
  // Sorting State
  // ========================================

  readonly selectedSort = signal<ProductSortOption>('newest');

  readonly sortOptions: {
    value: ProductSortOption;
    label: string;
  }[] = [
    {
      value: 'newest',
      label: 'Newest first'
    },
    {
      value: 'oldest',
      label: 'Oldest first'
    },
    {
      value: 'price_asc',
      label: 'Price: Low to High'
    },
    {
      value: 'price_desc',
      label: 'Price: High to Low'
    },
    {
      value: 'name_asc',
      label: 'Name: A–Z'
    },
    {
      value: 'name_desc',
      label: 'Name: Z–A'
    }
  ];

  // ========================================
  // Selected Filters
  // ========================================

  readonly selectedBrandId = signal<number | null>(null);
  readonly selectedMaterialId = signal<number | null>(null);
  readonly selectedColorId = signal<number | null>(null);

  // ========================================
  // Price Range
  // ========================================

  readonly minPrice = signal<number | null>(null);
  readonly maxPrice = signal<number | null>(null);

  readonly priceError = computed(() => {

    const min = this.minPrice();
    const max = this.maxPrice();

    if (
      (min !== null && (!Number.isFinite(min) || min < 0)) ||
      (max !== null && (!Number.isFinite(max) || max < 0))
    ) {
      return 'Please enter a valid non-negative price.';
    }

    if (
      min !== null &&
      max !== null &&
      min > max
    ) {
      return 'Minimum price cannot exceed maximum price.';
    }

    return null;

  });

  // ========================================
  // Expanded Filter Sections
  // ========================================

  readonly expandedFilters = signal<Record<FilterSection, boolean>>({
    price: true,
    brands: false,
    materials: false,
    colors: false
  });

  // ========================================
  // Mobile Filters
  // ========================================

  readonly isMobileFiltersOpen = signal(false);

  private previousBodyOverflow = '';

  private readonly mobileBreakpoint = 900;

  // ========================================
  // Computed Filter State
  // ========================================

  readonly activeFilterCount = computed(() => {

    let count = 0;

    if (this.selectedCategoryId() !== null) count++;
    if (this.selectedBrandId() !== null) count++;
    if (this.selectedMaterialId() !== null) count++;
    if (this.selectedColorId() !== null) count++;

    if (
      this.minPrice() !== null ||
      this.maxPrice() !== null
    ) {
      count++;
    }

    return count;

  });

  readonly hasActiveFilters = computed(
    () => this.activeFilterCount() > 0
  );

  // ========================================
  // Unified Catalog Query State
  // ========================================

  readonly queryParams = computed<ProductQueryParams | null>(() => {

    if (this.priceError()) {
      return null;
    }

    return {

      pageNumber: this.currentPage(),
      pageSize: this.pageSize(),

      search: this.searchTerm().trim() || undefined,

      categoryId: this.selectedCategoryId() ?? undefined,
      brandId: this.selectedBrandId() ?? undefined,
      materialId: this.selectedMaterialId() ?? undefined,
      colorId: this.selectedColorId() ?? undefined,

      minPrice: this.minPrice() ?? undefined,
      maxPrice: this.maxPrice() ?? undefined,

      sortBy: this.selectedSort()

    };

  });

  // ========================================
  // Request State & Retry Mechanism
  // ========================================

  private readonly requestState = computed(() => ({

    params: this.queryParams(),
    retry: this.retryTrigger()

  }));

  private readonly queryParams$ = toObservable(
    this.requestState
  ).pipe(

    distinctUntilChanged(
      (previous, current) =>
        JSON.stringify(previous) === JSON.stringify(current)
    ),

    map(state => state.params)

  );

  // ========================================
  // URL Synchronization State
  // ========================================

  private replaceNextUrl = true;

  // ========================================
  // Lifecycle
  // ========================================

  ngOnInit(): void {

    this.initializeUrlState();

    this.loadCategories();
    this.loadFilters();

    this.initializeProductQuery();

    this.destroyRef.onDestroy(() => {
      this.closeMobileFilters();
    });

  }

  // ========================================
  // URL State Initialization
  // ========================================

  private initializeUrlState(): void {

    this.applyUrlParams(
      this.route.snapshot.queryParamMap
    );

    this.route.queryParamMap.pipe(
      takeUntilDestroyed(this.destroyRef)
    ).subscribe(params => {

      const navigation = this.router.getCurrentNavigation();

      const isInternalNavigation =
        navigation?.trigger === 'imperative' &&
        navigation.extras.state?.['catalogStateSync'] === true;

      if (isInternalNavigation) {
        return;
      }

      this.replaceNextUrl = true;

      this.applyUrlParams(params);

    });

  }

  // ========================================
  // URL Parameter Parsing
  // ========================================

  private parsePositiveInteger(
    value: string | null
  ): number | null {

    if (
      value === null ||
      !/^\d+$/.test(value)
    ) {
      return null;
    }

    const number = Number(value);

    return Number.isSafeInteger(number) &&
      number > 0 &&
      number <= 2147483647
        ? number
        : null;

  }

  private parsePrice(
    value: string | null
  ): number | null {

    if (
      value === null ||
      value.trim() === ''
    ) {
      return null;
    }

    const number = Number(value);

    return Number.isFinite(number) && number >= 0
      ? number
      : null;

  }

  private parseSort(
    value: string | null
  ): ProductSortOption {

    const option = this.sortOptions.find(
      option => option.value === value
    );

    return option?.value ?? 'newest';

  }

  // ========================================
  // Restore State From URL
  // ========================================

  private applyUrlParams(params: ParamMap): void {

    this.searchTerm.set(
      params.get('search') ?? ''
    );

    this.selectedCategoryId.set(
      this.parsePositiveInteger(
        params.get('categoryId')
      )
    );

    this.selectedBrandId.set(
      this.parsePositiveInteger(
        params.get('brandId')
      )
    );

    this.selectedMaterialId.set(
      this.parsePositiveInteger(
        params.get('materialId')
      )
    );

    this.selectedColorId.set(
      this.parsePositiveInteger(
        params.get('colorId')
      )
    );

    const min = this.parsePrice(
      params.get('minPrice')
    );

    const max = this.parsePrice(
      params.get('maxPrice')
    );

    if (
      min !== null &&
      max !== null &&
      min > max
    ) {

      this.minPrice.set(null);
      this.maxPrice.set(null);

    } else {

      this.minPrice.set(min);
      this.maxPrice.set(max);

    }

    this.selectedSort.set(
      this.parseSort(
        params.get('sortBy')
      )
    );

    this.currentPage.set(
      this.parsePositiveInteger(
        params.get('page')
      ) ?? 1
    );

    this.expandSelectedCategory();
    this.expandSelectedFilters();

  }

  // ========================================
  // Build URL Parameters
  // ========================================

  private buildUrlParams(
    query: ProductQueryParams
  ): Params {

    return {

      search: query.search || null,

      categoryId: query.categoryId ?? null,
      brandId: query.brandId ?? null,
      materialId: query.materialId ?? null,
      colorId: query.colorId ?? null,

      minPrice: query.minPrice ?? null,
      maxPrice: query.maxPrice ?? null,

      sortBy:
        query.sortBy && query.sortBy !== 'newest'
          ? query.sortBy
          : null,

      page:
        query.pageNumber && query.pageNumber > 1
          ? query.pageNumber
          : null

    };

  }

  // ========================================
  // Synchronize State To URL
  // ========================================

  private synchronizeUrl(
    query: ProductQueryParams
  ): void {

    const queryParams = this.buildUrlParams(query);

    const urlTree = this.router.createUrlTree([], {
      relativeTo: this.route,
      queryParams
    });

    const targetUrl = this.router.serializeUrl(urlTree);

    const replaceUrl = this.replaceNextUrl;

    this.replaceNextUrl = false;

    if (targetUrl === this.router.url) {
      return;
    }

    void this.router.navigateByUrl(urlTree, {

      replaceUrl,

      state: {
        catalogStateSync: true
      }

    }).catch(error => {

      console.error(
        'Unable to synchronize catalog URL.',
        error
      );

    });

  }

  // ========================================
  // Expand Selected Category
  // ========================================

  private expandSelectedCategory(): void {

    const selectedId = this.selectedCategoryId();

    if (selectedId === null) {
      return;
    }

    const findPath = (
      categories: CategoryTree[],
      parents: number[] = []
    ): number[] | null => {

      for (const category of categories) {

        if (category.id === selectedId) {
          return parents;
        }

        const path = findPath(
          category.children,
          [...parents, category.id]
        );

        if (path !== null) {
          return path;
        }

      }

      return null;

    };

    const path = findPath(this.categories());

    if (path !== null) {

      this.isCategoriesExpanded.set(true);

      this.expandedCategoryIds.update(ids =>
        Array.from(
          new Set([...ids, ...path])
        )
      );

    }

  }

  // ========================================
  // Expand Selected Filters
  // ========================================

  private expandSelectedFilters(): void {

    this.expandedFilters.update(filters => ({

      price:
        filters.price ||
        this.minPrice() !== null ||
        this.maxPrice() !== null,

      brands:
        filters.brands ||
        this.selectedBrandId() !== null,

      materials:
        filters.materials ||
        this.selectedMaterialId() !== null,

      colors:
        filters.colors ||
        this.selectedColorId() !== null

    }));

  }

  // ========================================
  // Category API Integration
  // ========================================

  loadCategories(): void {

    this.isCategoriesLoading.set(true);
    this.categoriesError.set(null);

    this.categoryService.getTree().pipe(
      takeUntilDestroyed(this.destroyRef)
    ).subscribe({

      next: (categories) => {

        this.categories.set(
          categories.filter(category => category.isActive)
        );

        this.expandSelectedCategory();

        this.isCategoriesLoading.set(false);

      },

      error: () => {

        this.categoriesError.set(
          'Unable to load categories. Please try again.'
        );

        this.isCategoriesLoading.set(false);

      }

    });

  }

  // ========================================
  // Filter API Integration
  // ========================================

  loadFilters(): void {

    this.isFiltersLoading.set(true);
    this.filtersError.set(null);

    forkJoin({
      brands: this.brandService.getAll(),
      materials: this.materialService.getAll(),
      colors: this.colorService.getAll()
    }).pipe(
      takeUntilDestroyed(this.destroyRef)
    ).subscribe({

      next: ({ brands, materials, colors }) => {

        this.brands.set(
          brands.filter(brand => brand.isActive)
        );

        this.materials.set(
          materials.filter(material => material.isActive)
        );

        this.colors.set(
          colors.filter(color => color.isActive)
        );

        this.isFiltersLoading.set(false);

      },

      error: () => {

        this.filtersError.set(
          'Unable to load filters. Please try again.'
        );

        this.isFiltersLoading.set(false);

      }

    });

  }

  // ========================================
  // Product Query API Integration
  // ========================================

  private initializeProductQuery(): void {

    this.queryParams$.pipe(

      tap(params => {

        this.isProductsLoading.set(params !== null);
        this.productsError.set(null);

      }),

      switchMap(params => {

        if (params === null) {

          return of({
            invalid: true,
            result: null
          });

        }

        return timer(400).pipe(

          tap(() => {

            this.synchronizeUrl(params);

          }),

          switchMap(() =>
            this.productService.getProducts(params)
          ),

          map(result => ({
            invalid: false,
            result
          })),

          catchError(() => {

            this.productsError.set(
              'Unable to load products. Please try again.'
            );

            return of({
              invalid: false,
              result: null
            });

          })

        );

      }),

      takeUntilDestroyed(this.destroyRef)

    ).subscribe(({ invalid, result }) => {

      if (invalid) {

        this.products.set([]);
        this.totalProducts.set(0);
        this.totalPages.set(0);
        this.isProductsLoading.set(false);

        return;

      }

      if (result) {

        const lastPage = Math.max(
          1,
          result.totalPages
        );

        if (this.currentPage() > lastPage) {

          this.replaceNextUrl = true;

          this.currentPage.set(lastPage);

          return;

        }

        this.products.set(result.items);
        this.totalProducts.set(result.totalCount);
        this.totalPages.set(result.totalPages);

      } else {

        this.products.set([]);
        this.totalProducts.set(0);
        this.totalPages.set(0);

      }

      this.isProductsLoading.set(false);

    });

  }

  // ========================================
  // Category Interactions
  // ========================================

  toggleCategoriesSection(): void {

    this.isCategoriesExpanded.update(
      value => !value
    );

  }

  toggleCategory(categoryId: number): void {

    this.expandedCategoryIds.update(ids =>
      ids.includes(categoryId)
        ? ids.filter(id => id !== categoryId)
        : [...ids, categoryId]
    );

  }

  isCategoryExpanded(categoryId: number): boolean {

    return this.expandedCategoryIds().includes(categoryId);

  }

  selectCategory(categoryId: number | null): void {

    if (this.selectedCategoryId() === categoryId) {
      return;
    }

    this.selectedCategoryId.set(categoryId);
    this.currentPage.set(1);

  }

  // ========================================
  // Filter Section Interactions
  // ========================================

  toggleFilterSection(section: FilterSection): void {

    this.expandedFilters.update(filters => ({
      ...filters,
      [section]: !filters[section]
    }));

  }

  isFilterExpanded(section: FilterSection): boolean {

    return this.expandedFilters()[section];

  }

  // ========================================
  // Brand Selection
  // ========================================

  selectBrand(brandId: number): void {

    this.selectedBrandId.update(current =>
      current === brandId ? null : brandId
    );

    this.currentPage.set(1);

  }

  // ========================================
  // Material Selection
  // ========================================

  selectMaterial(materialId: number): void {

    this.selectedMaterialId.update(current =>
      current === materialId ? null : materialId
    );

    this.currentPage.set(1);

  }

  // ========================================
  // Color Selection
  // ========================================

  selectColor(colorId: number): void {

    this.selectedColorId.update(current =>
      current === colorId ? null : colorId
    );

    this.currentPage.set(1);

  }

  // ========================================
  // Price Interactions
  // ========================================

  setMinPrice(value: string): void {

    this.minPrice.set(
      value.trim() === '' ? null : Number(value)
    );

    this.currentPage.set(1);

  }

  setMaxPrice(value: string): void {

    this.maxPrice.set(
      value.trim() === '' ? null : Number(value)
    );

    this.currentPage.set(1);

  }

  // ========================================
  // Search Interactions
  // ========================================

  setSearchTerm(value: string): void {

    if (this.searchTerm() === value) {
      return;
    }

    this.searchTerm.set(value);
    this.currentPage.set(1);

  }

  clearSearch(): void {

    this.setSearchTerm('');

  }

  // ========================================
  // Sorting Interactions
  // ========================================

  setSortOption(value: string): void {

    const option = this.sortOptions.find(
      option => option.value === value
    );

    if (
      option &&
      this.selectedSort() !== option.value
    ) {

      this.selectedSort.set(option.value);
      this.currentPage.set(1);

    }

  }

  // ========================================
  // Pagination Interactions
  // ========================================

  goToPage(page: number): void {

    if (
      this.isProductsLoading() ||
      !Number.isInteger(page) ||
      page < 1 ||
      page > this.totalPages() ||
      page === this.currentPage()
    ) {
      return;
    }

    this.currentPage.set(page);

  }

  goToPreviousPage(): void {

    if (this.hasPreviousPage()) {
      this.goToPage(this.currentPage() - 1);
    }

  }

  goToNextPage(): void {

    if (this.hasNextPage()) {
      this.goToPage(this.currentPage() + 1);
    }

  }

  // ========================================
  // Mobile Filter Interactions
  // ========================================

  openMobileFilters(): void {

    if (
      this.isMobileFiltersOpen() ||
      window.innerWidth > this.mobileBreakpoint
    ) {
      return;
    }

    this.previousBodyOverflow =
      document.body.style.overflow;

    this.isMobileFiltersOpen.set(true);

    document.body.style.overflow = 'hidden';

  }

  closeMobileFilters(): void {

    if (!this.isMobileFiltersOpen()) {
      return;
    }

    this.isMobileFiltersOpen.set(false);

    document.body.style.overflow =
      this.previousBodyOverflow;

  }

  @HostListener('document:keydown.escape')
  onEscapeKey(): void {

    if (this.isMobileFiltersOpen()) {
      this.closeMobileFilters();
    }

  }

  @HostListener('window:resize')
  onWindowResize(): void {

    if (
      window.innerWidth > this.mobileBreakpoint &&
      this.isMobileFiltersOpen()
    ) {
      this.closeMobileFilters();
    }

  }

  // ========================================
  // Clear Filters
  // ========================================

  clearFilters(): void {

    this.selectedCategoryId.set(null);
    this.selectedBrandId.set(null);
    this.selectedMaterialId.set(null);
    this.selectedColorId.set(null);

    this.minPrice.set(null);
    this.maxPrice.set(null);

    this.currentPage.set(1);

  }

  // ========================================
  // Catalog State Interactions
  // ========================================

  retryProducts(): void {

    this.retryTrigger.update(
      value => value + 1
    );

  }

  resetCatalog(): void {

    this.searchTerm.set('');

    this.clearFilters();

    this.selectedSort.set('newest');
    this.currentPage.set(1);

    this.retryTrigger.update(
      value => value + 1
    );

  }

}