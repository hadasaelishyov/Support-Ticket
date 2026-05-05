import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';

import { Ticket } from '../../models/ticket.model';
import { TicketStatus } from '../../models/ticket-status.model';
import { TicketApiService } from '../../services/ticket-api.service';

@Component({
  selector: 'app-admin-tickets',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './admin-tickets.component.html',
  styleUrl: './admin-tickets.component.css'
})
export class AdminTicketsComponent implements OnInit {
  tickets: Ticket[] = [];

  selectedStatus: TicketStatus | '' = '';
  searchText = '';

  statuses: TicketStatus[] = [
    'Open',
    'InProgress',
    'Resolved',
    'Closed'
  ];

  isLoading = false;
  errorMessage = '';
  successMessage = '';

  constructor(private ticketApiService: TicketApiService) {}

  ngOnInit(): void {
    this.loadTickets();
  }

  loadTickets(): void {
    this.isLoading = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.ticketApiService
      .getTickets(this.selectedStatus, this.searchText)
      .subscribe({
        next: tickets => {
          this.tickets = tickets;
          this.isLoading = false;
        },
        error: () => {
          this.errorMessage = 'Failed to load tickets.';
          this.isLoading = false;
        }
      });
  }

  updateStatus(ticket: Ticket): void {
    this.errorMessage = '';
    this.successMessage = '';

    this.ticketApiService
      .updateTicketStatus(ticket.id, { status: ticket.status })
      .subscribe({
        next: updatedTicket => {
          this.replaceTicket(updatedTicket);
          this.successMessage = 'Status updated successfully.';
        },
        error: () => {
          this.errorMessage = 'Failed to update status.';
        }
      });
  }

  updateResolution(ticket: Ticket): void {
    this.errorMessage = '';
    this.successMessage = '';

    this.ticketApiService
      .updateTicketResolution(ticket.id, {
        resolutionText: ticket.resolutionText || ''
      })
      .subscribe({
        next: updatedTicket => {
          this.replaceTicket(updatedTicket);
          this.successMessage = 'Resolution updated successfully.';
        },
        error: () => {
          this.errorMessage = 'Failed to update resolution.';
        }
      });
  }

  saveTicket(ticket: Ticket): void {
    this.errorMessage = '';
    this.successMessage = '';

    this.ticketApiService
      .updateTicketStatus(ticket.id, { status: ticket.status })
      .subscribe({
        next: statusUpdatedTicket => {
          this.ticketApiService
            .updateTicketResolution(statusUpdatedTicket.id, {
              resolutionText: ticket.resolutionText || ''
            })
            .subscribe({
              next: fullyUpdatedTicket => {
                this.replaceTicket(fullyUpdatedTicket);
                this.successMessage = 'Ticket saved successfully.';
              },
              error: () => {
                this.errorMessage = 'Status was saved, but resolution update failed.';
              }
            });
        },
        error: () => {
          this.errorMessage = 'Failed to save ticket.';
        }
      });
  }

  clearFilters(): void {
    this.selectedStatus = '';
    this.searchText = '';
    this.loadTickets();
  }

  private replaceTicket(updatedTicket: Ticket): void {
    const index = this.tickets.findIndex(ticket => ticket.id === updatedTicket.id);

    if (index !== -1) {
      this.tickets[index] = updatedTicket;
    }
  }
}