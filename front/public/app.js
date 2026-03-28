const API_BASE = '/api';
const STORAGE_KEYS = { session: 'burgerSession', cart: 'burgerCart' };
const ORDER_LABELS = {
  pending: 'În așteptare',
  approved_admin: 'Aprobată de admin',
  approved_provider: 'Aprobată de provider',
  delivered: 'Livrată'
};
const ACCOUNT_CARDS = [
  { role: 'admin', title: 'Admin', email: 'admin@burger.local', password: 'admin123', text: 'Adaugă și șterge produse, aprobă comenzile.' },
  { role: 'provider', title: 'Provider', email: 'provider@burger.local', password: 'provider123', text: 'Aprobă comenzile după admin și marchează livrarea.' },
  { role: 'user', title: 'User', email: 'user@burger.local', password: 'user123', text: 'Alege produse și plasează comenzi.' }
];

const state = {
  session: loadJson(STORAGE_KEYS.session, null),
  cart: loadJson(STORAGE_KEYS.cart, []),
  productsPage: 1,
  ordersPage: 1
};

const el = {
  feedback: document.getElementById('feedback'),
  navToggle: document.getElementById('navToggle'),
  navLinks: document.getElementById('navLinks'),
  logoutButton: document.getElementById('logoutButton'),
  loginForm: document.getElementById('loginForm'),
  accountCards: document.getElementById('accountCards'),
  authIndicator: document.getElementById('authIndicator'),
  createProductForm: document.getElementById('createProductForm'),
  productsGrid: document.getElementById('productsGrid'),
  productSearchInput: document.getElementById('productSearchInput'),
  categoryFilter: document.getElementById('categoryFilter'),
  availabilityFilter: document.getElementById('availabilityFilter'),
  sortFilter: document.getElementById('sortFilter'),
  productCountBadge: document.getElementById('productCountBadge'),
  productPagination: document.getElementById('productPagination'),
  cartItems: document.getElementById('cartItems'),
  summaryItemsCount: document.getElementById('summaryItemsCount'),
  summaryTotal: document.getElementById('summaryTotal'),
  placeOrderButton: document.getElementById('placeOrderButton'),
  orderSearchInput: document.getElementById('orderSearchInput'),
  orderStatusFilter: document.getElementById('orderStatusFilter'),
  orderHistory: document.getElementById('orderHistory'),
  orderPagination: document.getElementById('orderPagination')
};

document.addEventListener('DOMContentLoaded', () => {
  seedUi();
  bindGlobalEvents();
  renderAuthState();

  if (el.loginForm) bindLogin();
  if (el.createProductForm) bindCreateProduct();
  if (el.productsGrid) {
    bindProductFilters();
    loadProducts();
  }
  if (el.cartItems || el.orderHistory) {
    renderCart();
    bindOrderFilters();
    loadOrders();
  }
});

function loadJson(key, fallback) {
  try {
    const value = JSON.parse(localStorage.getItem(key));
    return value ?? fallback;
  } catch {
    return fallback;
  }
}
function saveJson(key, value) { localStorage.setItem(key, JSON.stringify(value)); }
function currentUser() { return state.session?.user || null; }
function isRole(...roles) { return roles.includes(currentUser()?.role); }

async function api(path, options = {}) {
  const headers = { ...(options.headers || {}) };
  if (!(options.body instanceof FormData) && !headers['Content-Type']) headers['Content-Type'] = 'application/json';
  if (state.session?.token) headers.Authorization = `Bearer ${state.session.token}`;
  const response = await fetch(`${API_BASE}${path}`, { ...options, headers });
  const data = await response.json().catch(() => ({}));
  if (!response.ok) throw new Error(data.message || 'Cererea a eșuat.');
  return data;
}

function showFeedback(message, type = 'info') {
  if (!el.feedback) return;
  el.feedback.textContent = message;
  el.feedback.className = `feedback ${type}`;
  el.feedback.classList.remove('hidden');
  clearTimeout(showFeedback.timer);
  showFeedback.timer = setTimeout(() => el.feedback?.classList.add('hidden'), 3500);
}

function seedUi() {
  if (el.accountCards) {
    el.accountCards.innerHTML = `<div class="role-grid">${ACCOUNT_CARDS.map((acc) => `
      <article class="role-card">
        <div class="role-card-header">
          <h3>${acc.title}</h3>
          <span class="role-pill">${acc.role}</span>
        </div>
        <strong>${acc.email}</strong>
        <span>${acc.password}</span>
        <p>${acc.text}</p>
      </article>`).join('')}</div>`;
  }
}

