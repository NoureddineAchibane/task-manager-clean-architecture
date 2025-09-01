import { TaskDto, CreateTaskRequest, UpdateTaskRequest, TaskItemStatus } from '../types/task';

const API_BASE_URL = 'http://localhost:5000/api';

class TaskService {
  private async fetchApi<T>(endpoint: string, options?: RequestInit): Promise<T> {
    const response = await fetch(`${API_BASE_URL}${endpoint}`, {
      headers: {
        'Content-Type': 'application/json',
        ...options?.headers,
      },
      ...options,
    });

    if (!response.ok) {
      throw new Error(`HTTP error! status: ${response.status}`);
    }

    return response.json();
  }

  async getAllTasks(): Promise<TaskDto[]> {
    return this.fetchApi<TaskDto[]>('/tasks');
  }

  async getTaskById(id: string): Promise<TaskDto> {
    return this.fetchApi<TaskDto>(`/tasks/${id}`);
  }

  async createTask(task: CreateTaskRequest): Promise<TaskDto> {
    return this.fetchApi<TaskDto>('/tasks', {
      method: 'POST',
      body: JSON.stringify(task),
    });
  }

  async updateTask(task: UpdateTaskRequest): Promise<TaskDto> {
    return this.fetchApi<TaskDto>(`/tasks/${task.id}`, {
      method: 'PUT',
      body: JSON.stringify(task),
    });
  }

  async updateTaskStatus(id: string, status: TaskItemStatus): Promise<TaskDto> {
    return this.fetchApi<TaskDto>(`/tasks/${id}/status`, {
      method: 'PATCH',
      body: JSON.stringify(status),
    });
  }

  async deleteTask(id: string): Promise<void> {
    await this.fetchApi<void>(`/tasks/${id}`, {
      method: 'DELETE',
    });
  }
}

export const taskService = new TaskService();

