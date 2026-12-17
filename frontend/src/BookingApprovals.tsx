import { useEffect, useState } from "react";
import { api } from "./api";

type Booking = {
    id: number;
    researcherName: string;
    instrumentName: string;
    start: string;
    end: string;
    status: string;
    isAffected: boolean;
};

const statusNames: Record<string, string> = {
    Pending: "Inväntar godkännande",
    Confirmed: "Godkänd",
    Rejected: "Avslagen",
    Cancelled: "Avbokad"
};

function formatTime(value: string) {
    return new Date(value).toLocaleString("sv-SE", {
        timeZone: "Europe/Stockholm",
        dateStyle: "short",
        timeStyle: "short"
    });
}

export default function BookingApprovals({
    token
}: {
    token: string;
}) {
    const [bookings, setBookings] = useState<Booking[]>([]);
    const [pendingOnly, setPendingOnly] = useState(true);
    const [error, setError] = useState("");
    const [success, setSuccess] = useState("");
    const [loading, setLoading] = useState(true);
    const [busy, setBusy] = useState(false);
    const [refresh, setRefresh] = useState(0);

    useEffect(() => {
        const controller = new AbortController();
        const path = pendingOnly
            ? "/api/bookings/pending"
            : "/api/bookings";

        api<Booking[]>(
            path, { signal: controller.signal }, token
        )
            .then(data => {
                if (!controller.signal.aborted)
                    setBookings(data);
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
    }, [token, pendingOnly, refresh]);

    async function decide(id: number, approve: boolean) {
        setBusy(true);
        setError("");
        setSuccess("");

        try {
            await api<void>(
                `/api/bookings/${id}/${approve ? "approve" : "reject"}`,
                { method: "PATCH" },
                token
            );

            setSuccess(approve
                ? "Bokningen har godkänts."
                : "Bokningen har avslagits.");

            setRefresh(value => value + 1);
        } catch (err) {
            setError(err instanceof Error
                ? err.message
                : "Beslutet kunde inte sparas.");
        } finally {
            setBusy(false);
        }
    }

    return (
        <section>
            <div className="portal-nav">
                <button
                    aria-pressed={pendingOnly}
                    onClick={() => {
                        setLoading(true);
                        setError("");
                        setPendingOnly(true);
                        setRefresh(value => value + 1);
                    }}
                >
                    Väntande bokningar
                </button>

                <button
                    aria-pressed={!pendingOnly}
                    onClick={() => {
                        setLoading(true);
                        setError("");
                        setPendingOnly(false);
                        setRefresh(value => value + 1);
                    }}
                >
                    Alla bokningar
                </button>
            </div>

            {loading && <p>Laddar bokningar...</p>}
            {error && <p role="alert" className="error">{error}</p>}
            {success && (
                <p role="status" className="training-good">
                    {success}
                </p>
            )}

            {!loading && !error && bookings.length === 0 && (
                <p>Inga bokningar hittades.</p>
            )}

            {!loading && (
                <div className="instrument-grid">
                    {bookings.map(booking => (
                        <article key={booking.id} className="panel">
                            <h3>{booking.instrumentName}</h3>
                            <p>Forskare: {booking.researcherName}</p>
                            <p>Från: {formatTime(booking.start)}</p>
                            <p>Till: {formatTime(booking.end)}</p>
                            <p>
                                Status: {statusNames[booking.status] ??
                                    booking.status}
                            </p>

                            {booking.isAffected && (
                                <p className="training-warning">
                                    Berörd av instrumentfel.
                                </p>
                            )}

                            {booking.status === "Pending" && (
                                <div className="portal-nav">
                                    <button
                                        disabled={busy}
                                        onClick={() => decide(
                                            booking.id, true)}
                                    >
                                        Godkänn
                                    </button>
                                    <button
                                        className="reject-button"
                                        disabled={busy}
                                        onClick={() => decide(
                                            booking.id, false)}
                                    >
                                        Avslå
                                    </button>
                                </div>
                            )}
                        </article>
                    ))}
                </div>
            )}
        </section>
    );
}
