import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, OnChanges, Output, SimpleChanges } from '@angular/core';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzModalComponent, NzModalModule } from 'ng-zorro-antd/modal';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { EmailTemplateService } from '../../../../../core/api/email-template.service';

@Component({
  selector: 'app-popup-add-template',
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
  ],
  templateUrl: './popup-add-template.component.html',
  styleUrl: './popup-add-template.component.scss',
})
export class PopupAddTemplateComponent implements OnChanges {
  @Input() isVisible!: boolean;
  @Input() isEdit: boolean = false;
  @Input() idTemplate?: string;
  @Output() changeVisibleDetail = new EventEmitter<boolean>();

  form: FormGroup = this.fb.group({
    templateName: ['', Validators.required],
    subject: ['', Validators.required],
    body: ['', Validators.required],
  });

  constructor(
    private fb: FormBuilder,
    private notification: NzNotificationService,
    private emailTemplateService: EmailTemplateService
  ) {}

  ngOnChanges(changes: SimpleChanges): void {
    // Mỗi lần mở popup
    if (changes['isVisible'] && changes['isVisible'].currentValue === true) {
      this.resetForm();

      if (this.isEdit && this.idTemplate) {
        this.loadTemplateDetails();
      }
    }
  }

  resetForm(): void {
    this.form.reset();
  }

  loadTemplateDetails(): void {
    this.emailTemplateService.getTemplateById(this.idTemplate!).subscribe({
      next: (res) => {
        const data = res.data;
        this.form.patchValue({
          templateName: data.templateName,
          subject: data.subject,
          body: data.body,
        });
      },
      error: (err) => {
        this.notification.error('Lỗi', 'Không thể tải thông tin cấu hình email');
        console.error('Error loading template:', err);
      },
    });
  }

  handleOk(): void {
    if (this.form.invalid) {
      Object.values(this.form.controls).forEach((control) => {
        control.markAsDirty();
        control.updateValueAndValidity();
      });
      this.notification.warning('Cảnh báo', 'Vui lòng điền đầy đủ thông tin');
      return;
    }

    const body = {
      id: this.idTemplate,
      templateName: this.form.value.templateName,
      subject: this.form.value.subject,
      body: this.form.value.body,
    };

    if (this.isEdit) {
      this.emailTemplateService.updatedTemplate(body).subscribe({
        next: () => {
          this.notification.success('Thành công', 'Cập nhật cấu hình thành công!');
          this.handleCancel();
        },
        error: () => {
          this.notification.error('Thất bại', 'Cập nhật cấu hình thất bại!');
        },
      });
    } else {
      this.emailTemplateService.createTemplate(body).subscribe({
        next: () => {
          this.notification.success('Thành công', 'Tạo cấu hình mới thành công!');
          this.handleCancel();
          this.resetForm();
        },
        error: () => {
          this.notification.error('Thất bại', 'Tạo cấu hình mới thất bại!');
        },
      });
    }
  }

  handleCancel(): void {
    this.changeVisibleDetail.emit(false);
  }
}
