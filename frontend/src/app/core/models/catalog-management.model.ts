export type CatalogEntity =
  | 'categories'
  | 'brands'
  | 'colors'
  | 'materials';

export interface CatalogItem {
  id: number;
  name: string;
  isActive: boolean;

  slug?: string;
  description?: string | null;

  imageUrl?: string | null;
  logoUrl?: string | null;

  parentId?: number | null;
  parentName?: string | null;

  hexCode?: string;
  createdAt?: string;
}

export interface CategoryRequest {
  name: string;
  slug: string;
  description: string | null;
  imageUrl: string | null;
  parentId: number | null;
  isActive: boolean;
}

export interface BrandRequest {
  name: string;
  slug: string;
  description: string | null;
  logoUrl: string | null;
  isActive: boolean;
}

export interface ColorRequest {
  name: string;
  hexCode: string;
  isActive: boolean;
}

export interface MaterialRequest {
  name: string;
  description: string | null;
  isActive: boolean;
}

export type CatalogRequest =
  | CategoryRequest
  | BrandRequest
  | ColorRequest
  | MaterialRequest;

export interface CatalogForm {
  name: string;
  slug: string;
  description: string;
  imageUrl: string;
  logoUrl: string;
  parentId: number | null;
  hexCode: string;
  isActive: boolean;
}