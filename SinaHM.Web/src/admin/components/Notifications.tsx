import {
  createContext,
  useCallback,
  useContext,
  useEffect,
  useRef,
  useState,
  type ReactNode,
} from 'react';
import { CircleAlert, CircleCheck, Info, X } from 'lucide-react';

export type NoticeKind = 'success' | 'error' | 'info';
interface Notice {
  id: number;
  kind: NoticeKind;
  message: string;
}
type Notify = (notice: { kind: NoticeKind; message: string }) => void;

const NotifyContext = createContext<Notify | null>(null);
const visibleFor: Record<NoticeKind, number> = { success: 5000, info: 6000, error: 10000 };
const maxNotices = 4;

/** Short messages after an action ("Contact saved."), read out by screen readers. */
export function NotificationsProvider({ children }: { children: ReactNode }) {
  const [notices, setNotices] = useState<Notice[]>([]);
  const nextId = useRef(0);
  const dismiss = useCallback(
    (id: number) => setNotices((list) => list.filter((notice) => notice.id !== id)),
    [],
  );
  const notify = useCallback<Notify>((notice) => {
    const id = ++nextId.current;
    setNotices((list) => [...list.slice(-(maxNotices - 1)), { ...notice, id }]);
  }, []);
  return (
    <NotifyContext value={notify}>
      {children}
      {/* Always rendered: a live region must exist before messages are added to it. */}
      <div className="admin-toasts" role="status" aria-live="polite">
        {notices.map((notice) => (
          <Toast key={notice.id} notice={notice} onDismiss={dismiss} />
        ))}
      </div>
    </NotifyContext>
  );
}

export function useNotify(): Notify {
  const notify = useContext(NotifyContext);
  if (!notify) throw new Error('NotificationsProvider is required');
  return notify;
}

function Toast({ notice, onDismiss }: { notice: Notice; onDismiss: (id: number) => void }) {
  useEffect(() => {
    const timer = setTimeout(() => onDismiss(notice.id), visibleFor[notice.kind]);
    return () => clearTimeout(timer);
  }, [notice, onDismiss]);
  const Icon =
    notice.kind === 'success' ? CircleCheck : notice.kind === 'error' ? CircleAlert : Info;
  return (
    <div className={`admin-toast admin-toast-${notice.kind}`}>
      <Icon size={18} aria-hidden="true" />
      <p>{notice.message}</p>
      <button
        type="button"
        className="admin-icon-button"
        aria-label="Dismiss notification"
        onClick={() => onDismiss(notice.id)}
      >
        <X size={16} />
      </button>
    </div>
  );
}
