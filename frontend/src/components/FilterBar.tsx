import type { Epic, TicketType } from '../types';

interface Props {
  epics: Epic[];
  type: TicketType | '';
  epicId: string;
  search: string;
  onTypeChange: (value: TicketType | '') => void;
  onEpicChange: (value: string) => void;
  onSearchChange: (value: string) => void;
  onCreateTicket: () => void;
}

const TICKET_TYPES: TicketType[] = ['Bug', 'Feature', 'Fix'];

export function FilterBar({ epics, type, epicId, search, onTypeChange, onEpicChange, onSearchChange, onCreateTicket }: Props) {
  return (
    <div className="filter-bar">
      <input
        type="search"
        placeholder="Search by title…"
        value={search}
        onChange={(e) => onSearchChange(e.target.value)}
      />
      <select value={type} onChange={(e) => onTypeChange(e.target.value as TicketType | '')}>
        <option value="">All types</option>
        {TICKET_TYPES.map((t) => (
          <option key={t} value={t}>
            {t}
          </option>
        ))}
      </select>
      <select value={epicId} onChange={(e) => onEpicChange(e.target.value)}>
        <option value="">All epics</option>
        {epics.map((epic) => (
          <option key={epic.id} value={epic.id}>
            {epic.title}
          </option>
        ))}
      </select>
      <button type="button" className="primary" onClick={onCreateTicket}>
        + New Ticket
      </button>
    </div>
  );
}
