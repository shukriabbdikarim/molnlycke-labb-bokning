export const apiBase = import.meta.env.VITE_API_URL
    ?? (import.meta.env.DEV ? "http://localhost:5080" : "");

export class ApiError extends Error {
    status: number;

    constructor(status: number, message: string) {
        super(message);
        this.status = status;
    }
}

export async function api<T>(
    path: string,
    options: RequestInit = {},
    token?: string
): Promise<T> {
    const headers = new Headers(options.headers);

    if (options.body)
        headers.set("Content-Type", "application/json");

    if (token)
        headers.set("Authorization", `Bearer ${token}`);

    const response = await fetch(`${apiBase}${path}`, {
        ...options,
        headers
    });

    if (!response.ok) {
        const data = await response.json().catch(() => null);

        const messages: Record<number, string> = {
            400: "Kontrollera dina uppgifter.",
            401: "Felaktiga inloggningsuppgifter eller utgången session.",
            403: "Du saknar behörighet.",
            404: "Resursen hittades inte.",
            409: "Åtgärden kunde inte genomföras.",
            429: "För många försök. Vänta en minut."
        };

        throw new ApiError(
            response.status,
            data?.message ?? messages[response.status]
                ?? "Ett oväntat fel uppstod."
        );
    }

    if (response.status === 204)
        return undefined as T;

    return response.json();
}
