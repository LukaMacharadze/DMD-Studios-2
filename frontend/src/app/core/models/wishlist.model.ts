export interface WishlistItem {
  id: number;

  productId: number;
  productName: string;
  productSlug: string;
  productSku: string;

  imageUrl: string | null;

  price: number;

  isActive: boolean;

  addedAt: string;
}

export interface Wishlist {
  totalItems: number;

  items: WishlistItem[];
}