import { TicketStatus } from './ticket-status.model';

export interface Ticket {
  id: string;
  fullName: string;
  email: string;
  description: string;
  aiSummary?: string;
  imageUrl?: string;
  status: TicketStatus;
  resolutionText?: string;
  createdAt: string;
  updatedAt: string;
}