import * as Sentry from '@sentry/react';
import { SENTRY_DSN } from './config';

const SENSITIVE_FIELDS = [
  'pin',
  'password',
  'token',
  'refreshToken',
  'authorization',
  'otp',
];

function redactObject(obj) {
  if (!obj) return;
  for (const key of Object.keys(obj)) {
    if (
      SENSITIVE_FIELDS.some((field) =>
        key.toLowerCase().includes(field.toLowerCase()),
      )
    ) {
      obj[key] = '[REDACTED]';
    }
  }
}

Sentry.init({
  dsn: SENTRY_DSN,
  integrations: [Sentry.browserTracingIntegration()],
  tracesSampleRate: 0.2,
  tracePropagationTargets: [
    'localhost',
    /^https:\/\/api\.domain-ewallet-anda\.com/,
  ],
  sendDefaultPii: false,

  beforeSend(event) {
    // 1. Sensor header HTTP
    redactObject(event.request?.headers);

    // 2. Hapus cookies & query string sensitif
    if (event.request) {
      delete event.request.cookies;
      if (event.request.query_string) {
        event.request.query_string = '[REDACTED]';
      }
    }

    // 3. Sensor extra context
    redactObject(event.extra);

    return event;
  },

  beforeBreadcrumb(breadcrumb) {
    // Jangan rekam body atau header sensitif di breadcrumb fetch/xhr
    if (breadcrumb.category === 'xhr' || breadcrumb.category === 'fetch') {
      redactObject(breadcrumb.data);
    }
    return breadcrumb;
  },
});
