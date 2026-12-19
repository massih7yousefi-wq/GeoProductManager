export interface Continent {
  id: number;
  code: string;
  name: string;
  countryCount: number;
}

export interface CreateContinent {
  code: string;
  name: string;
}

export interface UpdateContinent {
  code: string;
  name: string;
}
