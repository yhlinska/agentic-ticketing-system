import { useEffect, useState, type FormEvent } from 'react';
import type { Comment, Epic, Ticket, TicketType } from '../types';
import { createComment, createTicket, getComments, updateTicket } from '../api/tickets';
import { extractErrorMessage } from '../api/client';

interface Props {
  teamId: string;
  epics: Epic[];
  ticket: Ticket | null;
  onClose: () => void;
  onSaved: (ticket: Ticket) => void;
}

const TICKET_TYPES: TicketType[] = ['Bug', 'Feature', 'Fix'];

export function TicketModal({ teamId, epics, ticket, onClose, onSaved }: Props) {
  const isEditing = !!ticket;
  const [type, setType] = useState<TicketType>(ticket?.type ?? 'Feature');
  const [title, setTitle] = useState(ticket?.title ?? '');
  const [body, setBody] = useState(ticket?.body ?? '');
  const [epicId, setEpicId] = useState(ticket?.epicId ?? '');
  const [error, setError] = useState<string | null>(null);
  const [submitting, setSubmitting] = useState(false);

  const [comments, setComments] = useState<Comment[]>([]);
  const [newComment, setNewComment] = useState('');

  useEffect(() => {
    if (ticket) {
      getComments(ticket.id).then((res) => setComments(res.data));
    }
  }, [ticket]);

  async function handleSubmit(e: FormEvent) {
    e.preventDefault();
    setError(null);
    setSubmitting(true);
    try {
      const payload = { type, title, body, epicId: epicId || null };
      const response = isEditing
        ? await updateTicket(ticket!.id, payload)
        : await createTicket({ ...payload, teamId });
      onSaved(response.data);
    } catch (err) {
      setError(extractErrorMessage(err));
    } finally {
      setSubmitting(false);
    }
  }

  async function handleAddComment() {
    if (!ticket || !newComment.trim()) return;
    const response = await createComment(ticket.id, newComment.trim());
    setComments((prev) => [...prev, response.data]);
    setNewComment('');
  }

  return (
    <div className="modal-overlay" onClick={onClose}>
      <div className="modal" onClick={(e) => e.stopPropagation()}>
        <h2>{isEditing ? 'Edit Ticket' : 'New Ticket'}</h2>
        <form onSubmit={handleSubmit}>
          <label>
            Type
            <select value={type} onChange={(e) => setType(e.target.value as TicketType)}>
              {TICKET_TYPES.map((t) => (
                <option key={t} value={t}>
                  {t}
                </option>
              ))}
            </select>
          </label>
          <label>
            Title
            <input value={title} onChange={(e) => setTitle(e.target.value)} placeholder="Ticket title" required />
          </label>
          <label>
            Description
            <textarea value={body} onChange={(e) => setBody(e.target.value)} placeholder="Describe the ticket…" rows={4} />
          </label>
          <label>
            Epic
            <select value={epicId} onChange={(e) => setEpicId(e.target.value)}>
              <option value="">No epic</option>
              {epics.map((epic) => (
                <option key={epic.id} value={epic.id}>
                  {epic.title}
                </option>
              ))}
            </select>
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

        {isEditing && (
          <div className="comments-section">
            <h3>Comments</h3>
            <ul className="comment-list">
              {comments.map((c) => (
                <li key={c.id}>
                  <strong>{c.authorName}</strong>: {c.body}
                </li>
              ))}
              {comments.length === 0 && <li className="info-text">No comments yet.</li>}
            </ul>
            <div className="comment-input">
              <input
                value={newComment}
                onChange={(e) => setNewComment(e.target.value)}
                placeholder="Add a comment…"
              />
              <button type="button" onClick={handleAddComment}>
                Post
              </button>
            </div>
          </div>
        )}
      </div>
    </div>
  );
}
