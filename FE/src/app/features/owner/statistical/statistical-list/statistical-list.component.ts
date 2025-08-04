import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { ChartColumnsComponent } from '../chart-columns/chart-columns.component';
import { ChartCircleComponent } from '../chart-circle/chart-circle.component';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { RouterModule } from '@angular/router';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { StatisticsService } from '../../../../core/api/statistics.service';
import { FormsModule } from '@angular/forms';
import { PopupListHistoryComponent } from './popup-list-history/popup-list-history.component';

@Component({
  selector: 'app-statistical-list',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    FormsModule,
    ChartColumnsComponent,
    ChartCircleComponent,
    NzSpinModule,
    PopupListHistoryComponent
  ],
  templateUrl: './statistical-list.component.html',
  styleUrl: './statistical-list.component.scss'
})
export class StatisticalListComponent implements OnInit {
  chartType: string = 'columns';
  public listHistory: any = [];

  revenueThisMonth: number = 0;
  totalBookingsThisMonth: number = 0;
  todayBookings: number = 0;
  totalEvents: number = 0;
  totalFacilities: number = 0;
  todayPendingBookings: number = 0;
  completedBookingsThisMonth: number = 0;


  listData: any[] = [];

  month: number = new Date().getMonth() + 1;
  year: number = new Date().getFullYear();
  months = Array.from({ length: 12 }, (_, i) => i + 1);
  years = Array.from({ length: 5 }, (_, i) => this.year - i);

  isHistoryVisible = false;

  constructor(
    private cdr: ChangeDetectorRef,
    private notification: NzNotificationService,
    private statisticsService: StatisticsService
  ) {}

  ngOnInit(): void {
    this.fetchStatistics();
  }

  handleHistoryVisibilityChange(visible: boolean): void {
    this.isHistoryVisible = visible;
  }

  openPopupHistory() {
    this.isHistoryVisible = true;
  }

  handleChangeChart(name: string) {
    this.chartType = name;
  }

  onMonthYearChange() {
    this.fetchStatistics();
  }

  openTodayHistory() {
    const today = new Date();
    const fromDate = new Date(today.setHours(0, 0, 0, 0)).toISOString();
    const toDate = new Date(today.setHours(23, 59, 59, 999)).toISOString();

    this.statisticsService.getMonthlyRevenueDetail(undefined, fromDate, toDate).subscribe({
      next: (res) => {
        this.listHistory = res.data || [];
        this.isHistoryVisible = true;
      },
      error: () => {
        this.notification.error('Lỗi', 'Không thể lấy dữ liệu đơn hôm nay');
      }
    });
  }

  openThisMonthHistory() {
    const now = new Date();
    const fromDate = new Date(now.getFullYear(), now.getMonth(), 1).toISOString();
    const toDate = new Date(now.getFullYear(), now.getMonth() + 1, 0).toISOString();

    this.statisticsService.getMonthlyRevenueDetail(undefined, fromDate, toDate).subscribe({
      next: (res) => {
        this.listHistory = res.data || [];
        this.isHistoryVisible = true;
      },
      error: () => {
        this.notification.error('Lỗi', 'Không thể lấy dữ liệu đơn trong tháng');
      }
    });
  }

  openPopupTodayHistory(): void {
    const today = new Date();
    const from = new Date(today.setHours(0, 0, 0, 0)).toISOString();
    const to = new Date(today.setHours(23, 59, 59, 999)).toISOString();

    this.statisticsService.getMonthlyRevenueDetail(undefined, from, to).subscribe({
      next: (res) => {
        this.listHistory = res.data || [];
        this.isHistoryVisible = true;
      },
      error: () => {
        this.notification.error('Lỗi', 'Không thể lấy đơn hôm nay');
      }
    });
  }

  fetchStatistics() {
    let hasError = false;

    this.statisticsService.getMonthlyRevenue(this.month, this.year).subscribe({
      next: (res) => (this.revenueThisMonth = res.data),
      error: () => (hasError = true)
    });

    this.statisticsService.getMonthlyBookingCount(this.month, this.year).subscribe({
      next: (res) => (this.totalBookingsThisMonth = res.data),
      error: () => (hasError = true)
    });
    const fromMonth = new Date(this.year, this.month - 1, 1).toISOString();
    const toMonth = new Date(this.year, this.month, 0, 23, 59, 59, 999).toISOString();

    this.statisticsService.getMonthlyRevenueDetail(undefined, fromMonth, toMonth).subscribe({
      next: (res) => {
        const completed = (res.data || []).filter(
          (item: any) => item.status === 'Completed' || item.status === 2
        );
        this.completedBookingsThisMonth = completed.length;
      },
      error: () => (hasError = true)
    });


    this.statisticsService.getTodayBookings().subscribe({
      next: (res) => (this.todayBookings = res.data),
      error: () => (hasError = true)
    });

    this.statisticsService.getTotalEvents().subscribe({
      next: (res) => (this.totalEvents = res.data),
      error: () => (hasError = true)
    });

    this.statisticsService.getTotalFacilities().subscribe({
      next: (res) => (this.totalFacilities = res.data),
      error: () => (hasError = true)
    });

    this.statisticsService.getMonthlyBookingChart().subscribe({
      next: (res) => {
        this.listData = (res.data || []).map((item: any) => ({
          name: item.facilityName,
          total: item.bookingCount
        }));
        setTimeout(() => this.cdr.detectChanges(), 0);
      },
      error: () => (hasError = true)
    });

    this.statisticsService.getMonthlyRevenueDetail().subscribe({
      next: (res) => {
        if (res.success) {
          this.listHistory = res.data;
        }
      },
      error: () => (hasError = true)
    });
        const today = new Date();
    const from = new Date(today.setHours(0, 0, 0, 0)).toISOString();
    const to = new Date(today.setHours(23, 59, 59, 999)).toISOString();

    this.statisticsService.getMonthlyRevenueDetail(undefined, from, to).subscribe({
      next: (res) => {
        const pending = (res.data || []).filter((item: any) => item.status === 'Pending' || item.status === 4);
        this.todayPendingBookings = pending.length;
      },
      error: () => (hasError = true)
    });

    setTimeout(() => {
      if (hasError) {
        this.notification.error('Lỗi', 'Không thể lấy thông tin thống kê');
      }
    }, 500);
  }
  openCompletedThisMonthPopup(): void {
    const fromMonth = new Date(this.year, this.month - 1, 1).toISOString();
    const toMonth = new Date(this.year, this.month, 0, 23, 59, 59, 999).toISOString();
  
    this.statisticsService.getMonthlyRevenueDetail(undefined, fromMonth, toMonth).subscribe({
      next: (res) => {
        this.listHistory = (res.data || []).filter(
          (item: any) => item.status === 'Completed' || item.status === 2
        );
        this.isHistoryVisible = true;
      },
      error: () => {
        this.notification.error('Lỗi', 'Không thể lấy đơn hoàn thành trong tháng');
      }
    });
  }
  
  
}
