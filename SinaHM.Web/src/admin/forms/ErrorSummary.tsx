import { useEffect, useRef } from 'react';
import { CircleAlert } from 'lucide-react';
import { fieldId, fieldLabel, type FieldErrors } from './fieldErrors';

/**
 * Shown above a form after a failed save: the general message and every field message.
 * Each field message jumps to its field; the same message is also shown next to the field.
 * It takes focus after each failed attempt (`attempt` changes), so screen readers announce it.
 */
export function ErrorSummary({
  message,
  errors,
  attempt,
  onFocusField,
}: {
  message: string | null;
  errors: FieldErrors;
  attempt: number;
  onFocusField?: (name: string) => void;
}) {
  const ref = useRef<HTMLDivElement>(null);
  useEffect(() => {
    if (attempt > 0) ref.current?.focus();
  }, [attempt]);

  const entries = Object.entries(errors);
  if (!message && entries.length === 0) return null;
  return (
    <div ref={ref} className="admin-error-summary" role="alert" tabIndex={-1}>
      <p className="admin-error-summary-title">
        <CircleAlert size={18} aria-hidden="true" />
        {message ?? 'Some fields need your attention.'}
      </p>
      {entries.length > 0 && (
        <ul>
          {entries.map(([name, messages]) => (
            <li key={name}>
              <button
                type="button"
                className="admin-link-button"
                onClick={() => {
                  if (onFocusField) onFocusField(name);
                  else focusField(name);
                }}
              >
                {name ? `${fieldLabel(name)}: ` : ''}
                {messages.join(' ')}
              </button>
            </li>
          ))}
        </ul>
      )}
    </div>
  );
}

function focusField(name: string) {
  const field = document.getElementById(fieldId(name));
  field?.scrollIntoView({ block: 'center' });
  field?.focus();
}
