import { ComponentFixture, TestBed } from '@angular/core/testing';

import { OwnerBookingDetailComponent } from './owner-booking-detail.component';

describe('OwnerBookingDetailComponent', () => {
  let component: OwnerBookingDetailComponent;
  let fixture: ComponentFixture<OwnerBookingDetailComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [OwnerBookingDetailComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(OwnerBookingDetailComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
