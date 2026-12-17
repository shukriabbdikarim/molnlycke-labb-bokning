import { useEffect, useState } from "react";
import { api } from "./api";

type Instrument = {
    id: number;
    name: string;
    laboratoryName: string;
    status: string;
};

type Fault = {
    id: number;
    instrumentId: number;
    instrumentName: string;
    researcherName: string;
    description: string;
    reportedAtUtc: string;
    resolvedAtUtc: string | null;
};

const statusNames: Record<string, string> = {
    Active: "I drift",
    OutOfService: "Ur drift",
    Retired: "Ur bruk"
};

export default function DriftManagement({ token }: { token: string }) {
    const [instruments, setInstruments] = useState<Instrument[]>([]);
    const [faults, setFaults] = useState<Fault[]>([]);
    const [error, setError] = useState("");
    const [success, setSuccess] = useState("");
    const [loading, setLoading] = useState(true);
    const [saving, setSaving] = useState(false);
    const [refresh, setRefresh] = useState(0);

    useEffect(() => {
        const controller = new AbortController();
        const options = { signal: controller.signal };

        Promise.all([
            api<Instrument[]>("/api/instruments", options, token),
            api<Fault[]>("/api/fault-reports", options, token)
        ])
            .then(([items, reports]) => {
                if (controller.signal.aborted) return;

                setInstruments(items);
                setFaults(reports);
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
    }, [token, refresh]);

    async function changeStatus(id: number, status: string) {
        const question = status === "Active"
            ? "Bekräfta att instrumentet är reparerat."
            : "Vill du sätta instrumentet ur drift?";

        if (!window.confirm(question)) return;

        setSaving(true);
        setError("");
        setSuccess("");

        try {
            await api<void>(
                `/api/instruments/${id}/status`,
                {
                    method: "PATCH",
                    body: JSON.stringify({ status })
                },
                token
            );

            setSuccess("Instrumentets driftstatus har uppdaterats.");
            setRefresh(value => value + 1);
        } catch (err) {
            setError(err instanceof Error
                ? err.message
                : "Driftstatus kunde inte ändras.");
        } finally {
            setSaving(false);
        }
    }

    async function resolve(id: number) {
        if (!window.confirm("Är felet åtgärdat och instrumentet reparerat?"))
            return;

        setSaving(true);
        setError("");
        setSuccess("");

        try {
            await api<void>(
                `/api/fault-reports/${id}/resolve`,
                { method: "PATCH" },
                token
            );

            setSuccess("Felet har åtgärdats och instrumentet är i drift.");
            setRefresh(value => value + 1);
        } catch (err) {
            setError(err instanceof Error
                ? err.message
                : "Felanmälan kunde inte uppdateras.");
        } finally {
            setSaving(false);
        }
    }

    return (
        <section>
            <h2>Driftstatus och felanmälningar</h2>

            {loading && <p>Laddar instrument...</p>}
            {error && <p role="alert" className="error">{error}</p>}
            {success && (
                <p role="status" className="training-good">{success}</p>
            )}

            <h3>Instrument</h3>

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

                        <p>{item.laboratoryName}</p>

                        {item.status === "Active" && (
                            <button
                                className="reject-button"
                                disabled={saving}
                                onClick={() =>
                                    changeStatus(item.id, "OutOfService")}
                            >
                                Sätt ur drift
                            </button>
                        )}

                        {item.status === "OutOfService" && (
                            <button
                                disabled={saving}
                                onClick={() =>
                                    changeStatus(item.id, "Active")}
                            >
                                Återställ till i drift
                            </button>
                        )}
                    </article>
                ))}
            </div>

            <h3>Felanmälningar</h3>

            {!loading && faults.length === 0 && !error && (
                <p>Inga felanmälningar registrerade.</p>
            )}

            <div className="instrument-grid">
                {faults.map(fault => (
                    <article key={fault.id} className="panel">
                        <h3>{fault.instrumentName}</h3>
                        <p>Rapporterad av: {fault.researcherName}</p>
                        <p>{fault.description}</p>

                        <p>
                            Status: {fault.resolvedAtUtc
                                ? "Åtgärdad"
                                : "Öppen"}
                        </p>

                        <p>
                            Rapporterad: {new Date(
                                fault.reportedAtUtc
                            ).toLocaleString("sv-SE", {
                                timeZone: "Europe/Stockholm"
                            })}
                        </p>

                        {!fault.resolvedAtUtc && (
                            <button
                                disabled={saving}
                                onClick={() => resolve(fault.id)}
                            >
                                Markera som åtgärdad
                            </button>
                        )}
                    </article>
                ))}
            </div>
        </section>
    );
}
