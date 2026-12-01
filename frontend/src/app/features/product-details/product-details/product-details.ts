import {
  Component,
  DestroyRef,
  computed,
  inject,
  OnInit,
  signal
} from '@angular/core';

import {
  ActivatedRoute,
  Router,
  RouterLink
} from '@angular/router';

import { Title } from '@angular/platform-browser';
import { DecimalPipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';

import {
  catchError,
  distinctUntilChanged,
  map,
  of,
  switchMap,
  tap,
  finalize
} from 'rxjs';

import {
  takeUntilDestroyed
} from '@angular/core/rxjs-interop';

import {
  LucideAngularModule,
  ChevronRight,
  ChevronLeft,
  ChevronDown,
  ArrowLeft,
  ArrowRight,
  ArrowUpRight,
  Heart,
  ShoppingBag,
  Minus,
  Plus,
  Truck,
  ShieldCheck,
  Package,
  RefreshCw,
  SearchX,
  ImageOff,
  CheckCircle,
  AlertCircle,
  XCircle
} from 'lucide-angular';

import { DeliveryMethodService } from '../../../core/services/delivery-method.service';
import { DeliveryMethod } from '../../../core/models/delivery-method.model';
import { ProductService } from '../../../core/services/product.service';
import { Product } from '../../../core/models/product.model';
import { ProductAvailability } from '../../../core/models/product-availability.model';
import { AuthService } from '../../../core/services/auth.service';
import { CartStateService } from '../../../core/services/cart-state.service';
import { WishlistStateService } from '../../../core/services/wishlist-state.service';

import { environment } from '../../../../environments/environment';

import { RelatedProducts } from '../components/related-products/related-products';
import { ProductReviews } from '../components/product-reviews/product-reviews';

// ========================================
// Gallery Image Model
// ========================================

interface GalleryImage {
  id: number;
  url: string;
  altText: string;
  isPrimary: boolean;
  sortOrder: number;
}

@Component({
  selector: 'app-product-details',
  imports: [
    RouterLink,
    DecimalPipe,
    LucideAngularModule,
    RelatedProducts,
    ProductReviews
  ],
  templateUrl: './product-details.html',
  styleUrl: './product-details.scss'
})
export class ProductDetails implements OnInit {

  // ========================================
  // Services
  // ========================================

  private readonly route = inject(ActivatedRoute);
  private readonly productService = inject(ProductService);
  private readonly deliveryMethodService = inject(DeliveryMethodService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly titleService = inject(Title);

  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private readonly cartState = inject(CartStateService);
  private readonly wishlistState = inject(WishlistStateService);

  // ========================================
  // Icons
  // ========================================

  readonly ChevronRightIcon = ChevronRight;
  readonly ChevronLeftIcon = ChevronLeft;
  readonly ChevronDownIcon = ChevronDown;

  readonly ArrowLeftIcon = ArrowLeft;
  readonly ArrowRightIcon = ArrowRight;
  readonly ArrowUpRightIcon = ArrowUpRight;

  readonly HeartIcon = Heart;
  readonly ShoppingBagIcon = ShoppingBag;

  readonly MinusIcon = Minus;
  readonly PlusIcon = Plus;

  readonly TruckIcon = Truck;
  readonly ShieldCheckIcon = ShieldCheck;
  readonly PackageIcon = Package;

  readonly RefreshIcon = RefreshCw;
  readonly SearchXIcon = SearchX;
  readonly ImageOffIcon = ImageOff;

  readonly CheckCircleIcon = CheckCircle;
  readonly AlertCircleIcon = AlertCircle;
  readonly XCircleIcon = XCircle;

  // ========================================
  // Product State
  // ========================================

  readonly product = signal<Product | null>(null);

  readonly isLoading = signal(true);

  readonly errorMessage = signal<string | null>(null);

  readonly isNotFound = signal(false);

  // ========================================
  // Availability State
  // ========================================

  readonly availability =
    signal<ProductAvailability | null>(null);

  readonly isAvailabilityLoading = signal(false);

  readonly availabilityError = signal<string | null>(null);

  readonly availableQuantity = computed(
    () => this.availability()?.availableQuantity ?? 0
  );

  readonly isInStock = computed(
    () => this.availability()?.isInStock ?? false
  );

  readonly isLowStock = computed(
    () => this.availability()?.isLowStock ?? false
  );

  readonly isOutOfStock = computed(
    () => this.availability()?.isOutOfStock ?? false
  );

  readonly availabilityStatus = computed(() => {

    if (this.isAvailabilityLoading()) {
      return 'loading';
    }

    if (this.availabilityError()) {
      return 'error';
    }

    if (!this.availability()) {
      return 'unknown';
    }

    if (this.isOutOfStock()) {
      return 'out-of-stock';
    }

    if (this.isLowStock()) {
      return 'low-stock';
    }

    if (this.isInStock()) {
      return 'in-stock';
    }

    return 'unknown';

  });

  readonly availabilityTitle = computed(() => {

    switch (this.availabilityStatus()) {

      case 'loading':
        return 'Checking availability...';

      case 'error':
        return 'Availability unavailable';

      case 'in-stock':
        return 'In stock';

      case 'low-stock':
        return 'Low stock';

      case 'out-of-stock':
        return 'Out of stock';

      default:
        return 'Availability information pending';

    }

  });

  readonly availabilityDescription = computed(() => {

    switch (this.availabilityStatus()) {

      case 'loading':
        return 'Checking current stock levels';

      case 'error':
        return 'Unable to check availability.';

      case 'in-stock':
        return 'Available for delivery';

      case 'low-stock':
        return `Only ${this.availableQuantity()} ${
          this.availableQuantity() === 1 ? 'item' : 'items'
        } left`;

      case 'out-of-stock':
        return 'Currently unavailable';

      default:
        return '';

    }

  });

  // ========================================
  // Delivery State
  // ========================================

  readonly deliveryMethods = signal<DeliveryMethod[]>([]);

  readonly isDeliveryLoading = signal(false);

  readonly deliveryError = signal<string | null>(null);

  readonly hasDeliveryMethods = computed(
    () => this.deliveryMethods().length > 0
  );

  // ========================================
  // Quantity State
  // ========================================

  readonly quantity = signal(1);

  readonly canPurchase = computed(() =>

    this.product() !== null &&
    this.availability() !== null &&
    !this.isLoading() &&
    !this.isAvailabilityLoading() &&
    !this.availabilityError() &&
    this.isInStock() &&
    !this.isOutOfStock() &&
    this.quantity() >= 1 &&
    this.quantity() <= this.availableQuantity()

  );

  readonly canDecreaseQuantity = computed(
    () => this.canPurchase() && this.quantity() > 1
  );

  readonly canIncreaseQuantity = computed(
    () =>
      this.canPurchase() &&
      this.quantity() < this.availableQuantity()
  );

  // ========================================
  // Shopping Cart State
  // ========================================

  readonly isAddingToCart = signal(false);

  readonly cartSuccessMessage = signal<string | null>(null);

  readonly cartErrorMessage = signal<string | null>(null);

  readonly isCartBusy = computed(
    () =>
      this.cartState.isLoading() ||
      this.cartState.isUpdating()
  );

  // ========================================
  // Wishlist State
  // ========================================

  readonly wishlistErrorMessage = signal<string | null>(null);

  readonly isWishlisted = computed(() => {
    const product = this.product();
    return product ? this.wishlistState.isInWishlist(product.id) : false;
  });

  readonly isWishlistBusy = computed(() =>
    this.authService.isCustomer() &&
    (this.wishlistState.isLoading() || this.wishlistState.isUpdating())
  );

  // ========================================
  // Fallback Image
  // ========================================

  readonly fallbackImage =
    'data:image/svg+xml;charset=UTF-8,' +
    encodeURIComponent(`
      <svg xmlns="http://www.w3.org/2000/svg"
           width="1000"
           height="1000"
           viewBox="0 0 1000 1000">

        <rect width="1000"
              height="1000"
              fill="#eeece7"/>

        <g fill="none"
           stroke="#a68a64"
           stroke-width="3">

          <rect x="440"
                y="390"
                width="120"
                height="90"
                rx="4"/>

          <circle cx="470"
                  cy="415"
                  r="9"/>

          <path d="M440 465 L480 435 L510 460 L535 430 L560 455"/>

        </g>

        <text x="500"
              y="540"
              text-anchor="middle"
              font-family="Georgia, serif"
              font-size="30"
              fill="#1c1c1c">
          DMD. STUDIOS
        </text>

        <text x="500"
              y="580"
              text-anchor="middle"
              font-family="Arial, sans-serif"
              font-size="16"
              letter-spacing="3"
              fill="#737373">
          IMAGE COMING SOON
        </text>

      </svg>
    `);

  // ========================================
  // Gallery State
  // ========================================

  readonly selectedImageIndex = signal(0);

  readonly failedImageUrls = signal<string[]>([]);

  // ========================================
  // Gallery Images
  // ========================================

  readonly galleryImages = computed<GalleryImage[]>(() => {

    const product = this.product();

    if (!product) {
      return [];
    }

    const images: GalleryImage[] = product.images

      .filter(image => Boolean(image.imageUrl?.trim()))

      .map(image => ({
        id: image.id,

        url: this.resolveImageUrl(image.imageUrl),

        altText: image.altText?.trim() || product.name,

        isPrimary: image.isPrimary,

        sortOrder: image.sortOrder
      }))

      .sort((first, second) => {

        if (first.isPrimary !== second.isPrimary) {
          return first.isPrimary ? -1 : 1;
        }

        return first.sortOrder - second.sortOrder;

      });

    // Include the primary image if it is not
    // already present in the image collection.

    if (product.primaryImageUrl) {

      const primaryUrl = this.resolveImageUrl(
        product.primaryImageUrl
      );

      const primaryIndex = images.findIndex(
        image => image.url === primaryUrl
      );

      if (primaryIndex === -1) {

        images.unshift({
          id: -1,
          url: primaryUrl,
          altText: product.name,
          isPrimary: true,
          sortOrder: -1
        });

      } else {

        const [primaryImage] = images.splice(
          primaryIndex,
          1
        );

        images.unshift({
          ...primaryImage,
          isPrimary: true
        });

      }

    }

    // Remove duplicate image URLs.

    const uniqueImages = images.filter(
      (image, index, collection) =>
        collection.findIndex(
          item => item.url === image.url
        ) === index
    );

    return uniqueImages;

  });

  // ========================================
  // Computed Gallery State
  // ========================================

  readonly imageCount = computed(
    () => this.galleryImages().length
  );

  readonly hasMultipleImages = computed(
    () => this.imageCount() > 1
  );

  readonly hasProductImages = computed(
    () => this.imageCount() > 0
  );

  readonly selectedImage = computed<GalleryImage | null>(() => {

    const images = this.galleryImages();

    if (images.length === 0) {
      return null;
    }

    return images[this.selectedImageIndex()]
      ?? images[0];

  });

  readonly mainImage = computed(() => {

    const image = this.selectedImage();

    if (!image) {
      return this.fallbackImage;
    }

    if (this.failedImageUrls().includes(image.url)) {
      return this.fallbackImage;
    }

    return image.url;

  });

  readonly mainImageAlt = computed(
    () =>
      this.selectedImage()?.altText
      || this.product()?.name
      || 'Product image'
  );

  readonly currentImageNumber = computed(
    () =>
      this.hasProductImages()
        ? this.selectedImageIndex() + 1
        : 0
  );

  // ========================================
  // Lifecycle
  // ========================================

  ngOnInit(): void {

    this.loadProduct();

    this.loadDeliveryMethods();

  }

  // ========================================
  // Delivery API Integration
  // ========================================

  loadDeliveryMethods(): void {

    if (this.isDeliveryLoading()) {
      return;
    }

    this.isDeliveryLoading.set(true);
    this.deliveryError.set(null);
    this.deliveryMethods.set([]);

    this.deliveryMethodService.getAll().pipe(

      takeUntilDestroyed(this.destroyRef)

    ).subscribe({

      next: methods => {

        this.deliveryMethods.set(
          methods.filter(method => method.isActive)
            .sort(
              (first, second) =>
                first.price - second.price ||
                first.id - second.id
            )
        );

        this.isDeliveryLoading.set(false);

      },

      error: () => {

        this.deliveryError.set(
          'Unable to load delivery methods. Please try again.'
        );

        this.isDeliveryLoading.set(false);

      }

    });

  }

  formatDeliveryPrice(price: number): string {

    return price === 0
      ? 'Free'
      : `${new Intl.NumberFormat('en-US', {
          minimumFractionDigits: 2,
          maximumFractionDigits: 2
        }).format(price)} ₾`;

  }

  formatDeliveryEstimate(method: DeliveryMethod): string {

    const min = method.estimatedMinDays;
    const max = method.estimatedMaxDays;

    if (min === max) {

      return `${min} ${min === 1 ? 'day' : 'days'}`;

    }

    return `${min}–${max} days`;

  }

  // ========================================
  // Product API Integration
  // ========================================

  private loadProduct(): void {

    this.route.paramMap.pipe(

      map(params => params.get('slug')),

      distinctUntilChanged(),

      tap(() => {

        this.isLoading.set(true);
        this.errorMessage.set(null);
        this.isNotFound.set(false);
        this.product.set(null);

        this.resetGallery();
        this.resetAvailability();

        this.titleService.setTitle(
          'Product Details | DMD Studios'
        );

      }),

      switchMap(slug => {

        if (!slug) {

          this.isNotFound.set(true);
          this.isLoading.set(false);

          return of(null);

        }

        return this.productService.getBySlug(slug).pipe(

          catchError((error: HttpErrorResponse) => {

            if (error.status === 404) {

              this.isNotFound.set(true);

            } else {

              this.errorMessage.set(
                'Unable to load this product. Please try again.'
              );

            }

            return of(null);

          }),

          switchMap(product => {

            this.product.set(product);
            this.isLoading.set(false);

            if (!product) {
              return of(null);
            }

            this.titleService.setTitle(
              `${product.name} | DMD Studios`
            );

            this.isAvailabilityLoading.set(true);
            this.availabilityError.set(null);

            return this.productService
              .getAvailability(product.id)
              .pipe(

                catchError(() => {

                  this.availabilityError.set(
                    'Unable to check product availability.'
                  );

                  return of(null);

                })

              );

          })

        );

      }),

      takeUntilDestroyed(this.destroyRef)

    ).subscribe(availability => {

      this.availability.set(availability);
      this.isAvailabilityLoading.set(false);

      if (availability) {

        const maximum = Math.max(
          0,
          availability.availableQuantity
        );

        this.quantity.set(
          maximum > 0
            ? Math.min(this.quantity(), maximum)
            : 1
        );

      }

    });

  }

  // ========================================
  // Availability Reset
  // ========================================

  private resetAvailability(): void {

    this.availability.set(null);

    this.isAvailabilityLoading.set(false);

    this.availabilityError.set(null);

    this.quantity.set(1);

    this.cartSuccessMessage.set(null);

    this.cartErrorMessage.set(null);
    this.wishlistErrorMessage.set(null);

  }

  // ========================================
  // Quantity Interactions
  // ========================================

  decreaseQuantity(): void {

    if (!this.canDecreaseQuantity()) {
      return;
    }

    this.quantity.update(
      quantity => Math.max(1, quantity - 1)
    );

  }

  increaseQuantity(): void {

    if (!this.canIncreaseQuantity()) {
      return;
    }

    this.quantity.update(
      quantity => Math.min(
        quantity + 1,
        this.availableQuantity()
      )
    );

  }

  // ========================================
  // Shopping Cart Integration
  // ========================================

  addToCart(): void {

    const product = this.product();

    if (
      !product ||
      !this.canPurchase() ||
      this.isAddingToCart() ||
      this.isCartBusy()
    ) {
      return;
    }

    this.cartSuccessMessage.set(null);
    this.cartErrorMessage.set(null);

    // Redirect unauthenticated users to Login.

    if (!this.authService.getToken()) {

      this.router.navigate(['/login'], {
        queryParams: {
          returnUrl: this.router.url
        }
      });

      return;

    }

    // Only Customer accounts can access the cart.

    if (!this.authService.isCustomer()) {

      this.cartErrorMessage.set(
        'Only customer accounts can add products to the cart.'
      );

      return;

    }

    const quantity = this.quantity();

    this.isAddingToCart.set(true);

    this.cartState.addItem(
      product.id,
      quantity
    ).pipe(

      takeUntilDestroyed(this.destroyRef),

      finalize(() => {
        this.isAddingToCart.set(false);
      })

    ).subscribe({

      next: () => {

        if (this.product()?.id === product.id) {

          this.cartSuccessMessage.set(
            `${quantity} ${
              quantity === 1 ? 'item' : 'items'
            } added to your cart.`
          );

        }

      },

      error: () => {

        if (this.product()?.id === product.id) {

          this.cartErrorMessage.set(
            this.cartState.errorMessage() ??
            'Unable to add this product to your cart.'
          );

        }

      }

    });

  }

  // ========================================
  // Wishlist Integration
  // ========================================

  toggleWishlist(): void {
    const product = this.product();
    if (!product || this.isWishlistBusy()) return;

    this.wishlistErrorMessage.set(null);

    if (!this.authService.getToken()) {
      void this.router.navigate(['/login'], {
        queryParams: { returnUrl: this.router.url }
      });
      return;
    }

    if (!this.authService.isCustomer()) {
      this.wishlistErrorMessage.set('Wishlist is available for customer accounts only.');
      return;
    }

    const productId = product.id;

    if (!this.wishlistState.isLoaded()) {
      this.wishlistState.loadWishlist()
        .pipe(takeUntilDestroyed(this.destroyRef))
        .subscribe({
          next: () => {
            if (this.product()?.id === productId) this.updateWishlist(productId);
          },
          error: () => {
            if (this.product()?.id === productId) {
              this.wishlistErrorMessage.set(this.wishlistState.errorMessage() || 'Unable to load your wishlist.');
            }
          }
        });
      return;
    }

    this.updateWishlist(productId);
  }

  private updateWishlist(productId: number): void {
    this.wishlistState.toggleItem(productId).subscribe({
      next: () => {
        if (this.product()?.id === productId) this.wishlistErrorMessage.set(null);
      },
      error: () => {
        if (this.product()?.id === productId) {
          this.wishlistErrorMessage.set(this.wishlistState.errorMessage() || 'Unable to update your wishlist.');
        }
      }
    });
  }

  // ========================================
  // Image URL Resolution
  // ========================================

  private resolveImageUrl(imageUrl: string): string {

    try {

      const url = new URL(
        imageUrl,
        environment.baseUrl
      );

      if (
        url.protocol !== 'http:' &&
        url.protocol !== 'https:'
      ) {
        return this.fallbackImage;
      }

      return url.href;

    } catch {

      return this.fallbackImage;

    }

  }

  // ========================================
  // Thumbnail Image
  // ========================================

  getThumbnailImage(image: GalleryImage): string {

    return this.failedImageUrls().includes(image.url)
      ? this.fallbackImage
      : image.url;

  }

  // ========================================
  // Gallery Reset
  // ========================================

  private resetGallery(): void {

    this.selectedImageIndex.set(0);

    this.failedImageUrls.set([]);

  }

  // ========================================
  // Image Error Handling
  // ========================================

  handleImageError(event: Event): void {

    const image = event.target as HTMLImageElement;

    const failedUrl = image.src;

    if (failedUrl === this.fallbackImage) {
      return;
    }

    this.failedImageUrls.update(urls =>

      urls.includes(failedUrl)
        ? urls
        : [...urls, failedUrl]

    );

    image.src = this.fallbackImage;

  }

  // ========================================
  // Gallery Navigation
  // ========================================

  selectImage(index: number): void {

    if (
      !Number.isInteger(index) ||
      index < 0 ||
      index >= this.imageCount()
    ) {
      return;
    }

    this.selectedImageIndex.set(index);

  }

  previousImage(): void {

    const count = this.imageCount();

    if (count <= 1) {
      return;
    }

    this.selectedImageIndex.update(
      index => (index - 1 + count) % count
    );

  }

  nextImage(): void {

    const count = this.imageCount();

    if (count <= 1) {
      return;
    }

    this.selectedImageIndex.update(
      index => (index + 1) % count
    );

  }

  isImageSelected(index: number): boolean {

    return this.selectedImageIndex() === index;

  }

}