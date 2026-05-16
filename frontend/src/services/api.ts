import type { GeoJsonFeatureCollection, LoginPayload, LoginResponse } from "../types";

const API_BASE_URL = "http://localhost:5000/api";

export async function login(payload: LoginPayload): Promise<LoginResponse> {
  const response = await fetch(`${API_BASE_URL}/auth/login`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(payload)
  });

  if (!response.ok) {
    throw new Error("Login i pasuksesshëm.");
  }

  return response.json() as Promise<LoginResponse>;
}

export async function fetchAnomalite(
  token: string,
  bashkia?: number,
  status?: string
): Promise<GeoJsonFeatureCollection> {
  const params = new URLSearchParams();
  if (bashkia) {
    params.set("bashkia", String(bashkia));
  }
  if (status) {
    params.set("status", status);
  }

  const url = params.size > 0 ? `${API_BASE_URL}/anomalite?${params.toString()}` : `${API_BASE_URL}/anomalite`;

  const response = await fetch(url, {
    headers: {
      Authorization: `Bearer ${token}`
    }
  });

  if (!response.ok) {
    throw new Error("Nuk u morën anomalitë nga API.");
  }

  return response.json() as Promise<GeoJsonFeatureCollection>;
}
