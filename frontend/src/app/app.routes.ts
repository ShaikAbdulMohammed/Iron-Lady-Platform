import { Routes } from '@angular/router';
import { ProgramListComponent } from './components/program-list/program-list.component';
import { ProgramFormComponent } from './components/program-form/program-form.component';

import { ProgramAdvisorComponent } from './components/program-advisor/program-advisor.component';
import { AiAdvisorComponent } from './components/ai-advisor/ai-advisor.component';

export const routes: Routes = [
    { path: '', redirectTo: '/programs', pathMatch: 'full' },
    { path: 'programs', component: ProgramListComponent },
    { path: 'programs/new', component: ProgramFormComponent },
    { path: 'programs/edit/:id', component: ProgramFormComponent },
    { path: 'advisor', component: AiAdvisorComponent },
    { path: 'ai-advisor', component: AiAdvisorComponent }
];
