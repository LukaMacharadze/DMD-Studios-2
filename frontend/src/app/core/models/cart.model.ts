export interface CartItem {
  id: number;
  productId: number;
  productName: string;
  productSlug: string;
  productSku: string;
  imageUrl: string | null;

  unitPrice: number;
  quantity: number;
  availableStock: number;

  isProductActive: boolean;
  isAvailable: boolean;

  addedAt: string;

  promotionId: number | null;
  promotionName: string | null;

  discountPercentage: number;
  unitDiscountAmount: number;
  finalUnitPrice: number;
  totalDiscountAmount: number;

  hasDiscount: boolean;
  totalPrice: number;
}

export interface Cart {
  id: number;
  userId: string;

  items: CartItem[];

  totalItems: number;
  totalQuantity: number;

  subtotal: number;
  discountAmount: number;
  totalAmount: number;

  hasUnavailableItems: boolean;

  createdAt: string;
  updatedAt: string | null;
}

export interface AddCartItemRequest {
  productId: number;
  quantity: number;
}

export interface UpdateCartItemRequest {
  quantity: number;
}