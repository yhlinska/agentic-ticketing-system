import { client } from './client';
import type { Team } from '../types';

export function getTeams() {
  return client.get<Team[]>('/teams');
}

export function createTeam(name: string) {
  return client.post<Team>('/teams', { name });
}

export function updateTeam(id: string, name: string) {
  return client.put<Team>(`/teams/${id}`, { name });
}

export function deleteTeam(id: string) {
  return client.delete<void>(`/teams/${id}`);
}
