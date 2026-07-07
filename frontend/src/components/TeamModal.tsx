import { useState, type FormEvent } from 'react';
import type { Team } from '../types';
import { createTeam, updateTeam } from '../api/teams';
import { extractErrorMessage } from '../api/client';

interface Props {
  team: Team | null;
  onClose: () => void;
  onSaved: (team: Team) => void;
}

export function TeamModal({ team, onClose, onSaved }: Props) {
  const isEditing = !!team;
  const [name, setName] = useState(team?.name ?? '');
  const [error, setError] = useState<string | null>(null);
  const [submitting, setSubmitting] = useState(false);

  async function handleSubmit(e: FormEvent) {
    e.preventDefault();
    setError(null);
    setSubmitting(true);
    try {
      const response = isEditing ? await updateTeam(team!.id, name) : await createTeam(name);
      onSaved(response.data);
    } catch (err) {
      setError(extractErrorMessage(err));
    } finally {
      setSubmitting(false);
    }
  }

  return (
    <div className="modal-overlay" onClick={onClose}>
      <div className="modal" onClick={(e) => e.stopPropagation()}>
        <h2>{isEditing ? 'Edit Team' : 'New Team'}</h2>
        <form onSubmit={handleSubmit}>
          <label>
            Name
            <input value={name} onChange={(e) => setName(e.target.value)} placeholder="Team name" required />
          </label>
          {error && <p className="error-text">{error}</p>}
          <div className="modal-actions">
            <button type="button" onClick={onClose}>
              Cancel
            </button>
            <button type="submit" className="primary" disabled={submitting}>
              {submitting ? 'Saving…' : 'Save'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}
