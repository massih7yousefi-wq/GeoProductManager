export interface Country {
  id: number;
  code: string;
  name: string;
  continentId: number;
  continentName: string;
  productCount: number;
}

export interface CreateCountry {
  code: string;
  name: string;
  continentId: number;
}

export interface UpdateCountry {
  code: string;
  name: string;
  continentId: number;
}
