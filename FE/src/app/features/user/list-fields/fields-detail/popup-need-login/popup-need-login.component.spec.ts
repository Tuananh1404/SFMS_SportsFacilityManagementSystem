import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PopupNeedLoginComponent } from './popup-need-login.component';

describe('PopupNeedLoginComponent', () => {
  let component: PopupNeedLoginComponent;
  let fixture: ComponentFixture<PopupNeedLoginComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PopupNeedLoginComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(PopupNeedLoginComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
