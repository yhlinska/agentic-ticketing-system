import { useDroppable } from '@dnd-kit/core';
import type { Ticket, TicketState } from '../types';
import { TICKET_STATE_LABELS } from '../types';
import { TicketCard } from './TicketCard';

interface Props {
  state: TicketState;
  tickets: Ticket[];
  onOpenTicket: (ticket: Ticket) => void;
}

export function KanbanColumn({ state, tickets, onOpenTicket }: Props) {
  const { setNodeRef, isOver } = useDroppable({ id: state });

  return (
    <div ref={setNodeRef} className={`kanban-column${isOver ? ' drop-target' : ''}`}>
      <h2>
        {TICKET_STATE_LABELS[state]} <span className="count">{tickets.length}</span>
      </h2>
      <div className="kanban-column-body">
        {tickets.map((ticket) => (
          <TicketCard key={ticket.id} ticket={ticket} onOpen={onOpenTicket} />
        ))}
      </div>
    </div>
  );
}
