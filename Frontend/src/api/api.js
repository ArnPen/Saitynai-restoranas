const BASE_URL = import.meta.env.DEV
  ? import.meta.env.VITE_API_URL || "http://localhost:5298"
  : "";
const STORAGE_KEY = "session";
const SAFE_METHODS = new Set(["GET", "HEAD", "OPTIONS", "TRACE"]);

let csrfToken = null;
let refreshPromise = null;

export const imageUrl = (url) =>
  url ? (url.startsWith("/") ? `${BASE_URL}${url}` : url) : null;

export const session = {
  get() {
    try {
      const stored = JSON.parse(localStorage.getItem(STORAGE_KEY));
      if (stored?.accessToken || stored?.refreshToken) {
        localStorage.removeItem(STORAGE_KEY);
        return null;
      }
      return stored;
    } catch {
      return null;
    }
  },
  set(user) {
    localStorage.setItem(STORAGE_KEY, JSON.stringify({ user }));
  },
  clear() {
    localStorage.removeItem(STORAGE_KEY);
  },
};

async function parseError(res) {
  try {
    const body = await res.json();
    if (body.errors) return Object.values(body.errors).flat().join(" ");
    return body.detail || body.title || `Request failed (${res.status})`;
  } catch {
    return `Request failed (${res.status})`;
  }
}

async function getCsrfToken(forceRefresh = false) {
  if (csrfToken && !forceRefresh) return csrfToken;

  const res = await fetch(`${BASE_URL}/api/auth/csrf`, {
    credentials: "include",
    cache: "no-store",
  });
  if (!res.ok) throw new Error(await parseError(res));
  csrfToken = (await res.json()).requestToken;
  return csrfToken;
}

async function refreshSession() {
  refreshPromise ??= (async () => {
    const token = await getCsrfToken(true);
    const res = await fetch(`${BASE_URL}/api/auth/refresh`, {
      method: "POST",
      headers: { "X-CSRF-TOKEN": token },
      credentials: "include",
    });
    if (!res.ok) throw new Error(await parseError(res));

    const user = await res.json();
    session.set(user);
    await getCsrfToken(true);
    return user;
  })().finally(() => {
    refreshPromise = null;
  });
  return refreshPromise;
}

async function send(path, { method = "GET", body, form } = {}) {
  const headers = {};
  const upperMethod = method.toUpperCase();
  if (!SAFE_METHODS.has(upperMethod))
    headers["X-CSRF-TOKEN"] = await getCsrfToken();

  let payload;
  if (form) {
    payload = form;
  } else if (body !== undefined) {
    headers["Content-Type"] = "application/json";
    payload = JSON.stringify(body);
  }

  return fetch(`${BASE_URL}${path}`, {
    method,
    headers,
    body: payload,
    credentials: "include",
  });
}

export async function request(path, options = {}) {
  const authRoute = path.startsWith("/api/auth/");
  if (path === "/api/auth/login" || path === "/api/auth/register")
    await getCsrfToken(true);

  let res = await send(path, options);

  if (res.status === 401 && session.get()?.user && !authRoute) {
    try {
      await refreshSession();
      res = await send(path, options);
    } catch {
      session.clear();
      window.dispatchEvent(new Event("auth:logout"));
    }
  }

  if (!res.ok) throw new Error(await parseError(res));

  const data = res.status === 204 ? null : await res.json();
  if (path === "/api/auth/login" || path === "/api/auth/register") {
    session.set(data);
    await getCsrfToken(true);
  } else if (path === "/api/auth/logout") {
    session.clear();
    csrfToken = null;
    await getCsrfToken(true);
  }
  return data;
}

const json = (method, body) => ({ method, body });
const pageQuery = ({ page = 1, pageSize = 2, ...filters } = {}) => {
  const query = new URLSearchParams({
    page: String(page),
    pageSize: String(pageSize),
  });
  Object.entries(filters).forEach(([key, value]) => {
    if (value !== undefined && value !== null && value !== "")
      query.set(key, String(value));
  });
  return `?${query}`;
};

