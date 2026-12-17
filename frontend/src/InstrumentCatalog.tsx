import FaultReportForm from "./FaultReportForm";
import { useEffect, useState } from "react";
import { api } from "./api";
import BookingForm from "./BookingForm";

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
    hasTraining: boolean | null;
    canBook: boolean;
};

const statusNames: Record<string, string> = {
    Active: "I drift",
    OutOfService: "Ur drift",
    Retired: "Ur bruk"
};

export default function InstrumentCatalog({
    token, role
}: {
    token: string;
    role: string;
}) {
    const [labs, setLabs] = useState<Laboratory[]>([]);
    const [instruments, setInstruments] = useState<Instrument[]>([]);
    const [labId, setLabId] = useState("");
    const [selected, setSelected] = useState<number | null>(null);
    const [faultId, setFaultId] = useState<number | null>(null);
    const [faultSuccess, setFaultSuccess] = useState("");
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState("");

    useEffect(() => {
        const controller = new AbortController();
        const options = { signal: controller.signal };
        const filter = labId
            ? `?laboratoryId=${encodeURIComponent(labId)}` : "";

        Promise.all([
            api<Laboratory[]>("/api/laboratories", options, token),
            api<Instrument[]>("/api/instruments" + filter, options, token)
        ])
            .then(([laboratories, items]) => {
                if (controller.signal.aborted) return;

                setLabs(laboratories);
                setInstruments(items);
                setError("");
            })
            .catch(err => {
                if (!controller.signal.aborted)
                    setError(err.message);
            })
            .finally(() => {
                if (!controller.signal.aborted)
                    setLoading(false);
            });

        return () => controller.abort();
    }, [token, labId]);

    return (
        <section>
            {faultSuccess && <p role="status" className="training-good">{faultSuccess}</p>}
            <div className="filter-bar">
                <label htmlFor="lab-filter">Laboratorium</label>
                <select
                    id="lab-filter"
                    value={labId}
                    onChange={event => {
                        setLoading(true);
                        setError("");
                        setLabId(event.target.value);
                    }}
                >
                    <option value="">Alla laboratorier</option>
                    {labs.map(lab => (
                        <option key={lab.id} value={lab.id}>
                            {lab.name}
                        </option>
                    ))}
                </select>
            </div>

            {loading && <p>Laddar instrument...</p>}
            {error && <p role="alert" className="error">{error}</p>}

            {!loading && !error && (
                <div className="instrument-grid">
                    {instruments.length === 0 && (
                        <p>Inga instrument hittades.</p>
                    )}

                    {instruments.map(item => (
                        <article key={item.id} className="panel instrument">
                            <div className="instrument-heading">
                                <h2>{item.name}</h2>
                                <span className={
                                    item.status === "Active"
                                        ? "status good" : "status bad"
                                }>
                                    {statusNames[item.status] ?? item.status}
                                </span>
                            </div>

                            <p className="muted">{item.laboratoryName}</p>
                            <p>{item.description}</p>

                            {role === "Researcher" && (
                                <p className={
                                    item.hasTraining ? "training-good" : "training-warning"
                                }>
                                    {item.hasTraining
                                        ? "Utbildning registrerad"
                                        : "Utbildning saknas"}
                                </p>
                            )}

                            {item.requiresApproval && (
                                <p>Godkännande krävs vid bokning.</p>
                            )}

                            {role === "Researcher" && (
                                <strong>
                                    {item.canBook
                                        ? "Behörig att boka"
                                        : "Kan inte bokas"}
                                </strong>
                            )}
                            {role === "Researcher" && item.canBook && (
                                <>
                                    <button
                                        type="button"
                                        onClick={() => setSelected(
                                            selected === item.id ? null : item.id
                                        )}
                                    >
                                        {selected === item.id
                                            ? "Stäng bokning"
                                            : "Boka instrument"}
                                    </button>

                                    {selected === item.id && (
                                        <BookingForm
                                            token={token}
                                            instrumentId={item.id}
                                            requiresApproval={item.requiresApproval}
                                        />
                                    )}
                                </>
                            )}
                            {role === "Researcher" && item.status === "Active" && (
                                <>
                                    <button
                                        type="button"
                                        className="reject-button"
                                        onClick={() => {
                                            setSelected(null);
                                            setFaultSuccess("");
                                            setFaultId(
                                                faultId === item.id ? null : item.id
                                            );
                                        }}
                                    >
                                        {faultId === item.id
                                            ? "Stäng felanmälan"
                                            : "Felanmäl instrument"}
                                    </button>

                                    {faultId === item.id && (
                                        <FaultReportForm
                                            token={token}
                                            instrumentId={item.id}
                                            onReported={() => {
                                                setInstruments(current =>
                                                    current.map(instrument =>
                                                        instrument.id === item.id
                                                            ? {
                                                                ...instrument,
                                                                status: "OutOfService",
                                                                canBook: false
                                                            }
                                                            : instrument
                                                    )
                                                );
                                                setFaultId(null);
                                                setSelected(null);
                                                setFaultSuccess(
                                                    "Felanmälan har registrerats. Instrumentet är nu ur drift."
                                                );
                                            }}
                                        />
                                    )}
                                </>
                            )}
                        </article>
                    ))}
                </div>
            )}
        </section>
    );
}


