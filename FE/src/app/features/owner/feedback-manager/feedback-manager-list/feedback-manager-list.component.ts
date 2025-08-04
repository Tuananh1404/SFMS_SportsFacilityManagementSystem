import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { OAuthService } from 'angular-oauth2-oidc';
import { FacilityReviewService } from '../../../../core/api/facility-review.service'; // chỉnh lại nếu khác path
import { NzToolTipModule } from 'ng-zorro-antd/tooltip';

@Component({
  selector: 'app-feedback-manager-list',
  standalone: true,
  imports: [CommonModule, NzTableModule,NzToolTipModule],
  templateUrl: './feedback-manager-list.component.html',
  styleUrl: './feedback-manager-list.component.scss'
})
export class FeedbackManagerListComponent implements OnInit {
  feedbacks: any[] = [];
  loading = false;
  pageIndex: number = 1;
  pageSize: number = 10;
  totalCount: number = 0;

  constructor(
    private reviewService: FacilityReviewService,
    private oauthService: OAuthService,
    private notification: NzNotificationService
  ) {}

  ngOnInit(): void {
    this.loadFeedbacks();
  }
  
  onPageChange(pageIndex: number): void {
    this.pageIndex = pageIndex;
    this.loadFeedbacks();
  }
  

  loadFeedbacks(): void {
    this.loading = true;
    this.reviewService.getReviewsByOwner(this.pageIndex, this.pageSize).subscribe({
      next: (res) => {
        this.feedbacks = res.data;
        this.totalCount = res.totalCount;
        this.loading = false;
      },
      error: () => {
        this.notification.error('Lỗi', 'Không thể tải phản hồi');
        this.loading = false;
      }
    });
  }
  deleteReview(reviewId: string): void {
    if (!reviewId) return;
  
    this.reviewService.removeReview(reviewId).subscribe({
      next: () => {
        this.notification.success('Thành công', 'Đã xoá phản hồi');
        this.feedbacks = this.feedbacks.filter(r => r.id !== reviewId);
      },
      error: () => {
        this.notification.error('Lỗi', 'Không thể xoá phản hồi');
      }
    });
  }
  
  
}
