import { useState } from 'react';
import { useTasks } from '../context/taskContext';
import type { Task } from '../models/task';
import { EditTaskForm } from './taskEditForm';
import { CreateTaskForm } from './taskCreateForm';
import { TaskStatusBadge } from './taskStatusBadge';
import { formatDate } from '../utils/date';
import { TaskSearchInput } from './taskSearchInput';
import { PageSizeSelect, Pagination } from './pagination';
import { TaskStatusFilter } from './taskStatusFilter';
import { TaskOrderingEditor } from './taskOrderding';

export function TaskList() {
  const { tasks, paging, setPage, setPageSize } = useTasks();
  const [showCreate, setShowCreate] = useState(false);

  return (
    <div className="task-list">
      <div className="task-toolbar">
        <TaskSearchInput />
        <TaskStatusFilter />
        <TaskOrderingEditor />
      </div>

      <div className="task-list__header">
        <h3>Tasks</h3>
        {!showCreate ? (
          <button onClick={() => setShowCreate(true)}>New Task</button>
        ) : (
          <button onClick={() => setShowCreate(false)}>Close</button>
        )}
      </div>

      {showCreate && (
        <div className="task-create">
          <h4>Create Task</h4>
          <CreateTaskForm
            onCreated={() => setShowCreate(false)}
            onCancel={() => setShowCreate(false)}
          />
        </div>
      )}

      {!tasks.length && <div>No tasks yet.</div>}

      {tasks.map((t) => (
        <TaskRow key={t.id} task={t} />
      ))}

      <Pagination
        page={paging.page}
        totalPages={paging.totalPages}
        hasPrevious={paging.hasPrevious}
        hasNext={paging.hasNext}
        onPageChange={setPage}
      />

      <PageSizeSelect
        value={paging.pageSize}
        onChange={setPageSize}
      />
    </div>
  );
}

function TaskRow({ task }: { task: Task }) {
  const [editing, setEditing] = useState(false);
  const { removeTask } = useTasks();

  if (editing) {
    return (
      <div className="task-card task-card--editing">
        <div className="task-card__top">
          <h4>Edit Task</h4>
          <TaskStatusBadge status={task.status} />
        </div>
        <EditTaskForm
          task={task}
          onSaved={() => setEditing(false)}
          onCancel={() => setEditing(false)}
        />
      </div>
    );
  }

  return (
    <div className="task-card">
      <div className="task-card__content">
        <div>
          <div className="task-card__title">{task.title}</div>

          {task.description && (
            <div className="task-card__description">{task.description}</div>
          )}

          <TaskStatusBadge status={task.status} />

          <div className="task-card__meta">
            Created: {formatDate(task.created)}
          </div>
        </div>

        <div className="task-card__actions">         
          <button
            type="button"
            className="task-action-btn task-action-btn--edit"
            onClick={() => setEditing(true)}
          >
            Edit
          </button>

          <button
            type="button"
            className="task-action-btn task-action-btn--delete"
            onClick={() => removeTask(task.id)}
          >
            Delete
          </button>
        </div>
      </div>
    </div>
  );
}