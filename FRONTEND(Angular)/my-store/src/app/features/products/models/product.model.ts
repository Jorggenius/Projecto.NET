export interface ProductRead {
  id: number;
  name: string;
  description?: string | null;
  price: number;
  stock: number;
  active: boolean;
}

export interface ProductCreate {
  name: string;
  description?: string | null;
  price: number;
  stock: number;
}

export interface ProductUpdate extends ProductCreate {
  active: boolean;
}

export interface PagedResponse<T> {
  page: number;
  size: number;
  total: number;
  totalPages: number;
  items: T[];
}