export const api = {
  register: (data) => request("/api/auth/register", json("POST", data)),
  login: (data) => request("/api/auth/login", json("POST", data)),
  logout: () => request("/api/auth/logout", { method: "POST" }),

  getRestaurants: (options) => request(`/api/restaurants${pageQuery(options)}`),
  getPendingRestaurants: (options = {}) =>
    request(`/api/restaurants${pageQuery({ ...options, status: "pending" })}`),
  getMyRestaurants: (options) =>
    request(`/api/restaurants/mine${pageQuery(options)}`),
  getRestaurant: (id) => request(`/api/restaurants/${id}`),
  createRestaurant: (data) => request("/api/restaurants", json("POST", data)),
  updateRestaurant: (id, data) =>
    request(`/api/restaurants/${id}`, json("PUT", data)),
  deleteRestaurant: (id) =>
    request(`/api/restaurants/${id}`, { method: "DELETE" }),
  approveRestaurant: (id) =>
    request(`/api/restaurants/${id}/approve`, { method: "POST" }),
  uploadRestaurantImage: (id, file) => {
    const form = new FormData();
    form.append("file", file);
    return request(`/api/restaurants/${id}/image`, { method: "POST", form });
  },

  getMenu: (restaurantId, options) =>
    request(`/api/restaurants/${restaurantId}/menu${pageQuery(options)}`),
  createCategory: (restaurantId, data) =>
    request(`/api/restaurants/${restaurantId}/categories`, json("POST", data)),
  updateCategory: (restaurantId, categoryId, data) =>
    request(
      `/api/restaurants/${restaurantId}/categories/${categoryId}`,
      json("PUT", data),
    ),
  deleteCategory: (restaurantId, categoryId) =>
    request(`/api/restaurants/${restaurantId}/categories/${categoryId}`, {
      method: "DELETE",
    }),

  getFood: (restaurantId, categoryId, foodId) =>
    request(
      `/api/restaurants/${restaurantId}/categories/${categoryId}/foods/${foodId}`,
    ),
  createFood: (restaurantId, categoryId, data) =>
    request(
      `/api/restaurants/${restaurantId}/categories/${categoryId}/foods`,
      json("POST", data),
    ),
  updateFood: (restaurantId, categoryId, foodId, data) =>
    request(
      `/api/restaurants/${restaurantId}/categories/${categoryId}/foods/${foodId}`,
      json("PUT", data),
    ),
  deleteFood: (restaurantId, categoryId, foodId) =>
    request(
      `/api/restaurants/${restaurantId}/categories/${categoryId}/foods/${foodId}`,
      { method: "DELETE" },
    ),
  uploadFoodImage: (restaurantId, categoryId, foodId, file) => {
    const form = new FormData();
    form.append("file", file);
    return request(
      `/api/restaurants/${restaurantId}/categories/${categoryId}/foods/${foodId}/image`,
      { method: "POST", form },
    );
  },

  getReviews: (restaurantId, categoryId, foodId, options) =>
    request(
      `/api/restaurants/${restaurantId}/categories/${categoryId}/foods/${foodId}/reviews${pageQuery(options)}`,
    ),
  createReview: (restaurantId, categoryId, foodId, data) =>
    request(
      `/api/restaurants/${restaurantId}/categories/${categoryId}/foods/${foodId}/reviews`,
      json("POST", data),
    ),
  deleteReview: (restaurantId, categoryId, foodId, reviewId) =>
    request(
      `/api/restaurants/${restaurantId}/categories/${categoryId}/foods/${foodId}/reviews/${reviewId}`,
      { method: "DELETE" },
    ),

  getUsers: () => request("/api/users"),
  deleteUser: (id) => request(`/api/users/${id}`, { method: "DELETE" }),
  followPage: (href) => request(href),
};
