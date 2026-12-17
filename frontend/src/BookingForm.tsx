import { useEffect, useState } from "react";
import type { FormEvent } from "react";
import { api } from "./api";

type Slot = {
    start: string;
    end: string;
};

type Booking = {
    id: number;
    status: string;
};

type Props = {
    token: string;
    instrumentId: number;
    requiresApproval: boolean;
};

function formatTime(value: string) {
    return new Date(value).toLocaleString("sv-SE", {
        timeZone: "Europe/Stockholm",
        weekday: "short",
        month: "short",
        day: "numeric",
        hour: "2-digit",
        minute: "2-digit"
    });
}

export default function BookingForm({
    token,
    instrumentId,
    requiresApproval
}: Props) {
    const [slots, setSlots] = useState<Slot[]>([]);
    const [start, setStart] = useState("");
    const [duration, setDuration] = useState(1);
    const [loading, setLoading] = useState(true);
    const [saving, setSaving] = useState(false);
    const [error, setError] = useState("");
    const [success, setSuccess] = useState("");
    const [refresh, setRefresh] = useState(0);

    useEffect(() => {
        let cancelled = false;

        api<Slot[]>(
            `/api/instruments/${instrumentId}/availability`,
            {},
            token
        )
            .then(data => {
                if (!cancelled) {
                    setSlots(data);
                    setLoading(false);
                }
            })
            .catch((err: Error) => {
                if (!cancelled) {
                    setError(err.message);
                    setLoading(false);
                }
            });

        return () => { cancelled = true; };
    }, [instrumentId, token, refresh]);

    const availableStarts = new Set(
        slots.map(slot => Date.parse(slot.start))
    );

    const durations = [1, 2, 3, 4].filter(hours =>
        start && Array.from(
            { length: hours },
            (_, i) => Date.parse(start) + i * 3600000
        ).every(time => availableStarts.has(time))
    );

    async function submit(event: FormEvent) {
        event.preventDefault();
        if (!start || !durations.includes(duration)) return;

        setSaving(true);
        setError("");
        setSuccess("");

        try {
            const result = await api<Booking>(
                "/api/bookings",
                {
                    method: "POST",
                    body: JSON.stringify({
                        instrumentId,
                        start: new Date(start).toISOString(),
                        end: new Date(
                            Date.parse(start) + duration * 3600000
                        ).toISOString()
                    })
                },
                token
            );

            setSuccess(result.status === "Pending"
                ? "Bokningen inväntar godkännande."
                : "Bokningen har bekräftats.");

            setStart("");
            setDuration(1);
            setLoading(true);
            setRefresh(value => value + 1);
        } catch (err) {
            setError(err instanceof Error
                ? err.message
                : "Bokningen misslyckades.");
        } finally {
            setSaving(false);
        }
    }

    return (
        <form className="booking-form" onSubmit={submit}>
            <h3>Boka instrument</h3>

            {requiresApproval && (
                <p>Bokningen kräver godkännande av labbchef.</p>
            )}

            {loading ? (
                <p>Hämtar lediga tider...</p>
            ) : slots.length === 0 ? (
                <p>Inga lediga tider hittades.</p>
            ) : (
                <>
                    <label>
                        Starttid
                        <select
                            value={start}
                            onChange={event => {
                                setStart(event.target.value);
                                setDuration(1);
                            }}
                            required
                        >
                            <option value="">Välj ledig tid</option>
                            {slots.map(slot => (
                                <option key={slot.start} value={slot.start}>
                                    {formatTime(slot.start)}
                                </option>
                            ))}
                        </select>
                    </label>

                    <label>
                        Antal timmar
                        <select
                            value={duration}
                            onChange={event =>
                                setDuration(Number(event.target.value))
                            }
                            disabled={!start}
                        >
                            {durations.map(hours => (
                                <option key={hours} value={hours}>
                                    {hours} h
                                </option>
                            ))}
                        </select>
                    </label>

                    <button
                        type="submit"
                        disabled={
                            saving || !start ||
                            !durations.includes(duration)
                        }
                    >
                        {saving ? "Bokar..." : "Bekräfta bokning"}
                    </button>
                </>
            )}

            {error && <p role="alert" className="error">{error}</p>}
            {success && <p role="status" className="training-good">{success}</p>}
        </form>
    );
}
