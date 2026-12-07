export function Tags({ values }: { values: string[] }) {
  return (
    <div className="tags">
      {values.map((text, i) => (
        <span className="tag" key={`${i}-${text}`}>
          {text}
        </span>
      ))}
    </div>
  );
}
