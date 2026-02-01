import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { Program } from '../../models/program';
import { ProgramService } from '../../services/program.service';

@Component({
  selector: 'app-program-list',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './program-list.component.html',
  styleUrl: './program-list.component.css'
})
export class ProgramListComponent implements OnInit {
  programs: Program[] = [];
  programService = inject(ProgramService);

  ngOnInit(): void {
    this.loadPrograms();
  }

  loadPrograms(): void {
    this.programService.getPrograms().subscribe(data => {
      this.programs = data;
    });
  }

  deleteProgram(id: string): void {
    if (confirm('Are you sure you want to delete this program?')) {
      this.programService.deleteProgram(id).subscribe(() => {
        this.programs = this.programs.filter(p => p.id !== id);
      });
    }
  }
}
