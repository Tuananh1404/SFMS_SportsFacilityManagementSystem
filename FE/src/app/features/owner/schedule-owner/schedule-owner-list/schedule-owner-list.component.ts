import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { FormBuilder, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { NzPaginationModule } from 'ng-zorro-antd/pagination';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzMessageService } from 'ng-zorro-antd/message';
import { debounceTime, distinctUntilChanged, Subject } from 'rxjs';
import { FacilityService } from '../../../../core/api/facility.service';

@Component({
  selector: 'app-schedule-owner-list',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    NzSelectModule,
    ReactiveFormsModule,
    NzPaginationModule,
  ],
  templateUrl: './schedule-owner-list.component.html',
  styleUrl: './schedule-owner-list.component.scss'
})
export class ScheduleOwnerListComponent implements OnInit {
  // ✅ Biến hiển thị tiêu đề loại sân
  nameFeildCheck: string = 'Tất cả sân thể thao';

  // ✅ Biến dropdown
  selectedFieldName: string = 'Tất cả sân thể thao';
  selectedFieldId: number = -1;

  // ✅ Danh sách chính
  allFacilities: any[] = [];
  listFeilds: any[] = [];
  listSanBong: any[] = [];

  // ✅ Trạng thái UI
  isLoading = false;
  searchTerm = '';
  searchTerms = new Subject<string>();
  currentPage = 1;
  pageSize = 6;
  totalItems = 0;

  constructor(
    private fb: FormBuilder,
    private cdr: ChangeDetectorRef,
    private router: Router,
    private message: NzMessageService,
    private facilityService: FacilityService
  ) {}

  ngOnInit(): void {
    this.searchTerms.pipe(
      debounceTime(300),
      distinctUntilChanged()
    ).subscribe(term => {
      this.searchTerm = term;
      this.currentPage = 1;
      this.filterFacilities();
    });

    this.loadAllFacilities();
  }

  onSearch(event: any): void {
    const term = event.target.value;
    this.searchTerms.next(term);
  }

  onPageChange(page: number): void {
    this.currentPage = page;
    this.filterFacilities();
  }

  loadAllFacilities(): void {
    this.isLoading = true;
    this.facilityService.getAllFacilityOwner(1, 999, '').subscribe(res => {
      this.isLoading = false;
      this.allFacilities = res.data;
      this.generateFacilityTypeList();
      this.filterFacilities();
      this.cdr.detectChanges();
    });
  }

  generateFacilityTypeList(): void {
    const typesMap = new Map<string, number>();

    this.allFacilities.forEach(facility => {
      if (facility.facilityType) {
        const count = typesMap.get(facility.facilityType) || 0;
        typesMap.set(facility.facilityType, count + 1);
      }
    });

    this.listFeilds = Array.from(typesMap).map(([name, count], index) => ({
      id: index,
      name,
      count
    }));

    this.listFeilds.unshift({
      id: -1,
      name: 'Tất cả sân thể thao',
      count: this.allFacilities.length
    });

    this.selectedFieldName = 'Tất cả sân thể thao';
    this.nameFeildCheck = 'Tất cả sân thể thao';
    this.selectedFieldId = -1;
  }

  onSelectFieldFilter(): void {
    const selected = this.listFeilds.find(f => f.name === this.selectedFieldName);
    this.selectedFieldId = selected?.id ?? -1;
    this.nameFeildCheck = selected?.name ?? 'Tất cả sân thể thao';
    this.currentPage = 1;
    this.filterFacilities();
  }

  filterFacilities(): void {
    let filteredList = [...this.allFacilities];

    if (this.searchTerm && this.searchTerm.trim() !== '') {
      const term = this.searchTerm.toLowerCase().trim();
      filteredList = filteredList.filter(item =>
        item.name && item.name.toLowerCase().includes(term)
      );
    }

    if (this.selectedFieldId !== -1) {
      const selectedType = this.listFeilds.find(f => f.id === this.selectedFieldId)?.name;
      if (selectedType && selectedType !== 'Tất cả sân thể thao') {
        filteredList = filteredList.filter(item =>
          item.facilityType === selectedType
        );
      }
    }

    this.totalItems = filteredList.length;
    const startIndex = (this.currentPage - 1) * this.pageSize;
    this.listSanBong = filteredList.slice(startIndex, startIndex + this.pageSize);
  }

  viewDetail(id: any): void {
    this.router.navigate([`/shedule-owner/book/${id}`]);
  }
}
