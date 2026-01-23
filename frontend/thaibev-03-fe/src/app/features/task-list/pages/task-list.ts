import { CommonModule } from '@angular/common';
import { Component, ElementRef, inject, ViewChild, ChangeDetectorRef, signal, computed } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { TaskService } from '../services/services/task.service';
import { TaskItem } from '../interfaces/task-item';

@Component({
  selector: 'app-task-list',
  imports: [CommonModule, FormsModule],
  templateUrl: './task-list.html',
  styleUrl: './task-list.css',
})
export class TaskList {
  private taskService = inject(TaskService);
  private cdr = inject(ChangeDetectorRef);

  @ViewChild('approveModal') approveModal!: ElementRef<HTMLDialogElement>;
  @ViewChild('rejectModal') rejectModal!: ElementRef<HTMLDialogElement>;

  tasks = signal<TaskItem[]>([]);
  inputjustification = signal<string>('');

  selectedItems = computed(() =>
    this.tasks().filter(task => task.selected)
  );

  pendingTasks = computed(() =>
    this.tasks().filter(task => task.taskStatusId === 1)
  );

  isAllPendingSelected = computed(() => {
    const pending = this.pendingTasks();
    return pending.length > 0 && pending.every(task => task.selected);
  });

  ngOnInit() {
    this.loadTasks();
  }

  loadTasks() {
    this.taskService.getTasks().subscribe({
      next: data => {
        this.tasks.set(
          data.map(item => ({
            ...item,
            selected: false
          }))
        );
      },
      error: err => console.error('Error fetching tasks:', err),
    });
  }

  toggleSelectAllPending(event: Event) {
    const isChecked = (event.target as HTMLInputElement).checked;

    this.tasks.update(Tasklist =>
      Tasklist.map(task =>
        task.taskStatusId === 1 ? { ...task, selected: isChecked } : task
      )
    );
  }

  toggleOne(taskId: number, event: Event) {
    const isChecked = (event.target as HTMLInputElement).checked;

    this.tasks.update(Tasklist =>
      Tasklist.map(task =>
        task.taskId === taskId ? { ...task, selected: isChecked } : task
      )
    );
  }

  openApproveModal() {
    if (this.selectedItems().length === 0) {
      alert('กรุณาเลือกรายการที่ต้องการอนุมัติก่อน');
      return;
    }
    this.inputjustification.set('');
    this.approveModal.nativeElement.showModal();
  }

  openRejectModal() {
    if (this.selectedItems().length === 0) {
      alert('กรุณาเลือกรายการที่ต้องการปฏิเสธก่อน');
      return;
    }
    this.inputjustification.set('');
    this.rejectModal.nativeElement.showModal();
  }

  confirmApprove() {
    const payload = {
      taskItems: this.selectedItems().map(task => ({
        taskId: task.taskId,
        taskStatusId: 2
      })),
      justification: this.inputjustification().trim()
    };
    // console.log('payload:', payload);
    
    // call API
    this.taskService.updateTaskStatuses(payload).subscribe({
      next: () => {
        this.loadTasks();           
        this.approveModal.nativeElement.close();
        alert('บันทึกข้อมูลสำเร็จ');
      },
      error: (err) => {
        alert('เกิดข้อผิดพลาด กรุณาลองใหม่');
      }
     });
  }

  confirmReject() {
    const payload = {
      taskItems: this.selectedItems().map(task => ({
        taskId: task.taskId,
        taskStatusId: 3
      })),
      justification: this.inputjustification().trim()
    };
    // console.log(this.tasks());

    // call API
    this.taskService.updateTaskStatuses(payload).subscribe({
      next: () => {
        this.loadTasks();           
        this.rejectModal.nativeElement.close();
        alert('บันทึกข้อมูลสำเร็จ');
      },
      error: (err) => {
        alert('เกิดข้อผิดพลาด กรุณาลองใหม่');
      }
     });
    
  }
}
