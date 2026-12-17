import { useEffect, useState } from "react";
import type { FormEvent } from "react";
import { api } from "./api";

type Laboratory = {
    id: number;
    name: string;
};

type Instrument = {
    id: number;
    name: string;
    description: string;
    laboratoryId: number;
    laboratoryName: string;
    status: string;
    requiresApproval: boolean;
};

const statusNames: Record<string, string> = {
    Active: "I drift",
    OutOfService: "Ur drift",
    Retired: "Ur bruk"
};

export default function AdminInstruments({ token }: { token: string }) {
    const [labs, setLabs] = useState<Laboratory[]>([]);
    const [instruments, setInstruments] = useState<Instrument[]>([]);
    const [editing, setEditing] = useState<number | null>(null);
    const [name, setName] = useState("");
    const [description, setDescription] = useState("");
    const [labId, setLabId] = useState("");
    const [approval, setApproval] = useState(false);
    const [error, setError] = useState("");
    const [success, setSuccess] = useState("");
    const [busy, setBusy] = useState(false);
    const [refresh, setRefresh] = useState(0);

    useEffect(() => {
        const controller = new AbortController();
        const options = { signal: controller.signal };

        Promise.all([
            api<Laboratory[]>("/api/laboratories", options, token),
            api<Instrument[]>("/api/instruments", options, token)
        ])
            .then(([laboratories, items]) => {
                if (controller.signal.aborted) return;

                setLabs(laboratories);
                setInstruments(items);
            })
            .catch((err: Error) => {
                if (!controller.signal.aborted)
                    setError(err.message);
            });

        return () => controller.abort();
    }, [token, refresh]);

    function reset() {
        setEditing(null);
        setName("");
        setDescription("");
        setLabId("");
        setApproval(false);
    }

    function edit(item: Instrument) {
        setEditing(item.id);
        setName(item.name);
        setDescription(item.description);
        setLabId(String(item.laboratoryId));
        setApproval(item.requiresApproval);
        setError("");
        setSuccess("");
        document.getElementById("instrument-form")
            ?.scrollIntoView({ behavior: "smooth" });
    }

    async function save(event: FormEvent) {
        event.preventDefault();
        setBusy(true);
        setError("");
        setSuccess("");

        try {
            await api(
                editing === null
                    ? "/api/admin/instruments"
                    : `/api/admin/instruments/${editing}`,
                {
                    method: editing === null ? "POST" : "PUT",
                    body: JSON.stringify({
                        Name: name.trim(),
                        Description: description.trim(),
                        LaboratoryId: Number(labId),
                        RequiresApproval: approval
                    })
                },
                token
            );

            setSuccess(editing === null
                ? "Instrumentet har registrerats."
                : "Instrumentet har uppdaterats.");

            reset();
            setRefresh(value => value + 1);
        } catch (err) {
            setError(err instanceof Error
                ? err.message
                : "Instrumentet kunde inte sparas.");
        } finally {
            setBusy(false);
        }
    }

    async function retire(id: number) {
        if (!window.confirm(
            "Ta instrumentet ur bruk? Historiken sparas."
        )) return;

        setBusy(true);
        setError("");
        setSuccess("");

        try {
            await api<void>(
                `/api/admin/instruments/${id}/retire`,
                { method: "PATCH" },
                token
            );

            setSuccess("Instrumentet har tagits ur bruk.");
            if (editing === id) reset();
            setRefresh(value => value + 1);
        } catch (err) {
            setError(err instanceof Error
                ? err.message
                : "Åtgärden misslyckades.");
        } finally {
            setBusy(false);
        }
    }

    return (
        <section>
            <h2>Hantera instrument</h2>

            {error && <p role="alert" className="error">{error}</p>}
            {success && (
                <p role="status" className="training-good">{success}</p>
            )}

            <form
                id="instrument-form"
                className="panel booking-form"
                onSubmit={save}
            >
                <h3>{editing === null
                    ? "Registrera nytt instrument"
                    : "Redigera instrument"}</h3>

                <label>
                    Instrumentnamn
                    <input
                        value={name}
                        onChange={event => setName(event.target.value)}
                        maxLength={120}
                        required
                    />
                </label>

                <label>
                    Beskrivning
                    <textarea
                        value={description}
                        onChange={event =>
                            setDescription(event.target.value)}
                        maxLength={1000}
                        required
                    />
                </label>

                <label>
                    Laboratorium
                    <select
                        value={labId}
                        onChange={event => setLabId(event.target.value)}
                        disabled={editing !== null}
                        required
                    >
                        <option value="">Välj laboratorium</option>
                        {labs.map(lab => (
                            <option key={lab.id} value={lab.id}>
                                {lab.name}
                            </option>
                        ))}
                    </select>
                </label>

                <label className="admin-approval">
                    <input
                        type="checkbox"
                        checked={approval}
                        onChange={event => setApproval(event.target.checked)}
                    />
                    Kräver godkännande vid bokning
                </label>

                <button type="submit"
                    disabled={busy || !labId || !name.trim() ||
                        !description.trim()}>
                    {editing === null
                        ? "Registrera instrument"
                        : "Spara ändringar"}
                </button>

                {editing !== null && (
                    <button type="button" onClick={reset}>
                        Avbryt redigering
                    </button>
                )}
            </form>

            <h3>Registrerade instrument</h3>

            <div className="instrument-grid">
                {instruments.map(item => (
                    <article key={item.id} className="panel">
                        <div className="instrument-heading">
                            <h3>{item.name}</h3>
                            <span className={
                                item.status === "Active"
                                    ? "status good"
                                    : "status bad"
                            }>
                                {statusNames[item.status]}
                            </span>
                        </div>

                        <p>Instrument-ID: {item.id}</p>
                        <p>{item.laboratoryName}</p>
                        <p>{item.description}</p>

                        <p>
                            Godkännandekrav:
                            {" "}{item.requiresApproval ? "Ja" : "Nej"}
                        </p>

                        {item.status !== "Retired" && (
                            <div className="portal-nav">
                                <button
                                    disabled={busy}
                                    onClick={() => edit(item)}
                                >
                                    Redigera
                                </button>

                                <button
                                    disabled={busy}
                                    className="reject-button"
                                    onClick={() => retire(item.id)}
                                >
                                    Ta ur bruk
                                </button>
                            </div>
                        )}
                    </article>
                ))}
            </div>
        </section>
    );
}
