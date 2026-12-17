import { useState } from "react";
import type { FormEvent } from "react";
import { api } from "./api";

export default function FaultReportForm({
    token, instrumentId, onReported
}: {
    token: string;
    instrumentId: number;
    onReported: () => void;
}) {
    const [description, setDescription] = useState("");
    const [error, setError] = useState("");
    const [saving, setSaving] = useState(false);

    async function submit(event: FormEvent) {
        event.preventDefault();

        if (!description.trim()) {
            setError("En felbeskrivning krävs.");
            return;
        }

        setSaving(true);
        setError("");

        try {
            await api(
                "/api/fault-reports",
                {
                    method: "POST",
                    body: JSON.stringify({
                        instrumentId,
                        description: description.trim()
                    })
                },
                token
            );

            onReported();
        } catch (err) {
            setError(err instanceof Error
                ? err.message
                : "Felanmälan misslyckades.");
        } finally {
            setSaving(false);
        }
    }

    return (
        <form className="booking-form" onSubmit={submit}>
            <h3>Felanmäl instrument</h3>

            <label>
                Felbeskrivning
                <textarea
                    value={description}
                    onChange={event => setDescription(event.target.value)}
                    required
                    maxLength={1000}
                    rows={4}
                    placeholder="Beskriv vad som inte fungerar..."
                />
            </label>

            <p className="training-warning">
                Instrumentet sätts ur drift när felanmälan skickas.
            </p>

            {error && <p role="alert" className="error">{error}</p>}

            <button type="submit"
                disabled={saving || !description.trim()}>
                {saving ? "Skickar..." : "Skicka felanmälan"}
            </button>
        </form>
    );
}
