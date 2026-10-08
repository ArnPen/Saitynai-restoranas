const BASE_URL = import.meta.env.VITE_API_URL || "http://localhost:5298";
const STORAGE_KEY = "session";

export const imageUrl = (url) =>
  url ? (url.startsWith("/") ? `${BASE_URL}${url}` : url) : null;

export const session = {
  get() {
    try {
      return JSON.parse(localStorage.getItem(STORAGE_KEY));
    } catch {
      return null;
    }
  },
  set(data) {
    localStorage.setItem(STORAGE_KEY, JSON.stringify(data));
  },
  clear() {
    localStorage.removeItem(STORAGE_KEY);
  },
};

let refreshPromise = null;

async function refreshSession() {
  const current = session.get();
  if (!current?.refreshToken) throw new Error("No session");
  refreshPromise ??= fetch(`${BASE_URL}/api/auth/refresh`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ refreshToken: current.refreshToken }),
  })
    .then(async (res) => {
      if (!res.ok) throw new Error("Session expired");
      const data = await res.json();
      session.set(data);
      return data;
    })
    .finally(() => {
      refreshPromise = null;
    });
  return refreshPromise;
}

async function parseError(res) {
  try {
    const body = await res.json();
    if (body.errors) return Object.values(body.errors).flat().join(" ");
    return body.detail || body.title || `Request failed (${res.status})`;
  } catch {
    return `Request failed (${res.status})`;
  }
}

async function send(path, { method = "GET", body, form } = {}, token) {
  const headers = {};
  if (token) headers.Authorization = `Bearer ${token}`;
  let payload;
  if (form) {
    payload = form;
  } else if (body !== undefined) {
    headers["Content-Type"] = "application/json";
    payload = JSON.stringify(body);
  }
  return fetch(`${BASE_URL}${path}`, { method, headers, body: payload });
}

export async function request(path, options = {}) {
  let res = await send(path, options, session.get()?.accessToken);

  if (
    res.status === 401 &&
    session.get()?.refreshToken &&
    !path.startsWith("/api/auth/")
  ) {
    try {
      const fresh = await refreshSession();
      res = await send(path, options, fresh.accessToken);
    } catch {
      session.clear();
      window.dispatchEvent(new Event("auth:logout"));
    }
  }

  if (!res.ok) throw new Error(await parseError(res));
  return res.status === 204 ? null : res.json();
}

const json = (method, body) => ({ method, body });

export const api = {
  register: (data) => request("/api/auth/register", json("POST", data)),
  login: (data) => request("/api/auth/login", json("POST", data)),
  logout: (refreshToken) =>
    request("/api/auth/logout", json("POST", { refreshToken })),

  getRestaurants: () => request("/api/restaurants"),
  getPendingRestaurants: () => request("/api/restaurants?status=pending"),
  getMyRestaurants: () => request("/api/restaurants/mine"),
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

  getMenu: (restaurantId) => request(`/api/restaurants/${restaurantId}/menu`),
  createCategory: (restaurantId, data) =>
    request(`/api/restaurants/${restaurantId}/categories`, json("POST", data)),
  updateCategory: (id, data) =>
    request(`/api/categories/${id}`, json("PUT", data)),
  deleteCategory: (id) =>
    request(`/api/categories/${id}`, { method: "DELETE" }),

  getFood: (id) => request(`/api/foods/${id}`),
  createFood: (categoryId, data) =>
    request(`/api/categories/${categoryId}/foods`, json("POST", data)),
  updateFood: (id, data) => request(`/api/foods/${id}`, json("PUT", data)),
  deleteFood: (id) => request(`/api/foods/${id}`, { method: "DELETE" }),
  uploadFoodImage: (id, file) => {
    const form = new FormData();
    form.append("file", file);
    return request(`/api/foods/${id}/image`, { method: "POST", form });
  },

  getReviews: (foodId) => request(`/api/foods/${foodId}/reviews`),
  createReview: (foodId, data) =>
    request(`/api/foods/${foodId}/reviews`, json("POST", data)),
  deleteReview: (id) => request(`/api/reviews/${id}`, { method: "DELETE" }),

  getUsers: () => request("/api/users"),
  deleteUser: (id) => request(`/api/users/${id}`, { method: "DELETE" }),
};
