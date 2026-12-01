export interface DeliveryMethod {
  id: number;
  name: string;
  description: string | null;
  price: number;
  estimatedMinDays: number;
  estimatedMaxDays: number;
  isActive: boolean;
  createdAt: string;
  updatedAt: string | null;
}

export interface DeliveryMethodRequest {
  name: string;
  description: string | null;
  price: number;
  estimatedMinDays: number;
  estimatedMaxDays: number;
  isActive: boolean;
}