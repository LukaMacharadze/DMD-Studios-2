export interface ProductImage {
  id: number;
  productId: number;
  imageUrl: string;
  altText: string | null;
  isPrimary: boolean;
  sortOrder: number;
}

export interface ProductSpecification {
  id: number;
  productId: number;
  name: string;
  value: string;
  unit: string | null;
  sortOrder: number;
}

export interface Product {
  id: number;
  name: string;
  slug: string;
  sku: string;
  description: string;

  price: number;

  categoryId: number;
  categoryName: string;

  brandId: number | null;
  brandName: string | null;

  materialId: number | null;
  materialName: string | null;

  colorId: number | null;
  colorName: string | null;
  hexCode: string | null;

  isActive: boolean;
  isFeatured: boolean;

  createdAt: string;
  updatedAt: string | null;

  promotionId: number | null;
  promotionName: string | null;

  discountPercentage: number;
  discountAmount: number;
  finalPrice: number;
  hasDiscount: boolean;

  primaryImageUrl: string | null;

  images: ProductImage[];
  specifications: ProductSpecification[];
}

export interface ProductQueryParams {
  pageNumber?: number;
  pageSize?: number;

  search?: string;

  categoryId?: number;
  brandId?: number;
  materialId?: number;
  colorId?: number;

  minPrice?: number;
  maxPrice?: number;

  isFeatured?: boolean;

  sortBy?:
    | 'newest'
    | 'oldest'
    | 'price_asc'
    | 'price_desc'
    | 'name_asc'
    | 'name_desc';
}

// ========================================
// Admin Product Requests
// ========================================

export interface ProductRequest {
  name: string;
  slug: string;
  sku: string;
  description: string;

  price: number;

  categoryId: number;
  brandId: number | null;
  materialId: number | null;
  colorId: number | null;

  isActive: boolean;
  isFeatured: boolean;
}

// ========================================
// Product Image Requests
// ========================================

export interface UploadProductImageRequest {
  file: File;
  altText: string | null;
  isPrimary: boolean;
  sortOrder: number;
}

export interface UpdateProductImageRequest {
  altText: string | null;
  isPrimary: boolean;
  sortOrder: number;
}

// ========================================
// Product Specification Requests
// ========================================

export interface ProductSpecificationRequest {
  name: string;
  value: string;
  unit: string | null;
  sortOrder: number;
}