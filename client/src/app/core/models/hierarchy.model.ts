export interface HierarchyProduct {
  id: number;
  code: string;
  name: string;
}

export interface HierarchyCountry {
  id: number;
  code: string;
  name: string;
  products: HierarchyProduct[];
}

export interface Hierarchy {
  id: number;
  code: string;
  name: string;
  countries: HierarchyCountry[];
}
