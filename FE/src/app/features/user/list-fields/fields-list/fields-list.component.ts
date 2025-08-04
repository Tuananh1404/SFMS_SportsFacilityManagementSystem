// ✅ fields-list.component.ts (UPDATED WITH FIELD + SORT BELOW SIDEBAR)
import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { FormBuilder, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { NzPaginationModule } from 'ng-zorro-antd/pagination';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzMessageService } from 'ng-zorro-antd/message';
import { FacilityService } from '../../../../core/api/facility.service';
import { debounceTime, distinctUntilChanged, Subject } from 'rxjs';

@Component({
  selector: 'app-fields-list',
  standalone: true,
  imports: [
    RouterLink,
    CommonModule,
    FormsModule,
    NzSelectModule,
    ReactiveFormsModule,
    NzPaginationModule,
  ],
  templateUrl: './fields-list.component.html',
  styleUrl: './fields-list.component.scss'
})
export class FieldsListComponent implements OnInit {
  nameFeildCheck = 'Tất cả sân thể thao';
  selectedFieldId: number = -1;
  selectedFieldName: string = 'Tất cả sân thể thao';
  sortBy: string = '';

  pageSize = 6;
  currentPage = 1;
  isLoading = false;
  searchTerm = '';
  searchTerms = new Subject<string>();
  totalItems = 0;

  listFeilds: any[] = [];
  allFacilities: any[] = [];
  listSanBong: any[] = [];

  constructor(
    private fb: FormBuilder,
    private cdr: ChangeDetectorRef,
    private router: Router,
    private message: NzMessageService,
    private facilityService: FacilityService,
  ) {}

  ngOnInit(): void {
    this.searchTerms.pipe(
      debounceTime(300),
      distinctUntilChanged()
    ).subscribe(term => {
      this.searchTerm = term;
      this.currentPage = 1;
      this.applyFilterSort();
    });
    this.loadAllFacilities();
  }

  onSearch(event: any): void {
    const term = event.target.value;
    this.searchTerms.next(term);
  }

  onPageChange(page: number) {
    this.currentPage = page;
    this.applyFilterSort();
  }

  loadAllFacilities() {
    this.isLoading = true;
    this.facilityService.getAllFacility(1, 999, '').subscribe(res => {
      this.isLoading = false;
      this.allFacilities = res.data;
      this.generateFacilityTypeList();
      this.applyFilterSort();
      this.cdr.detectChanges();
    });
  }

  generateFacilityTypeList() {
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
  }

  onSelectFieldFilter() {
    const selected = this.listFeilds.find(f => f.name === this.selectedFieldName);
    this.selectedFieldId = selected?.id ?? -1;
    this.nameFeildCheck = selected?.name ?? 'Tất cả sân thể thao';
    this.currentPage = 1;
    this.applyFilterSort();
  }

  applyFilterSort() {
    let filtered = [...this.allFacilities];

    if (this.searchTerm && this.searchTerm.trim() !== '') {
      const term = this.searchTerm.toLowerCase().trim();
      filtered = filtered.filter(item =>
        item.name && item.name.toLowerCase().includes(term)
      );
    }

    if (this.selectedFieldId !== -1) {
      const selectedType = this.listFeilds.find(f => f.id === this.selectedFieldId)?.name;
      if (selectedType && selectedType !== 'Tất cả sân thể thao') {
        filtered = filtered.filter(item => item.facilityType === selectedType);
      }
    }

    switch (this.sortBy) {
      case 'name_asc':
        filtered.sort((a, b) => a.name.localeCompare(b.name));
        break;
      case 'name_desc':
        filtered.sort((a, b) => b.name.localeCompare(a.name));
        break;
      case 'type_asc':
        filtered.sort((a, b) => a.facilityType?.localeCompare(b.facilityType));
        break;
      case 'type_desc':
        filtered.sort((a, b) => b.facilityType?.localeCompare(a.facilityType));
        break;
      case 'review_desc':
        filtered.sort((a, b) => (b.reviewCount || 0) - (a.reviewCount || 0));
        break;
      case 'booking_desc':
        filtered.sort((a, b) => (b.bookingCount || 0) - (a.bookingCount || 0));
        break;
    }

    this.totalItems = filtered.length;
    const startIndex = (this.currentPage - 1) * this.pageSize;
    this.listSanBong = filtered.slice(startIndex, startIndex + this.pageSize);
  }

  checkFeild(item: any) {
    this.nameFeildCheck = item.name;
    this.selectedFieldId = item.id;
    this.selectedFieldName = item.name;
    this.currentPage = 1;
    this.applyFilterSort();
  }

  viewDetail(id: any) {
    this.router.navigate([`/list-feilds/detail/${id}`]);
  }
}