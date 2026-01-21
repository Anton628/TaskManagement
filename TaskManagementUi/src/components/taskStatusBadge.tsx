import type { TaskStatus } from '../models/task';

const STATUS_CLASS_MAP: Record<TaskStatus, string> = {
  NotStarted: 'task-status-badge--notstarted',
  InProgress: 'task-status-badge--inprogress',
  Completed:  'task-status-badge--completed',
  Cancelled:  'task-status-badge--cancelled',
};

export function TaskStatusBadge({ status }: { status: TaskStatus }) {
  const statusClass =
    STATUS_CLASS_MAP[status] ?? 'task-status-badge--unknown';

  return (
    <span
      className={`task-status-badge ${statusClass}`}
      aria-label={`Status: ${status}`}
      title={status}
    >
      <span className="task-status-badge__dot" />
      {status}
    </span>
  );
}