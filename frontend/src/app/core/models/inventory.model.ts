export interface Inventory {
  id: number;
  productId: number;
  productName: string;
  productSku: string;
  quantity: number;
  minimumStock: number;
  isLowStock: boolean;
  isOutOfStock: boolean;
  updatedAt: string;
}

export interface InventoryQueryParams {
  pageNumber?: number;
  pageSize?: number;
  search?: string;
  isLowStock?: boolean;
  isOutOfStock?: boolean;
  sortBy?: string;
}

// ========================================
// Inventory Movements
// ========================================

export type InventoryMovementType =
  | 'StockIn'
  | 'StockOut'
  | 'Adjustment'
  | 'Return';

export interface InventoryMovement {
  id: number;
  inventoryId: number;
  productId: number;
  productName: string;
  userId: string | null;
  userName: string | null;
  orderId: number | null;
  movementType: InventoryMovementType;
  quantity: number;
  previousQuantity: number;
  newQuantity: number;
  reason: string | null;
  createdAt: string;
}

export interface InventoryMovementQueryParams {
  pageNumber?: number;
  pageSize?: number;
  productId?: number;
  userId?: string;
  orderId?: number;
  movementType?: InventoryMovementType;
  fromDate?: string;
  toDate?: string;
  sortBy?: string;
}

// ========================================
// Inventory Requests
// ========================================

export interface StockInRequest {
  quantity: number;
  reason: string | null;
}

export interface StockOutRequest {
  quantity: number;
  reason: string | null;
}

export interface StockAdjustmentRequest {
  newQuantity: number;
  reason: string;
}

export interface UpdateMinimumStockRequest {
  minimumStock: number;
}

export type InventoryOperation =
  | 'stock-in'
  | 'stock-out'
  | 'adjustment'
  | 'minimum-stock';