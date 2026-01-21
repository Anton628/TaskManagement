
import axios from 'axios';
import type { Task } from '../models/task';
import type { UpdateTaskRequest } from '../models/updateTaskRequest';
import type { PagedResult } from '../models/pagedResult';
import type { TaskSearchRequest } from '../models/taskSearchRequest';

const api = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL
});

export const fetchTasks = async (
  req: TaskSearchRequest
): Promise<PagedResult<Task>> => {
  const res = await api.post('/tasks/filter', req);
  return res.data;
};

export const createTask = async (title: string, description?: string): Promise<Task> => {
  const res = await api.post('/tasks', { title, description });
  return res.data;
};

export const updateTaskStatus = async (id: string, status: string) => {
  await api.patch(`/tasks/${id}/status`, { id, status });
};

export const deleteTask = async (id: string) => {
  await api.delete(`/tasks/${id}`);
};

export const updateTask = async (
  id: string,
  data: UpdateTaskRequest
): Promise<Task> => {
  const res = await api.put(`/tasks/${id}`, data);
  return res.data;
};

