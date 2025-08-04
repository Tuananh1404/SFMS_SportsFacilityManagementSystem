import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { FormBuilder, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { ShareTableModule } from '../../../../shared/components/share-table/share-table.module';
import { Router, RouterModule } from '@angular/router';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { TranslateModule } from '@ngx-translate/core';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { PagiComponent } from '../../../../shared/components/pagi/pagi.component';
import { FacilityService } from '../../../../core/api/facility.service';
import { PopupDeleteComponent } from './popup-delete/popup-delete.component';
import { Subject, debounceTime, distinctUntilChanged } from 'rxjs';

@Component({
  selector: 'app-list-facility',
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
    PopupDeleteComponent
  ],
  templateUrl: './list-facility.component.html',
  styleUrl: './list-facility.component.scss'
})
export class ListFacilityComponent implements OnInit {
  public isLoading = false;
  public totalCount = 0;
  public listFacility: any[] = [];
  public originalFacilityList: any[] = [];
  public selectedFacilityId: number | null = null;
  public facilityItem: any;
  public isVisible = false;
  public maxheight: string = '';
  public searchTerms = new Subject<string>();
  public searchText = '';

  public params = {
    page: 1,
    pageSize: 10,
    sortBy: '',
    typeFilter: ''
  };

  public listType = [
    { value: '', label: 'Tất cả môn thể thao' },
    { value: 'Bóng đá', label: 'Bóng đá' },
    { value: 'Pickleball', label: 'Pickleball' },
    { value: 'Tennis', label: 'Tennis' },
    { value: 'Bóng rổ', label: 'Bóng rổ' },
    { value: 'Cầu lông', label: 'Cầu lông' }
  ];

  constructor(
    private fb: FormBuilder,
    private cdr: ChangeDetectorRef,
    private router: Router,
    private facilityService: FacilityService,
    private message: NzMessageService
  ) {}

  ngOnInit(): void {
    this.setupSearch();
    this.viewListFacility();
  }

  setupSearch(): void {
    this.searchTerms.pipe(
      debounceTime(300),
      distinctUntilChanged()
    ).subscribe(term => {
      this.searchText = term;
      this.params.page = 1;
      this.viewListFacility();
    });
  }

  onSearch(event: any): void {
    const term = event.target.value;
    this.searchTerms.next(term);
  }

  viewListFacility(): void {
    this.isLoading = true;
    this.facilityService.getAllFacilityOwner(this.params.page, this.params.pageSize, this.searchText)
      .subscribe(res => {
        this.isLoading = false;
        this.originalFacilityList = res.data;
        this.totalCount = res.data.length;
        this.applyFilterSort();
      });
  }

  applyFilterSort(): void {
    let filtered = [...this.originalFacilityList];

    if (this.params.typeFilter) {
      filtered = filtered.filter(f =>
        f.facilityType?.toLowerCase() === this.params.typeFilter.toLowerCase()
      );
    }

    switch (this.params.sortBy) {
      case 'name_asc':
        filtered.sort((a, b) => a.name?.localeCompare(b.name));
        break;
      case 'name_desc':
        filtered.sort((a, b) => b.name?.localeCompare(a.name));
        break;
      case 'address_asc':
        filtered.sort((a, b) => a.address?.localeCompare(b.address));
        break;
      case 'address_desc':
        filtered.sort((a, b) => b.address?.localeCompare(a.address));
        break;
    }

    this.listFacility = filtered;
  }

  toggleSort(field: string): void {
    const asc = `${field}_asc`;
    const desc = `${field}_desc`;

    this.params.sortBy = this.params.sortBy === asc ? desc : asc;
    this.applyFilterSort();
  }

  changePage(e: number): void {
    this.params.page = e;
    this.viewListFacility();
  }

  changePageSize(e: number): void {
    this.params.pageSize = e;
    this.viewListFacility();
  }

  viewDetail(id?: any): void {
    this.router.navigate([`/facility/edit/${id}`]);
  }

  toggleMenu(id: number): void {
    this.selectedFacilityId = this.selectedFacilityId === id ? null : id;
  }

  openDeletePopup(item?: any): void {
    this.facilityItem = item;
    this.isVisible = true;
  }

  handleChangeVisible(data: any): void {
    this.isVisible = data.visible;
    if (data.isSuccess === true) {
      this.viewListFacility();
    }
  }
}