function bindGlobalEvents() {
  el.navToggle?.addEventListener('click', () => el.navLinks?.classList.toggle('open'));
  el.logoutButton?.addEventListener('click', () => {
    state.session = null;
    saveJson(STORAGE_KEYS.session, null);
    showFeedback('Ai ieșit din cont.', 'success');
    renderAuthState();
    if (location.pathname.endsWith('create-product.html')) location.href = 'auth.html';
    if (el.orderHistory) loadOrders();
  });
}

function renderAuthState() {
  const user = currentUser();
  if (el.logoutButton) el.logoutButton.classList.toggle('hidden', !user);
  if (el.authIndicator) {
    el.authIndicator.textContent = user ? `${user.name} • ${user.role}` : 'Nu ești logat';
  }
}

function bindLogin() {
  el.loginForm.addEventListener('submit', async (event) => {
    event.preventDefault();
    const formData = Object.fromEntries(new FormData(el.loginForm).entries());
    try {
      const data = await api('/auth/login', { method: 'POST', body: JSON.stringify(formData) });
      state.session = data;
      saveJson(STORAGE_KEYS.session, data);
      renderAuthState();
      showFeedback('Autentificare reușită.', 'success');
      setTimeout(() => { location.href = 'products.html'; }, 500);
    } catch (error) {
      showFeedback(error.message, 'error');
    }
  });
}

function bindCreateProduct() {
  if (!isRole('admin')) {
    el.createProductForm.innerHTML = '<div class="empty-state"><i class="fa-solid fa-lock"></i><p>Doar adminul poate adăuga produse.</p></div>';
    return;
  }
  el.createProductForm.addEventListener('submit', async (event) => {
    event.preventDefault();
    const formData = new FormData(el.createProductForm);
    formData.set('isAvailable', formData.get('isAvailable') === 'on' ? 'true' : 'false');
    try {
      await api('/products', { method: 'POST', body: formData, headers: {} });
      el.createProductForm.reset();
      showFeedback('Produs adăugat cu succes.', 'success');
    } catch (error) {
      showFeedback(error.message, 'error');
    }
  });
}

function bindProductFilters() {
  ['input', 'change'].forEach((eventName) => {
    el.productSearchInput?.addEventListener(eventName, debounce(() => { state.productsPage = 1; loadProducts(); }, 250));
    el.categoryFilter?.addEventListener(eventName, () => { state.productsPage = 1; loadProducts(); });
    el.availabilityFilter?.addEventListener(eventName, () => { state.productsPage = 1; loadProducts(); });
    el.sortFilter?.addEventListener(eventName, () => { state.productsPage = 1; loadProducts(); });
  });
}

async function loadProducts() {
  try {
    const params = new URLSearchParams({
      page: String(state.productsPage),
      pageSize: '6',
      search: el.productSearchInput?.value || '',
      category: el.categoryFilter?.value || 'all',
      availability: el.availabilityFilter?.value || 'all',
      sort: el.sortFilter?.value || 'newest'
    });
    const data = await api(`/products?${params.toString()}`);
    fillCategoryFilter(data.categories || []);
    renderProducts(data.items || []);
    renderPagination(el.productPagination, data.pagination, (page) => {
      state.productsPage = page;
      loadProducts();
    });
    if (el.productCountBadge) el.productCountBadge.textContent = `${data.pagination.totalItems} produse`;
  } catch (error) {
    showFeedback(error.message, 'error');
  }
}

function fillCategoryFilter(categories) {
  if (!el.categoryFilter || el.categoryFilter.dataset.loaded === 'true') return;
  const current = el.categoryFilter.value || 'all';
  el.categoryFilter.innerHTML = '<option value="all">Toate categoriile</option>' + categories.map((c) => `<option value="${escapeHtml(c)}">${escapeHtml(c)}</option>`).join('');
  el.categoryFilter.value = current;
  el.categoryFilter.dataset.loaded = 'true';
}

