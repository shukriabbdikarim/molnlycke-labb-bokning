import { useEffect, useState } from "react";
import { api } from "./api";

type Notification = {
    id: number;
    bookingId: number;
    instrumentName: string;
    bookingStart: string;
    bookingEnd: string;
    message: string;
    createdAtUtc: string;
    readAtUtc: string | null;
};

function formatTime(value: string) {
    return new Date(value).toLocaleString("sv-SE", {
        timeZone: "Europe/Stockholm",
        dateStyle: "short",
        timeStyle: "short"
    });
}

export default function NotificationsPanel({
    token, onBookings
}: {
    token: string;
    onBookings: () => void;
}) {
    const [notifications, setNotifications] = useState<Notification[]>([]);
    const [showRead, setShowRead] = useState(false);
    const [error, setError] = useState("");
    const [refresh, setRefresh] = useState(0);

    useEffect(() => {
        const controller = new AbortController();

        async function load() {
            try {
                const data = await api<Notification[]>(
                    "/api/notifications/my",
                    { signal: controller.signal },
                    token
                );

                if (!controller.signal.aborted) {
                    setNotifications(data);
                    setError("");
                }
            } catch (err) {
                if (!controller.signal.aborted)
                    setError(err instanceof Error
                        ? err.message
                        : "Notiser kunde inte hämtas.");
            }
        }

        void load();

        const timer = window.setInterval(
            () => { void load(); }, 15000
        );

        return () => {
            controller.abort();
            window.clearInterval(timer);
        };
    }, [token, refresh]);

    async function markRead(id: number) {
        try {
            await api<void>(
                `/api/notifications/${id}/read`,
                { method: "PATCH" },
                token
            );

            setRefresh(value => value + 1);
        } catch (err) {
            setError(err instanceof Error
                ? err.message
                : "Notisen kunde inte uppdateras.");
        }
    }

    const unread = notifications.filter(
        notification => !notification.readAtUtc
    );

    const visible = showRead ? notifications : unread;

    return (
        <section className="notifications-panel">
            <h2>Notiser ({unread.length} olästa)</h2>

            {error && <p role="alert" className="error">{error}</p>}

            {unread.length === 0 && !showRead && (
                <p>Inga olästa notiser.</p>
            )}

            {visible.map(notification => (
                <article key={notification.id} className={
                    notification.readAtUtc
                        ? "notification-item"
                        : "notification-item unread"
                }>
                    <strong>{notification.instrumentName}</strong>

                    <p>{notification.message}</p>

                    <p>
                        Bokning: {formatTime(notification.bookingStart)}
                        {" – "}
                        {formatTime(notification.bookingEnd)}
                    </p>

                    <p className="muted">
                        Mottagen: {formatTime(notification.createdAtUtc)}
                    </p>

                    <div className="portal-nav">
                        <button onClick={onBookings}>
                            Visa mina bokningar
                        </button>

                        {!notification.readAtUtc && (
                            <button onClick={() =>
                                markRead(notification.id)}>
                                Markera som läst
                            </button>
                        )}
                    </div>
                </article>
            ))}

            {notifications.some(n => n.readAtUtc) && (
                <button onClick={() => setShowRead(value => !value)}>
                    {showRead ? "Dölj lästa notiser" : "Visa lästa notiser"}
                </button>
            )}
        </section>
    );
}
