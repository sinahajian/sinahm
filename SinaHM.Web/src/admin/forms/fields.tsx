import { useState, type ReactNode } from 'react';
import { CircleAlert } from 'lucide-react';
import { fieldId } from './fieldErrors';

/** What every control takes; `form.field(name)` returns name, value, onChange and error. */
interface FieldProps<T> {
  label: string;
  name: string;
  value: T;
  onChange: (value: T) => void;
  error?: string;
  hint?: string;
  required?: boolean;
  disabled?: boolean;
}

/** Ids that tie the hint and the error message to the input for screen readers. */
function describe(id: string, hint?: string, error?: string) {
  return {
    'aria-invalid': error ? true : undefined,
    'aria-describedby':
      [hint && `${id}-hint`, error && `${id}-error`].filter(Boolean).join(' ') || undefined,
  };
}

function FieldShell({
  id,
  label,
  hint,
  error,
  required,
  children,
}: {
  id: string;
  label: string;
  hint?: string;
  error?: string;
  required?: boolean;
  children: ReactNode;
}) {
  return (
    <div className={`admin-field${error ? ' has-error' : ''}`}>
      <label htmlFor={id}>
        {label}
        {required && (
          <span className="admin-required" aria-hidden="true">
            {' '}
            *
          </span>
        )}
      </label>
      {hint && (
        <p id={`${id}-hint`} className="admin-hint">
          {hint}
        </p>
      )}
      {children}
      <FieldError id={id} error={error} />
    </div>
  );
}

function FieldError({ id, error }: { id: string; error?: string }) {
  if (!error) return null;
  return (
    <p id={`${id}-error`} className="admin-field-error">
      <CircleAlert size={14} aria-hidden="true" />
      {error}
    </p>
  );
}

export function TextField({
  type = 'text',
  autoComplete,
  ...props
}: FieldProps<string> & {
  type?: 'text' | 'url' | 'email' | 'password' | 'date' | 'number';
  autoComplete?: string;
}) {
  const id = fieldId(props.name);
  return (
    <FieldShell id={id} {...props}>
      <input
        id={id}
        name={props.name}
        type={type}
        value={props.value}
        onChange={(event) => props.onChange(event.target.value)}
        required={props.required}
        disabled={props.disabled}
        autoComplete={autoComplete}
        {...describe(id, props.hint, props.error)}
      />
    </FieldShell>
  );
}

export function TextAreaField({ rows = 4, ...props }: FieldProps<string> & { rows?: number }) {
  const id = fieldId(props.name);
  return (
    <FieldShell id={id} {...props}>
      <textarea
        id={id}
        name={props.name}
        rows={rows}
        value={props.value}
        onChange={(event) => props.onChange(event.target.value)}
        required={props.required}
        disabled={props.disabled}
        {...describe(id, props.hint, props.error)}
      />
    </FieldShell>
  );
}

/**
 * A whole number. The text is kept while typing (so the field can be empty for a moment);
 * only valid numbers reach the form, and leaving the field shows the form's value again.
 */
export function NumberField(props: FieldProps<number>) {
  const id = fieldId(props.name);
  const [text, setText] = useState(String(props.value));
  const [shown, setShown] = useState(props.value);
  // The form changed the value (e.g. reset): show it.
  if (props.value !== shown) {
    setShown(props.value);
    setText(String(props.value));
  }
  return (
    <FieldShell id={id} {...props}>
      <input
        id={id}
        name={props.name}
        type="number"
        inputMode="numeric"
        step={1}
        value={text}
        onChange={(event) => {
          setText(event.target.value);
          if (/^-?\d+$/.test(event.target.value)) {
            const value = Number(event.target.value);
            setShown(value);
            props.onChange(value);
          }
        }}
        onBlur={() => setText(String(props.value))}
        required={props.required}
        disabled={props.disabled}
        {...describe(id, props.hint, props.error)}
      />
    </FieldShell>
  );
}

export function SelectField({
  options,
  ...props
}: FieldProps<string> & { options: readonly (string | { value: string; label: string })[] }) {
  const id = fieldId(props.name);
  return (
    <FieldShell id={id} {...props}>
      <select
        id={id}
        name={props.name}
        value={props.value}
        onChange={(event) => props.onChange(event.target.value)}
        required={props.required}
        disabled={props.disabled}
        {...describe(id, props.hint, props.error)}
      >
        {options.map((option) => {
          const { value, label } =
            typeof option === 'string' ? { value: option, label: option } : option;
          return (
            <option key={value} value={value}>
              {label}
            </option>
          );
        })}
      </select>
    </FieldShell>
  );
}

export function CheckboxField(props: FieldProps<boolean>) {
  const id = fieldId(props.name);
  return (
    <div className={`admin-field admin-checkbox${props.error ? ' has-error' : ''}`}>
      <div className="admin-checkbox-row">
        <input
          id={id}
          name={props.name}
          type="checkbox"
          checked={props.value}
          onChange={(event) => props.onChange(event.target.checked)}
          disabled={props.disabled}
          {...describe(id, props.hint, props.error)}
        />
        <label htmlFor={id}>{props.label}</label>
      </div>
      {props.hint && (
        <p id={`${id}-hint`} className="admin-hint">
          {props.hint}
        </p>
      )}
      <FieldError id={id} error={props.error} />
    </div>
  );
}
