
export type SortDirection = 'Asc' | 'Desc';

export type TaskOrderField =
  | 'Created'
  | 'Title'
  | 'Description'
  | 'Status';

export interface TaskOrdering {
  field: TaskOrderField;
  direction: SortDirection;
}
