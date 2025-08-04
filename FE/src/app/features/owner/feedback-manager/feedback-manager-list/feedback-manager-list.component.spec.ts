import { ComponentFixture, TestBed } from '@angular/core/testing';

import { FeedbackManagerListComponent } from './feedback-manager-list.component';

describe('FeedbackManagerListComponent', () => {
  let component: FeedbackManagerListComponent;
  let fixture: ComponentFixture<FeedbackManagerListComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [FeedbackManagerListComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(FeedbackManagerListComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
