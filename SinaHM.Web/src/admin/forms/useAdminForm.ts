import { useCallback, useMemo, useState, type FormEvent } from 'react';
import { AdminApiError, errorMessage } from '../api/client';
import { normalizeFieldErrors, withoutField, type FieldErrors } from './fieldErrors';
import { useUnsavedChangesGuard } from './useUnsavedChangesGuard';

/**
 * Form state for one admin editor: values, "unsaved changes" tracking and the API's errors.
 *
 * - `field(name)` gives a control its name, value, onChange and error: `<TextField {...form.field('value')} />`.
 * - `handleSubmit` sends the values with `onSubmit`. On a validation error the messages appear
 *   next to their fields and in `summary`; other errors appear in `summary` only.
 * - After a successful save the form is clean again, then `onSaved` runs (it may navigate away).
 * - Render `unsavedChangesDialog`: leaving with unsaved changes asks first.
 *
 * Validation lives in the API only, so its rules are never duplicated (and never disagree).
 */
export function useAdminForm<T extends object, TResult>(
  initial: T,
  {
    onSubmit,
    onSaved,
  }: {
    onSubmit: (values: T) => Promise<TResult>;
    onSaved?: (result: TResult, values: T) => void;
  },
) {
  const [saved, setSaved] = useState(initial);
  const [values, setValues] = useState(initial);
  const [errors, setErrors] = useState<FieldErrors>({});
  const [formError, setFormError] = useState<string | null>(null);
  const [submitting, setSubmitting] = useState(false);
  const [failedAttempts, setFailedAttempts] = useState(0);

  // Values only ever come from `initial` and plain edits, so their key order is stable.
  const dirty = useMemo(() => JSON.stringify(values) !== JSON.stringify(saved), [values, saved]);
  const guard = useUnsavedChangesGuard(dirty);

  const set = useCallback(<K extends keyof T>(name: K, value: T[K]) => {
    setValues((current) => ({ ...current, [name]: value }));
    setErrors((current) => withoutField(current, String(name)));
  }, []);

  function field<K extends keyof T & string>(name: K) {
    return {
      name,
      value: values[name],
      onChange: (value: T[K]) => set(name, value),
      error: errors[name]?.join(' '),
    };
  }

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (submitting) return;
    setSubmitting(true);
    setFormError(null);
    try {
      const result = await onSubmit(values);
      setSaved(values);
      setErrors({});
      guard.allowNavigation();
      onSaved?.(result, values);
    } catch (error) {
      if (error instanceof AdminApiError && error.isValidation) {
        setErrors(normalizeFieldErrors(error.fieldErrors));
        setFormError(error.message);
      } else if (error instanceof AdminApiError && error.status === 401) {
        // The session-expired dialog is open; nothing was saved yet.
        setFormError('Nothing was saved because your session expired. Sign in again, then save.');
      } else setFormError(errorMessage(error));
      setFailedAttempts((count) => count + 1);
    } finally {
      setSubmitting(false);
    }
  }

  return {
    values,
    set,
    field,
    dirty,
    submitting,
    handleSubmit,
    summary: { message: formError, errors, attempt: failedAttempts },
    unsavedChangesDialog: guard.dialog,
  };
}
