export interface LoginPayload {
  username: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  username: string;
  role: string;
  expiresAtUtc: string;
}

export interface GeoJsonFeatureCollection {
  type: "FeatureCollection";
  features: GeoJsonFeature[];
}

export interface GeoJsonFeature {
  type: "Feature";
  geometry: GeoJSON.Geometry;
  properties: {
    id: number;
    titull: string;
    pershkrim?: string;
    status: string;
    shkallaRrezikut: number;
    imageryUrl?: string;
    bashkia?: string;
    bashkiId: number;
    createdAt: string;
  };
}
