import { client } from './client';
import type { LoginResponse } from '../types';

export function signup(name: string, username: string, email: string, password: string) {
  return client.post('/auth/signup', { name, username, email, password });
}

export function login(email: string, password: string) {
  return client.post<LoginResponse>('/auth/login', { email, password });
}

export function verifyEmail(token: string) {
  return client.post('/auth/verify-email', { token });
}

export function resendVerification(email: string) {
  return client.post('/auth/resend-verification', { email });
}
