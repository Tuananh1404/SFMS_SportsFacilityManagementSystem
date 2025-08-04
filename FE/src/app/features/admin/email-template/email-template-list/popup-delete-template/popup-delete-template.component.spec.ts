import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PopupDeleteTemplateComponent } from './popup-delete-template.component';

describe('PopupDeleteTemplateComponent', () => {
  let component: PopupDeleteTemplateComponent;
  let fixture: ComponentFixture<PopupDeleteTemplateComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PopupDeleteTemplateComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(PopupDeleteTemplateComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
