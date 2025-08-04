import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { BookService } from '../../../core/api/book.service';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-history-detail',
  standalone: true,
  imports: [
    RouterLink,
    CommonModule,
  ],
  templateUrl: './history-detail.component.html',
  styleUrl: './history-detail.component.scss'
})
export class HistoryDetailComponent implements OnInit {
  historyDetail: any;

  constructor(
    private route: ActivatedRoute,
    private bookService: BookService,
    private notification: NzNotificationService
  ) {}

  ngOnInit(): void {
    const bookingId = this.route.snapshot.paramMap.get('id');
    if (bookingId) {
      this.bookService.getBookingById(bookingId).subscribe({
        next: (res) => {
          this.historyDetail = res.data;
        },
        error: () => {
          this.notification.error('Lỗi!', 'Không thể lấy chi tiết đặt sân!');
        }
      });
    }
  }

  getStatusLabel(status: string): string {
    switch (status) {
      case 'Pending': return 'Đang chờ xác nhận';
      case 'Booked': return 'Đã đặt';
      default: return '';
    }
  }

  getStatusClass(status: string): string {
    switch (status) {
      case 'Pending': return 'text-orange-500';
      case 'Booked': return 'text-blue-600';
      default: return '';
    }
  }
}
