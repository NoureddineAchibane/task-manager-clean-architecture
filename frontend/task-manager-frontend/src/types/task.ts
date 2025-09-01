export enum TaskItemStatus {
  Todo = 0,
  InProgress = 1,
  Done = 2,
  Cancelled = 3
}

export enum Priority {
  Low = 0,
  Medium = 1,
  High = 2,
  Critical = 3
}

export interface TaskDto {
  id: string;
  title: string;
  description: string;
  status: TaskItemStatus;
  priority: Priority;
  dueDate?: string;
  completedAt?: string;
  createdAt: string;
  updatedAt?: string;
  isOverdue: boolean;
}

export interface CreateTaskRequest {
  title: string;
  description: string;
  priority: Priority;
  dueDate?: string;
}

export interface UpdateTaskRequest {
  id: string;
  title: string;
  description: string;
  priority: Priority;
  dueDate?: string;
}

export interface ApiResponse<T> {
  isSuccess: boolean;
  data?: T;
  errorMessage?: string;
  validationErrors: string[];
}

