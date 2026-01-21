
import { createContext, useContext, useEffect, useState } from 'react';
import { type Task, type TaskStatus } from '../models/task';
import * as api from '../api/taskApi';
import type { TaskOrdering } from '../models/taskOrdering';

interface TaskContextType {
  tasks: Task[];
  
  paging: {
    total: number;
    page: number;
    pageSize: number;
    totalPages: number;
    hasPrevious: boolean;
    hasNext: boolean;
  };
  setPage: (p: number) => void;
  setPageSize: (ps: number) => void;

  searchQuery: string;
  setSearchQuery: (q: string) => void;
  
  selectedStatuses: TaskStatus[];
  setSelectedStatuses: (s: TaskStatus[]) => void;
  
  orderings: TaskOrdering[];
  setOrderings: (o: TaskOrdering[]) => void;

  addTask: (title: string, description?: string) => Promise<Task>;
  updateStatus: (id: string, status: TaskStatus) => Promise<void>;
  removeTask: (id: string) => Promise<void>;
  editTask: (id: string, title: string, description?: string) => Promise<Task>;

  reload: () => Promise<void>;
}

const DEFAULT_PAGE_SIZE = 10;
const TaskContext = createContext<TaskContextType | null>(null);

export const TaskProvider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const [tasks, setTasks] = useState<Task[]>([]);
  const [searchQuery, _setSearchQuery] = useState('');
  
  const [paging, setPaging] = useState({
    total: 0,
    page: 1,
    pageSize: DEFAULT_PAGE_SIZE,
    totalPages: 1,
    hasPrevious: false,
    hasNext: false,
  });

  const [selectedStatuses, _setSelectedStatuses] = useState<TaskStatus[]>([]);
  const [orderings, _setOrderings] = useState<TaskOrdering[]>([]);
  
  const reload = async () => {
    const result = await api.fetchTasks({
      searchTerm: searchQuery || undefined,   
      statuses: selectedStatuses.length ? selectedStatuses : undefined,
      orderings: orderings.length ? orderings : undefined,   
      page: paging.page,
      pageSize: paging.pageSize,

    });

    setTasks(result.items);
    
    setPaging({
      total: result.total,
      page: result.page,
      pageSize: result.pageSize,
      totalPages: result.totalPages,
      hasPrevious: result.hasPrevious,
      hasNext: result.hasNext,
    });
  };

  
  useEffect(() => {
    reload();
  }, [searchQuery, selectedStatuses, orderings, paging.page, paging.pageSize]);

  const setPage = (page: number) => {
    setPaging((p) => ({ ...p, page }));
  };

  const setPageSize = (pageSize: number) => {
    setPaging((p) => ({ ...p, pageSize, page: 1 }));
  };
  
  const setSearchQuery = (q: string) => {
    _setSearchQuery(prev => {
      if (prev === q) return prev;
      setPaging(p => ({ ...p, page: 1 }));
      return q;
  })};

  const setSelectedStatuses = (statuses: TaskStatus[]) => {
    _setSelectedStatuses((prev) => {
    if (
      prev.length === statuses.length &&
      prev.every((s) => statuses.includes(s))
    ) {
      return prev;
    }

    setPaging((p) => ({ ...p, page: 1 }));
    return statuses;
  })};

  const setOrderings = (next: TaskOrdering[]) => {
    _setOrderings((prev) => {
    const same =
      prev.length === next.length &&
      prev.every(
        (o, i) =>
          o.field === next[i]?.field &&
          o.direction === next[i]?.direction
      );

    if (same) return prev;

    setPaging((p) => ({ ...p, page: 1 }));
    return next;
  })};

  const addTask = async (title: string, description?: string) => {
    const task = await api.createTask(title, description);
    setPage(1);
    await reload();
    return task;
  };

  const updateStatus = async (id: string, status: TaskStatus) => {
    await api.updateTaskStatus(id, status);
    setPage(1);
    await reload();
  };

  const removeTask = async (id: string) => {
    await api.deleteTask(id);
    setPage(1);
    await reload();
  };

  const editTask = async (id: string, title: string, description?: string) => {
    const updated = await api.updateTask(id, { title, description });
    setPage(1);
    await reload();
    return updated;
  };

  return (
    <TaskContext.Provider 
      value={{ 
        tasks,
        reload, 
        paging,
        searchQuery,
        setSearchQuery,
        setPage,
        setPageSize,
        selectedStatuses,
        setSelectedStatuses,
        orderings, 
        setOrderings,
        addTask, 
        updateStatus, 
        removeTask, 
        editTask 
      }}>
      {children}
    </TaskContext.Provider>
  );
};

export const useTasks = () => {
  const ctx = useContext(TaskContext);
  if (!ctx) throw new Error('useTasks must be used within TaskProvider');
  return ctx;
};
