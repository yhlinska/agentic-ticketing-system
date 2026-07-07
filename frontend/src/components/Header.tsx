import { NavLink } from 'react-router-dom';
import { useAuth } from '../auth/AuthContext';

export function Header() {
  const { user, logout } = useAuth();

  return (
    <header className="app-header">
      <div className="header-left">
        <h1>TeamBoard</h1>
        <nav className="header-tabs">
          <NavLink to="/board" className={({ isActive }) => (isActive ? 'header-tab active' : 'header-tab')}>
            Board
          </NavLink>
          <NavLink to="/teams" className={({ isActive }) => (isActive ? 'header-tab active' : 'header-tab')}>
            Teams
          </NavLink>
          <NavLink to="/epics" className={({ isActive }) => (isActive ? 'header-tab active' : 'header-tab')}>
            Epics
          </NavLink>
        </nav>
      </div>
      <div className="header-controls">
        <span className="current-user">{user?.name}</span>
        <button type="button" onClick={logout}>
          Log out
        </button>
      </div>
    </header>
  );
}
