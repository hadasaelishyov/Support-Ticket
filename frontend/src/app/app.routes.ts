import { Routes } from '@angular/router';

import { HomeComponent } from './pages/home/home.component';
import { CreateTicketComponent } from './pages/create-ticket/create-ticket.component';
import { TicketDetailsComponent } from './pages/ticket-details/ticket-details.component';
import { AdminTicketsComponent } from './pages/admin-tickets/admin-tickets.component';
import { TrackTicketComponent } from './pages/track-ticket/track-ticket.component';

export const routes: Routes = [
  { path: '', component: HomeComponent },
  { path: 'create-ticket', component: CreateTicketComponent },
  { path: 'track-ticket', component: TrackTicketComponent },
  { path: 'tickets/:id', component: TicketDetailsComponent },
  { path: 'admin/tickets', component: AdminTicketsComponent },
  { path: '**', redirectTo: '' }
];