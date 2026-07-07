import { useState, type FormEvent } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { login as loginRequest, resendVerification } from '../api/auth';
import { extractErrorMessage } from '../api/client';
import { useAuth } from '../auth/AuthContext';

export function LoginPage() {
  const { login } = useAuth();
  const navigate = useNavigate();
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState<string | null>(null);
  const [unverified, setUnverified] = useState(false);
  const [resendStatus, setResendStatus] = useState<string | null>(null);
  const [submitting, setSubmitting] = useState(false);

  async function handleSubmit(e: FormEvent) {
    e.preventDefault();
    setError(null);
    setUnverified(false);
    setResendStatus(null);
    setSubmitting(true);
    try {
      const response = await loginRequest(email, password);
      login(response.data.token, response.data.user);
      navigate('/board');
    } catch (err) {
      const message = extractErrorMessage(err);
      setError(message);
      if (message.toLowerCase().includes('verify')) {
        setUnverified(true);
      }
    } finally {
      setSubmitting(false);
    }
  }

  async function handleResend() {
    setResendStatus(null);
    try {
      await resendVerification(email);
      setResendStatus('If an unverified account exists for this email, a new verification link has been sent.');
    } catch (err) {
      setResendStatus(extractErrorMessage(err));
    }
  }

  return (
    <div className="auth-page">
      <form className="auth-form" onSubmit={handleSubmit}>
        <h1>Log in</h1>
        <label>
          Email
          <input type="email" value={email} onChange={(e) => setEmail(e.target.value)} required />
        </label>
        <label>
          Password
          <input type="password" value={password} onChange={(e) => setPassword(e.target.value)} required />
        </label>
        {error && <p className="error-text">{error}</p>}
        {unverified && (
          <button type="button" className="link-button" onClick={handleResend}>
            Resend verification email
          </button>
        )}
        {resendStatus && <p className="info-text">{resendStatus}</p>}
        <button type="submit" disabled={submitting}>
          {submitting ? 'Logging in…' : 'Log in'}
        </button>
        <p>
          Don't have an account? <Link to="/signup">Sign up</Link>
        </p>
      </form>
    </div>
  );
}
