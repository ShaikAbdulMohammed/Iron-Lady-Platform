import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { ProgramService } from '../../services/program.service';
import { Program } from '../../models/program';

@Component({
  selector: 'app-program-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './program-form.component.html',
  styleUrl: './program-form.component.css'
})
export class ProgramFormComponent implements OnInit {
  programForm: FormGroup;
  isEditMode = false;
  programId: string | null = null;

  private fb = inject(FormBuilder);
  private programService = inject(ProgramService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  constructor() {
    this.programForm = this.fb.group({
      title: ['', Validators.required],
      description: ['', Validators.required],
      duration: ['', Validators.required],
      status: ['Active', Validators.required]
    });
  }

  ngOnInit(): void {
    this.programId = this.route.snapshot.paramMap.get('id');
    if (this.programId) {
      this.isEditMode = true;
      this.loadProgram(this.programId);
    }
  }

  loadProgram(id: string): void {
    this.programService.getProgram(id).subscribe(data => {
      this.programForm.patchValue(data);
    });
  }

  onSubmit(): void {
    if (this.programForm.invalid) return;

    const program: Program = this.programForm.value;

    if (this.isEditMode && this.programId) {
      program.id = this.programId; // Ensure ID is present for update? Usually handled by backend or ID in URL.
      this.programService.updateProgram(this.programId, program).subscribe(() => {
        this.router.navigate(['/programs']);
      });
    } else {
      this.programService.createProgram(program).subscribe(() => {
        this.router.navigate(['/programs']);
      });
    }
  }

  isGenerating = false;
  generateDescription(): void {
    const title = this.programForm.get('title')?.value;
    if (!title) return;

    this.isGenerating = true;
    this.programService.generateDescription(title).subscribe({
      next: (res) => {
        this.programForm.patchValue({ description: res.description });
        this.isGenerating = false;
      },
      error: () => this.isGenerating = false
    });
  }
}
