import { ReactFlow, Background, Controls, Position, type Node, type Edge } from '@xyflow/react';
import '@xyflow/react/dist/style.css';
import type { ProjectSummary } from '../../types/contracts';
import { useLocale } from '../../i18n/LocaleProvider';
import { usePreferences } from '../../hooks/usePreferences';

export default function ArchitectureGraph({
  project,
  reducedMotion,
}: {
  project: ProjectSummary;
  reducedMotion: boolean;
}) {
  const { t } = useLocale();
  const { theme } = usePreferences();
  const rows = Math.max(project.technologySkills.length, project.architectureSkills.length, 1);
  const nodes: Node[] = [
    {
      id: 'project',
      position: { x: 290, y: (rows - 1) * 44 },
      data: { label: project.name },
      sourcePosition: Position.Right,
      targetPosition: Position.Left,
      className: 'project-flow-node',
    },
  ];
  const edges: Edge[] = [];
  project.technologySkills.forEach((skill, i) => {
    const id = `technology-${skill.id}`;
    nodes.push({
      id,
      type: 'input',
      position: { x: 0, y: i * 88 },
      data: { label: skill.name },
      sourcePosition: Position.Right,
    });
    edges.push({
      id,
      source: id,
      target: 'project',
      label: t('uses'),
      animated: !reducedMotion,
      type: 'smoothstep',
    });
  });
  project.architectureSkills.forEach((skill, i) => {
    const id = `architecture-${skill.id}`;
    nodes.push({
      id,
      type: 'output',
      position: { x: 580, y: i * 88 },
      data: { label: skill.name },
      targetPosition: Position.Left,
    });
    edges.push({ id, source: 'project', target: id, label: t('follows'), type: 'smoothstep' });
  });
  return (
    <div
      className="architecture-graph"
      dir="ltr"
      role="region"
      aria-label={`${t('relationships')}: ${project.name}`}
    >
      <ReactFlow
        nodes={nodes}
        edges={edges}
        fitView
        fitViewOptions={{ padding: 0.25 }}
        nodesDraggable={false}
        nodesConnectable={false}
        edgesFocusable={false}
        zoomOnScroll={false}
        panOnScroll={false}
        preventScrolling={false}
        minZoom={0.3}
        colorMode={theme}
      >
        <Background color={theme === 'dark' ? '#303238' : '#D0D3DC'} gap={22} />
        <Controls showInteractive={false} />
      </ReactFlow>
      <div className="sr-only">
        {t('technologies')}: {project.technologySkills.map((skill) => skill.name).join(', ')}.{' '}
        {t('architecture')}: {project.architectureSkills.map((skill) => skill.name).join(', ')}.
      </div>
    </div>
  );
}
