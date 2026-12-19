export interface Product {
  id: number;
  code: string;
  name: string;
  countryId: number;
  countryName: string;
}

export interface CreateProduct {
  code: string;
  name: string;
  countryId: number;
}

export interface UpdateProduct {
  code: string;
  name: string;
  countryId: number;
}
