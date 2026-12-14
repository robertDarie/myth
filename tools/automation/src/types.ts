export const TASK_STATES = [
  "QUEUED",
  "READY",
  "RUNNING",
  "BUILDING",
  "TESTING",
  "REVIEWING",
  "NEEDS_FIXES",
  "WAITING_FOR_OWNER",
  "WAITING_FOR_QUOTA",
  "BLOCKED",
  "COMPLETED",
  "FAILED",
  "CANCELLED",
] as const;

export type TaskState = (typeof TASK_STATES)[number];
export type AgentName = "cursor" | "codex";
export type PublicationPermission = "none" | "origin-main";

export interface Task {
  id: string;
  title: string;
  description: string;
  priority: number;
  assignedAgent: AgentName;
  dependencies: string[];
  authorizedScope: string;
  acceptanceCriteria: string;
  referenceImages: string[];
  maxAttempts: number;
  runtimeBudgetSeconds: number;
  reviewRequirements: string;
  ownerApprovalRequired: boolean;
  publicationPermission: PublicationPermission;
  state: TaskState;
  attempt: number;
  parentTaskId: string | null;
  corrective: string;
  resultSummary: string;
  blockedReason: string;
  createdAt: string;
  updatedAt: string;
  startedAt: string | null;
  finishedAt: string | null;
  sortOrder: number;
  retryAfter: string | null;
}

export interface TaskDraft {
  title: string;
  description: string;
  priority?: number;
  assignedAgent?: AgentName;
  dependencies?: string[];
  authorizedScope?: string;
  acceptanceCriteria?: string;
  referenceImages?: string[];
  maxAttempts?: number;
  runtimeBudgetSeconds?: number;
  reviewRequirements?: string;
  ownerApprovalRequired?: boolean;
  publicationPermission?: PublicationPermission;
}

export interface AgentProbe {
  name: AgentName;
  state: "AVAILABLE" | "UNAVAILABLE";
  version: string;
  auth: string;
  reason: string;
  command: string;
}

export interface ReviewPayload {
  verdict: "accept" | "needs_fixes";
  summary: string;
  defects: { category: string; detail: string }[];
  imagesIngested: string[];
  acceptanceRecommendation: "recommend" | "withhold";
}

export interface StoredReview {
  id: string;
  taskId: string;
  at: string;
  verdict: string;
  summary: string;
  defects: { category: string; detail: string }[];
  imagesIngested: string[];
  ingestionOk: boolean;
  ingestionReason: string;
  recommendation: string;
  ownerDecision: string;
  ownerNote: string;
}

export interface OvernightConfig {
  enabled: boolean;
  startTime: string;
  stopTime: string;
  maxDurationMinutes: number;
  maxRetries: number;
  taskSelection: string;
  workingDirectories: string[];
  publication: PublicationPermission;
  enabledAt: string | null;
  sessionStartedAt: string | null;
}

export interface ControlState {
  mode: "stopped" | "running" | "pause_after_current" | "overnight";
  overnight: OvernightConfig;
  activeRunId: string | null;
}
