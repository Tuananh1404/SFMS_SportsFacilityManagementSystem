import { CommonModule } from '@angular/common';
import {
  AfterViewInit,
  ChangeDetectorRef,
  Component,
  ElementRef,
  OnInit,
  ViewChild
} from '@angular/core';
import {
  FormBuilder,
  FormGroup,
  FormsModule,
  ReactiveFormsModule
} from '@angular/forms';
import { Router, RouterLink, RouterOutlet } from '@angular/router';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { FacilityService } from '../../core/api/facility.service';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzCarouselComponent, NzCarouselModule } from 'ng-zorro-antd/carousel';
import { BannerService } from '../../core/api/banner.service';

@Component({
  selector: 'app-home-page',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    NzSelectModule,
    ReactiveFormsModule,
    NzCarouselModule,
    RouterLink,
    RouterOutlet
  ],
  templateUrl: './home-page.component.html',
  styleUrl: './home-page.component.scss'
})
export class HomePageComponent implements OnInit, AfterViewInit {
  @ViewChild('scroller') scroller!: ElementRef;
  @ViewChild('carousel', { static: false }) carousel!: NzCarouselComponent;

  isLoading: boolean = false;

  listType: any = [
    { value: 'Bóng đá', label: 'Bóng Đá' },
    { value: 'Pickleball', label: 'Pickleball' },
    { value: 'Tennis', label: 'Tennis' },
    { value: 'Bóng rổ', label: 'Bóng rổ' },
    { value: 'Cầu lông', label: 'Cầu lông' },
  ];

  banners: string[] = [];
  listSanBong: any = [];
  totalItems: number = 0;

  public form: FormGroup = this.fb.group({
    type: [null],
    time: [null],
    address: [null],
  });

  constructor(
    private fb: FormBuilder,
    private cdr: ChangeDetectorRef,
    private router: Router,
    private facilityService: FacilityService,
    private bannerService: BannerService,
    private message: NzMessageService
  ) {}

  ngOnInit(): void {
    this.search();
    this.loadBanners();
  }

  ngAfterViewInit(): void {
    setInterval(() => {
      if (this.carousel) {
        this.carousel.next();
      }
    }, 5000); // Chuyển banner mỗi 5 giây
  }

  loadBanners(): void {
    this.bannerService.getAllBanners().subscribe({
      next: (res) => {
        this.banners =
          res.data?.flatMap((banner: any) =>
            banner.images?.map((img: any) => img.imageUrl)
          ) || [];
        this.cdr.detectChanges();
      },
      error: () => {
        console.error('❌ Không thể tải banner từ API');
      }
    });
  }

  search(): void {
    const { type, address } = this.form.value;
    this.isLoading = true;
    this.facilityService
      .getFilteredFacilities(1, 10, '', type, address)
      .subscribe({
        next: (res) => {
          this.isLoading = false;
          this.listSanBong = res.items;
          this.totalItems = res.totalCount;
          this.cdr.detectChanges();
        },
        error: () => {
          this.isLoading = false;
          this.message.error('Không thể tìm kiếm sân');
        }
      });
  }

  scrollLeft(): void {
    if (this.scroller?.nativeElement) {
      this.scroller.nativeElement.scrollBy({ left: -300, behavior: 'smooth' });
    }
  }

  scrollRight(): void {
    if (this.scroller?.nativeElement) {
      this.scroller.nativeElement.scrollBy({ left: 300, behavior: 'smooth' });
    }
  }

  viewDetail(id: any): void {
    this.router.navigate([`/list-feilds/detail/${id}`]);
  }

  goToEvent(): void {
    this.router.navigate(['/concert']);
  }
}
