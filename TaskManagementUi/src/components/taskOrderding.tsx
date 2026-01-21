import { useTasks } from '../context/taskContext';
import type { TaskOrderField } from '../models/taskOrdering';

const AVAILABLE_FIELDS: TaskOrderField[] = [
  'Created',
  'Title',
  'Status',
  'Description'
];

const FIELD_LABELS: Record<TaskOrderField, string> = {
  Created: 'Created',
  Title: 'Title',
  Status: 'Status',
  Description: 'Description'
};

export function TaskOrderingEditor() {
  const { orderings, setOrderings } = useTasks();

  const isUsed = (field: TaskOrderField) =>
    orderings.some((o) => o.field === field);

  const addOrdering = (field: TaskOrderField) => {
    if (isUsed(field)) return;

    setOrderings([
      ...orderings,
      { field, direction: 'Asc' },
    ]);
  };

  const toggleDirection = (idx: number) => {
    const next = [...orderings];
    next[idx] = {
      ...next[idx],
      direction: next[idx].direction === 'Asc' ? 'Desc' : 'Asc',
    };
    setOrderings(next);
  };

  const remove = (idx: number) => {
    setOrderings(orderings.filter((_, i) => i !== idx));
  };

  return (
    <section>
    <div className="task-ordering__header">
      <legend className="task-ordering__legend">
        Order By
      </legend>
    </div>
    <div className="task-ordering">
      <select
        onChange={(e) => {
          addOrdering(e.target.value as TaskOrderField);
          e.currentTarget.value = '';
        }}
        value=""
      >
        <option value="">Add ordering…</option>
        {AVAILABLE_FIELDS.map((f) => (
          <option key={f} value={f} disabled={isUsed(f)}>
            {FIELD_LABELS[f]}
          </option>
        ))}
      </select>

      {orderings.length > 0 && (
        <div className="task-ordering__list">
          {orderings.map((o, idx) => (
            <div key={o.field} className="task-ordering__item">
              <span className="task-ordering__item-label">
                {idx + 1}. {FIELD_LABELS[o.field]}
              </span>

              <button
                type="button"
                className="task-ordering__btn"
                onClick={() => toggleDirection(idx)}
              >
                {o.direction}
              </button>

              <button
                type="button"
                className="task-ordering__btn task-ordering__btn--remove"
                onClick={() => remove(idx)}
                aria-label={`Remove ordering ${FIELD_LABELS[o.field]}`}
              >
                ✕
              </button>
            </div>
          ))}
        </div>
      )}
    </div>
    </section>
  );
}