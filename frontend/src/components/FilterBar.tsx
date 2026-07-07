import type { Epic, Team, TicketType } from '../types';

interface Props {
  teams: Team[];
  selectedTeamId: string;
  epics: Epic[];
  type: TicketType | '';
  epicId: string;
  search: string;
  onTeamChange: (teamId: string) => void;
  onTypeChange: (value: TicketType | '') => void;
  onEpicChange: (value: string) => void;
  onSearchChange: (value: string) => void;
  onClearFilters: () => void;
  onCreateTicket: () => void;
}

const TICKET_TYPES: TicketType[] = ['Bug', 'Feature', 'Fix'];

export function FilterBar({
  teams,
  selectedTeamId,
  epics,
  type,
  epicId,
  search,
  onTeamChange,
  onTypeChange,
  onEpicChange,
  onSearchChange,
  onClearFilters,
  onCreateTicket,
}: Props) {
  const hasActiveFilters = type !== '' || epicId !== '' || search !== '';

  return (
    <div className="filter-bar">
      <select value={selectedTeamId} onChange={(e) => onTeamChange(e.target.value)} aria-label="Team">
        {teams.map((team) => (
          <option key={team.id} value={team.id}>
            {team.name}
          </option>
        ))}
      </select>
      <input
        type="search"
        placeholder="Search by title…"
        value={search}
        onChange={(e) => onSearchChange(e.target.value)}
      />
      <select value={type} onChange={(e) => onTypeChange(e.target.value as TicketType | '')} aria-label="Type">
        <option value="">All types</option>
        {TICKET_TYPES.map((t) => (
          <option key={t} value={t}>
            {t}
          </option>
        ))}
      </select>
      <select value={epicId} onChange={(e) => onEpicChange(e.target.value)} aria-label="Epic">
        <option value="">All epics</option>
        {epics.map((epic) => (
          <option key={epic.id} value={epic.id}>
            {epic.title}
          </option>
        ))}
      </select>
      <button type="button" onClick={onClearFilters} disabled={!hasActiveFilters}>
        Clear
      </button>
      <button type="button" className="primary" onClick={onCreateTicket}>
        + New Ticket
      </button>
    </div>
  );
}
