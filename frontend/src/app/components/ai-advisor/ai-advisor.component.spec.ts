import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AiAdvisorComponent } from './ai-advisor.component';

describe('AiAdvisorComponent', () => {
  let component: AiAdvisorComponent;
  let fixture: ComponentFixture<AiAdvisorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AiAdvisorComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AiAdvisorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
