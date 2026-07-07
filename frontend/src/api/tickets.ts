import { client } from './client';
import type { Ticket, TicketType, TicketState, Comment } from '../types';

export interface TicketFilters {
  type?: TicketType;
  epicId?: string;
  search?: string;
}

export function getTickets(teamId: string, filters: TicketFilters = {}) {
  return client.get<Ticket[]>('/tickets', {
    params: {
      teamId,
      type: filters.type,
      epicId: filters.epicId,
      search: filters.search || undefined,
    },
  });
}

export function getTicket(id: string) {
  return client.get<Ticket>(`/tickets/${id}`);
}

export function createTicket(payload: { type: TicketType; title: string; body: string; teamId: string; epicId?: string | null }) {
  return client.post<Ticket>('/tickets', payload);
}

export function updateTicket(id: string, payload: { type: TicketType; title: string; body: string; epicId?: string | null }) {
  return client.put<Ticket>(`/tickets/${id}`, payload);
}

export function updateTicketState(id: string, state: TicketState) {
  return client.patch<Ticket>(`/tickets/${id}/state`, { state });
}

export function getComments(ticketId: string) {
  return client.get<Comment[]>(`/tickets/${ticketId}/comments`);
}

export function createComment(ticketId: string, body: string) {
  return client.post<Comment>(`/tickets/${ticketId}/comments`, { body });
}
