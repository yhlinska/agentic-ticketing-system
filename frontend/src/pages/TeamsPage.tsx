import { useEffect, useState } from 'react';
import type { Team } from '../types';
import { deleteTeam, getTeams } from '../api/teams';
import { extractErrorMessage } from '../api/client';
import { formatModifiedAt } from '../utils/format';
import { TeamModal } from '../components/TeamModal';

export function TeamsPage() {
  const [teams, setTeams] = useState<Team[]>([]);
  const [error, setError] = useState<string | null>(null);
  const [modalTeam, setModalTeam] = useState<Team | null | 'new'>(null);

  function loadTeams() {
    getTeams()
      .then((res) => setTeams(res.data))
      .catch((err) => setError(extractErrorMessage(err)));
  }

  useEffect(loadTeams, []);

  function handleSaved(team: Team) {
    setTeams((prev) => {
      const exists = prev.some((t) => t.id === team.id);
      return exists ? prev.map((t) => (t.id === team.id ? team : t)) : [...prev, team];
    });
    setModalTeam(null);
  }

  async function handleDelete(team: Team) {
    if (!window.confirm(`Delete team "${team.name}"? This also removes its epics and tickets.`)) return;
    setError(null);
    try {
      await deleteTeam(team.id);
      setTeams((prev) => prev.filter((t) => t.id !== team.id));
    } catch (err) {
      setError(extractErrorMessage(err));
    }
  }

  return (
    <div className="manage-page">
      {error && <div className="banner error-banner">{error}</div>}
      <div className="manage-page-toolbar">
        <button type="button" className="primary" onClick={() => setModalTeam('new')}>
          + New Team
        </button>
      </div>

      <table className="manage-table">
        <thead>
          <tr>
            <th>Name</th>
            <th>Tickets</th>
            <th>Epics</th>
            <th>Last modified</th>
            <th />
          </tr>
        </thead>
        <tbody>
          {teams.map((team) => (
            <tr key={team.id}>
              <td>{team.name}</td>
              <td>{team.ticketCount}</td>
              <td>{team.epicCount}</td>
              <td>{formatModifiedAt(team.modifiedAt)}</td>
              <td>
                <div className="manage-table-actions">
                  <button type="button" onClick={() => setModalTeam(team)}>
                    Edit
                  </button>
                  <button type="button" onClick={() => handleDelete(team)}>
                    Delete
                  </button>
                </div>
              </td>
            </tr>
          ))}
          {teams.length === 0 && (
            <tr>
              <td colSpan={5} className="info-text">
                No teams yet.
              </td>
            </tr>
          )}
        </tbody>
      </table>

      {modalTeam && (
        <TeamModal team={modalTeam === 'new' ? null : modalTeam} onClose={() => setModalTeam(null)} onSaved={handleSaved} />
      )}
    </div>
  );
}
