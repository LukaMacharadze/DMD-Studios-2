export interface Review {
  id: number;
  productId: number;
  productName: string;
  userId: string;
  userName: string;
  rating: number;
  comment: string | null;
  isApproved: boolean;
  createdAt: string;
  updatedAt: string | null;
}

// ========================================
// Public Review
// ========================================

export interface PublicReview {
  id: number;
  productId: number;
  authorName: string;
  rating: number;
  comment: string | null;
  createdAt: string;
  updatedAt: string | null;
}

// ========================================
// Review Summary
// ========================================

export interface ReviewSummary {
  productId: number;
  averageRating: number;
  totalReviews: number;
  fiveStarCount: number;
  fourStarCount: number;
  threeStarCount: number;
  twoStarCount: number;
  oneStarCount: number;
}

// ========================================
// Review Query Params
// ========================================

export interface ReviewQueryParams {
  pageNumber?: number;
  pageSize?: number;

  search?: string;

  productId?: number;
  userId?: string;

  rating?: number;
  isApproved?: boolean;

  fromDate?: string;
  toDate?: string;

  sortBy?: string;
}

// ========================================
// Customer Review Requests
// ========================================

export interface CreateReviewRequest {
  productId: number;
  rating: number;
  comment: string | null;
}

export interface UpdateReviewRequest {
  rating: number;
  comment: string | null;
}

// ========================================
// Admin Review Requests
// ========================================

export interface UpdateReviewApprovalRequest {
  isApproved: boolean;
}