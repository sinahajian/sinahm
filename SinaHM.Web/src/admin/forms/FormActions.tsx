import { Link } from 'react-router';

/** Save and cancel, with an "unsaved changes" hint. Cancel goes through the unsaved-changes check. */
export function FormActions({
  submitLabel,
  submitting,
  dirty,
  cancelTo,
}: {
  submitLabel: string;
  submitting: boolean;
  dirty: boolean;
  cancelTo: string;
}) {
  return (
    <div className="admin-form-actions">
      <button
        type="submit"
        className="button button-primary button-small"
        disabled={submitting}
        aria-busy={submitting}
      >
        {submitting ? 'Saving…' : submitLabel}
      </button>
      <Link className="button button-secondary button-small" to={cancelTo}>
        Cancel
      </Link>
      {dirty && !submitting && <span className="admin-dirty">Unsaved changes</span>}
    </div>
  );
}
