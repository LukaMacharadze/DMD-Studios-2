export enum PaymentMethod {
  CashOnDelivery = 1,
  BankTransfer = 2,
  TestOnlinePayment = 3
}

export type PaymentMethodName =
  | 'CashOnDelivery'
  | 'BankTransfer'
  | 'TestOnlinePayment';

export type PaymentStatus =
  | 'Pending'
  | 'Completed'
  | 'Failed'
  | 'Cancelled'
  | 'Refunded';

export interface CreatePaymentRequest {
  orderId: number;
  paymentMethod: PaymentMethodName;
}

export interface Payment {
  id: number;
  orderId: number;
  orderNumber: string;

  paymentMethod: PaymentMethodName;
  status: PaymentStatus;

  amount: number;
  currency: string;

  transactionId: string | null;

  createdAt: string;
  paidAt: string | null;
  updatedAt: string | null;
}