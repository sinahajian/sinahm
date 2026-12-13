import { useEffect, useId, useRef, useState, type ReactNode } from 'react';
import { CircleAlert } from 'lucide-react';
import { errorMessage } from '../api/client';

/**
 * A modal on the native <dialog>: the browser traps focus, makes the page behind it inert and
 * returns focus afterwards. Esc calls `onClose`; without `onClose` the dialog cannot be dismissed.
 * Mark the element that should get focus first with `data-autofocus`.
 */
export function Modal({
  title,
  onClose,
  alert = false,
  children,
}: {
  title: string;
  onClose?: () => void;
  alert?: boolean;
  children: ReactNode;
}) {
  const ref = useRef<HTMLDialogElement>(null);
  const titleId = useId();
  useEffect(() => {
    const dialog = ref.current;
    if (!dialog || dialog.open) return;
    dialog.showModal();
    dialog.querySelector<HTMLElement>('[data-autofocus]')?.focus();
  }, []);
  return (
    <dialog
      ref={ref}
      className="admin-dialog"
      role={alert ? 'alertdialog' : undefined}
      aria-labelledby={titleId}
      onCancel={(event) => {
        event.preventDefault();
        onClose?.();
      }}
    >
      <h2 id={titleId}>{title}</h2>
      {children}
    </dialog>
  );
}

/**
 * Asks before something that cannot be undone. While `onConfirm` runs both buttons are disabled;
 * if it fails, its error is shown and the dialog stays open. The parent closes it on success.
 */
export function ConfirmDialog({
  title,
  message,
  confirmLabel,
  cancelLabel = 'Cancel',
  danger = false,
  onConfirm,
  onCancel,
}: {
  title: string;
  message: ReactNode;
  confirmLabel: string;
  cancelLabel?: string;
  danger?: boolean;
  onConfirm: () => unknown;
  onCancel: () => void;
}) {
  const [pending, setPending] = useState(false);
  const [error, setError] = useState<string | null>(null);
  async function confirm() {
    setPending(true);
    setError(null);
    try {
      await onConfirm();
    } catch (failure) {
      setError(errorMessage(failure));
      setPending(false);
    }
  }
  return (
    <Modal title={title} alert onClose={pending ? undefined : onCancel}>
      <div className="admin-dialog-body">{message}</div>
      {error && (
        <p className="admin-inline-alert" role="alert">
          <CircleAlert size={16} aria-hidden="true" />
          {error}
        </p>
      )}
      <div className="admin-dialog-actions">
        <button
          type="button"
          className="button button-secondary button-small"
          onClick={onCancel}
          disabled={pending}
          data-autofocus
        >
          {cancelLabel}
        </button>
        <button
          type="button"
          className={`button button-small ${danger ? 'admin-button-danger' : 'button-primary'}`}
          onClick={() => void confirm()}
          disabled={pending}
          aria-busy={pending}
        >
          {pending ? 'Please wait…' : confirmLabel}
        </button>
      </div>
    </Modal>
  );
}
