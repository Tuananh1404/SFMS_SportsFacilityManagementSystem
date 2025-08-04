import { CommonModule, DatePipe } from '@angular/common';
import { Component, ElementRef, EventEmitter, Input, Output, ViewChild } from '@angular/core';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzModalComponent, NzModalModule } from 'ng-zorro-antd/modal';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { phoneNumberValidator } from '../../../../../shared/validate/check-phone-number.directive';
import { BookService } from '../../../../../core/api/book.service';
import { ActivatedRoute } from '@angular/router';
import { HttpClient, HttpEventType } from '@angular/common/http';
import { Observable } from 'rxjs';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { AccountService } from '../../../../../core/api/account.service';
import { OnChanges, SimpleChanges } from '@angular/core';

@Component({
  selector: 'app-modal-book',
  standalone: true,
  imports: [
    FormsModule,
    CommonModule,
    NzModalComponent,
    NzModalModule,
    NzIconModule,
    MatFormFieldModule,
    MatSelectModule,
    ReactiveFormsModule,
    NzSpinModule,
  ],
  templateUrl: './modal-book.component.html',
  styleUrl: './modal-book.component.scss',
  providers: [DatePipe]
})
export class ModalBookComponent {
  @ViewChild('fileInput') fileInput!: ElementRef;
  @Input() isVisibleBook!: boolean;
  @Input() slot: any;
  @Input() detailInfo: any;
  @Output() changeVisibleBook = new EventEmitter<any>();
  

  isLoading: boolean = false;
  isVNPayModalVisible = false;
  useMyInfo: boolean = true;
  paymentImage: string | null = null;
  uploadProgress: number = 0;
  selectedFileName: string = '';

  public form: FormGroup = this.fb.group({
    nameCustomer: ['', Validators.required],
    customerEmail: ['', [Validators.required, Validators.email]],
    cellPhone: ['', [Validators.required, phoneNumberValidator()]],
    paymentMethod: ['cash', Validators.required],
    description: [''],
    imageUrl: [null]
  });

  constructor(
    private fb: FormBuilder,
    private bookService: BookService,
    private route: ActivatedRoute,
    private notification: NzNotificationService,
    private datePipe: DatePipe,
    private http: HttpClient,
    private accountService: AccountService 
  ) {}
  

  ngOnInit(): void {
    // Gọi sẵn khi load form lần đầu nếu mặc định là dùng info
    this.onToggleUseMyInfo(true);
  }

  fetchUserInfo(): void {
    if (this.useMyInfo) {
      this.getViewInfo().subscribe({
        next: (res) => {
          this.form.patchValue({
            nameCustomer: res.fullName || '',
            customerEmail: res.email || '',
            cellPhone: res.phone || ''
          });
        },
      });
    }
  }

  onToggleUseMyInfo(value: boolean): void {
    this.useMyInfo = value;
    if (value) {
      this.accountService.getViewInfo().subscribe({
        next: (res) => {
          this.form.patchValue({
            nameCustomer: res.fullName || '',
            customerEmail: res.email || '',
            cellPhone: res.phone || ''
          });
        },
      });
    } else {
      this.form.patchValue({
        nameCustomer: '',
        customerEmail: '',
        cellPhone: ''
      });
    }
  }
  

  getViewInfo(): Observable<any> {
    return this.http.get('/api/user/UserInfo');
  }

