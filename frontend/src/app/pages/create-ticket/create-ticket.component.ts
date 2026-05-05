import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';

import { Ticket } from '../../models/ticket.model';
import { TicketApiService } from '../../services/ticket-api.service';

@Component({
  selector: 'app-create-ticket',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './create-ticket.component.html',
  styleUrl: './create-ticket.component.css'
})
export class CreateTicketComponent {
  fullName = '';
  email = '';
  description = '';
  selectedImage?: File;

  createdTicket?: Ticket;
  errorMessage = '';
  isSubmitting = false;

  constructor(private ticketApiService: TicketApiService) {}

  onImageSelected(event: Event): void {
    const input = event.target as HTMLInputElement;

    if (!input.files || input.files.length === 0) {
      this.selectedImage = undefined;
      return;
    }

    this.selectedImage = input.files[0];
  }

  submit(): void {
    this.errorMessage = '';
    this.createdTicket = undefined;

    if (!this.fullName.trim() || !this.email.trim() || !this.description.trim()) {
      this.errorMessage = 'Please fill in all required fields.';
      return;
    }

    this.isSubmitting = true;

    this.ticketApiService.createTicket({
      fullName: this.fullName,
      email: this.email,
      description: this.description,
      image: this.selectedImage
    }).subscribe({
      next: ticket => {
        this.createdTicket = ticket;
        this.isSubmitting = false;
        this.resetForm();
      },
      error: error => {
        this.errorMessage = error.error || 'Failed to create ticket.';
        this.isSubmitting = false;
      }
    });
  }

  private resetForm(): void {
    this.fullName = '';
    this.email = '';
    this.description = '';
    this.selectedImage = undefined;
  }
}