import { getPageHref, getVisiblePages } from "./pagination.js";

export default function PaginationControls({ pageData, onNavigate }) {
  if (!pageData || pageData.totalPages <= 1) return null;

  const links = pageData?._links ?? [];
  const previous = links.find((link) => link.rel === "prev");
  const next = links.find((link) => link.rel === "next");
  const self = links.find((link) => link.rel === "self");

  if (!self) return null;

  return (
    <nav className="pagination-controls" aria-label="Pagination">
      <button
        className="btn btn-secondary btn-small"
        disabled={!previous}
        aria-label="Previous page"
        onClick={() => previous && onNavigate(previous.href)}
      >
        Previous
      </button>
      {getVisiblePages(pageData.page, pageData.totalPages).map((page, index) =>
        page === null ? (
          <span key={`ellipsis-${index}`} className="muted" aria-hidden="true">
            …
          </span>
        ) : (
          <button
            key={page}
            className={`btn btn-small ${page === pageData.page ? "" : "btn-secondary"}`}
            aria-label={`Page ${page}`}
            aria-current={page === pageData.page ? "page" : undefined}
            disabled={page === pageData.page}
            onClick={() => onNavigate(getPageHref(self.href, page))}
          >
            {page}
          </button>
        ),
      )}
      <span className="muted">
        Page {pageData.page} of {pageData.totalPages} ({pageData.totalItems}{" "}
        items)
      </span>
      <button
        className="btn btn-secondary btn-small"
        disabled={!next}
        aria-label="Next page"
        onClick={() => next && onNavigate(next.href)}
      >
        Next
      </button>
    </nav>
  );
}
