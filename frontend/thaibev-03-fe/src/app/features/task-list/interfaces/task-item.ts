
export interface TaskApiResponse {
  taskId: number;
  taskName: string;
  requestReason: string;
  taskStatusId: number;
  taskStatus: string; 
}

export interface TaskItem extends TaskApiResponse {
  selected: boolean;
}

export interface UpdateTaskStatusItem {
  taskId: number;
  taskStatusId: number;
}

export interface UpdateTaskStatusRequest {
  taskItems: UpdateTaskStatusItem[];
  justification: string;
}