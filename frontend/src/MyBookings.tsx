import { useEffect, useState } from "react";
import { api } from "./api";

type Booking = {
    id: number;
    instrumentName: string;
    start: string;
    end: string;
    status: string;
    isAffected: boolean;
};

const statusNames: Record<string, string> = {
    Confirmed: "Bekräftad",
    Pending: "Inväntar godkännande",
    Cancelled: "Avbokad",
    Rejected: "Avslagen"
};

function formatTime(value: string) {
    return new Date(value).toLocaleString("sv-SE", {
        timeZone: "Europe/Stockholm",
        dateStyle: "short",
        timeStyle: "short"
    });
}

export default function MyBookings({ token }: { token: string }) {
    const [bookings, setBookings] = useState<Booking[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState("");
    const [success, setSuccess] = useState("");
    const [busy, setBusy] = useState(false);
    const [refresh, setRefresh] = useState(0);
    const [now, setNow] = useState(() => Date.now());

    useEffect(() => {
        const timer = window.setInterval(
            () => setNow(Date.now()), 1000
        );
        return () => window.clearInterval(timer);
    }, []);

    useEffect(() => {
        const controller = new AbortController();

        api<Booking[]>(
            "/api/bookings/my",
            { signal: controller.signal },
            token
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
    }, [token, refresh]);

    async function cancel(id: number) {
        if (!window.confirm("Vill du avboka instrumentet?"))
            return;

        setBusy(true);
        setError("");
        setSuccess("");

        try {
            await api<void>(
                `/api/bookings/${id}/cancel`,
                { method: "PATCH" },
                token
            );

            setSuccess("Bokningen har avbokats.");
            setRefresh(value => value + 1);
        } catch (err) {
            setError(err instanceof Error
                ? err.message
                : "Avbokningen misslyckades.");
        } finally {
            setBusy(false);
        }
    }

    return (
        <section>
            

            {loading && <p>Laddar bokningar...</p>}
            {error && <p role="alert" className="error">{error}</p>}
            {success && (
                <p role="status" className="training-good">
                    {success}
                </p>
            )}

            {!loading && bookings.length === 0 && !error && (
                <p>Du har inga bokningar ännu.</p>
            )}

            <div className="instrument-grid">
                {bookings.map(booking => {
                    const canCancel =
                        Date.parse(booking.start) > now &&
                        ["Confirmed", "Pending"].includes(booking.status);

                    return (
                        <article key={booking.id} className="panel">
                            <h3>{booking.instrumentName}</h3>
                            <p>Från: {formatTime(booking.start)}</p>
                            <p>Till: {formatTime(booking.end)}</p>

                            <p>
                                <strong>Status: </strong>
                                {statusNames[booking.status] ??
                                    booking.status}
                            </p>

                            {booking.isAffected && (
                                <p className="training-warning">
                                    Bokningen är berörd av ett instrumentfel.
                                </p>
                            )}

                            {canCancel && (
                                <button
                                    type="button"
                                    disabled={busy}
                                    onClick={() => cancel(booking.id)}
                                >
                                    Avboka
                                </button>
                            )}
                        </article>
                    );
                })}
            </div>
        </section>
    );
}


