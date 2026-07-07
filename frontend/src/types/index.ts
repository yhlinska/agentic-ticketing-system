export type TicketType = 'Bug' | 'Feature' | 'Fix';

export type TicketState = 'New' | 'ReadyForImplementation' | 'InProgress' | 'ReadyForAcceptance' | 'Done';

export const TICKET_STATES: TicketState[] = ['New', 'ReadyForImplementation', 'InProgress', 'ReadyForAcceptance', 'Done'];

export const TICKET_STATE_LABELS: Record<TicketState, string> = {
  New: 'New',
  ReadyForImplementation: 'Ready for Implementation',
  InProgress: 'In Progress',
  ReadyForAcceptance: 'Ready for Acceptance',
  Done: 'Done',
};

export interface User {
  id: string;
  name: string;
  username: string;
  email: string;
}

export interface LoginResponse {
  token: string;
  expiresAt: string;
  user: User;
}

export interface Team {
  id: string;
  name: string;
  ticketCount: number;
  epicCount: number;
  modifiedAt: string;
}

export interface Epic {
  id: string;
  title: string;
  description: string | null;
  teamId: string;
  ticketCount: number;
  modifiedAt: string;
}

export interface Ticket {
  id: string;
  type: TicketType;
  state: TicketState;
  title: string;
  body: string;
  createdAt: string;
  modifiedAt: string;
  teamId: string;
  epicId: string | null;
  epicTitle: string | null;
  createdByUserId: string;
  createdByName: string;
}

export interface Comment {
  id: string;
  body: string;
  createdAt: string;
  authorId: string;
  authorName: string;
  ticketId: string;
}
