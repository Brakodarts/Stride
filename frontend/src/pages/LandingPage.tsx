import { useState } from "react";
import { api, saveToken } from "../api/client";


interface LandingPageProps {
    onAuthSuccess: () => void;
}

export function LandingPage({ onAuthSuccess }: LandingPageProps) {
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState<string | null>(null);
    const [mode, setMode] = useState<"login" | "register">("login");
    const [name, setName] = useState("");
    const [email, setEmail] = useState("");
    const [password, setPassword] = useState("");

    async function handleGuestLogin() {
        setError(null);
        setLoading(true);

        try {
            const res = await api.guestLogin();
            saveToken(res.token, true);
            onAuthSuccess();
        } catch (err) {
            setError(err instanceof Error ? err.message : "Could not start guest session.");
        } finally {
            setLoading(false);
        }
    }

    async function handleSubmit(e: React.FormEvent) {
        e.preventDefault();
        setError(null);
        setLoading(true);

        try {
            const res =
                mode === "login" ? await api.login(email, password)
                    : await api.register(name, email, password);

            saveToken(res.token, false);
            onAuthSuccess();
        } catch (err) {
            setError(err instanceof Error ? err.message : "Authentication failed.");
        } finally {
            setLoading(false);
        }

    }

    return (
        <main>
            <section>
                <h1>Stride</h1>
                <p>
                    An adaptive learning scheduler that balances your Core, Builder and Maintainer skills around your real weekly availability.
                </p>
                <button type="button" onClick={handleGuestLogin} disabled={loading}>
                    {loading ? "Starting..." : "Try Demo as Guest"}
                </button>

                {error && <p style={{ color: "crimson" }}>{error}</p>}
            </section>

            <section>
                <div>
                    <button type="button" onClick={() => setMode("login")}>
                        Login
                    </button>
                    <button type="button" onClick={() => setMode("register")}>
                        Register
                    </button>
                </div>

                <form onSubmit={handleSubmit}>
                    {mode === "register" && (
                        <div>
                            <label>Name</label>
                            <input
                                type="text"
                                value={name}
                                onChange={(e) => setName(e.target.value)}
                                required
                            />
                        </div>
                    )}

                    <div>
                        <label>Email</label>
                        <input
                            type="email"
                            value={email}
                            onChange={(e) => setEmail(e.target.value)}
                            required
                        />
                    </div>

                    <div>
                        <label>Password</label>
                        <input
                            type="password"
                            value={password}
                            onChange={(e) => setPassword(e.target.value)}
                            required
                        />
                    </div>

                    {error && <p style={{ color: "crimson" }}>{error}</p>}

                    <button type="submit" disabled={loading}>
                        {mode === "login" ? "Sign In" : "Create Account"}
                    </button>
                </form>
            </section>
        </main>
    );
}
