import { useEffect, useState } from "react";
import { api } from "./api";

type Laboratory = {
    id: number;
    name: string;
};

type InstrumentStatistics = {
    instrumentId: number;
    instrumentName: string;
    bookedHours: number;
    availableHours: number;
    utilizationPercent: number | null;
    affectedBookings: number;
};

type WeeklyStatistics = {
    laboratoryId: number;
    weekStart: string;
    weekEnd: string;
    instruments: InstrumentStatistics[];
};

function formatNumber(value: number) {
    return value.toLocaleString("sv-SE", {
        maximumFractionDigits: 2
    });
}

export default function StatisticsPanel({ token }: { token: string }) {
    const [labs, setLabs] = useState<Laboratory[]>([]);
    const [labId, setLabId] = useState("");
    const [date, setDate] = useState(() =>
        new Date().toLocaleDateString("sv-SE", {
            timeZone: "Europe/Stockholm",
            year: "numeric",
            month: "2-digit",
            day: "2-digit"
        })
    );

    const [statistics, setStatistics] =
        useState<WeeklyStatistics | null>(null);

    const [error, setError] = useState("");
    const [loading, setLoading] = useState(true);

    useEffect(() => {
        const controller = new AbortController();

        api<Laboratory[]>(
            "/api/laboratories",
            { signal: controller.signal },
            token
        )
            .then(data => {
                if (controller.signal.aborted) return;

                setLabs(data);
                setLabId(data.length > 0 ? String(data[0].id) : "");

                if (data.length === 0)
                    setLoading(false);
            })
            .catch((err: Error) => {
                if (!controller.signal.aborted) {
                    setError(err.message);
                    setLoading(false);
                }
            });

        return () => controller.abort();
    }, [token]);

    useEffect(() => {
        if (!labId || !date) return;

        const controller = new AbortController();

        api<WeeklyStatistics>(
            `/api/statistics/utilization?laboratoryId=${labId}&weekStart=${date}`,
            { signal: controller.signal },
            token
        )
            .then(data => {
                if (!controller.signal.aborted)
                    setStatistics(data);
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
    }, [labId, date, token]);

    return (
        <section>
            <h2>Statistik</h2>

            <div className="panel statistics-filters">
                <label>
                    Laboratorium
                    <select
                        value={labId}
                        onChange={event => {
                            setLabId(event.target.value);
                            setError("");
                            setStatistics(null);
                            setLoading(true);
                        }}
                    >
                        {labs.map(lab => (
                            <option key={lab.id} value={lab.id}>
                                {lab.name}
                            </option>
                        ))}
                    </select>
                </label>

                <label>
                    Välj en dag i önskad vecka
                    <input
                        type="date"
                        value={date}
                        required
                        onChange={event => {
                            if (!event.target.value) return;

                            setDate(event.target.value);
                            setError("");
                            setStatistics(null);
                            setLoading(true);
                        }}
                    />
                </label>
            </div>

            {loading && <p>Laddar statistik...</p>}
            {error && <p role="alert" className="error">{error}</p>}

            {!loading && labs.length === 0 && !error && (
                <p>Inga laboratorier tilldelade.</p>
            )}

            {!loading && !error && statistics && (
                <section className="panel">
                    <h3>
                        Vecka: {statistics.weekStart} – {statistics.weekEnd}
                    </h3>

                    <div className="statistics-scroll">
                        <table className="statistics-table">
                            <thead>
                                <tr>
                                    <th>Instrument</th>
                                    <th>Bokade timmar</th>
                                    <th>Tillgängliga timmar</th>
                                    <th>Nyttjandegrad</th>
                                    <th>Berörda bokningar</th>
                                </tr>
                            </thead>
                            <tbody>
                                {statistics.instruments.map(item => (
                                    <tr key={item.instrumentId}>
                                        <td>{item.instrumentName}</td>
                                        <td>{formatNumber(item.bookedHours)}</td>
                                        <td>{formatNumber(item.availableHours)}</td>
                                        <td>
                                            {item.utilizationPercent === null
                                                ? "Ej beräkningsbar"
                                                : `${formatNumber(item.utilizationPercent)} %`}
                                        </td>
                                        <td>{item.affectedBookings}</td>
                                    </tr>
                                ))}
                            </tbody>
                        </table>
                    </div>

                    <p className="muted">
                        Nyttjandegrad avser bekräftad bokad tid i
                        förhållande till schemalagd kapacitet.
                    </p>

                    <p>
                        <strong>Totalt antal berörda bokningar: </strong>
                        {statistics.instruments.reduce(
                            (sum, item) => sum + item.affectedBookings, 0
                        )}
                    </p>
                </section>
            )}
        </section>
    );
}
