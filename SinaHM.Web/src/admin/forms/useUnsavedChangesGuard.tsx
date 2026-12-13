import { useCallback, useEffect, useRef } from 'react';
import { useBlocker, type BlockerFunction } from 'react-router';
import { ConfirmDialog } from '../components/Dialog';

/**
 * While `when` is true, asks before leaving: links, back/forward and sign-out show a dialog,
 * closing or reloading the tab shows the browser's own warning.
 * Render the returned `dialog`. Call `allowNavigation()` right before navigating away on purpose
 * (e.g. after saving), because the new state is not rendered yet at that moment.
 */
export function useUnsavedChangesGuard(when: boolean) {
  const active = useRef(when);
  const allowed = useRef(false);
  useEffect(() => {
    active.current = when;
    allowed.current = false;
  }, [when]);

  const shouldBlock = useCallback<BlockerFunction>(
    ({ currentLocation, nextLocation }) =>
      active.current && !allowed.current && currentLocation.pathname !== nextLocation.pathname,
    [],
  );
  const blocker = useBlocker(shouldBlock);

  useEffect(() => {
    if (!when) return;
    const warn = (event: BeforeUnloadEvent) => {
      event.preventDefault();
      event.returnValue = ''; // Older browsers need this to show the warning.
    };
    window.addEventListener('beforeunload', warn);
    return () => window.removeEventListener('beforeunload', warn);
  }, [when]);

  const dialog =
    blocker.state === 'blocked' ? (
      <ConfirmDialog
        title="Discard unsaved changes?"
        message={
          <p>You have changes that are not saved yet. If you leave this page, they are lost.</p>
        }
        confirmLabel="Discard changes"
        cancelLabel="Keep editing"
        danger
        onConfirm={() => blocker.proceed()}
        onCancel={() => blocker.reset()}
      />
    ) : null;

  const allowNavigation = useCallback(() => {
    allowed.current = true;
  }, []);

  return { dialog, allowNavigation };
}
