const VALID_USER = "admin";
const VALID_PASS = "Admin1234";
const STORAGE_KEY = "qa_inventory_items_v1";

let items = JSON.parse(localStorage.getItem(STORAGE_KEY)) || [
  { id: 1, name: "Laptop Lenovo ThinkPad", category: "Computo", qty: 4 },
  { id: 2, name: "Interfaz Focusrite 2i2", category: "Audio", qty: 2 }
];

const loginView = document.getElementById("login-view");
const dashboardView = document.getElementById("dashboard-view");
const loginForm = document.getElementById("login-form");
const usernameInput = document.getElementById("username");
const passwordInput = document.getElementById("password");
const loginError = document.getElementById("login-error");
const welcomeUser = document.getElementById("welcome-user");
const btnLogout = document.getElementById("btn-logout");

const itemForm = document.getElementById("item-form");
const itemIdInput = document.getElementById("item-id");
const itemNameInput = document.getElementById("item-name");
const itemCategoryInput = document.getElementById("item-category");
const itemQtyInput = document.getElementById("item-qty");
const btnSaveItem = document.getElementById("btn-save-item");
const btnCancelEdit = document.getElementById("btn-cancel-edit");
const crudFeedback = document.getElementById("crud-feedback");
const searchInput = document.getElementById("search-input");
const itemsTbody = document.getElementById("items-tbody");
const emptyTableMsg = document.getElementById("empty-table-msg");

function saveStorage() {
  localStorage.setItem(STORAGE_KEY, JSON.stringify(items));
}

function setFeedback(text, type) {
  crudFeedback.textContent = text;
  crudFeedback.className = `msg-feedback ${type}`;
}

loginForm.addEventListener("submit", (e) => {
  e.preventDefault();
  const user = usernameInput.value.trim();
  const pass = passwordInput.value.trim();

  if (!user || !pass) {
    loginError.textContent = "Todos los campos son obligatorios.";
    return;
  }
  if (user.length < 4 || pass.length < 6) {
    loginError.textContent = "Usuario mínimo 4 caracteres y contraseña mínimo 6.";
    return;
  }
  if (user !== VALID_USER || pass !== VALID_PASS) {
    loginError.textContent = "Credenciales incorrectas.";
    return;
  }

  loginError.textContent = "";
  welcomeUser.textContent = `Sesión: ${user}`;
  loginView.hidden = true;
  dashboardView.hidden = false;
  renderTable();
});

btnLogout.addEventListener("click", () => {
  loginForm.reset();
  loginError.textContent = "";
  dashboardView.hidden = true;
  loginView.hidden = false;
});

function validateItem(name, category, qtyRaw) {
  if (!name) return "El nombre del equipo es obligatorio.";
  if (name.length < 3 || name.length > 40) {
    return "El nombre debe tener entre 3 y 40 caracteres.";
  }
  if (!category) return "Debes seleccionar una categoría.";
  if (qtyRaw === "" || isNaN(Number(qtyRaw))) {
    return "La cantidad debe ser un número válido.";
  }
  const qty = Number(qtyRaw);
  if (!Number.isInteger(qty) || qty < 1 || qty > 100) {
    return "La cantidad debe estar entre 1 y 100.";
  }
  return null;
}

itemForm.addEventListener("submit", (e) => {
  e.preventDefault();
  const id = itemIdInput.value;
  const name = itemNameInput.value.trim();
  const category = itemCategoryInput.value;
  const qtyRaw = itemQtyInput.value.trim();

  const error = validateItem(name, category, qtyRaw);
  if (error) {
    setFeedback(error, "error");
    return;
  }

  const qty = Number(qtyRaw);

  if (id) {
    items = items.map((item) =>
      item.id === Number(id) ? { ...item, name, category, qty } : item
    );
    setFeedback("Equipo actualizado correctamente.", "success");
  } else {
    items.push({ id: Date.now(), name, category, qty });
    setFeedback("Equipo registrado correctamente.", "success");
  }

  saveStorage();
  resetCrudForm();
  renderTable();
});

function resetCrudForm() {
  itemForm.reset();
  itemIdInput.value = "";
  btnSaveItem.textContent = "Guardar equipo";
  btnCancelEdit.hidden = true;
}

btnCancelEdit.addEventListener("click", () => {
  resetCrudForm();
  setFeedback("", "");
});

function startEdit(id) {
  const target = items.find((i) => i.id === id);
  if (!target) return;
  itemIdInput.value = target.id;
  itemNameInput.value = target.name;
  itemCategoryInput.value = target.category;
  itemQtyInput.value = target.qty;
  btnSaveItem.textContent = "Actualizar equipo";
  btnCancelEdit.hidden = false;
  setFeedback("", "");
}

function deleteItem(id) {
  items = items.filter((i) => i.id !== id);
  saveStorage();
  setFeedback("Equipo eliminado correctamente.", "success");
  renderTable();
}

searchInput.addEventListener("input", renderTable);

function renderTable() {
  const term = searchInput.value.trim().toLowerCase();
  const filtered = items.filter((i) => i.name.toLowerCase().includes(term));

  itemsTbody.innerHTML = "";
  emptyTableMsg.hidden = filtered.length > 0;

  filtered.forEach((item) => {
    const tr = document.createElement("tr");
    tr.setAttribute("data-item-name", item.name);

    tr.innerHTML = `
      <td>${item.name}</td>
      <td>${item.category}</td>
      <td>${item.qty}</td>
      <td>
        <button type="button" class="btn-edit" data-action="edit">Editar</button>
        <button type="button" class="btn-delete" data-action="delete">Eliminar</button>
      </td>
    `;

    tr.querySelector('[data-action="edit"]').addEventListener("click", () => startEdit(item.id));
    tr.querySelector('[data-action="delete"]').addEventListener("click", () => deleteItem(item.id));
    itemsTbody.appendChild(tr);
  });
}