import AdminInstruments from "./AdminInstruments";
import StatisticsPanel from "./StatisticsPanel";
import DriftManagement from "./DriftManagement";
import NotificationsPanel from "./NotificationsPanel";
import TrainingPanel from "./TrainingPanel";
import BookingApprovals from "./BookingApprovals";
import MyBookings from "./MyBookings";
import { useEffect, useState } from "react";
import type { FormEvent } from "react";
import { api } from "./api";
import "./App.css";
import InstrumentCatalog from "./InstrumentCatalog";

type UserInfo = {
    id: number;
    name: string;
    email: string;
    role: "Researcher" | "LabManager" | "Admin";
};

type Session = {
    token: string;
    user: UserInfo;
    expiresAtUtc: string;
};

const roleNames = {
    Researcher: "Forskare",
    LabManager: "Labbchef",
    Admin: "Administratör"
};

const pageTitles = {
    Researcher: "Instrumentöversikt",
    LabManager: "Labbchefens översikt",
    Admin: "Administration"
};

function App() {
    const [email, setEmail] = useState("");
    const [password, setPassword] = useState("");
    const [session, setSession] = useState<Session | null>(null);
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState("");

    useEffect(() => {
        if (!session) return;
        const remaining = Date.parse(session.expiresAtUtc) - Date.now();
        const timer = window.setTimeout(
            () => setSession(null),
            Math.max(0, remaining)
        );
        return () => window.clearTimeout(timer);
    }, [session]);

    async function login(event: FormEvent<HTMLFormElement>) {
        event.preventDefault();
        setError("");
        setLoading(true);

        try {
            const result = await api<Session>("/api/auth/login", {
                method: "POST",
                body: JSON.stringify({ email, password })
            });

            setSession(result);
            setPassword("");
        } catch (err) {
            setError(err instanceof Error
                ? err.message
                : "Inloggningen misslyckades.");
        } finally {
            setLoading(false);
        }
    }

    const [page, setPage] = useState<"catalog" | "bookings" | "approval" | "training" | "drift" | "statistics">("catalog");

    if (session) {
        return (
            <div className="portal">
                <header className="topbar">
                    <strong>Labbportalen</strong>
                    <div className="account">
                        <span>{roleNames[session.user.role]}</span>
                        <button onClick={() => { setSession(null); setPage("catalog"); }}>
                            Logga ut
                        </button>
                    </div>
                </header>
                <main className="dashboard">
                    <h1>{session.user.role === "Researcher" && page === "bookings" ? "Mina bokningar" : pageTitles[session.user.role]}</h1>
                    <p>Välkommen, {session.user.name}!</p>

                    {session.user.role === "Researcher" && (
                        <NotificationsPanel
                            token={session.token}
                            onBookings={() => setPage("bookings")}
                        />
                    )}
                    {session.user.role === "Researcher" && (
                        <nav className="portal-nav">
                            <button
                                type="button"
                                aria-pressed={page === "catalog"}
                                onClick={() => setPage("catalog")}
                            >
                                Instrumentöversikt
                            </button>
                            <button
                                type="button"
                                aria-pressed={page === "bookings"}
                                onClick={() => setPage("bookings")}
                            >
                                Mina bokningar
                            </button>
                            <button
                                aria-pressed={page === "training"}
                                onClick={() => setPage("training")}
                            >
                                Utbildningsbehörigheter
                            </button>
                        </nav>
                    )}

                    {session.user.role === "LabManager" && (
                        <nav className="portal-nav">
                            <button
                                aria-pressed={page === "catalog"}
                                onClick={() => setPage("catalog")}
                            >
                                Instrumentöversikt
                            </button>
                            <button
                                aria-pressed={page === "approval"}
                                onClick={() => setPage("approval")}
                            >
                                Hantera bokningar
                            </button>
                            <button
                                aria-pressed={page === "drift"}
                                onClick={() => setPage("drift")}
                            >
                                Driftstatus och felanmälningar
                            </button>
                            <button
                                aria-pressed={page === "statistics"}
                                onClick={() => setPage("statistics")}
                            >
                                Statistik
                            </button>
                            <button
                                aria-pressed={page === "training"}
                                onClick={() => setPage("training")}
                            >
                                Utbildningsbehörigheter
                            </button>
                        </nav>
                    )}

                    {page === "statistics" && session.user.role === "LabManager"
                        ? <StatisticsPanel token={session.token} />
                        : page === "drift" && session.user.role === "LabManager"
                        ? <DriftManagement token={session.token} />
                        : page === "training" && (session.user.role === "Researcher" || session.user.role === "LabManager")
                        ? <TrainingPanel token={session.token} role={session.user.role} />
                        : session.user.role === "Researcher" && page === "bookings"
                        ? <MyBookings token={session.token} />
                        : session.user.role === "LabManager" && page === "approval"
                            ? <BookingApprovals token={session.token} />
                            : session.user.role === "Admin"
                            ? <AdminInstruments token={session.token} />
                            : <InstrumentCatalog token={session.token} role={session.user.role} />
                    }
                </main>
            </div>
        );
    }

    return (
        <main className="login-page">
            <section className="login-card">
                <div className="brand">Labbportalen</div>
                <h1>Logga in</h1>
                <p className="muted">
                    Bokning av labbinstrument
                </p>

                <form onSubmit={login}>
                    <label htmlFor="email">E-postadress</label>
                    <input
                        id="email"
                        type="email"
                        autoComplete="username"
                        value={email}
                        onChange={e => setEmail(e.target.value)}
                        required
                    />

                    <label htmlFor="password">Lösenord</label>
                    <input
                        id="password"
                        type="password"
                        autoComplete="current-password"
                        value={password}
                        onChange={e => setPassword(e.target.value)}
                        required
                    />

                    {error && <p className="error" role="alert">{error}</p>}

                    <button type="submit" disabled={loading}>
                        {loading ? "Loggar in..." : "Logga in"}
                    </button>
                </form>
            </section>
        </main>
    );
}

export default App;









