// 1 = Core, 2 = Builder, 3 = Maintainer.
export type PriorityLevel = 1 | 2 | 3;
// 0 = Pending, 1 = Completed, 2 = Completed. 
export type SessionStatus = 0 | 1 | 2;

export interface AuthResponse {
    token: string;
    expiresAt: string; // ISO date string forom .NET backend
    userId: string;
    name: string;
    email: string;
}

export interface Profile {
    userId: string;
    name: string;
    email: string;
    age: number;
    weekdayAvailableMinutes: number;
    weekendAvailableMinutes: number;
    holidaysAvailable: boolean;
    weekendsAvailable: boolean;
    customDailyMinutes: Record<string, number> | null;
}

export interface Skill {
    id: number;
    name: string;
    priority: PriorityLevel;
    urgencyLevel: number;
    lastPracticed: string | null;
    minutesInvested: number;
    minutesDebt: number;
}

export interface ScheduledSession {
    id: number;
    skillId: number;
    skillName: string;
    priorityLevel: PriorityLevel;
    scheduledDate: string; // "YYYY-MM-DD"
    durationMinutes: number;
    status: SessionStatus;
    completedAt: string | null;
}

export interface DayPostponementStat {
    dayOfWeek: number;
    totalSessions: number;
    posponedSessions: number;
    postponementRate: number;
}