  handleOk(): void {
    if (this.form.invalid) {
      Object.keys(this.form.controls).forEach(key => {
        const control = this.form.get(key);
        control?.markAsTouched();
      });

      this.notification.warning(
        'Thông báo',
        'Vui lòng điền đầy đủ thông tin bắt buộc',
        { nzDuration: 3000 }
      );
      return;
    }

    this.isLoading = true;

    let formattedBookingDate = this.slot.startDate;
    if (this.slot.startDate instanceof Date) {
      formattedBookingDate = this.datePipe.transform(this.slot.startDate, 'yyyy-MM-dd');
    } else if (typeof this.slot.startDate === 'string') {
      const dateObj = new Date(this.slot.startDate);
      formattedBookingDate = this.datePipe.transform(dateObj, 'yyyy-MM-dd');
    }

    let formattedStartTime = this.slot.startTime;
    let formattedEndTime = this.slot.endTime;

    if (this.slot.startTime instanceof Date) {
      formattedStartTime = this.datePipe.transform(this.slot.startTime, 'HH:mm');
    }

    if (this.slot.endTime instanceof Date) {
      formattedEndTime = this.datePipe.transform(this.slot.endTime, 'HH:mm');
    }

    const body = {
      facilityTimeSlotId: this.slot.slotId,
      facilityId: this.route.snapshot.paramMap.get('id'),
      bookingDate: formattedBookingDate.toString(),
      startTime: formattedStartTime,
      endTime: formattedEndTime,
      customerName: this.form.value.nameCustomer,
      customerPhone: this.form.value.cellPhone,
      customerEmail: this.form.value.customerEmail,
      paymentMethod: this.form.value.paymentMethod,
      note: this.form.value.description?.trim() || 'Không có ghi chú',
      finalPrice: this.slot.finalPrice,
      payImageUrl: this.form.get('imageUrl')?.value
    };

    this.bookService.createBooking(body).subscribe({
      next: () => {
        this.isLoading = false;
        this.notification.success(
          'Thành công',
          'Đặt sân thành công',
          { nzDuration: 3000 }
        );
        this.form.reset({ paymentMethod: 'cash' });
        this.changeVisibleBook.emit({ visible: false, success: true });
      },
      error: () => {
        this.isLoading = false;
        this.notification.error(
          'Thất bại',
          'Đặt sân không thành công',
          { nzDuration: 3000 }
        );
      }
    });
  }

  onPaymentMethodChange(event: Event) {
    this.isVNPayModalVisible = true;
  }

  handleVNPayCancel() {
    this.isVNPayModalVisible = false;
  }
  ngOnChanges(changes: SimpleChanges): void {
    if (changes['isVisibleBook']?.currentValue === true) {
      this.resetFormState();
      this.onToggleUseMyInfo(this.useMyInfo);
    }
  }
  resetFormState(): void {
    this.form.reset({ paymentMethod: 'cash' });
    this.paymentImage = null;
    this.uploadProgress = 0;
    this.selectedFileName = '';
  }
  

  handleCancel(): void {
    this.form.reset({ paymentMethod: 'cash' });
    this.paymentImage = null;
    this.uploadProgress = 0;
    this.selectedFileName = '';
    this.changeVisibleBook.emit({ visible: false, success: false });
  }

  onFileSelected(event: any): void {
    const file = event.target.files[0];
    if (file) {
      this.selectedFileName = file.name;

      const reader = new FileReader();
      reader.onload = (e: any) => {
        this.paymentImage = e.target.result;
      };
      reader.readAsDataURL(file);
      this.uploadFile(file);
    }
  }

  uploadFile(file: File): void {
    const formData = new FormData();
    formData.append('file', file);

    this.http.post('https://cdn-test.eztek.net/gateway/Media/Upload', formData, {
      reportProgress: true,
      observe: 'events'
    }).subscribe({
      next: (event) => {
        if (event.type === HttpEventType.UploadProgress && event.total) {
          this.uploadProgress = Math.round(100 * event.loaded / event.total);
        } else if (event.type === HttpEventType.Response) {
          const response = event.body as any;
          if (response && Array.isArray(response) && response.length > 0) {
            this.form.patchValue({ imageUrl: response[0] });
            this.notification.create('success', 'Thành công!', 'Tải ảnh lên thành công!');
          }
        }
      },
      error: () => {
        this.notification.create('error', 'Thất bại!', 'Tải ảnh lên thất bại!');
        this.uploadProgress = 0;
      }
    });
  }

  removeImage(): void {
    this.paymentImage = null;
    this.form.patchValue({ imageUrl: null });
    this.selectedFileName = '';
  }
}
