
import { useEffect, useState } from 'react';
import { useTasks } from '../context/taskContext';

const DEBOUNCE_MS = 400;
const MIN_CHARS = 2;

export function TaskSearchInput() {
  const { searchQuery, setSearchQuery } = useTasks();
  const [input, setInput] = useState(searchQuery ?? '');

  useEffect(() => {
    const handle = setTimeout(() => {
      const q = input.trim();

      if (q === '' || q.length >= MIN_CHARS) {
        if (q !== searchQuery) {
          setSearchQuery(q); // context resets page to 1 on actual change
        }
      }
    }, DEBOUNCE_MS);

    return () => clearTimeout(handle);
  }, [input, searchQuery, setSearchQuery]);

  const onClear = () => {
    setInput('');
    if (searchQuery !== '') {
      setSearchQuery('');
    }
  };

  return (
    <div className="task-search">
      <input
        type="search"
        className="task-search__input"
        placeholder={`Search tasks${MIN_CHARS > 1 ? ` (min ${MIN_CHARS} chars)` : ''}…`}
        value={input}
        onChange={(e) => setInput(e.target.value)}
      />

      {input && (
        <button
          type="button"
          className="task-search__clear"
          onClick={onClear}
          aria-label="Clear search"
        >
          Clear
        </button>
      )}
    </div>
  );
}