import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { FormBuilder, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { ShareTableModule } from '../../../../shared/components/share-table/share-table.module';
import { Router, RouterModule } from '@angular/router';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { TranslateModule } from '@ngx-translate/core';
import { ManagermentService } from '../../../../core/api/managerment.service';
import { MatInputModule } from '@angular/material/input';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatSelectModule } from '@angular/material/select';
import { AccountDisableComponent } from './account-disable/account-disable.component';
import { AccountService } from '../../../../core/api/account.service';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { PagiComponent } from '../../../../shared/components/pagi/pagi.component';
import { NzNotificationService } from 'ng-zorro-antd/notification';

@Component({
  selector: 'app-management-list',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    FormsModule,
    MatFormFieldModule,
    ShareTableModule,
    RouterModule,
    NzIconModule,
    NzSpinModule,
    TranslateModule,
    MatInputModule,
    MatFormFieldModule,
    MatDatepickerModule,
    MatSelectModule,
    AccountDisableComponent,
    PagiComponent
  ],
  templateUrl: './management-list.component.html',
  styleUrl: './management-list.component.scss'
})
export class ManagementListComponent implements OnInit {
  public isLoading = false;
  public idManagement: any = '';
  public nameManagement: any = '';
  public isVisible = false;

  public totalCount = 0;
  public listUserManagements: any[] = [];
  public listUserManagementsOrigin: any[] = [];

  public maxheight: string = '';
  public params = {
    page: 1,
    pageSize: 10,
    searchKeyword: '',
    sortBy: '',
    roleFilter: '', // Thêm lọc chức vụ
    statusFilter: ''
  };

  constructor(
    private fb: FormBuilder,
    private cdr: ChangeDetectorRef,
    private router: Router,
    private managermentService: ManagermentService,
    private accountService: AccountService,
    private notification: NzNotificationService
  ) {}

  ngOnInit(): void {
    this.viewListUser();
  }

  viewListUser() {
    this.isLoading = true;
    this.managermentService.getAllManagement(this.params.page, this.params.pageSize).subscribe(res => {
      this.isLoading = false;
      this.listUserManagementsOrigin = res.users;
      this.totalCount = res.totalCount;
      this.applyFilterSort(); // Apply ngay sau khi load
    });
  }

  toggleSort(field: 'name' | 'role') {
    const asc = `${field}_asc`;
    const desc = `${field}_desc`;
  
    if (this.params.sortBy === asc) {
      this.params.sortBy = desc;
    } else {
      this.params.sortBy = asc;
    }
  
    this.applyFilterSort();
  }
  
  applyFilterSort() {
    let filtered = [...this.listUserManagementsOrigin];

    // Filter theo từ khoá
    if (this.params.searchKeyword) {
      const keyword = this.params.searchKeyword.toLowerCase();
      filtered = filtered.filter(item =>
        item.fullName?.toLowerCase().includes(keyword) ||
        item.username?.toLowerCase().includes(keyword)
      );
    }

    // Filter theo chức vụ
    if (this.params.roleFilter) {
      filtered = filtered.filter(item =>
        item.role?.toLowerCase() === this.params.roleFilter.toLowerCase()
      );
    }

    // Filter theo trạng thái
    if (this.params.statusFilter) {
      const isActive = this.params.statusFilter === 'active';
      filtered = filtered.filter(item => item.isActive === isActive);
    }

    // Sort
    switch (this.params.sortBy) {
      case 'name_asc':
        filtered.sort((a, b) => a.fullName?.localeCompare(b.fullName));
        break;
      case 'name_desc':
        filtered.sort((a, b) => b.fullName?.localeCompare(a.fullName));
        break;
      case 'role_asc':
        filtered.sort((a, b) => a.role?.localeCompare(b.role));
        break;
      case 'role_desc':
        filtered.sort((a, b) => b.role?.localeCompare(a.role));
        break;
    }

    this.listUserManagements = filtered;
  }

  openDisablePopup(id?: string, name?: any, status?: any) {
    this.idManagement = id;
    if (status === true) {
      this.isVisible = true;
      this.nameManagement = name;
    } else if (status === false) {
      this.accountService.activeAccount(this.idManagement).subscribe({
        next: () => {
          this.viewListUser();
          this.cdr.detectChanges();
          this.notification.create('success', 'Xác thực thành công', 'Active account successfully!');
        }
      });
    }
  }

  handleChangeVisible(data: any) {
    this.isVisible = data.visible;
    if (data.isSuccess === true) {
      this.viewListUser();
    }
  }

  changePage(e: number) {
    this.params.page = e;
    this.viewListUser();
  }

  changePageSize(e: number) {
    this.params.pageSize = e;
    this.viewListUser();
  }

  viewDetail(id?: any) {
    this.router.navigate([`/user-management/detail/${id}`]);
  }
}
