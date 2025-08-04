import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { FormBuilder, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { Router, RouterModule } from '@angular/router';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { TranslateModule } from '@ngx-translate/core';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { Subject, debounceTime, distinctUntilChanged } from 'rxjs';
import { PopupDeleteComponent } from './popup-delete/popup-delete.component';
import { ShareTableModule } from '../../../../shared/components/share-table/share-table.module';
import { PagiComponent } from '../../../../shared/components/pagi/pagi.component';
import { ConcertService } from '../../../../core/api/concert.service';

@Component({
  selector: 'app-concert-by-owner-list',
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
  templateUrl: './concert-by-owner-list.component.html',
  styleUrl: './concert-by-owner-list.component.scss'
})
export class ConcertByOwnerListComponent implements OnInit {
  public isLoading = false;
  public totalCount = 0;
  public listConcert: any[] = [];
  public originalConcertList: any[] = [];
  public selectedConcertId: number | null = null;
  public eventItem: any;
  public isVisible = false;
  public maxheight = '';
  public searchTerms = new Subject<string>();
  public searchText = '';

  public params = {
    page: 1,
    pageSize: 10,
    sortBy: '',
    eventTypeFilter: ''
  };

  public listEventTypes = [
    { value: '', label: 'Tất cả sự kiện' },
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
    private concertService: ConcertService,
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
    this.concertService.getAllEventOwner(this.params.page, this.params.pageSize, this.searchText)
      .subscribe(res => {
        this.isLoading = false;
        this.originalConcertList = res.data;
        this.totalCount = res.data.length;
        this.applyFilterSort();
      });
  }

  applyFilterSort(): void {
    let filtered = [...this.originalConcertList];

    if (this.params.eventTypeFilter) {
      filtered = filtered.filter(item =>
        item.eventType?.toLowerCase() === this.params.eventTypeFilter.toLowerCase()
      );
    }

    switch (this.params.sortBy) {
      case 'title_asc':
        filtered.sort((a, b) => a.title?.localeCompare(b.title));
        break;
      case 'title_desc':
        filtered.sort((a, b) => b.title?.localeCompare(a.title));
        break;
      case 'eventType_asc':
        filtered.sort((a, b) => a.eventType?.localeCompare(b.eventType));
        break;
      case 'eventType_desc':
        filtered.sort((a, b) => b.eventType?.localeCompare(a.eventType));
        break;
      case 'startTime_asc':
        filtered.sort((a, b) => new Date(a.startTime).getTime() - new Date(b.startTime).getTime());
        break;
      case 'startTime_desc':
        filtered.sort((a, b) => new Date(b.startTime).getTime() - new Date(a.startTime).getTime());
        break;
    }

    this.listConcert = filtered;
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
    this.router.navigate([`/concert-by-owner/edit/${id}`]);
  }

  toggleMenu(id: number): void {
    this.selectedConcertId = this.selectedConcertId === id ? null : id;
  }

  openDeletePopup(item?: any): void {
    this.eventItem = item;
    this.isVisible = true;
  }

  handleChangeVisible(data: any): void {
    this.isVisible = data.visible;
    if (data.isSuccess === true) {
      this.viewListFacility();
    }
  }
}
