import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { TaskItem, UpdateTaskStatusRequest } from '../../interfaces/task-item';

@Injectable({
  providedIn: 'root',
})
export class TaskService {
  // จริงๆต้องทำ  httpClient เป็น service กลางอันนี้งานรีบนะครับ ^^
  private http = inject(HttpClient);
  private apiUrl = '/api/TaskLists';

  getTasks(): Observable<TaskItem[]> {
    return this.http.get<TaskItem[]>(this.apiUrl);
  }

  updateTaskStatuses(payload: UpdateTaskStatusRequest): Observable<void> {
    return this.http.post<void>(this.apiUrl, payload);
  }

}
