import type {
    AuthResponse,
    DayPostponementStat,
    PriorityLevel,
    Profile,
    ScheduledSession,
    Skill,
} from "..//types/api";

const API_BASE = "http://localhost:5125/api";

// Helper to read the JWT (sessionStorage for guets, localStorage for nurmal users)
export function getToken(): string | null {
    return sessionStorage.getItem("stride_token") ??
        localStorage.getItem("stride_token");
}

// Stores the UserToken in Storage
export function saveToken(token: string, isGuest: boolean): void {
    if (isGuest) {
        sessionStorage.setItem("stride_token", token);
        localStorage.removeItem("stride_token");
    } else {
        localStorage.setItem("stride_token", token);
        sessionStorage.removeItem("stride_token");
    }
}

export function clearToken(): void {
    sessionStorage.removeitem("stride_token");
    localStorage.removeItem("stride_token");
}

// Generic fetch function
async function request<T>(path: string, options: RequestInit = {}): Promise<T> {
    const token = getToken();

    const headers: Record<string, string> = {
        "Content-Type": "application/json",
        ...(options.headers as Record<string, string>),
    };

    if (token) {
        headers["Authorization"] = `Bearer ${token}`;
    }

    const res = await fetch(`${API_BASE}${path}`, { ...options, headers });

    if (!res.ok) {
        const errorBody = await res.text();
        throw new Error(errorBody || `Request failed (${res.status})`);
    }
    if (res.status === 204) {
        return undefined as T;
    }

    return res.json() as Promise<T>;



}

// --- API Methods ---
export const api =
{
    // Auth
    guestLogin: () =>
        request<AuthResponse>("/auth/guest", { method: "POST" }),

    login: (email: string, password: string) =>
        request<AuthResponse>("/auth/login", {
            method: "POST",
            body: JSON.stringify({ email, password, })
        }),

    register: (name: string, email: string, password: string) =>
        request<AuthResponse>("/auth/register", {
            method: "POST",
            body: JSON.stringify({ name, email, password })
        }),

    getProfile: () => request<Profile>("/profile"),

    getSkills: () => request<Skill[]>("/skills"),

    createSkill: (name: string, priority: PriorityLevel) =>
        request<Skill>("/skills", {
            method: "POST",
            body: JSON.stringify({ name, priority }),
        }),

    deleteSkill: (id: number) =>
        request<void>(`/skills/${id}`, { method: "DELETE" }),

    // Schedule
    getSchedule: (days = 7) =>
        request<ScheduledSession[]>(`/schedule?days=${days}`),

    generateSchedule: (dayOverrides?: Record<string, number>) =>
        request<ScheduledSession[]>("/schedule/generate", {
            method: "POST",
            body: JSON.stringify({ dayOverrides }),
        }),
    completeSession: (id: number) =>
        request<void>(`/schedule/sessions/${id}/complete`, { method: "POST" }),

    postponeSession: (id: number) =>
        request<void>(`/schedule/sessions/${id}/postpone`, { method: "POST" }),

    getPostponementStats: () =>
        request<DayPostponementStat[]>("/schedule/analytics/postponements"),
};