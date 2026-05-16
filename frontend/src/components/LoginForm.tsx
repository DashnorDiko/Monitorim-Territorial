import { useState } from "react";
import type { FormEvent } from "react";
import { login } from "../services/api";
import { useAuth } from "../context/AuthContext";

export function LoginForm() {
  const { setAuth } = useAuth();
  const [username, setUsername] = useState("analist.demo");
  const [password, setPassword] = useState("demo123!");
  const [error, setError] = useState<string | null>(null);
  const [isLoading, setIsLoading] = useState(false);

  async function onSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setError(null);
    setIsLoading(true);
    try {
      const response = await login({ username, password });
      setAuth(response);
    } catch (submitError) {
      const message = submitError instanceof Error ? submitError.message : "Gabim i panjohur gjatë login.";
      setError(message);
    } finally {
      setIsLoading(false);
    }
  }

  return (
    <div className="mx-auto mt-20 w-full max-w-md rounded-xl bg-white p-6 shadow-md">
      <h1 className="text-xl font-semibold text-slate-900">Monitorimi Territorial</h1>
      <p className="mt-1 text-sm text-slate-600">Hyni si analist ose inspektor për të parë hartën.</p>

      <form className="mt-6 space-y-4" onSubmit={onSubmit}>
        <div>
          <label className="mb-1 block text-sm font-medium text-slate-700" htmlFor="username">
            Username
          </label>
          <input
            id="username"
            className="w-full rounded-md border border-slate-300 px-3 py-2 text-sm focus:border-sky-500 focus:outline-none"
            value={username}
            onChange={(event) => setUsername(event.target.value)}
          />
        </div>

        <div>
          <label className="mb-1 block text-sm font-medium text-slate-700" htmlFor="password">
            Password
          </label>
          <input
            id="password"
            type="password"
            className="w-full rounded-md border border-slate-300 px-3 py-2 text-sm focus:border-sky-500 focus:outline-none"
            value={password}
            onChange={(event) => setPassword(event.target.value)}
          />
        </div>

        {error && <p className="text-sm text-red-600">{error}</p>}

        <button
          type="submit"
          disabled={isLoading}
          className="w-full rounded-md bg-sky-600 px-4 py-2 text-sm font-semibold text-white transition hover:bg-sky-700 disabled:cursor-not-allowed disabled:opacity-70"
        >
          {isLoading ? "Duke u loguar..." : "Login"}
        </button>
      </form>
    </div>
  );
}
