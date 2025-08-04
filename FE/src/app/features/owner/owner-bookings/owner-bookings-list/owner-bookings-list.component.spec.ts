import { ComponentFixture, TestBed } from '@angular/core/testing';

import { OwnerBookingsListComponent } from './owner-bookings-list.component';

describe('OwnerBookingsListComponent', () => {
  let component: OwnerBookingsListComponent;
  let fixture: ComponentFixture<OwnerBookingsListComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [OwnerBookingsListComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(OwnerBookingsListComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
