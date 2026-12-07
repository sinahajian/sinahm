import {
  Server,
  Monitor,
  Database,
  Network,
  Workflow,
  FlaskConical,
  Sparkles,
  Code2,
  ChevronDown,
  type LucideIcon,
} from 'lucide-react';
import { Section, QueryPanel, ContentImage } from '../../components/ui';
import { useSkills } from '../../hooks/usePortfolio';
import { useLocale } from '../../i18n/LocaleProvider';
import type { MessageKey } from '../../i18n/messages';
import type { Skill } from '../../types/contracts';

const categories: { pattern: RegExp; key: MessageKey; icon: LucideIcon }[] = [
  { pattern: /backend|back.end|بک.?اند/i, key: 'backend', icon: Server },
  { pattern: /frontend|front.end|فرانت/i, key: 'frontend', icon: Monitor },
  { pattern: /database|datenbank|پایگاه|داده/i, key: 'databases', icon: Database },
  { pattern: /architect|architektur|معماری/i, key: 'softwareArchitecture', icon: Network },
  { pattern: /devops|دواپس/i, key: 'devops', icon: Workflow },
  { pattern: /test|آزمون|تست/i, key: 'testing', icon: FlaskConical },
  { pattern: /artificial|intelligen|^ai$|هوش/i, key: 'ai', icon: Sparkles },
];

export function SkillsSection() {
  const { t } = useLocale();
  const skills = useSkills();
  return (
    <Section
      id="skills"
      eyebrow={t('toolkit')}
      title={t('skillsTitle')}
      description={t('skillsIntro')}
    >
      <QueryPanel query={skills} empty={!skills.data?.length} emptyText={t('skillsEmpty')}>
        <div className="skills-grid">
          {skills.data?.map((group) => {
            const category = categories.find((item) => item.pattern.test(group.name));
            const Icon = category?.icon || Code2;
            return (
              <article className="card skill-category" key={group.id}>
                <div className="skill-heading">
                  <span className="small-icon">
                    <Icon size={20} />
                  </span>
                  <h3>{category ? t(category.key) : group.name}</h3>
                </div>
                {group.description && <p className="muted text-sm mb-5">{group.description}</p>}
                <div className="skill-list">
                  {(group.children.length ? group.children : [group]).map((skill) => (
                    <SkillItem key={skill.id} skill={skill} />
                  ))}
                </div>
              </article>
            );
          })}
        </div>
      </QueryPanel>
    </Section>
  );
}
function SkillItem({ skill }: { skill: Skill }) {
  const { label } = useLocale();
  return (
    <details className="skill-item">
      <summary>
        <ContentImage
          src={skill.iconUrl}
          alt=""
          className="skill-icon"
          fallback={
            <span className="skill-glyph" aria-hidden="true">
              {skill.name.slice(0, 2)}
            </span>
          }
        />
        <span>{skill.name}</span>
        <ChevronDown size={14} className="disclosure-chevron" />
      </summary>
      <div className="skill-detail">
        {skill.level && <span className="tag">{label(skill.level)}</span>}
        {skill.description && <p>{skill.description}</p>}
        {!!skill.children.length && (
          <div className="nested-skills">
            {skill.children.map((child) => (
              <SkillItem key={child.id} skill={child} />
            ))}
          </div>
        )}
      </div>
    </details>
  );
}
