import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { FeildsSheduleComponent } from './feilds-shedule/feilds-shedule.component';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { BookService } from '../../../../core/api/book.service';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { OAuthService } from 'angular-oauth2-oidc';
import { FacilityReviewService } from '../../../../core/api/facility-review.service'; // Thêm dòng này nếu chưa có

@Component({
  selector: 'app-fields-detail',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    FeildsSheduleComponent,
    RouterLink
  ],
  templateUrl: './fields-detail.component.html',
  styleUrl: './fields-detail.component.scss'
})
export class FieldsDetailComponent implements OnInit {
  currentUserId: string | null = null;

  isShedule: boolean = false;
  idFacility: any;
  selectedField: any;
  reviews: any[] = [];

  constructor(
    private route: ActivatedRoute,
    private cdr: ChangeDetectorRef,
    private bookService: BookService,
    private notification: NzNotificationService,
    private oauthService: OAuthService,
    private facilityReviewService: FacilityReviewService // Inject ReviewService
  ) {}

  ngOnInit(): void {
    this.idFacility = this.route.snapshot.paramMap.get('id');
    this.getViewInfo();
    this.loadReviews();
    const claims: any = this.oauthService.getIdentityClaims();
    this.currentUserId = claims?.sub || null;

  }

  isLoggedIn(): boolean {
    return this.oauthService.hasValidAccessToken();
  }

  getViewInfo(): void {
    if (!this.idFacility) return;

    const callback = {
      next: (res: any) => {
        this.selectedField = res.data;
      },
      error: () => {
        this.notification.create('error', 'Thất bại!', 'Không thể lấy thông tin sân!');
      }
    };

    if (this.isLoggedIn()) {
      this.bookService.getCalendarIdByCustomerLogin(this.idFacility).subscribe(callback);
    } else {
      this.bookService.getCalendarIdByCustomer(this.idFacility).subscribe(callback);
    }
  }

  loadReviews(): void {
    if (!this.idFacility) return;

    this.facilityReviewService.getFacilityReviews(this.idFacility, 1, 10).subscribe({
      next: (res) => {
        this.reviews = res.data;
        this.cdr.detectChanges();
      },
      error: () => {
        this.notification.create('error', 'Lỗi!', 'Không thể tải đánh giá.');
      }
    });
  }

  nextShedule(): void {
    this.isShedule = true;
  }
  deleteReview(reviewId: string): void {
    this.facilityReviewService.removeReview(reviewId).subscribe({
      next: () => {
        this.notification.success('Thành công', 'Đã xoá đánh giá');
        this.reviews = this.reviews.filter(r => r.id !== reviewId);
        this.cdr.detectChanges();
      },
      error: () => {
        this.notification.error('Lỗi', 'Không thể xoá đánh giá');
      }
    });
  }
  
}
