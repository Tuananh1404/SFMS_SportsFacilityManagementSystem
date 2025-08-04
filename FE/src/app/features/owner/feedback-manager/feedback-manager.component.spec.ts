import { ComponentFixture, TestBed } from '@angular/core/testing';

import { FeedbackManagerComponent } from './feedback-manager.component';

describe('FeedbackManagerComponent', () => {
  let component: FeedbackManagerComponent;
  let fixture: ComponentFixture<FeedbackManagerComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [FeedbackManagerComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(FeedbackManagerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
