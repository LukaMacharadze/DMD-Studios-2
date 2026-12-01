export interface Category {
  id: number;
  name: string;
  slug: string;
  description: string | null;
  imageUrl: string | null;
  parentId: number | null;
  parentName: string | null;
  isActive: boolean;
  createdAt: string;
}

export interface CategoryTree {
  id: number;
  name: string;
  slug: string;
  imageUrl: string | null;
  parentId: number | null;
  isActive: boolean;
  children: CategoryTree[];
}