import { useMemo, useState } from 'react';
import { useTasks } from '../context/taskContext';
import type { Task } from '../models/task';

type CreateTaskFormProps = {
  onCreated?: (task: Task) => void;
  onCancel?: () => void;
  autoFocusTitle?: boolean;
  maxTitleLength?: number;
  maxDescriptionLength?: number;
  className?: string;
};

export function CreateTaskForm({
  onCreated,
  onCancel,
  autoFocusTitle = true,
  maxTitleLength = 100,
  maxDescriptionLength = 1000,
  className
}: CreateTaskFormProps) {
  const { addTask } = useTasks();

  const [title, setTitle] = useState('');
  const [description, setDescription] = useState('');
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [touched, setTouched] = useState(false);

  const isTitleValid = useMemo(() => title.trim().length > 0, [title]);
  const showTitleError = touched && !isTitleValid;

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError(null);
    setTouched(true);

    const trimmedTitle = title.trim();
    if (!trimmedTitle) {
      setError('Title is required.');
      return;
    }

    setSaving(true);
    try {
      const created = await addTask(
        trimmedTitle,
        description.trim() ? description : undefined
      );
      onCreated?.(created);
      setTitle('');
      setDescription('');
      setTouched(false);
      onCancel?.();
    } catch (err: any) {
      const msg =
        err?.response?.data?.message ??
        err?.response?.data?.error ??
        err?.message ??
        'Failed to create task.';
      setError(msg);
    } finally {
      setSaving(false);
    }
  };

  return (
    <form
      onSubmit={handleSubmit}
      className={`task-form ${className ?? ''}`}
      aria-labelledby="create-task-title-label"
      noValidate
    >
      {/* Title */}
      <div className="task-form__field">
        <label id="create-task-title-label" htmlFor="create-task-title">Title</label>
        <input
          id="create-task-title"
          value={title}
          onChange={(e) => setTitle(e.target.value)}
          onBlur={() => setTouched(true)}
          maxLength={maxTitleLength}
          required
          autoFocus={autoFocusTitle}
          aria-invalid={showTitleError}
          aria-describedby={showTitleError ? 'create-task-title-error' : undefined}
          placeholder="Enter task title"
        />
        {showTitleError && (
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
        <label htmlFor="create-task-description">Description</label>
        <textarea
          id="create-task-description"
          value={description}
          onChange={(e) => setDescription(e.target.value)}
          maxLength={maxDescriptionLength}
          rows={4}
          placeholder="Optional description"
        />
        <div className="task-form__counter">
          {description.length}/{maxDescriptionLength}
        </div>
      </div>

      {/* Server error */}
      {error && (
        <div role="alert" className="task-form__error">
          {error}
        </div>
      )}

      {/* Actions */}
      <div className="task-form__actions">
        <button type="submit" disabled={saving || !isTitleValid}>
          {saving ? 'Creating…' : 'Create'}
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