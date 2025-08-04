import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { NzPaginationModule } from 'ng-zorro-antd/pagination';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzMessageService } from 'ng-zorro-antd/message';
import { BookService } from '../../../core/api/book.service';
import { debounceTime, distinctUntilChanged, Subject, lastValueFrom } from 'rxjs';
import { HistoryRateComponent } from '../history-rate/history-rate.component';
import { OAuthService } from 'angular-oauth2-oidc';
import { FacilityReviewService } from '../../../core/api/facility-review.service';

@Component({
  selector: 'app-history-list',
  standalone: true,
  imports: [
    RouterLink,
    CommonModule,
    FormsModule,
    NzSelectModule,
    ReactiveFormsModule,
    NzPaginationModule,
    HistoryRateComponent
  ],
  templateUrl: './history-list.component.html',
  styleUrl: './history-list.component.scss'
})
export class HistoryListComponent implements OnInit {
  searchTerm: string = '';
  searchTerms = new Subject<string>();
  currentPage = 1;
  pageSize = 5;
  totalItems = 0;
  isLoading = false;

  listAll: any[] = [];
  listFilteredBookings: any[] = [];

  isVisibleRate: boolean = false;
  item: any;

  selectedStatus: string = '';

  constructor(
    private router: Router,
    private cdr: ChangeDetectorRef,
    private message: NzMessageService,
    private bookService: BookService,
    private oauthService: OAuthService,
    private facilityReviewService: FacilityReviewService,
  ) {}

  ngOnInit(): void {
    this.searchTerms.pipe(
      debounceTime(300),
      distinctUntilChanged()
    ).subscribe(term => {
      this.searchTerm = term;
      this.currentPage = 1;
      this.filterBookings();
    });

    this.loadAllBookings();
  }

  onSearch(event: any): void {
    const term = event.target.value;
    this.searchTerms.next(term);
  }

  onPageChange(page: number) {
    this.currentPage = page;
    this.filterBookings();
  }

  loadAllBookings() {
    this.isLoading = true;
    const claims: any = this.oauthService.getIdentityClaims();
    const userId = claims?.sub;

    if (!userId) {
      this.message.error('Không thể xác định người dùng!');
      this.isLoading = false;
      return;
    }

    this.bookService.getBookingsByUserId(userId).subscribe({
      next: async (res: any) => {
        const bookings = res?.data || [];

        this.listAll = await Promise.all(
          bookings.map(async (item: any) => {
            try {
              const response = await lastValueFrom(
                this.facilityReviewService.checkReviewed(userId, item.id)
              );
              return {
                ...item,
                image: 'assets/img/bookingHistory.png',
                hasReviewed: response?.data === true,
                reviewId: response?.reviewId || null
              };
            } catch (error) {
              return {
                ...item,
                image: 'assets/img/bookingHistory.png',
                hasReviewed: false,
                reviewId: null
              };
            }
          })
        );

        this.filterBookings();
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: () => {
        this.message.error('Không thể tải lịch sử đặt sân!');
        this.isLoading = false;
      }
    });
  }

  filterBookings() {
    let filtered = [...this.listAll];

    if (this.selectedStatus) {
      filtered = filtered.filter(item => item.status === this.selectedStatus);
    }
    
    if (this.searchTerm?.trim()) {
      const term = this.searchTerm.trim().toLowerCase();
      filtered = filtered.filter(item =>
        item.facilityName?.toLowerCase().includes(term) ||
        item.facilityAddress?.toLowerCase().includes(term)
      );
    }

    // Sắp xếp từ mới đến cũ
    filtered.sort((a, b) => {
      return new Date(b.bookingDate).getTime() - new Date(a.bookingDate).getTime();
    });

    this.totalItems = filtered.length;
    const startIndex = (this.currentPage - 1) * this.pageSize;
    this.listFilteredBookings = filtered.slice(startIndex, startIndex + this.pageSize);
  }

  openPopupRate(item: any) {
    this.item = item;
    this.isVisibleRate = true;
  }

  handleChangeVisibleRate(data: any) {
    this.isVisibleRate = data.visible;
  }

  viewDetail(id: any) {
    this.router.navigate(['/history/', id]);
  }

  getBookingStatusLabel(status: string): string {
    switch (status) {
      case 'Pending':
        return 'Đang chờ xác nhận';
      case 'Confirmed':
        return 'Đã xác nhận';
      case 'Canceled':
        return 'Đã hủy';
      case 'Completed':
        return 'Đã hoàn thành';
      default:
        return 'Không xác định';
    }
  }

  getStatusColor(status: string): string {
    switch (status) {
      case 'Pending':
        return 'bg-orange-400 text-white';
      case 'Confirmed':
        return 'bg-blue-400 text-white';
      case 'Canceled':
        return 'bg-red-400 text-white';
      case 'Completed':
        return 'bg-green-500 text-white';
      default:
        return 'bg-gray-400 text-white';
    }
  }

  getStatusIcon(status: string): string {
    switch (status) {
      case 'Pending':
        return '⏳';
      case 'Confirmed':
        return '✅';
      case 'Canceled':
        return '❌';
      case 'Completed':
        return '🏁';
      default:
        return '❓';
    }
  }
}
