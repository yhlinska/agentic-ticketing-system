import { useCallback, useEffect, useMemo, useState } from 'react';
import { DndContext, type DragEndEvent, PointerSensor, useSensor, useSensors } from '@dnd-kit/core';
import type { Epic, Team, Ticket, TicketState, TicketType } from '../types';
import { TICKET_STATES } from '../types';
import { getTeams, createTeam } from '../api/teams';
import { getEpics, createEpic } from '../api/epics';
import { getTickets, updateTicketState } from '../api/tickets';
import { extractErrorMessage } from '../api/client';
import { Header } from '../components/Header';
import { FilterBar } from '../components/FilterBar';
import { KanbanColumn } from '../components/KanbanColumn';
import { TicketModal } from '../components/TicketModal';

export function BoardPage() {
  const [teams, setTeams] = useState<Team[]>([]);
  const [selectedTeamId, setSelectedTeamId] = useState<string>('');
  const [epics, setEpics] = useState<Epic[]>([]);
  const [tickets, setTickets] = useState<Ticket[]>([]);
  const [type, setType] = useState<TicketType | ''>('');
  const [epicId, setEpicId] = useState('');
  const [search, setSearch] = useState('');
  const [error, setError] = useState<string | null>(null);
  const [modalTicket, setModalTicket] = useState<Ticket | null | 'new'>(null);

  const sensors = useSensors(useSensor(PointerSensor, { activationConstraint: { distance: 5 } }));

  useEffect(() => {
    getTeams().then((res) => {
      setTeams(res.data);
      if (res.data.length > 0) setSelectedTeamId(res.data[0].id);
    });
  }, []);

  useEffect(() => {
    if (selectedTeamId) getEpics(selectedTeamId).then((res) => setEpics(res.data));
  }, [selectedTeamId]);

  const loadTickets = useCallback(() => {
    if (!selectedTeamId) return;
    getTickets(selectedTeamId, { type: type || undefined, epicId: epicId || undefined, search })
      .then((res) => setTickets(res.data))
      .catch((err) => setError(extractErrorMessage(err)));
  }, [selectedTeamId, type, epicId, search]);

  useEffect(() => {
    const handle = setTimeout(loadTickets, 250);
    return () => clearTimeout(handle);
  }, [loadTickets]);

  const ticketsByState = useMemo(() => {
    const map = new Map<TicketState, Ticket[]>();
    for (const state of TICKET_STATES) map.set(state, []);
    for (const ticket of tickets) map.get(ticket.state)?.push(ticket);
    return map;
  }, [tickets]);

  async function handleDragEnd(event: DragEndEvent) {
    const { active, over } = event;
    if (!over) return;

    const ticketId = active.id as string;
    const newState = over.id as TicketState;
    const ticket = tickets.find((t) => t.id === ticketId);
    if (!ticket || ticket.state === newState) return;

    const previousTickets = tickets;
    setTickets((prev) => prev.map((t) => (t.id === ticketId ? { ...t, state: newState } : t)));
    setError(null);

    try {
      const response = await updateTicketState(ticketId, newState);
      setTickets((prev) => prev.map((t) => (t.id === ticketId ? response.data : t)));
    } catch (err) {
      setTickets(previousTickets);
      setError(extractErrorMessage(err));
    }
  }

  async function handleCreateTeam() {
    const name = window.prompt('New team name:');
    if (!name) return;
    const response = await createTeam(name);
    setTeams((prev) => [...prev, response.data]);
    setSelectedTeamId(response.data.id);
  }

  async function handleCreateEpic() {
    const title = window.prompt('New epic title:');
    if (!title || !selectedTeamId) return;
    const response = await createEpic(selectedTeamId, title);
    setEpics((prev) => [...prev, response.data]);
  }

  function handleTicketSaved(ticket: Ticket) {
    setTickets((prev) => {
      const exists = prev.some((t) => t.id === ticket.id);
      return exists ? prev.map((t) => (t.id === ticket.id ? ticket : t)) : [ticket, ...prev];
    });
    setModalTicket(null);
  }

  return (
    <div className="board-page">
      <Header teams={teams} selectedTeamId={selectedTeamId} onTeamChange={setSelectedTeamId} onCreateTeam={handleCreateTeam} />
      {error && <div className="banner error-banner">{error}</div>}
      <FilterBar
        epics={epics}
        type={type}
        epicId={epicId}
        search={search}
        onTypeChange={setType}
        onEpicChange={setEpicId}
        onSearchChange={setSearch}
        onCreateTicket={() => setModalTicket('new')}
      />
      <button type="button" className="link-button epic-quick-add" onClick={handleCreateEpic}>
        + New Epic
      </button>

      <DndContext sensors={sensors} onDragEnd={handleDragEnd}>
        <div className="kanban-board">
          {TICKET_STATES.map((state) => (
            <KanbanColumn key={state} state={state} tickets={ticketsByState.get(state) ?? []} onOpenTicket={setModalTicket} />
          ))}
        </div>
      </DndContext>

      {modalTicket && (
        <TicketModal
          teamId={selectedTeamId}
          epics={epics}
          ticket={modalTicket === 'new' ? null : modalTicket}
          onClose={() => setModalTicket(null)}
          onSaved={handleTicketSaved}
        />
      )}
    </div>
  );
}
