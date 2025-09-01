import React from 'react';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Badge } from '@/components/ui/badge';
import { TaskDto, TaskItemStatus, Priority } from '../types/task';
import { Calendar, Clock, Edit, Trash2 } from 'lucide-react';

interface TaskCardProps {
  task: TaskDto;
  onEdit: (task: TaskDto) => void;
  onDelete: (id: string) => void;
  onStatusChange: (id: string, status: TaskItemStatus) => void;
}

const getStatusColor = (status: TaskItemStatus): string => {
  switch (status) {
    case TaskItemStatus.Todo:
      return 'bg-gray-100 text-gray-800';
    case TaskItemStatus.InProgress:
      return 'bg-blue-100 text-blue-800';
    case TaskItemStatus.Done:
      return 'bg-green-100 text-green-800';
    case TaskItemStatus.Cancelled:
      return 'bg-red-100 text-red-800';
    default:
      return 'bg-gray-100 text-gray-800';
  }
};

const getPriorityColor = (priority: Priority): string => {
  switch (priority) {
    case Priority.Low:
      return 'bg-green-100 text-green-800';
    case Priority.Medium:
      return 'bg-yellow-100 text-yellow-800';
    case Priority.High:
      return 'bg-orange-100 text-orange-800';
    case Priority.Critical:
      return 'bg-red-100 text-red-800';
    default:
      return 'bg-gray-100 text-gray-800';
  }
};

const getStatusText = (status: TaskItemStatus): string => {
  switch (status) {
    case TaskItemStatus.Todo:
      return 'To Do';
    case TaskItemStatus.InProgress:
      return 'In Progress';
    case TaskItemStatus.Done:
      return 'Done';
    case TaskItemStatus.Cancelled:
      return 'Cancelled';
    default:
      return 'Unknown';
  }
};

const getPriorityText = (priority: Priority): string => {
  switch (priority) {
    case Priority.Low:
      return 'Low';
    case Priority.Medium:
      return 'Medium';
    case Priority.High:
      return 'High';
    case Priority.Critical:
      return 'Critical';
    default:
      return 'Unknown';
  }
};

export const TaskCard: React.FC<TaskCardProps> = ({ task, onEdit, onDelete, onStatusChange }) => {
  const formatDate = (dateString: string) => {
    return new Date(dateString).toLocaleDateString();
  };

  const getNextStatus = (currentStatus: TaskItemStatus): TaskItemStatus | null => {
    switch (currentStatus) {
      case TaskItemStatus.Todo:
        return TaskItemStatus.InProgress;
      case TaskItemStatus.InProgress:
        return TaskItemStatus.Done;
      case TaskItemStatus.Done:
        return TaskItemStatus.Todo;
      case TaskItemStatus.Cancelled:
        return TaskItemStatus.Todo;
      default:
        return null;
    }
  };

  const getStatusButtonText = (currentStatus: TaskItemStatus): string => {
    const nextStatus = getNextStatus(currentStatus);
    if (!nextStatus) return '';
    return `Mark as ${getStatusText(nextStatus)}`;
  };

  const nextStatus = getNextStatus(task.status);

  return (
    <Card className={`w-full ${task.isOverdue ? 'border-red-500 bg-red-50' : ''}`}>
      <CardHeader>
        <div className="flex justify-between items-start">
          <div className="flex-1">
            <CardTitle className="text-lg">{task.title}</CardTitle>
            <CardDescription className="mt-1">{task.description}</CardDescription>
          </div>
          <div className="flex gap-2 ml-4">
            <Button
              variant="outline"
              size="sm"
              onClick={() => onEdit(task)}
            >
              <Edit className="h-4 w-4" />
            </Button>
            <Button
              variant="outline"
              size="sm"
              onClick={() => onDelete(task.id)}
            >
              <Trash2 className="h-4 w-4" />
            </Button>
          </div>
        </div>
      </CardHeader>
      <CardContent>
        <div className="flex flex-wrap gap-2 mb-4">
          <Badge className={getStatusColor(task.status)}>
            {getStatusText(task.status)}
          </Badge>
          <Badge className={getPriorityColor(task.priority)}>
            {getPriorityText(task.priority)}
          </Badge>
          {task.isOverdue && (
            <Badge className="bg-red-100 text-red-800">
              Overdue
            </Badge>
          )}
        </div>

        <div className="flex flex-col gap-2 text-sm text-gray-600">
          <div className="flex items-center gap-2">
            <Calendar className="h-4 w-4" />
            <span>Created: {formatDate(task.createdAt)}</span>
          </div>
          {task.dueDate && (
            <div className="flex items-center gap-2">
              <Clock className="h-4 w-4" />
              <span>Due: {formatDate(task.dueDate)}</span>
            </div>
          )}
          {task.completedAt && (
            <div className="flex items-center gap-2">
              <Clock className="h-4 w-4" />
              <span>Completed: {formatDate(task.completedAt)}</span>
            </div>
          )}
        </div>

        {nextStatus && (
          <div className="mt-4">
            <Button
              onClick={() => onStatusChange(task.id, nextStatus)}
              className="w-full"
            >
              {getStatusButtonText(task.status)}
            </Button>
          </div>
        )}
      </CardContent>
    </Card>
  );
};

