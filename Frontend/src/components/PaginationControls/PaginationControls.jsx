export default function PaginationControls({ pageData, onNavigate }) {
  const links = pageData?._links ?? [];
  const previous = links.find((link) => link.rel === "prev");
  const next = links.find((link) => link.rel === "next");

  if (!previous && !next) return null;

  return (
    <nav className="pagination-controls" aria-label="Pagination">
      <button
        className="btn btn-secondary btn-small"
        disabled={!previous}
        onClick={() => previous && onNavigate(previous.href)}
      >
        Previous
      </button>
      <span className="muted">
        Page {pageData.page} of {pageData.totalPages} ({pageData.totalItems}{" "}
        items)
      </span>
      <button
        className="btn btn-secondary btn-small"
        disabled={!next}
        onClick={() => next && onNavigate(next.href)}
      >
        Next
      </button>
    </nav>
  );
}
