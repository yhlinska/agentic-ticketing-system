import { useState, type FormEvent } from 'react';
import type { Epic } from '../types';
import { createEpic, updateEpic } from '../api/epics';
import { extractErrorMessage } from '../api/client';

interface Props {
  teamId: string;
  epic: Epic | null;
  onClose: () => void;
  onSaved: (epic: Epic) => void;
}

export function EpicForm({ teamId, epic, onClose, onSaved }: Props) {
  const isEditing = !!epic;
  const [title, setTitle] = useState(epic?.title ?? '');
  const [description, setDescription] = useState(epic?.description ?? '');
  const [error, setError] = useState<string | null>(null);
  const [submitting, setSubmitting] = useState(false);

  async function handleSubmit(e: FormEvent) {
    e.preventDefault();
    setError(null);
    setSubmitting(true);
    try {
      const response = isEditing
        ? await updateEpic(teamId, epic!.id, title, description)
        : await createEpic(teamId, title, description);
      onSaved(response.data);
    } catch (err) {
      setError(extractErrorMessage(err));
    } finally {
      setSubmitting(false);
    }
  }

  return (
    <div className="side-form">
      <h2>{isEditing ? 'Edit Epic' : 'New Epic'}</h2>
      <form onSubmit={handleSubmit}>
        <label>
          Title
          <input value={title} onChange={(e) => setTitle(e.target.value)} placeholder="Epic title" required />
        </label>
        <label>
          Description
          <textarea
            value={description}
            onChange={(e) => setDescription(e.target.value)}
            placeholder="Describe the epic…"
            rows={5}
          />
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
  );
}
