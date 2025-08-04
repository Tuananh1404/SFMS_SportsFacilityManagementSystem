import { ComponentFixture, TestBed } from '@angular/core/testing';

import { HistoryRateComponent } from './history-rate.component';

describe('HistoryRateComponent', () => {
  let component: HistoryRateComponent;
  let fixture: ComponentFixture<HistoryRateComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [HistoryRateComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(HistoryRateComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
