import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PopupAddTemplateComponent } from './popup-add-template.component';

describe('PopupAddTemplateComponent', () => {
  let component: PopupAddTemplateComponent;
  let fixture: ComponentFixture<PopupAddTemplateComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PopupAddTemplateComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(PopupAddTemplateComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
