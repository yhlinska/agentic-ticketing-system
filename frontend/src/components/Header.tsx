import type { Team } from '../types';
import { useAuth } from '../auth/AuthContext';

interface Props {
  teams: Team[];
  selectedTeamId: string;
  onTeamChange: (teamId: string) => void;
  onCreateTeam: () => void;
}

export function Header({ teams, selectedTeamId, onTeamChange, onCreateTeam }: Props) {
  const { user, logout } = useAuth();

  return (
    <header className="app-header">
      <h1>Ticketing Board</h1>
      <div className="header-controls">
        <select value={selectedTeamId} onChange={(e) => onTeamChange(e.target.value)}>
          {teams.map((team) => (
            <option key={team.id} value={team.id}>
              {team.name}
            </option>
          ))}
        </select>
        <button type="button" onClick={onCreateTeam}>
          + New Team
        </button>
        <span className="current-user">{user?.name}</span>
        <button type="button" onClick={logout}>
          Log out
        </button>
      </div>
    </header>
  );
}
