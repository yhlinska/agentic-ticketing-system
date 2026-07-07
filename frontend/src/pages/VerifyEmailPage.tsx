import { useEffect, useState } from 'react';
import { Link, useLocation, useSearchParams } from 'react-router-dom';
import { verifyEmail, resendVerification } from '../api/auth';
import { extractErrorMessage } from '../api/client';

type Status = 'pending-signup' | 'verifying' | 'success' | 'error';

export function VerifyEmailPage() {
  const [searchParams] = useSearchParams();
  const location = useLocation() as { state?: { justSignedUp?: boolean; email?: string } };
  const token = searchParams.get('token');

  const [status, setStatus] = useState<Status>(token ? 'verifying' : 'pending-signup');
  const [error, setError] = useState<string | null>(null);
  const [resendEmail, setResendEmail] = useState(location.state?.email ?? '');
  const [resendStatus, setResendStatus] = useState<string | null>(null);

  useEffect(() => {
    if (!token) return;
    verifyEmail(token)
      .then(() => setStatus('success'))
      .catch((err) => {
        setError(extractErrorMessage(err));
        setStatus('error');
      });
  }, [token]);

  async function handleResend() {
    setResendStatus(null);
    try {
      await resendVerification(resendEmail);
      setResendStatus('If an unverified account exists for this email, a new verification link has been sent.');
    } catch (err) {
      setResendStatus(extractErrorMessage(err));
    }
  }

  return (
    <div className="auth-page">
      <div className="auth-form">
        {status === 'pending-signup' && (
          <>
            <h1>Check your email</h1>
            <p>We sent a verification link to your email address. Click it to activate your account.</p>
          </>
        )}
        {status === 'verifying' && <h1>Verifying…</h1>}
        {status === 'success' && (
          <>
            <h1>Email verified</h1>
            <p>
              Your email has been verified. You can now <Link to="/login">log in</Link>.
            </p>
          </>
        )}
        {status === 'error' && (
          <>
            <h1>Verification failed</h1>
            <p className="error-text">{error}</p>
          </>
        )}
        {(status === 'error' || status === 'pending-signup') && (
          <div className="resend-block">
            <label>
              Resend verification email
              <input type="email" value={resendEmail} onChange={(e) => setResendEmail(e.target.value)} placeholder="you@example.com" />
            </label>
            <button type="button" onClick={handleResend} disabled={!resendEmail}>
              Resend
            </button>
            {resendStatus && <p className="info-text">{resendStatus}</p>}
          </div>
        )}
      </div>
    </div>
  );
}
