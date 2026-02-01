import { Component, inject, OnInit, ViewChild, ElementRef, AfterViewChecked } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { ProgramService } from '../../services/program.service';
import { Program } from '../../models/program';

interface ChatMessage {
  text: string;
  isUser: boolean;
  programs?: Program[];
  reasoning?: string; // AI Logic explanation
}

@Component({
  selector: 'app-program-advisor',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './program-advisor.component.html',
  styleUrl: './program-advisor.component.css'
})
export class ProgramAdvisorComponent implements OnInit, AfterViewChecked {
  messages: ChatMessage[] = [];
  currentContext: string = 'Start';
  options: string[] = [];
  isLoading: boolean = false;

  @ViewChild('scrollContainer') private scrollContainer!: ElementRef;

  private programService = inject(ProgramService);

  ngOnInit() {
    // Start conversation immediately
    this.sendMessage('', 'Start');
  }

  ngAfterViewChecked() {
    this.scrollToBottom();
  }

  scrollToBottom(): void {
    try {
      this.scrollContainer.nativeElement.scrollTop = this.scrollContainer.nativeElement.scrollHeight;
    } catch (err) { }
  }

  handleOptionClick(option: string) {
    this.sendMessage(option, this.currentContext);
  }

  sendMessage(query: string, context: string) {
    if (query) {
      this.messages.push({ text: query, isUser: true });
    }

    this.isLoading = true;
    this.options = []; // Clear options while loading

    this.programService.recommendPrograms(query, context).subscribe({
      next: (response) => {
        this.isLoading = false;
        this.currentContext = response.nextContext;
        this.options = response.options;

        // Add AI response
        this.messages.push({
          text: response.message,
          isUser: false,
          programs: response.recommendedPrograms,
          reasoning: response.reasoning
        });
      },
      error: (err) => {
        this.isLoading = false;
        this.messages.push({ text: "I'm having trouble connecting. Please try again.", isUser: false });
        console.error(err);
      }
    });
  }
}
