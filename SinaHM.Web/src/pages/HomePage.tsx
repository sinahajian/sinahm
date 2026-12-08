import { Link } from 'react-router';
import { Hero } from '../features/home/Hero';
import { About } from '../features/home/About';
import { ContactSection } from '../features/home/ContactSection';
import { CustomSections } from '../features/home/CustomSections';
import { SkillsSection } from '../features/skills/SkillsSection';
import { ExperienceSection } from '../features/resume/ExperienceSection';
import { ResearchSection } from '../features/resume/ResearchSection';
import { LearningSection } from '../features/resume/LearningSection';
import { ProjectCard } from '../features/projects/ProjectCard';
import { usePersonFacts, useProfile, useProjects } from '../hooks/usePortfolio';
import { useLocale } from '../i18n/LocaleProvider';
import { Section, QueryPanel } from '../components/ui';
import { Seo } from '../components/Seo';
import { Reveal } from '../components/Reveal';

export default function HomePage() {
  const { locale, t } = useLocale();
  const projects = useProjects();
  const profile = useProfile();
  const facts = usePersonFacts();
  const featured = projects.data?.filter((project) => project.isFeatured);
  const selected = (featured?.length ? featured : projects.data)?.slice(0, 4);
  return (
    <>
      <Seo page="home" profile={profile.data} facts={facts} />
      <Hero />
      <Reveal>
        <Section
          id="projects"
          eyebrow={t('selectedWork')}
          title={t('projectsTitle')}
          description={t('projectsIntro')}
          action={
            <Link className="button button-secondary" to={`/${locale}/projects`}>
              {t('allProjects')}
            </Link>
          }
        >
          <QueryPanel query={projects} empty={!selected?.length} emptyText={t('projectsEmpty')}>
            <div className="projects-grid">
              {selected?.map((project, index) => (
                <ProjectCard key={project.id} project={project} index={index} />
              ))}
            </div>
          </QueryPanel>
        </Section>
      </Reveal>
      <Reveal>
        <About />
      </Reveal>
      <Reveal>
        <SkillsSection />
      </Reveal>
      <Reveal>
        <ExperienceSection />
      </Reveal>
      <Reveal>
        <ResearchSection />
      </Reveal>
      <Reveal>
        <LearningSection />
      </Reveal>
      <CustomSections />
      <ContactSection />
    </>
  );
}
