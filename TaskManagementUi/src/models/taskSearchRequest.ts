import type { TaskStatus } from "./task";
import type { TaskOrdering } from "./taskOrdering";

export interface TaskSearchRequest {
  searchTerm?: string;
  statuses?: TaskStatus[];
  orderings?: TaskOrdering[];
  page: number;
  pageSize: number;
}
