import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Program } from '../models/program';

@Injectable({
  providedIn: 'root'
})
export class ProgramService {
  private http = inject(HttpClient);
  // Using HTTP port from launchSettings.json
  private apiUrl = 'http://localhost:5120/api/programs';

  getPrograms(): Observable<Program[]> {
    return this.http.get<Program[]>(this.apiUrl);
  }

  getProgram(id: string): Observable<Program> {
    return this.http.get<Program>(`${this.apiUrl}/${id}`);
  }

  createProgram(program: Program): Observable<Program> {
    return this.http.post<Program>(this.apiUrl, program);
  }

  updateProgram(id: string, program: Program): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}`, program);
  }

  deleteProgram(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

  recommendPrograms(query: string, context: string = 'Start'): Observable<{
    message: string,
    nextContext: string,
    options: string[],
    reasoning: string, // AI Rationale
    recommendedPrograms: Program[]
  }> {
    return this.http.post<{
      message: string,
      nextContext: string,
      options: string[],
      reasoning: string,
      recommendedPrograms: Program[]
    }>(
      'http://localhost:5120/api/advisor/recommend',
      { query, context }
    );
  }

  getAiRecommendation(data: { goal: string; experience: string; interest: string }): Observable<any> {
    return this.http.post('http://localhost:5120/api/ai/program-advisor', data);
  }

  generateDescription(title: string): Observable<{ description: string }> {
    return this.http.post<{ description: string }>('http://localhost:5120/api/ai/generate-description', { title });
  }
}
