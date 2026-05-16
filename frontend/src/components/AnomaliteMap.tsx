import { useEffect, useMemo, useState } from "react";
import L from "leaflet";
import { GeoJSON, MapContainer, Popup, TileLayer } from "react-leaflet";
import { fetchAnomalite } from "../services/api";
import { useAuth } from "../context/AuthContext";
import type { GeoJsonFeature, GeoJsonFeatureCollection } from "../types";

const statusColors: Record<string, string> = {
  KONFIRMUAR: "#dc2626",
  NE_SHQYRTIM: "#f59e0b",
  E_RE: "#2563eb",
  REFUZUAR: "#64748b"
};

export function AnomaliteMap() {
  const { auth, setAuth } = useAuth();
  const [data, setData] = useState<GeoJsonFeatureCollection | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [isLoading, setIsLoading] = useState(false);
  const [bashkia, setBashkia] = useState<number | "">("");

  const center = useMemo<[number, number]>(() => [41.3275, 19.8187], []);

  useEffect(() => {
    const token = auth?.token;
    if (!token) {
      return;
    }

    let isMounted = true;
    setIsLoading(true);
    setError(null);

    fetchAnomalite(token, bashkia || undefined)
      .then((response) => {
        if (isMounted) {
          setData(response);
        }
      })
      .catch((mapError) => {
        if (isMounted) {
          const message = mapError instanceof Error ? mapError.message : "Gabim i panjohur.";
          setError(message);
        }
      })
      .finally(() => {
        if (isMounted) {
          setIsLoading(false);
        }
      });

    return () => {
      isMounted = false;
    };
  }, [auth?.token, bashkia]);

  function getColor(feature?: GeoJsonFeature): string {
    const status = feature?.properties?.status;
    return (status && statusColors[status]) || "#2563eb";
  }

  return (
    <div className="grid min-h-screen grid-rows-[auto_1fr] bg-slate-100">
      <header className="flex items-center justify-between border-b border-slate-200 bg-white px-6 py-3">
        <div>
          <h1 className="text-lg font-semibold text-slate-900">Sistemi i Monitorimit Territorial</h1>
          <p className="text-sm text-slate-600">
            Përdoruesi: <span className="font-medium">{auth?.username}</span> ({auth?.role})
          </p>
        </div>
        <button
          onClick={() => setAuth(null)}
          className="rounded-md border border-slate-300 px-3 py-1.5 text-sm font-medium text-slate-700 hover:bg-slate-50"
        >
          Logout
        </button>
      </header>

      <main className="grid grid-cols-[320px_1fr] gap-4 p-4">
        <aside className="rounded-lg bg-white p-4 shadow-sm">
          <h2 className="text-base font-semibold text-slate-900">Filtra</h2>
          <div className="mt-4">
            <label htmlFor="bashkia" className="mb-1 block text-sm text-slate-700">
              Bashkia
            </label>
            <select
              id="bashkia"
              value={bashkia}
              onChange={(event) => {
                const value = event.target.value;
                setBashkia(value === "" ? "" : Number(value));
              }}
              className="w-full rounded-md border border-slate-300 px-3 py-2 text-sm"
            >
              <option value="">Të gjitha</option>
              <option value="1">Kamëz</option>
              <option value="2">Fushë-Krujë</option>
            </select>
          </div>

          <div className="mt-6 space-y-2 text-sm">
            <p className="font-medium text-slate-800">Legjenda</p>
            {Object.entries(statusColors).map(([status, color]) => (
              <div className="flex items-center gap-2" key={status}>
                <span className="inline-block h-3 w-3 rounded-full" style={{ backgroundColor: color }} />
                <span>{status}</span>
              </div>
            ))}
          </div>

          {isLoading && <p className="mt-6 text-sm text-slate-600">Duke ngarkuar të dhënat...</p>}
          {error && <p className="mt-6 text-sm text-red-600">{error}</p>}
        </aside>

        <section className="overflow-hidden rounded-lg border border-slate-200 shadow-sm">
          <MapContainer center={center} zoom={11} className="h-full min-h-[650px] w-full">
            <TileLayer
              attribution='&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors'
              url="https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png"
            />
            {data && (
              <GeoJSON
                data={data as unknown as GeoJSON.GeoJsonObject}
                style={(feature) => ({
                  color: getColor(feature as unknown as GeoJsonFeature),
                  weight: 2,
                  fillOpacity: 0.35
                })}
                pointToLayer={(feature, latlng) =>
                  L.circleMarker(latlng, {
                    radius: 7,
                    color: getColor(feature as unknown as GeoJsonFeature),
                    fillOpacity: 0.9
                  })
                }
                onEachFeature={(feature, layer) => {
                  const props = (feature.properties || {}) as Record<string, unknown>;
                  const content = `
                    <div style="min-width: 220px;">
                      <strong>${String(props.titull ?? "Anomali")}</strong><br/>
                      <span>Status: ${String(props.status ?? "-")}</span><br/>
                      <span>Bashkia: ${String(props.Bashkia ?? "-")}</span><br/>
                      <span>Rrezik: ${String(props.shkallaRrezikut ?? "-")}</span>
                    </div>
                  `;
                  layer.bindPopup(content);
                }}
              >
                <Popup />
              </GeoJSON>
            )}
          </MapContainer>
        </section>
      </main>
    </div>
  );
}
