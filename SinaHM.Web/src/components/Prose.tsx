export function Prose({ children }: { children?: string | null }) {
  return children ? <p className="prose-text">{children}</p> : null;
}