function renderProducts(items) {
  if (!el.productsGrid) return;
  if (!items.length) {
    el.productsGrid.innerHTML = '<div class="empty-state"><i class="fa-solid fa-burger"></i><p>Nu există produse pentru filtrele selectate.</p></div>';
    return;
  }
  el.productsGrid.innerHTML = items.map((item) => `
    <article class="card reveal">
      <div class="card-media"><img src="${escapeHtml(item.image_url)}" alt="${escapeHtml(item.name)}" /></div>
      <div class="card-body">
        <div class="card-top"><span class="badge">${escapeHtml(item.category)}</span><strong class="card-price">$${Number(item.price).toFixed(2)}</strong></div>
        <h3>${escapeHtml(item.name)}</h3>
        <p>${escapeHtml(item.description)}</p>
        <div class="card-actions">
          <button class="btn btn-primary btn-sm" ${item.is_available ? '' : 'disabled'} onclick="addToCart(${item.id}, '${escapeJs(item.name)}', ${Number(item.price)}, '${escapeJs(item.image_url)}')">Adaugă în coș</button>
          ${isRole('admin') ? `<button class="btn btn-outline btn-sm" onclick="deleteProduct(${item.id})">Șterge</button>` : ''}
        </div>
      </div>
    </article>`).join('');
}

window.addToCart = function addToCart(productId, name, price, imageUrl) {
  const existing = state.cart.find((item) => item.productId === productId);
  if (existing) existing.quantity += 1;
  else state.cart.push({ productId, name, price, imageUrl, quantity: 1 });
  saveJson(STORAGE_KEYS.cart, state.cart);
  renderCart();
  showFeedback('Produs adăugat în coș.', 'success');
};

window.deleteProduct = async function deleteProduct(productId) {
  if (!isRole('admin')) return;
  try {
    await api(`/products/${productId}`, { method: 'DELETE' });
    state.cart = state.cart.filter((item) => item.productId !== productId);
    saveJson(STORAGE_KEYS.cart, state.cart);
    renderCart();
    loadProducts();
    showFeedback('Produs șters.', 'success');
  } catch (error) {
    showFeedback(error.message, 'error');
  }
};

function renderCart() {
  if (!el.cartItems) return;
  if (!state.cart.length) {
    el.cartItems.innerHTML = '<div class="empty-state"><i class="fa-solid fa-cart-shopping"></i><p>Coșul este gol.</p></div>';
  } else {
    el.cartItems.innerHTML = state.cart.map((item) => `
      <article class="cart-item">
        <img src="${escapeHtml(item.imageUrl)}" alt="${escapeHtml(item.name)}" />
        <div>
          <h4>${escapeHtml(item.name)}</h4>
          <p>$${Number(item.price).toFixed(2)} × ${item.quantity}</p>
        </div>
        <div class="card-actions">
          <button class="btn btn-outline btn-sm" onclick="changeQty(${item.productId}, -1)">-</button>
          <button class="btn btn-outline btn-sm" onclick="changeQty(${item.productId}, 1)">+</button>
        </div>
      </article>`).join('');
  }
  const totalItems = state.cart.reduce((sum, item) => sum + item.quantity, 0);
  const total = state.cart.reduce((sum, item) => sum + item.quantity * Number(item.price), 0);
  if (el.summaryItemsCount) el.summaryItemsCount.textContent = String(totalItems);
  if (el.summaryTotal) el.summaryTotal.textContent = `$${total.toFixed(2)}`;
  if (el.placeOrderButton) {
    el.placeOrderButton.disabled = !state.cart.length || !isRole('user');
    el.placeOrderButton.textContent = isRole('user') ? 'Plasează comanda' : 'Login ca user pentru comandă';
    el.placeOrderButton.onclick = placeOrder;
  }
}

window.changeQty = function changeQty(productId, delta) {
  const item = state.cart.find((entry) => entry.productId === productId);
  if (!item) return;
  item.quantity += delta;
  state.cart = state.cart.filter((entry) => entry.quantity > 0);
  saveJson(STORAGE_KEYS.cart, state.cart);
  renderCart();
};

async function placeOrder() {
  if (!isRole('user')) return showFeedback('Trebuie să fii logat ca user.', 'error');
  if (!state.cart.length) return showFeedback('Coșul este gol.', 'error');
  try {
    await api('/orders', {
      method: 'POST',
      body: JSON.stringify({ items: state.cart.map((item) => ({ productId: item.productId, quantity: item.quantity })) })
    });
    state.cart = [];
    saveJson(STORAGE_KEYS.cart, state.cart);
    renderCart();
    loadOrders();
    showFeedback('Comanda a fost trimisă.', 'success');
  } catch (error) {
    showFeedback(error.message, 'error');
  }
}

function bindOrderFilters() {
  el.orderSearchInput?.addEventListener('input', debounce(() => { state.ordersPage = 1; loadOrders(); }, 250));
  el.orderStatusFilter?.addEventListener('change', () => { state.ordersPage = 1; loadOrders(); });
}

