import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';

@Component({
  selector: 'app-track-ticket',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './track-ticket.component.html',
  styleUrl: './track-ticket.component.css'
})
export class TrackTicketComponent {
  ticketId = '';
  errorMessage = '';

  constructor(private router: Router) {}

  trackTicket(): void {
    this.errorMessage = '';

    if (!this.ticketId.trim()) {
      this.errorMessage = 'Please enter a ticket ID.';
      return;
    }

    this.router.navigate(['/tickets', this.ticketId.trim()]);
  }
}