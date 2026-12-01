export type OrderStatus =
  | 'Pending'
  | 'Paid'
  | 'Processing'
  | 'Shipped'
  | 'Delivered'
  | 'Cancelled';

export interface CreateOrderRequest {
  deliveryMethodId: number;

  recipientName: string;
  recipientPhone: string;

  shippingCity: string;
  shippingAddress: string;

  customerNote: string | null;
}

export interface OrderItem {
  id: number;
  productId: number;

  productName: string;
  productSku: string;

  unitPrice: number;
  quantity: number;

  discountAmount: number;
  totalPrice: number;
}

export interface OrderStatusHistory {
  id: number;
  orderId: number;

  changedByUserId: string | null;
  changedByUserName: string | null;

  previousStatus: OrderStatus | null;
  newStatus: OrderStatus;

  comment: string | null;

  createdAt: string;
}

export interface Order {
  id: number;
  orderNumber: string;

  userId: string;
  customerName: string;
  customerEmail: string;

  deliveryMethodId: number;
  deliveryMethodName: string;

  status: OrderStatus;

  recipientName: string;
  recipientPhone: string;

  shippingCity: string;
  shippingAddress: string;

  subtotal: number;
  discountAmount: number;
  deliveryFee: number;
  taxAmount: number;
  totalAmount: number;

  customerNote: string | null;

  createdAt: string;
  updatedAt: string | null;

  items: OrderItem[];
  statusHistory: OrderStatusHistory[];

  totalItems: number;
  totalQuantity: number;
}

export interface OrderQueryParams {
  pageNumber?: number;
  pageSize?: number;

  search?: string;
  status?: OrderStatus;

  userId?: string;
  deliveryMethodId?: number;

  fromDate?: string;
  toDate?: string;

  minTotalAmount?: number;
  maxTotalAmount?: number;

  sortBy?: string;
}

export interface UpdateOrderStatusRequest {
  status: OrderStatus;
  comment: string | null;
}