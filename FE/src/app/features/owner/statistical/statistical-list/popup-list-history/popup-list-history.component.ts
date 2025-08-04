import { CommonModule } from '@angular/common';
import {
  ChangeDetectorRef,
  Component,
  EventEmitter,
  Input,
  OnChanges,
  OnInit,
  Output,
  SimpleChanges
} from '@angular/core';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzModalComponent, NzModalModule } from 'ng-zorro-antd/modal';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatInput } from '@angular/material/input';
import { StatisticsService } from '../../../../../core/api/statistics.service';
import * as XLSX from 'xlsx';
import * as FileSaver from 'file-saver';
import { BookService } from '../../../../../core/api/book.service';
import { NzNotificationService } from 'ng-zorro-antd/notification';

@Component({
  selector: 'app-popup-list-history',
  standalone: true,
  imports: [
    FormsModule,
    CommonModule,
    NzModalComponent,
    NzModalModule,
    NzIconModule,
    MatFormFieldModule,
    MatSelectModule,
    MatDatepickerModule,
    ReactiveFormsModule,
    NzSpinModule,
    NzTableModule,
    MatInput,
    NzTagModule,
    NzButtonModule
  ],
  templateUrl: './popup-list-history.component.html',
  styleUrl: './popup-list-history.component.scss'
})
export class PopupListHistoryComponent implements OnInit, OnChanges {
  @Input() isVisible!: boolean;
  @Input() listHistory: any[] = [];
  @Input() slotId!: string;
  @Output() changeVisibleHistory = new EventEmitter<boolean>();

  searchFacilityName: string = '';
  filteredList: any[] = [];
  startDate?: Date;
  endDate?: Date;
  selectedStatus: string = '';
  processingBookingId: string | null = null;


  constructor(
    private statisticsService: StatisticsService,
    private cdr: ChangeDetectorRef,
    private bookService: BookService,
    private notification: NzNotificationService
  ) {}

