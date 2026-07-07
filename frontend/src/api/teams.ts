import { client } from './client';
import type { Team } from '../types';

export function getTeams() {
  return client.get<Team[]>('/teams');
}

export function createTeam(name: string) {
  return client.post<Team>('/teams', { name });
}
