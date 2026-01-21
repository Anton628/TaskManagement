
export type TaskStatus = 'NotStarted' | 'InProgress' | 'Completed' | 'Cancelled';

export interface Task {
  id: string;
  title: string;
  description?: string;
  status: TaskStatus;
  created: string;
}


export const TASK_STATUS_LABEL: Record<TaskStatus, string> = {
  NotStarted: 'Not Started',
  InProgress: 'In Progress',
  Completed: 'Completed',
  Cancelled: 'Cancelled',
};


export const ALLOWED_TRANSITIONS: Readonly<Record<TaskStatus, readonly TaskStatus[]>> = {
  NotStarted: ['InProgress', 'Cancelled'],
  InProgress: ['Completed', 'Cancelled'],
  Completed: [],
  Cancelled: [],
} as const;


export function canTransition(from: TaskStatus, to: TaskStatus): boolean {
  return from === to || ALLOWED_TRANSITIONS[from].includes(to);
}