  ngOnInit(): void {
    this.filteredList = [...this.listHistory];
    if (this.slotId) {
      this.fetchData(this.startDate, this.endDate, this.slotId);
    }
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['listHistory']) {
      this.filteredList = [...this.listHistory];
    }
  }

  handleCancel(): void {
    this.searchFacilityName = '';
    this.startDate = undefined;
    this.endDate = undefined;
    this.selectedStatus = '';
    this.filteredList = [...this.listHistory];
    this.changeVisibleHistory.emit(false);
  }

  onSearch(): void {
    this.fetchData(this.startDate, this.endDate);
  }

  openTodayHistory(): void {
    const today = new Date();
    const fromDate = new Date(today);
    fromDate.setHours(0, 0, 0, 0);
    const toDate = new Date(today);
    toDate.setHours(23, 59, 59, 999);

    this.fetchData(fromDate, toDate);
  }

  private fetchData(fromDate?: Date, toDate?: Date, slotId?: string): void {
    let fromDateISO: string | undefined;
    let toDateISO: string | undefined;

    if (fromDate) {
      const from = new Date(fromDate);
      from.setHours(0, 0, 0, 0);
      fromDateISO = from.toISOString();
    }

    if (toDate) {
      const to = new Date(toDate);
      to.setHours(23, 59, 59, 999);
      toDateISO = to.toISOString();
    }

    const statusEnum = this.mapStatusTextToEnum(this.selectedStatus);

    this.statisticsService.getOwnerBookings({
      fromDate: fromDateISO,
      toDate: toDateISO,
      slotId: slotId,
      status: statusEnum
    }).subscribe({
      next: (res) => {
        this.filteredList = res || [];
        this.cdr.detectChanges();
      },
      error: () => {
        console.error('Không thể tải dữ liệu thống kê chi tiết');
        this.filteredList = [];
        this.cdr.detectChanges();
      }
    });
  }

  mapStatusTextToEnum(statusText: string): number | undefined {
    switch (statusText) {
      case 'Pending': return 1;
      case 'Confirmed': return 2;
      case 'Canceled': return 3;
      case 'Completed': return 4;
      default: return undefined;
    }
  }
  

  getStatusColor(status: string): string {
    switch (status) {
      case 'Completed': return 'green';
      case 'Confirmed': return 'blue';
      case 'Pending': return 'orange';
      case 'Canceled': return 'red';
      default: return 'default';
    }
  }
  

  getStatusText(status: string): string {
    switch (status?.toLowerCase()) {
      case 'completed': return 'Hoàn tất';
      case 'confirmed': return 'Đã xác nhận';
      case 'pending': return 'Chờ xác nhận';
      case 'canceled': return 'Đã huỷ';
      default: return 'Không xác định';
    }
  }

  exportToExcel(): void {
    const exportData = this.filteredList.map(item => ({
      'Tên sân': item.facilityName,
      'Ngày đặt': this.formatDate(item.bookingDate),
      'Thời gian': `${item.startTime} - ${item.endTime}`,
      'Khách hàng': item.customerName,
      'SĐT': item.customerPhone,
      'Tổng tiền': new Intl.NumberFormat('vi-VN').format(item.price) + ' ₫',
      'Trạng thái': this.getStatusText(item.status)
    }));

    const worksheet: XLSX.WorkSheet = XLSX.utils.json_to_sheet(exportData);
    const workbook: XLSX.WorkBook = { Sheets: { 'Danh sách đơn': worksheet }, SheetNames: ['Danh sách đơn'] };
    const excelBuffer: any = XLSX.write(workbook, { bookType: 'xlsx', type: 'array' });
    const blob = new Blob([excelBuffer], { type: 'application/octet-stream' });

    FileSaver.saveAs(blob, `don-dat-hang-${new Date().getTime()}.xlsx`);
  }

  formatDate(date: string | Date): string {
    const d = new Date(date);
    return d.toLocaleDateString('vi-VN');
  }

  isProcessing = false;
  markBookingAsCompleted(booking: any): void {
    const id = booking?.id || booking?.bookingId;
    if (!id) return;
  
    this.processingBookingId = id;
  
    const slotId = booking?.slotId;
    const status = booking.status?.toLowerCase();
    const formattedDate = this.formatDateForApi(new Date(booking.bookingDate));
  
    const confirmData = {
      slotId,
      date: formattedDate,
      startTime: booking.startTime,
      endTime: booking.endTime,
      status: 1,
      finalPrice: booking.finalPrice,
      note: booking.note || ''
    };
  
    if (status === 'pending') {
      this.bookService.updatedBooking(confirmData).subscribe({
        next: () => {
          booking.status = 'Confirmed';
          this.notification.success('Đã xác nhận', 'Đơn đã được xác nhận!');
          this.cdr.detectChanges();
          this.processingBookingId = null;
        },
        error: () => {
          this.notification.error('Lỗi', 'Không thể xác nhận slot!');
          this.processingBookingId = null;
        }
      });
    } else if (status === 'confirmed') {
      this.bookService.completeBooking(id).subscribe({
        next: () => {
          booking.status = 'Completed';
          this.notification.success('Thành công', 'Đơn đã hoàn tất!');
          this.cdr.detectChanges();
          this.processingBookingId = null;
        },
        error: () => {
          this.notification.error('Lỗi', 'Không thể hoàn tất đơn!');
          this.processingBookingId = null;
        }
      });
    } else {
      this.notification.warning('Không hợp lệ', 'Chỉ xử lý đơn Chờ xác nhận hoặc Đã xác nhận.');
      this.processingBookingId = null;
    }
  }
  shouldShowConfirmButton(status: string): boolean {
    return status === 'Pending' || status === 'Confirmed';
  }
    

  formatDateForApi(date: Date): string {
    const year = date.getFullYear();
    const month = (date.getMonth() + 1).toString().padStart(2, '0');
    const day = date.getDate().toString().padStart(2, '0');
    return `${year}-${month}-${day}`;
  }
}
