import axios from 'axios';

export const api = axios.create({
  baseURL: process.env.REACT_APP_API_URL ?? 'http://localhost:5120',
  timeout: 30000,
  headers: { 'Content-Type': 'application/json' }
});

export function getApiError(error: unknown): string {
  if (axios.isAxiosError(error)) {
    const responseData = error.response?.data as { detail?: string; title?: string } | undefined;
    return responseData?.detail ?? responseData?.title ?? error.message;
  }
  return error instanceof Error ? error.message : 'An unexpected error occurred.';
}
