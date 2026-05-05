import { TicketStatus } from './ticket-status.model';

export interface UpdateTicketStatus {
  status: TicketStatus;
}

export interface UpdateTicketResolution {
  resolutionText: string;
}