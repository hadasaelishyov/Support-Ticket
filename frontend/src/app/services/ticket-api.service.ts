import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import { Ticket } from '../models/ticket.model';
import { CreateTicket } from '../models/create-ticket.model';
import { TicketStatus } from '../models/ticket-status.model';
import {
  UpdateTicketResolution,
  UpdateTicketStatus
} from '../models/update-ticket.model';

@Injectable({
  providedIn: 'root'
})
export class TicketApiService {
  private readonly apiUrl = 'https://localhost:7111/api/tickets';

  constructor(private http: HttpClient) {}

  createTicket(ticket: CreateTicket): Observable<Ticket> {
    const formData = new FormData();

    formData.append('FullName', ticket.fullName);
    formData.append('Email', ticket.email);
    formData.append('Description', ticket.description);

    if (ticket.image) {
      formData.append('Image', ticket.image);
    }

    return this.http.post<Ticket>(this.apiUrl, formData);
  }

  getTicketById(id: string): Observable<Ticket> {
    return this.http.get<Ticket>(`${this.apiUrl}/${id}`);
  }

  getTickets(status?: TicketStatus | '', searchText?: string): Observable<Ticket[]> {
    let params = new HttpParams();

    if (status) {
      params = params.set('status', status);
    }

    if (searchText && searchText.trim()) {
      params = params.set('searchText', searchText.trim());
    }

    return this.http.get<Ticket[]>(this.apiUrl, { params });
  }

  updateTicketStatus(id: string, dto: UpdateTicketStatus): Observable<Ticket> {
    return this.http.put<Ticket>(`${this.apiUrl}/${id}/status`, dto);
  }

  updateTicketResolution(id: string, dto: UpdateTicketResolution): Observable<Ticket> {
    return this.http.put<Ticket>(`${this.apiUrl}/${id}/resolution`, dto);
  }
}