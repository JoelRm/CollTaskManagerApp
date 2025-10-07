// Vanilla JS para manejar todo sin recargar
const $ = sel => document.querySelector(sel);
const lists = {
    0: $("#list-pending"),
    1: $("#list-inprogress"),
    2: $("#list-completed")
};
const dialog = $("#taskDialog");
const form = $("#taskForm");

let users = [];

async function fetchJSON(url, opts = {}) {
    const res = await fetch(url, Object.assign({ headers: { "Content-Type": "application/json" } }, opts));
    if (!res.ok) throw new Error(await res.text() || res.statusText);
    return res.json();
}

function statusBadge(st) {
    if (st === 0) return `<span class="badge pending">Pendiente</span>`;
    if (st === 1) return `<span class="badge inprogress">En progreso</span>`;
    return `<span class="badge completed">Completada</span>`;
}

function userName(id) {
    const u = users.find(x => x.id === id);
    return u ? u.name : "—";
}

function render(tasks) {
    lists[0].innerHTML = "";
    lists[1].innerHTML = "";
    lists[2].innerHTML = "";
    tasks.forEach(t => {
        const due = t.dueDate ? new Date(t.dueDate).toLocaleDateString() : "—";
        const el = document.createElement("div");
        el.className = "card";
        el.innerHTML = `
      <div class="title">${t.title}</div>
      <div class="meta">
        ${statusBadge(t.status)}
        <span class="badge">Asignado: ${userName(t.assignedUserId)}</span>
        <span class="badge">Vence: ${due}</span>
      </div>
      <div class="actions">
        <button class="btn small edit" data-action="edit">Editar</button>
        <button class="btn small danger" data-action="delete">Eliminar</button>
        <select class="btn small" data-action="status">
          <option value="0" ${t.status === 0 ? "selected" : ""}>Pendiente</option>
          <option value="1" ${t.status === 1 ? "selected" : ""}>En progreso</option>
          <option value="2" ${t.status === 2 ? "selected" : ""}>Completada</option>
        </select>
      </div>
    `;
        el.querySelector('[data-action="edit"]').onclick = () => openDialog(t);
        el.querySelector('[data-action="delete"]').onclick = () => removeTask(t.id);
        el.querySelector('[data-action="status"]').onchange = (e) => changeStatus(t.id, +e.target.value);
        lists[t.status].appendChild(el);
    });
}

async function loadUsers() {
    users = await fetchJSON(`/?handler=Users`);
    const filter = $("#assigneeFilter");
    const select = $("#assignedUserId");
    const OPTIONS = [`<option value="">(todos)</option>`].concat(users.map(u => `<option value="${u.id}">${u.name}</option>`));
    filter.innerHTML = OPTIONS.join("");
    select.innerHTML = [`<option value="">(sin asignar)</option>`].concat(users.map(u => `<option value="${u.id}">${u.name}</option>`)).join("");
}

async function loadTasks() {
    const assignee = $("#assigneeFilter").value || "";
    const tasks = await fetchJSON(`/?handler=Tasks&assignee=${encodeURIComponent(assignee)}`);
    render(tasks);
}

function openDialog(t = null) {
    $("#errTitle").textContent = "";
    $("#dialogTitle").textContent = t ? "Editar tarea" : "Nueva tarea";
    $("#taskId").value = t ? t.id : "";
    $("#title").value = t ? t.title : "";
    $("#description").value = t?.description ?? "";
    $("#dueDate").value = t?.dueDate ? new Date(t.dueDate).toISOString().slice(0, 10) : "";
    $("#assignedUserId").value = t?.assignedUserId ?? "";
    dialog.showModal();
}

async function saveTask(ev) {
    ev.preventDefault();
    const id = $("#taskId").value;
    const payload = {
        title: $("#title").value.trim(),
        description: $("#description").value.trim(),
        // dueDate: $("#dueDate").value ? new Date($("#dueDate").value) : null,
        dueDate: $("#dueDate").value || null, 
        assignedUserId: $("#assignedUserId").value || null
    };
    if (!payload.title) {
        $("#errTitle").textContent = "El título es obligatorio.";
        return;
    }
    try {
        if (id) {
            await fetchJSON(`/?handler=Update&id=${encodeURIComponent(id)}`, { method: "POST", body: JSON.stringify(payload) });
        } else {
            await fetchJSON(`/?handler=Create`, { method: "POST", body: JSON.stringify(payload) });
        }
        dialog.close();
        await loadTasks();
    } catch (e) {
        alert("Error: " + e.message);
    }
}

async function removeTask(id) {
    if (!confirm("¿Eliminar esta tarea?")) return;
    await fetchJSON(`/?handler=Delete&id=${encodeURIComponent(id)}`, { method: "POST" });
    await loadTasks();
}

async function changeStatus(id, status) {
    await fetchJSON(`/?handler=Status&id=${encodeURIComponent(id)}`, { method: "POST", body: JSON.stringify({ status }) });
    await loadTasks();
}

$("#btnNew").onclick = () => openDialog();
$("#btnCancel").onclick = () => dialog.close();
form.onsubmit = saveTask;
$("#assigneeFilter").onchange = loadTasks;

(async function init() {
    await loadUsers();
    await loadTasks();
})();
