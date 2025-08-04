import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { Router } from '@angular/router'; // ✅ import đúng chỗ
import { StatisticsService } from '../../../../core/api/statistics.service';
import { BookService } from '../../../../core/api/book.service';
import { NzNotificationService } from 'ng-zorro-antd/notification';


@Component({
  selector: 'app-owner-bookings-list',
  standalone: true,
  imports: [CommonModule, FormsModule, NzIconModule], // ✅ bỏ Router ở đây
  templateUrl: './owner-bookings-list.component.html',
  styleUrl: './owner-bookings-list.component.scss',
})
export class OwnerBookingsListComponent implements OnInit {
  listBookings: any[] = [];
  loading = false;
  processingBookingId: string | null = null;

  filter = {
    fromDate: '',
    toDate: '',
    facilityId: '',
    status: undefined as number | null | undefined, 
    customerName: '',
    bookingCode: '',
    customerPhone: '',
    quickView: ''
  };

  constructor(
    private statisticsService: StatisticsService,
    private bookService:BookService,
    private notification: NzNotificationService ,
    private cdr: ChangeDetectorRef,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadBookings();
  }

  loadBookings(): void {
    this.loading = true;

    // 👇 Chuyển null → undefined để tránh lỗi 404 do backend không hiểu
    const requestParams = {
      ...this.filter,
      status: this.filter.status ?? undefined
    };

    this.statisticsService.getOwnerBookings(requestParams).subscribe({
      next: (res) => {
        this.listBookings = res;
        this.loading = false;
      },
      error: (err) => {
        console.error('Lỗi khi lấy danh sách booking:', err);
        this.loading = false;
      }
    });
  }

  getStatusLabel(status: string): string {
    switch (status) {
      case 'Pending': return 'Chờ xác nhận';
      case 'Confirmed': return 'Đã xác nhận';
      case 'Canceled': return 'Đã hủy';
      case 'Completed': return 'Hoàn tất';
      default: return status;
    }
  }

  getStatusClass(status: string): string {
    switch (status) {
      case 'Pending': return 'bg-orange-400';
      case 'Confirmed': return 'bg-blue-500';
      case 'Canceled': return 'bg-red-500';
      case 'Completed': return 'bg-green-500';
      default: return 'bg-gray-400';
    }
  }
  applyQuickFilter(): void {
    const today = new Date();
    const todayStr = today.toISOString().split('T')[0]; // yyyy-mm-dd
    const quick = this.filter.quickView;
  
    // Reset các trường khác
    this.filter.fromDate = '';
    this.filter.toDate = '';
    this.filter.status = undefined;
  
    switch (quick) {
      case 'pending':
        this.filter.status = 1; // Pending
        break;
      case 'confirmed':
        this.filter.status = 2; // Confirmed
        break;
      case 'canceled':
        this.filter.status = 3; // Canceled
        break;
      case 'completed':
        this.filter.status = 4; // Completed
        break;
      case 'todayCompleted':
        this.filter.status = 4; // Completed
        this.filter.fromDate = todayStr;
        this.filter.toDate = todayStr;
        break;
      case 'upcoming':
        this.filter.status = 2; // Confirmed
        this.filter.fromDate = todayStr;
        break;
      case 'all':
        // Không cần lọc gì
        break;
    }
  
    this.loadBookings(); // Gọi lại hàm tải
  }
  
  viewDetail(item: any): void {
    this.router.navigate(['/owner-bookings/detail', item.id]);
  }
  openThisMonthHistory(): void {
    const now = new Date();
    const firstDay = new Date(now.getFullYear(), now.getMonth(), 1).toISOString().split('T')[0];
    const lastDay = new Date(now.getFullYear(), now.getMonth() + 1, 0).toISOString().split('T')[0];

    this.filter.fromDate = firstDay;
    this.filter.toDate = lastDay;
    this.filter.status = undefined;
    this.loadBookings();
  }

  openPendingBookings(): void {
    this.filter = {
      ...this.filter,
      fromDate: '',
      toDate: '',
      status: 1, // Pending
      quickView: ''
    };
    this.loadBookings();
  }
  openTodayConfirmedBookings(): void {
    const today = new Date().toISOString().split('T')[0];
  
    this.filter = {
      ...this.filter,
      fromDate: today,
      toDate: today,
      status: 2, // Confirmed
      quickView: ''
    };
    this.loadBookings();
  }
  
  openConfirmedBookings(): void {
    this.filter = {
      ...this.filter,
      fromDate: '',
      toDate: '',
      status: 2, // Confirmed
      quickView: ''
    };
    this.loadBookings();
  }
  markAsCompleted(bookingId: string): void {
    this.bookService.completeBooking(bookingId).subscribe({
      next: () => {
        this.notification.success('Thành công', 'Đơn đã được đánh dấu là hoàn tất');
        this.loadBookings();
      },
      error: (err) => {
        console.error('Lỗi khi hoàn tất booking:', err);
        this.notification.error('Thất bại', 'Không thể hoàn tất đơn. Vui lòng thử lại sau.');
      }
    });
  }
  
  formatDateForApi(date: Date | string): string {
    if (typeof date === 'string') {
      if (date.match(/^\d{4}-\d{2}-\d{2}$/)) {
        return date;
      }
      date = new Date(date);
    }
    
    const year = date.getFullYear();
    const month = (date.getMonth() + 1).toString().padStart(2, '0');
    const day = date.getDate().toString().padStart(2, '0');
    return `${year}-${month}-${day}`;
  }
  
  confirmBooking(booking: any): void {
    const bookingDate = booking.bookingDate.split('T')[0] || this.formatDateForApi(booking.bookingDate);
    const formattedDate = this.formatDateForApi(booking.bookingDate);
    const body = {
      slotId: booking.slotId,
      date: bookingDate || formattedDate,
      startTime: booking.startTime,
      endTime: booking.endTime,
      note: booking.note,
      finalPrice: booking.finalPrice,
      status: 1
    }
    this.processingBookingId = booking.id;
    this.bookService.updatedBooking(body).subscribe({
      next: () => {
        this.notification.success('Thành công', 'Đơn đã được xác nhận và hoàn tất!');
        this.processingBookingId = null;
        this.loadBookings();
        this.cdr.detectChanges();
      },
      error: () => {
        this.notification.error('Lỗi', 'Không thể xác nhận đơn.');
        this.processingBookingId = null;
      }
    });
  }
}
