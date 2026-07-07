import { useEffect, useState } from 'react';
import type { Epic, Team } from '../types';
import { getTeams } from '../api/teams';
import { deleteEpic, getEpics } from '../api/epics';
import { extractErrorMessage } from '../api/client';
import { formatModifiedAt } from '../utils/format';
import { EpicForm } from '../components/EpicForm';

export function EpicsPage() {
  const [teams, setTeams] = useState<Team[]>([]);
  const [selectedTeamId, setSelectedTeamId] = useState('');
  const [epics, setEpics] = useState<Epic[]>([]);
  const [error, setError] = useState<string | null>(null);
  const [formEpic, setFormEpic] = useState<Epic | null | 'new'>(null);

  useEffect(() => {
    getTeams().then((res) => {
      setTeams(res.data);
      if (res.data.length > 0) setSelectedTeamId(res.data[0].id);
    });
  }, []);

  function loadEpics() {
    if (!selectedTeamId) return;
    getEpics(selectedTeamId)
      .then((res) => setEpics(res.data))
      .catch((err) => setError(extractErrorMessage(err)));
  }

  useEffect(loadEpics, [selectedTeamId]);

  function handleTeamChange(teamId: string) {
    setSelectedTeamId(teamId);
    setFormEpic(null);
  }

  function handleSaved(epic: Epic) {
    setEpics((prev) => {
      const exists = prev.some((e) => e.id === epic.id);
      return exists ? prev.map((e) => (e.id === epic.id ? epic : e)) : [...prev, epic];
    });
    setFormEpic(null);
  }

  async function handleDelete(epic: Epic) {
    if (!window.confirm(`Delete epic "${epic.title}"?`)) return;
    setError(null);
    try {
      await deleteEpic(selectedTeamId, epic.id);
      setEpics((prev) => prev.filter((e) => e.id !== epic.id));
      if (formEpic !== 'new' && formEpic?.id === epic.id) setFormEpic(null);
    } catch (err) {
      setError(extractErrorMessage(err));
    }
  }

  return (
    <div className="manage-page">
      {error && <div className="banner error-banner">{error}</div>}
      <div className="manage-page-toolbar">
        <select value={selectedTeamId} onChange={(e) => handleTeamChange(e.target.value)} aria-label="Team">
          {teams.map((team) => (
            <option key={team.id} value={team.id}>
              {team.name}
            </option>
          ))}
        </select>
        <button type="button" className="primary" onClick={() => setFormEpic('new')} disabled={!selectedTeamId}>
          + New Epic
        </button>
      </div>

      <div className="manage-page-body">
        <table className="manage-table">
          <thead>
            <tr>
              <th>Title</th>
              <th>Tickets</th>
              <th>Last modified</th>
              <th />
            </tr>
          </thead>
          <tbody>
            {epics.map((epic) => (
              <tr key={epic.id}>
                <td>{epic.title}</td>
                <td>{epic.ticketCount}</td>
                <td>{formatModifiedAt(epic.modifiedAt)}</td>
                <td>
                  <div className="manage-table-actions">
                    <button type="button" onClick={() => setFormEpic(epic)}>
                      Edit
                    </button>
                    <button type="button" onClick={() => handleDelete(epic)}>
                      Delete
                    </button>
                  </div>
                </td>
              </tr>
            ))}
            {epics.length === 0 && (
              <tr>
                <td colSpan={4} className="info-text">
                  No epics yet.
                </td>
              </tr>
            )}
          </tbody>
        </table>

        {formEpic && (
          <EpicForm
            teamId={selectedTeamId}
            epic={formEpic === 'new' ? null : formEpic}
            onClose={() => setFormEpic(null)}
            onSaved={handleSaved}
          />
        )}
      </div>
    </div>
  );
}
