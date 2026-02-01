import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ProgramAdvisorComponent } from './program-advisor.component';

describe('ProgramAdvisorComponent', () => {
  let component: ProgramAdvisorComponent;
  let fixture: ComponentFixture<ProgramAdvisorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ProgramAdvisorComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ProgramAdvisorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
