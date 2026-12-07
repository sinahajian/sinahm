import { LazyMotion, m, domAnimation } from 'motion/react';
import type { ReactNode } from 'react';
import { usePreferences } from '../hooks/usePreferences';

export function Reveal({ children }: { children: ReactNode }) {
  const { lightweight, reducedMotion } = usePreferences();
  if (lightweight || reducedMotion) return <>{children}</>;
  return (
    <LazyMotion features={domAnimation}>
      <m.div
        initial={{ opacity: 0, y: 12 }}
        whileInView={{ opacity: 1, y: 0 }}
        viewport={{ once: true, margin: '40px' }}
        transition={{ duration: 0.4 }}
      >
        {children}
      </m.div>
    </LazyMotion>
  );
}
