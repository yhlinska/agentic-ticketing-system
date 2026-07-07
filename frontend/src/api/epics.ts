import { client } from './client';
import type { Epic } from '../types';

export function getEpics(teamId: string) {
  return client.get<Epic[]>(`/teams/${teamId}/epics`);
}

export function createEpic(teamId: string, title: string, description?: string) {
  return client.post<Epic>(`/teams/${teamId}/epics`, { title, description });
}

export function updateEpic(teamId: string, epicId: string, title: string, description?: string) {
  return client.put<Epic>(`/teams/${teamId}/epics/${epicId}`, { title, description });
}

export function deleteEpic(teamId: string, epicId: string) {
  return client.delete<void>(`/teams/${teamId}/epics/${epicId}`);
}
