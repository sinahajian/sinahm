import { useState } from 'react';
import { Trash2 } from 'lucide-react';
import { ConfirmDialog } from './Dialog';

/**
 * A delete button that asks first. `label` names the item in the question, e.g. 'contact “GitHub”'.
 * If `onDelete` fails (e.g. 409 "still in use"), the dialog shows why and stays open.
 */
export function DeleteButton({
  label,
  onDelete,
  message = 'This cannot be undone.',
}: {
  label: string;
  message?: string;
  onDelete: () => Promise<unknown>;
}) {
  const [confirming, setConfirming] = useState(false);
  return (
    <>
      <button
        type="button"
        className="admin-icon-button admin-icon-button-danger"
        aria-label={`Delete ${label}`}
        title="Delete"
        onClick={() => setConfirming(true)}
      >
        <Trash2 size={16} aria-hidden="true" />
      </button>
      {confirming && (
        <ConfirmDialog
          title={`Delete ${label}?`}
          message={<p>{message}</p>}
          confirmLabel="Delete"
          danger
          onConfirm={async () => {
            await onDelete();
            setConfirming(false);
          }}
          onCancel={() => setConfirming(false)}
        />
      )}
    </>
  );
}
