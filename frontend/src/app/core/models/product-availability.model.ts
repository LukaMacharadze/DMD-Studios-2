export interface ProductAvailability {
  productId: number;
  availableQuantity: number;
  isInStock: boolean;
  isLowStock: boolean;
  isOutOfStock: boolean;
}