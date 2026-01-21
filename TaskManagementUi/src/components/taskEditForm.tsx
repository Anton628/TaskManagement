import { useEffect, useMemo, useState } from 'react';
import {
  ALLOWED_TRANSITIONS,
  canTransition,
  TASK_STATUS_LABEL,
  type Task,
  type TaskStatus
} from '../models/task';
import { useTasks } from '../context/taskContext';

type EditTaskFormProps = {
  task: Task;
  onSaved?: (updated: Task) => void;
  onCancel?: () => void;
  autoFocusTitle?: boolean;
  maxTitleLength?: number;
  maxDescriptionLength?: number;
  className?: string;
};

export function EditTaskForm({
  task,
  onSaved,
  onCancel,
  autoFocusTitle = true,
  maxTitleLength = 100,
  maxDescriptionLength = 1000,
  className
}: EditTaskFormProps) {
  const { editTask, updateStatus } = useTasks();

  const [title, setTitle] = useState(task.title);
  const [description, setDescription] = useState(task.description ?? '');
  const [status, setStatus] = useState<TaskStatus>(task.status);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    setTitle(task.title);
    setDescription(task.description ?? '');
    setStatus(task.status);
  }, [task.id]);

  const isTitleValid = useMemo(() => title.trim().length > 0, [title]);

  const isContentDirty = useMemo(
    () =>
      title !== task.title ||
      (description ?? '') !== (task.description ?? ''),
    [title, description, task.title, task.description]
  );

  const isStatusDirty = status !== task.status;

  const allowedFromCurrent = ALLOWED_TRANSITIONS[task.status];
  const hasTransitions = allowedFromCurrent.length > 0;

  const statusOptions: TaskStatus[] = useMemo(() => {
    const nexts = new Set<TaskStatus>([task.status, ...allowedFromCurrent]);
    return Array.from(nexts);
  }, [task.status, allowedFromCurrent]);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError(null);

    const trimmedTitle = title.trim();
    if (!trimmedTitle) {
      setError('Title is required.');
      return;
    }

    if (isStatusDirty && !canTransition(task.status, status)) {
      setError(`Invalid status transition from ${task.status} to ${status}.`);
      return;
    }

    setSaving(true);
    try {
      let updated = task;

      if (isContentDirty) {
        updated = await editTask(
          task.id,
          trimmedTitle,
          description.trim() ? description : undefined
        );
      }

      if (isStatusDirty) {
        await updateStatus(task.id, status);
        updated = { ...updated, status };
      }

      onSaved?.(updated);
      onCancel?.();
    } catch (err: any) {
      const msg =
        err?.response?.data?.message ??
        err?.response?.data?.error ??
        err?.message ??
        'Failed to save changes.';
      setError(msg);
    } finally {
      setSaving(false);
    }
  };

  const nothingToSave = !isContentDirty && !isStatusDirty;

  return (
    <form
      onSubmit={handleSubmit}
      className={`task-form ${className ?? ''}`}
      aria-labelledby={`edit-task-${task.id}-title-label`}
      noValidate
    >
      {/* Title */}
      <div className="task-form__field">
        <label
          id={`edit-task-${task.id}-title-label`}
          htmlFor={`edit-task-${task.id}-title`}
        >
          Title
        </label>
        <input
          id={`edit-task-${task.id}-title`}
          value={title}
          onChange={(e) => setTitle(e.target.value)}
          maxLength={maxTitleLength}
          required
          autoFocus={autoFocusTitle}
          aria-invalid={!isTitleValid}
          aria-describedby={!isTitleValid ? 'create-task-title-error' : undefined}
        />
        {!isTitleValid && (
          <div id="create-task-title-error" role="alert" className="task-form__error">
            Title is required.
          </div>
        )}
        <div className="task-form__counter">
          {title.length}/{maxTitleLength}
        </div>
      </div>

      {/* Description */}
      <div className="task-form__field">
        <label htmlFor={`edit-task-${task.id}-description`}>Description</label>
        <textarea
          id={`edit-task-${task.id}-description`}
          value={description}
          onChange={(e) => setDescription(e.target.value)}
          maxLength={maxDescriptionLength}
          rows={4}
        />
        <div className="task-form__counter">
          {description.length}/{maxDescriptionLength}
        </div>
      </div>

      {/* Status */}
      <div className="task-form__field">
        <label htmlFor={`edit-task-${task.id}-status`}>Status</label>
        <select
          id={`edit-task-${task.id}-status`}
          value={status}
          onChange={(e) => setStatus(e.target.value as TaskStatus)}
          disabled={!hasTransitions}
          title={
            hasTransitions
              ? `Allowed: ${allowedFromCurrent.join(', ')}`
              : 'No further transitions allowed'
          }
        >
          {statusOptions.map((opt) => (
            <option
              key={opt}
              value={opt}
              disabled={!canTransition(task.status, opt)}
            >
              {TASK_STATUS_LABEL[opt]}
            </option>
          ))}
        </select>

        {!hasTransitions && (
          <div className="task-form__hint">
            Completed / Cancelled tasks cannot transition.
          </div>
        )}
      </div>

      {/* Error */}
      {error && (
        <div role="alert" className="task-form__error">
          {error}
        </div>
      )}

      {/* Actions */}
      <div className="task-form__actions">
        <button type="submit" disabled={saving || !isTitleValid || nothingToSave}>
          {saving ? 'Saving…' : 'Save'}
        </button>
        {onCancel && (
          <button type="button" onClick={onCancel} disabled={saving}>
            Cancel
          </button>
        )}
      </div>
    </form>
  );
}