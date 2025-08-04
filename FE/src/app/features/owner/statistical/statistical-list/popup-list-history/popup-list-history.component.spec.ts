import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PopupListHistoryComponent } from './popup-list-history.component';

describe('PopupListHistoryComponent', () => {
  let component: PopupListHistoryComponent;
  let fixture: ComponentFixture<PopupListHistoryComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PopupListHistoryComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(PopupListHistoryComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
