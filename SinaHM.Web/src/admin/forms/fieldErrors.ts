/** Validation messages by form field name, e.g. "translations[0].name" → ["This field is required."]. */
export type FieldErrors = Record<string, string[]>;

/**
 * Maps the API's field names onto form field names: the API uses C# names ("Translations[0].LangCode"),
 * forms use the JSON names ("translations[0].langCode"). JSON binding errors ("$.displayOrder")
 * are mapped too. A key that names no field (e.g. "translations") is still kept for the summary.
 */
export function normalizeFieldErrors(errors: Record<string, string[]>): FieldErrors {
  const result: FieldErrors = {};
  for (const [key, messages] of Object.entries(errors)) {
    const name = key
      .replace(/^\$\.?/, '')
      .split('.')
      .map((part) => part.charAt(0).toLowerCase() + part.slice(1))
      .join('.');
    (result[name] ??= []).push(...messages);
  }
  return result;
}

/** The input id of a field, so labels, messages and the error summary can point at it. */
export function fieldId(name: string): string {
  return `field-${name.replace(/[^A-Za-z0-9]+/g, '-').replace(/-$/, '')}`;
}

/** A readable name for a field: "translations[0].langCode" → "Translations 1 › Lang code". */
export function fieldLabel(name: string): string {
  return name
    .split('.')
    .map((part) =>
      part
        .replace(/\[(\d+)\]/g, (_, index: string) => ` ${Number(index) + 1}`)
        .replace(/([a-z])([A-Z])/g, '$1 $2')
        .toLowerCase()
        .replace(/^./, (first) => first.toUpperCase()),
    )
    .join(' › ');
}

/** Removes the errors of a field and of everything inside it. */
export function withoutField(errors: FieldErrors, name: string): FieldErrors {
  const remaining = Object.entries(errors).filter(
    ([key]) => key !== name && !key.startsWith(`${name}.`) && !key.startsWith(`${name}[`),
  );
  return remaining.length === Object.keys(errors).length ? errors : Object.fromEntries(remaining);
}
