import { useTasks } from '../context/taskContext';
import type { TaskStatus } from '../models/task';

const ALL_STATUSES: TaskStatus[] = [
  'NotStarted',
  'InProgress',
  'Completed',
  'Cancelled',
];

export function TaskStatusFilter() {
  const { selectedStatuses, setSelectedStatuses } = useTasks();

  const toggleStatus = (status: TaskStatus) => {
    if (selectedStatuses.includes(status)) {
      setSelectedStatuses(selectedStatuses.filter((s) => s !== status));
    } else {
      setSelectedStatuses([...selectedStatuses, status]);
    }
  };

  const clear = () => {
    setSelectedStatuses([]);
  };

  return (
    <fieldset className="task-status-filter">
      <div className="task-status-filter__header">
        <legend className="task-status-filter__legend">
            Status
        </legend>

        {selectedStatuses.length > 0 && (
          <button
            type="button"
            className="task-status-filter__clear"
            onClick={clear}
          >
            Clear status filter
          </button>
        )}
      </div>
      
      <div className="task-status-filter__options">
        {ALL_STATUSES.map((status) => (
          <label key={status} className="task-status-filter__option">
            <input
              type="checkbox"
              checked={selectedStatuses.includes(status)}
              onChange={() => toggleStatus(status)}
            />
            {status}
          </label>
        ))}
      </div>
    </fieldset>
  );
}