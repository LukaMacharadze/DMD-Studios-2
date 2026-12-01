export interface Promotion {
  id: number;
  name: string;
  description: string | null;
  discountPercentage: number;
  startDate: string;
  endDate: string;
  bannerUrl: string | null;
  isActive: boolean;
  isCurrentlyActive: boolean;
  totalProducts: number;
  createdAt: string;
  updatedAt: string | null;
}

// ========================================
// Promotion Product
// ========================================

export interface PromotionProduct {
  id: number;
  promotionId: number;
  productId: number;
  productName: string;
  productSlug: string;
  productSku: string;
  imageUrl: string | null;
  originalPrice: number;
  discountPercentage: number;
  discountAmount: number;
  discountedPrice: number;
  isProductActive: boolean;
  addedAt: string;
}

// ========================================
// Product Discount
// ========================================

export interface ProductDiscount {
  productId: number;
  promotionId: number | null;
  promotionName: string | null;
  originalPrice: number;
  discountPercentage: number;
  discountAmount: number;
  finalPrice: number;
  hasDiscount: boolean;
}

// ========================================
// Query Params
// ========================================

export interface PromotionQueryParams {
  pageNumber?: number;
  pageSize?: number;
  search?: string;
  isActive?: boolean;
  isCurrentlyActive?: boolean;
  productId?: number;
  minDiscountPercentage?: number;
  maxDiscountPercentage?: number;
  fromDate?: string;
  toDate?: string;
  sortBy?: string;
}

// ========================================
// Create / Update Promotion
// ========================================

export interface PromotionRequest {
  name: string;
  description: string | null;
  discountPercentage: number;
  startDate: string;
  endDate: string;
  bannerUrl: string | null;
  isActive: boolean;
}

// ========================================
// Add Promotion Product
// ========================================

export interface AddPromotionProductRequest {
  productId: number;
}