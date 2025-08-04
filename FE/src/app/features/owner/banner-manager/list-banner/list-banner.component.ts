import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { FormBuilder, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { ShareTableModule } from '../../../../shared/components/share-table/share-table.module';
import { Router, RouterModule } from '@angular/router';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { TranslateModule } from '@ngx-translate/core';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { PagiComponent } from '../../../../shared/components/pagi/pagi.component';
import { BannerService } from '../../../../core/api/banner.service';

@Component({
  selector: 'app-list-banner',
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
    PagiComponent,
  ],
  templateUrl: './list-banner.component.html',
  styleUrl: './list-banner.component.scss'
})
export class ListBannerComponent implements OnInit {
  public isLoading: boolean = false;
  public totalCount: number = 0;
  public listBanner: any[] = [];
  public selectedBannerId: string | null = null;

  public params = {
    page: 1,
    pageSize: 10
  };

  constructor(
    private fb: FormBuilder,
    private cdr: ChangeDetectorRef,
    private router: Router,
    private bannerService: BannerService
  ) {}

  ngOnInit(): void {
    this.viewListBanner();
  }

  viewListBanner(): void {
    this.isLoading = true;
    this.bannerService.getBannersByOwner(this.params.page, this.params.pageSize).subscribe({
      next: (res) => {
        this.listBanner = res.data || [];
        this.totalCount = res.totalCount || 0;
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('❌ Lỗi khi lấy danh sách banner:', err);
        this.isLoading = false;
      }
    });
  }

  changePage(e: number): void {
    this.params.page = e;
    this.viewListBanner();
  }

  changePageSize(e: number): void {
    this.params.pageSize = e;
    this.viewListBanner();
  }

  toggleMenu(id: string): void {
    this.selectedBannerId = this.selectedBannerId === id ? null : id;
  }

  // ✅ Điều hướng sang trang form chi tiết có thể edit được
  viewDetail(id?: string): void {
    if (id) {
      this.router.navigate(['/banner/detail', id]);
    }
  }

  updateBanner(item: any): void {
    this.viewDetail(item.id); // chỉ điều hướng sang form chi tiết
  }

  deleteBanner(id: string): void {
    this.bannerService.deleteBanner(id).subscribe({
      next: () => {
        console.log('🗑️ Xoá banner thành công');
        this.viewListBanner();
      },
      error: (err) => {
        console.error('❌ Lỗi khi xoá banner:', err);
      }
    });
  }
}
