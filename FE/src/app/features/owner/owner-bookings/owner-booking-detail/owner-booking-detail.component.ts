import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { BookService } from '../../../../core/api/book.service';

@Component({
  selector: 'app-owner-booking-detail',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './owner-booking-detail.component.html',
})
export class OwnerBookingDetailComponent implements OnInit {
  booking: any;
  bookingId = '';
  loading = false;

  constructor(
    private route: ActivatedRoute,
    private bookService: BookService
  ) {}

  ngOnInit(): void {
    this.bookingId = this.route.snapshot.paramMap.get('id') || '';
    if (this.bookingId) this.loadDetail();
  }

  loadDetail(): void {
    this.loading = true;
    this.bookService.getBookingById(this.bookingId).subscribe({
      next: (res) => {
        this.booking = res.data;
        this.loading = false;
      },
      error: () => {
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
  
}
