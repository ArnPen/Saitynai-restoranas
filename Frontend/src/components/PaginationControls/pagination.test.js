import assert from "node:assert/strict";
import test from "node:test";
import { getPageHref, getVisiblePages } from "./pagination.js";

test("shows all pages for short result sets and a compact range for long ones", () => {
  assert.deepEqual(getVisiblePages(2, 5), [1, 2, 3, 4, 5]);
  assert.deepEqual(getVisiblePages(1, 10), [1, 2, 3, 4, 5, 6, null, 10]);
  assert.deepEqual(getVisiblePages(5, 10), [1, null, 3, 4, 5, 6, 7, null, 10]);
  assert.deepEqual(getVisiblePages(10, 10), [1, null, 5, 6, 7, 8, 9, 10]);
});

test("changes the page while preserving other query parameters", () => {
  assert.equal(
    getPageHref(
      "/api/restaurants?search=coffee&sort=name&page=2&pageSize=20",
      5,
    ),
    "/api/restaurants?search=coffee&sort=name&page=5&pageSize=20",
  );
});
