
interface PaginationProps {
  page: number;
  totalPages: number;
  hasPrevious: boolean;
  hasNext: boolean;
  onPageChange: (page: number) => void;
  siblingCount?: number;
  className?: string;
}

const ELLIPSIS = 'ellipsis' as const;
type PageItem = number | typeof ELLIPSIS;

export function Pagination({
  page,
  totalPages,
  hasPrevious,
  hasNext,
  onPageChange,
  siblingCount = 1,
  className = '',
}: PaginationProps) {
  if (totalPages <= 1) return null;

  const go = (p: number) => {
    if (p < 1 || p > totalPages || p === page) return;
    onPageChange(p);
  };

  const range = (start: number, end: number) =>
    Array.from({ length: end - start + 1 }, (_, i) => start + i);

  const firstPage = 1;
  const lastPage = totalPages;

  const leftSibling = Math.max(page - siblingCount, 2);
  const rightSibling = Math.min(page + siblingCount, totalPages - 1);

  const showLeftDots = leftSibling > 2;
  const showRightDots = rightSibling < totalPages - 1;

  const pages: PageItem[] = [
    firstPage,
    ...(showLeftDots ? [ELLIPSIS] : range(2, leftSibling - 1)),
    ...range(leftSibling, rightSibling),
    ...(showRightDots ? [ELLIPSIS] : range(rightSibling + 1, lastPage - 1)),
    lastPage,
  ];

  const PageBtn = ({ p }: { p: number }) => (
    <button
      type="button"
      onClick={() => go(p)}
      disabled={p === page}
      aria-current={p === page ? 'page' : undefined}
      className={p === page ? 'current' : undefined}
    >
      {p}
    </button>
  );

  return (
    <nav
      aria-label="Pagination"
      className={`pagination ${className}`}
    >
      <button type="button" onClick={() => go(page - 1)} disabled={!hasPrevious}>
        Prev
      </button>

      {pages.map((p, i) =>
        p === ELLIPSIS ? (
          <span key={`ellipsis-${i}`} className="ellipsis" aria-hidden>
            …
          </span>
        ) : (
          <PageBtn key={p} p={p} />
        )
      )}

      <button type="button" onClick={() => go(page + 1)} disabled={!hasNext}>
        Next
      </button>
    </nav>
  );
}


export function PageSizeSelect({
  value,
  onChange,
  options = [5, 10, 20, 50],
}: {
  value: number;
  onChange: (ps: number) => void;
  options?: number[];
}) {
  return (
    <label className="page-size">
      <span>Rows</span>
      <select value={value} onChange={(e) => onChange(Number(e.target.value))}>
        {options.map((o) => (
          <option key={o} value={o}>
            {o}
          </option>
        ))}
      </select>
    </label>
  );
}