import type { ReactNode } from 'react';

export function Section({
  id,
  eyebrow,
  title,
  description,
  action,
  children,
  className = '',
}: {
  id?: string;
  eyebrow?: string;
  title: string;
  description?: string;
  action?: ReactNode;
  children: ReactNode;
  className?: string;
}) {
  return (
    <section
      id={id}
      className={`section ${className}`}
      aria-labelledby={id ? `${id}-title` : undefined}
    >
      <div className="section-heading">
        <div>
          {eyebrow && (
            <p className="eyebrow">
              <span />
              {eyebrow}
            </p>
          )}
          <h2 id={id ? `${id}-title` : undefined}>{title}</h2>
          {description && <p className="section-description">{description}</p>}
        </div>
        {action}
      </div>
      {children}
    </section>
  );
}
