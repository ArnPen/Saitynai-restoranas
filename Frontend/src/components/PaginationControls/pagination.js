export function getVisiblePages(currentPage, totalPages) {
  if (totalPages <= 0) return [];
  if (totalPages <= 7)
    return Array.from({ length: totalPages }, (_, index) => index + 1);

  const start = Math.max(2, Math.min(currentPage - 2, totalPages - 5));
  const end = Math.min(totalPages - 1, start + 4);
  const pages = [1];

  if (start > 2) pages.push(null);
  for (let page = start; page <= end; page++) pages.push(page);
  if (end < totalPages - 1) pages.push(null);
  pages.push(totalPages);

  return pages;
}

export function getPageHref(href, page) {
  const url = new URL(href, "http://localhost");
  url.searchParams.set("page", String(page));
  return `${url.pathname}${url.search}`;
}
