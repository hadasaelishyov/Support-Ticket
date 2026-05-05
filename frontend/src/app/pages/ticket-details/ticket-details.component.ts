import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';

import { Ticket } from '../../models/ticket.model';
import { TicketApiService } from '../../services/ticket-api.service';

@Component({
  selector: 'app-ticket-details',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './ticket-details.component.html',
  styleUrl: './ticket-details.component.css'
})
export class TicketDetailsComponent implements OnInit {
  ticket?: Ticket;
  errorMessage = '';
  isLoading = false;

  private readonly backendBaseUrl = 'https://localhost:7111';

  constructor(
    private route: ActivatedRoute,
    private ticketApiService: TicketApiService
  ) {}

  ngOnInit(): void {
    const ticketId = this.route.snapshot.paramMap.get('id');

    if (!ticketId) {
      this.errorMessage = 'Ticket ID was not provided.';
      return;
    }

    this.loadTicket(ticketId);
  }

  loadTicket(ticketId: string): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.ticketApiService.getTicketById(ticketId).subscribe({
      next: ticket => {
        this.ticket = ticket;
        this.isLoading = false;
      },
      error: () => {
        this.errorMessage = 'Ticket was not found.';
        this.isLoading = false;
      }
    });
  }

  getImageUrl(): string | undefined {
    if (!this.ticket?.imageUrl) {
      return undefined;
    }

    return `${this.backendBaseUrl}${this.ticket.imageUrl}`;
  }
}