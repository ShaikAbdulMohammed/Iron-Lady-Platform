import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ProgramService } from '../../services/program.service';

@Component({
  selector: 'app-ai-advisor',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './ai-advisor.component.html',
  styleUrl: './ai-advisor.component.css'
})
export class AiAdvisorComponent {
  goal: string = '';
  experience: string = '';
  interest: string = '';

  isLoading: boolean = false;
  response: any = null;
  errorMessage: string = '';

  private programService = inject(ProgramService);

  getRecommendation() {
    this.isLoading = true;
    this.response = null;
    this.errorMessage = '';

    const data = {
      goal: this.goal,
      experience: this.experience,
      interest: this.interest
    };

    this.programService.getAiRecommendation(data).subscribe({
      next: (res) => {
        this.response = res;
        this.isLoading = false;
      },
      error: (err) => {
        console.error(err);
        this.isLoading = false;
        this.errorMessage = 'Unable to connect to AI Advisor. Please try again later.';
      }
    });
  }
}
