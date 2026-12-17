import { useEffect, useState } from "react";
import type { FormEvent } from "react";
import { api } from "./api";

type Option = {
    id: number;
    name: string;
    status?: string;
};

type Training = {
    id: number;
    researcherName: string;
    instrumentName: string;
    grantedByUserId: number;
    grantedAtUtc: string;
    revokedAtUtc: string | null;
    revokedByUserId: number | null;
};

export default function TrainingPanel({
    token, role
}: {
    token: string;
    role: string;
}) {
    const manager = role === "LabManager";
    const [researchers, setResearchers] = useState<Option[]>([]);
    const [instruments, setInstruments] = useState<Option[]>([]);
    const [trainings, setTrainings] = useState<Training[]>([]);
    const [userId, setUserId] = useState("");
    const [instrumentId, setInstrumentId] = useState("");
    const [error, setError] = useState("");
    const [success, setSuccess] = useState("");
    const [loading, setLoading] = useState(true);
    const [saving, setSaving] = useState(false);
    const [refresh, setRefresh] = useState(0);

    useEffect(() => {
        const controller = new AbortController();
        const options = { signal: controller.signal };

        Promise.all([
            api<Training[]>(
                manager ? "/api/trainings" : "/api/trainings/my",
                options, token
            ),
            manager
                ? api<Option[]>(
                    "/api/trainings/researchers", options, token
                )
                : Promise.resolve([]),
            manager
                ? api<Option[]>("/api/instruments", options, token)
                : Promise.resolve([])
        ])
            .then(([history, users, items]) => {
                if (controller.signal.aborted) return;

                setTrainings(history);
                setResearchers(users);
                setInstruments(items.filter(
                    item => item.status !== "Retired"
                ));
            })
            .catch((err: Error) => {
                if (!controller.signal.aborted)
                    setError(err.message);
            })
            .finally(() => {
                if (!controller.signal.aborted)
                    setLoading(false);
            });

        return () => controller.abort();
    }, [token, manager, refresh]);

    async function grant(event: FormEvent) {
        event.preventDefault();
        setSaving(true);
        setError("");
        setSuccess("");

        try {
            await api(
                "/api/trainings",
                {
                    method: "POST",
                    body: JSON.stringify({
                        userId: Number(userId),
                        instrumentId: Number(instrumentId)
                    })
                },
                token
            );

            setSuccess("Utbildningsbehörigheten har registrerats.");
            setUserId("");
            setInstrumentId("");
            setRefresh(value => value + 1);
        } catch (err) {
            setError(err instanceof Error
                ? err.message
                : "Registreringen misslyckades.");
        } finally {
            setSaving(false);
        }
    }

    async function revoke(id: number) {
        if (!window.confirm("Vill du återkalla utbildningsbehörigheten?"))
            return;

        setSaving(true);
        setError("");
        setSuccess("");

        try {
            await api<void>(
                `/api/trainings/${id}/revoke`,
                { method: "PATCH" },
                token
            );

            setSuccess("Utbildningsbehörigheten har återkallats.");
            setRefresh(value => value + 1);
        } catch (err) {
            setError(err instanceof Error
                ? err.message
                : "Utbildningen kunde inte återkallas.");
        } finally {
            setSaving(false);
        }
    }

    return (
        <section>
            <h2>Utbildningsbehörigheter</h2>

            {loading && <p>Laddar utbildningar...</p>}
            {error && <p role="alert" className="error">{error}</p>}
            {success && (
                <p role="status" className="training-good">
                    {success}
                </p>
            )}

            {manager && (
                <form className="panel booking-form" onSubmit={grant}>
                    <h3>Registrera utbildning</h3>

                    <label>
                        Forskare
                        <select
                            value={userId}
                            onChange={event => setUserId(event.target.value)}
                            required
                        >
                            <option value="">Välj forskare</option>
                            {researchers.map(user => (
                                <option key={user.id} value={user.id}>
                                    {user.name}
                                </option>
                            ))}
                        </select>
                    </label>

                    <label>
                        Instrument
                        <select
                            value={instrumentId}
                            onChange={event =>
                                setInstrumentId(event.target.value)
                            }
                            required
                        >
                            <option value="">Välj instrument</option>
                            {instruments.map(item => (
                                <option key={item.id} value={item.id}>
                                    {item.name}
                                </option>
                            ))}
                        </select>
                    </label>

                    <button
                        type="submit"
                        disabled={saving || loading ||
                            !userId || !instrumentId}
                    >
                        Registrera utbildning
                    </button>
                </form>
            )}

            <h3>Registrerade utbildningar</h3>

            {!loading && trainings.length === 0 && !error && (
                <p>Inga utbildningar registrerade.</p>
            )}

            <div className="instrument-grid">
                {trainings.map(training => (
                    <article key={training.id} className="panel">
                        <h3>{training.instrumentName}</h3>
                        {manager && <p>{training.researcherName}</p>}

                        <p>
                            Status: {training.revokedAtUtc
                                ? "Återkallad"
                                : "Giltig"}
                        </p>

                        <p>
                            Registrerad: {new Date(
                                training.grantedAtUtc
                            ).toLocaleString("sv-SE", {
                                timeZone: "Europe/Stockholm"
                            })}
                        </p>

                        {manager && (
                            <p>
                                Registrerad av användare #{training.grantedByUserId}
                            </p>
                        )}
                        {training.revokedAtUtc && (
                            <>
                                <p>
                                    Återkallad: {new Date(
                                        training.revokedAtUtc
                                    ).toLocaleString("sv-SE", {
                                        timeZone: "Europe/Stockholm"
                                    })}
                                </p>
                                {manager && (
                                    <p>
                                        Återkallad av användare #{training.revokedByUserId}
                                    </p>
                                )}
                            </>
                        )}

                        {manager && !training.revokedAtUtc && (
                            <button
                                type="button"
                                className="reject-button"
                                disabled={saving}
                                onClick={() => revoke(training.id)}
                            >
                                Återkalla utbildning
                            </button>
                        )}
                    </article>
                ))}
            </div>
        </section>
    );
}