async function loadOrders() {
  if (!el.orderHistory) return;
  if (!currentUser()) {
    el.orderHistory.innerHTML = '<div class="empty-state"><i class="fa-solid fa-lock"></i><p>Login pentru a vedea comenzile.</p></div>';
    if (el.orderPagination) el.orderPagination.innerHTML = '';
    return;
  }
  try {
    const params = new URLSearchParams({
      page: String(state.ordersPage),
      pageSize: '5',
      search: el.orderSearchInput?.value || '',
      status: el.orderStatusFilter?.value || 'all'
    });
    const data = await api(`/orders?${params.toString()}`);
    renderOrders(data.items || []);
    renderPagination(el.orderPagination, data.pagination, (page) => { state.ordersPage = page; loadOrders(); });
  } catch (error) {
    showFeedback(error.message, 'error');
  }
}

function renderOrders(items) {
  if (!el.orderHistory) return;
  if (!items.length) {
    el.orderHistory.innerHTML = '<div class="empty-state"><i class="fa-solid fa-receipt"></i><p>Nu există comenzi pentru filtrele selectate.</p></div>';
    return;
  }
  el.orderHistory.innerHTML = items.map((order) => `
    <article class="order-card">
      <div class="order-card-header">
        <div>
          <strong>Comanda #${order.id}</strong>
          <p>${escapeHtml(order.customer_name)} • ${escapeHtml(order.customer_email)}</p>
        </div>
        <span class="badge">${ORDER_LABELS[order.status] || order.status}</span>
      </div>
      <div class="order-items">${order.items.map((item) => `<div class="summary-row"><span>${escapeHtml(item.name)} × ${item.quantity}</span><strong>$${Number(item.lineTotal).toFixed(2)}</strong></div>`).join('')}</div>
      <div class="summary-row"><span>Total</span><strong>$${Number(order.total_amount).toFixed(2)}</strong></div>
      <div class="card-actions">${renderOrderActions(order)}</div>
    </article>`).join('');
}

function renderOrderActions(order) {
  if (isRole('admin') && order.status === 'pending') {
    return `<button class="btn btn-primary btn-sm" onclick="orderAction(${order.id}, 'admin-approve')">Aprobă</button>`;
  }
  if (isRole('provider') && order.status === 'approved_admin') {
    return `<button class="btn btn-primary btn-sm" onclick="orderAction(${order.id}, 'provider-approve')">Confirmă</button>`;
  }
  if (isRole('provider') && order.status === 'approved_provider') {
    return `<button class="btn btn-primary btn-sm" onclick="orderAction(${order.id}, 'deliver')">Livrează</button>`;
  }
  return '<span class="summary-note">Fără acțiuni disponibile</span>';
}

window.orderAction = async function orderAction(orderId, action) {
  try {
    await api(`/orders/${orderId}/${action}`, { method: 'PATCH' });
    loadOrders();
    showFeedback('Comanda a fost actualizată.', 'success');
  } catch (error) {
    showFeedback(error.message, 'error');
  }
};

function renderPagination(container, pagination, onPageChange) {
  if (!container || !pagination) return;
  const { page, totalPages } = pagination;
  if (totalPages <= 1) {
    container.innerHTML = '';
    return;
  }
  const pages = [];
  for (let i = 1; i <= totalPages; i += 1) pages.push(i);
  container.innerHTML = `
    <button class="btn btn-outline btn-sm" ${page <= 1 ? 'disabled' : ''} data-page="${page - 1}">Anterior</button>
    ${pages.map((p) => `<button class="btn ${p === page ? 'btn-primary' : 'btn-outline'} btn-sm" data-page="${p}">${p}</button>`).join('')}
    <button class="btn btn-outline btn-sm" ${page >= totalPages ? 'disabled' : ''} data-page="${page + 1}">Următor</button>`;
  [...container.querySelectorAll('[data-page]')].forEach((button) => {
    button.addEventListener('click', () => onPageChange(Number(button.dataset.page)));
  });
}

function debounce(callback, delay) {
  let timer;
  return (...args) => {
    clearTimeout(timer);
    timer = setTimeout(() => callback(...args), delay);
  };
}

function escapeHtml(value) {
  return String(value)
    .replaceAll('&', '&amp;')
    .replaceAll('<', '&lt;')
    .replaceAll('>', '&gt;')
    .replaceAll('"', '&quot;')
    .replaceAll("'", '&#39;');
}
function escapeJs(value) { return String(value).replace(/\\/g, '\\\\').replace(/'/g, "\\'"); }
