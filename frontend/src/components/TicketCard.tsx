import { useDraggable } from '@dnd-kit/core';
import type { Ticket } from '../types';

interface Props {
  ticket: Ticket;
  onOpen: (ticket: Ticket) => void;
}

export function TicketCard({ ticket, onOpen }: Props) {
  const { attributes, listeners, setNodeRef, transform, isDragging } = useDraggable({
    id: ticket.id,
  });

  const style = transform
    ? { transform: `translate3d(${transform.x}px, ${transform.y}px, 0)`, zIndex: 10 }
    : undefined;

  return (
    <div
      ref={setNodeRef}
      style={style}
      {...listeners}
      {...attributes}
      className={`ticket-card${isDragging ? ' dragging' : ''}`}
      onClick={() => onOpen(ticket)}
    >
      <div className={`ticket-type ticket-type-${ticket.type.toLowerCase()}`}>{ticket.type}</div>
      <div className="ticket-title">{ticket.title}</div>
      {ticket.epicTitle && <div className="ticket-epic">{ticket.epicTitle}</div>}
    </div>
  );
}
