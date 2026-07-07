import { client } from './client';
import type { Epic } from '../types';

export function getEpics(teamId: string) {
  return client.get<Epic[]>(`/teams/${teamId}/epics`);
}

export function createEpic(teamId: string, title: string, description?: string) {
  return client.post<Epic>(`/teams/${teamId}/epics`, { title, description });
}
