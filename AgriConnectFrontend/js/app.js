
const role = localStorage.getItem("agriRole");
const token = localStorage.getItem("agriToken");

if (!token || !role || !AGRI_CONFIG.apis[role])
    window.location.href = "index.html";

const user = JSON.parse(localStorage.getItem("agriUser") || "{}");

const roleNames = {
    farmer: "Farmer",
    supplier: "Agri Supplier",
    officer: "Agri Officer",
    admin: "Administrator"
};

const menus = {
    farmer: [
        ["dashboard", "⌂", "Overview"],
        ["profile", "◉", "Farmers"],
        ["requests", "▤", "My requests"],
        ["crops", "▣", "Crops"]
    ],
    supplier: [
        ["dashboard", "⌂", "Overview"],
        ["inventory", "▦", "Inventory"],
        ["marketplace", "▦", "Crop marketplace"],
        ["requests", "▤", "Farmer requests"],
        ["quotations", "◷", "Quotations"],
        ["deliveries", "➜", "Delivery status"]
    ],
    officer: [
        ["dashboard", "⌂", "Overview"],
        ["verifications", "♙", "Verifications"],
        ["compliance", "♧", "Compliance"],
        ["recommendations", "▤", "Recommendations"],
        ["supplyRequests", "▤", "Supply requests"],
        ["supplyQuotations", "◷", "Supplier quotations"],
        ["supplyReviews", "▣", "Workflow reviews"],
        ["records", "▣", "Records"]
    ],
    admin: [
        ["dashboard", "⌂", "Overview"],
        ["users", "♙", "Users"],
        ["analytics", "▦", "Analytics"],
        ["activity", "▤", "Activity"],
        ["admins", "♧", "Administrators"]
    ]
};

const labels = {
    farmer: ["My requests", "My orders", "Profile"],
    supplier: ["Products", "Quotations", "Requests"],
    officer: ["Farmers", "Requests", "Reports"],
    admin: ["Users", "Suppliers", "Orders"]
};

const icons = ["▦", "▤", "♙", "▣"];

const $ = id => document.getElementById(id);

$("sideUserName").textContent = user.name || "Account";
$("sideUserRole").textContent = roleNames[role];
$("userAvatar").textContent = (user.name || "A").charAt(0).toUpperCase();
$("topRole").textContent = roleNames[role];

$("welcomeTitle").textContent =
    `Welcome, ${(user.name || roleNames[role]).split(" ")[0]}`;

$("welcomeText").textContent =
    `Here is your ${roleNames[role]} workspace overview.`;

$("todayDate").textContent = new Date().toLocaleDateString(
    undefined,
    {
        weekday: "short",
        month: "short",
        day: "numeric",
        year: "numeric"
    }
);

$("year").textContent = new Date().getFullYear();

$("logoutButton").addEventListener("click", logout);

$("menuToggle").addEventListener("click", () =>
    $("sidebar").classList.toggle("open")
);


// ==========================================
// NAVIGATION
// ==========================================

function buildNav() {
    const nav = $("sideNav");

    nav.innerHTML = "";

    menus[role].forEach(([key, icon, label]) => {
        const a = document.createElement("a");

        a.href = key === "dashboard"
            ? "#dashboard"
            : `#${key}`;

        a.className = "nav-link";
        a.dataset.key = key;

        a.innerHTML =
            `<span class="nav-icon">${icon}</span>
             <span>${label}</span>`;

        a.addEventListener("click", e => {
            e.preventDefault();

            $("sidebar").classList.remove("open");

            key === "dashboard"
                ? showDashboard()
                : showResource(key);
        });

        nav.appendChild(a);
    });
}

function activeNav(key) {
    document.querySelectorAll(".nav-link[data-key]")
        .forEach(a =>
            a.classList.toggle("active", a.dataset.key === key)
        );
}

function showNotice(message) {
    $("notice").textContent = message;
    $("notice").classList.remove("hidden");
}

function hideNotice() {
    $("notice").classList.add("hidden");
}


// ==========================================
// DASHBOARD
// ==========================================

function showDashboard() {
    hideNotice();

    activeNav("dashboard");

    $("pageTitle").textContent = "Dashboard";

    $("dashboardView").classList.remove("hidden");

    $("resourceView").classList.add("hidden");

    loadDashboard();
}

async function loadDashboard() {

    const grid = $("statGrid");

    grid.innerHTML =
        '<div class="stat-card">Loading overview…</div>';

    try {

        let dashboardPath = AGRI_CONFIG.dashboardPaths[role];

        if (role === "farmer") {

            const farmers = normalizeArray(
                await apiRequest(role, "/api/Farmer")
            );

            const farmer = farmers.find(f =>
                String(f.email || f.Email || "").toLowerCase() ===
                String(user.email || "").toLowerCase()
            ) || farmers.find(f =>
                String(f.fullName || f.FullName || "").toLowerCase() ===
                String(user.name || "").toLowerCase()
            ) || farmers.find(f =>
                String(f.farmerId || f.FarmerId || "") ===
                String(user.userId || "")
            );

            const farmerId =
                farmer?.farmerId ||
                farmer?.FarmerId ||
                user.userId;

            if (!farmerId) {
                throw new Error(
                    "The logged-in farmer record could not be found. Create or register this farmer account first."
                );
            }

            localStorage.setItem(
                "agriUser",
                JSON.stringify({
                    ...user,
                    userId: String(farmerId)
                })
            );

            user.userId = String(farmerId);

            dashboardPath =
                "/api/Farmer/Dashboard/" +
                encodeURIComponent(farmerId);

        } else if (dashboardPath.includes("{userId}")) {

            dashboardPath = dashboardPath.replace(
                "{userId}",
                encodeURIComponent(user.userId || user.id || "0")
            );
        }

        const data = await apiRequest(role, dashboardPath);

        const entries = Object.entries(data || {})
            .filter(([k, v]) =>
                typeof v === "number" ||
                typeof v === "string"
            )
            .slice(0, 4);

        if (entries.length) {

            grid.innerHTML = entries.map(([k, v], i) => `
                <article class="stat-card">
                    <div class="stat-top">
                        <span>${pretty(k)}</span>
                        <span class="stat-icon">
                            ${icons[i % icons.length]}
                        </span>
                    </div>

                    <div class="stat-value">
                        ${escapeHtml(v)}
                    </div>

                    <div class="stat-note">
                        Live information from your API
                    </div>
                </article>
            `).join("");

        } else {

            grid.innerHTML = fallbackStats();
        }

    } catch (e) {

        grid.innerHTML = fallbackStats();

        showNotice(
            `Dashboard data could not be loaded: ${e.message} You can still open the available sections below.`
        );
    }

    buildQuickLinks();
}

function fallbackStats() {

    const titles =
        role === "farmer"
            ? ["Farmers", "Requests", "Crops", "Account"]
            : role === "supplier"
                ? ["Inventory", "Requests", "Quotations", "Account"]
                : role === "admin"
                    ? ["Users", "Analytics", "Activity", "Administrators"]
                    : ["Verifications", "Compliance", "Recommendations", "Records"];

    return titles.map((t, i) => `
        <article class="stat-card">

            <div class="stat-top">
                <span>${t}</span>
                <span class="stat-icon">${icons[i]}</span>
            </div>

            <div class="stat-value">—</div>

            <div class="stat-note">
                Connect dashboard endpoint for live totals
            </div>

        </article>
    `).join("");
}

function buildQuickLinks() {

    const wrap = $("quickLinks");

    wrap.innerHTML = "";

    menus[role]
        .filter(x => x[0] !== "dashboard")
        .slice(0, 4)
        .forEach(([key, icon, label]) => {

            const a = document.createElement("a");

            a.href = "#" + key;
            a.className = "quick-link";

            a.innerHTML =
                `<span>${icon}</span><span>${label}</span>`;

            a.addEventListener("click", e => {
                e.preventDefault();
                showResource(key);
            });

            wrap.appendChild(a);
        });
}


// ==========================================
// HELPER FUNCTIONS
// ==========================================

function pretty(s) {

    return s
        .replace(/([A-Z])/g, " $1")
        .replace(/^./, c => c.toUpperCase())
        .replace(/Id$/, " ID");
}

function escapeHtml(v) {

    return String(v ?? "").replace(
        /[&<>"']/g,
        c => ({
            "&": "&amp;",
            "<": "&lt;",
            ">": "&gt;",
            '"': "&quot;",
            "'": "&#39;"
        }[c])
    );
}

function titleCase(s) {

    return s.charAt(0).toUpperCase() + s.slice(1);
}

function field(row, key) {

    return row[key] ??
        row[key[0].toUpperCase() + key.slice(1)];
}


// ==========================================
// LOAD RESOURCES
// ==========================================

async function showResource(key) {

    hideNotice();

    const cfg =
        role === "supplier" && supplierResources[key]
            ? supplierResources[key]
            : role === "supplier" && key === "marketplace"
                ? {
                    title: "Crop Marketplace",
                    path: "/api/Crop",
                    columns: [
                        "cropId",
                        "cropName",
                        "description",
                        "quantity",
                        "price",
                        "farmerId"
                    ],
                    description: "Browse all available farmer crops."
                }
                : AGRI_CONFIG.resources[role][key];

    if (!cfg) {
        showNotice("This section has not been configured yet.");
        return;
    }

    activeNav(key);

    $("dashboardView").classList.add("hidden");
    $("resourceView").classList.remove("hidden");

    $("pageTitle").textContent = cfg.title;
    $("resourceTitle").textContent = cfg.title;
    $("resourceDescription").textContent = cfg.description || "";

    $("resourceEyebrow").textContent =
        roleNames[role].toUpperCase() + " MANAGEMENT";

    $("resourceFormWrap").classList.add("hidden");

    $("addButton").classList.toggle("hidden", !cfg.createPath);

    $("addButton").onclick = () => showCreateForm(cfg);

    const actionHeader =
        key === "users" ||
        role === "farmer" && key === "requests" ||
        role === "supplier" &&
        ["requests", "quotations", "deliveries"].includes(key) ||
        role === "officer" &&
        [
            "verifications",
            "compliance",
            "supplyRequests",
            "supplyQuotations"
        ].includes(key);

    $("tableHead").innerHTML =
        "<tr>" +
        cfg.columns.map(c =>
            `<th>${escapeHtml(pretty(c))}</th>`
        ).join("") +
        (actionHeader ? "<th>Action</th>" : "") +
        "</tr>";

    $("tableBody").innerHTML =
        '<tr><td colspan="12">Loading…</td></tr>';

    $("emptyState").classList.add("hidden");

    try {

        let data = [];

        if (role === "supplier" && key === "marketplace") {

            const response = await fetch(
                AGRI_CONFIG.apis.farmer.replace(/\/$/, "") +
                "/api/Crop",
                {
                    headers: {
                        Accept: "application/json"
                    }
                }
            );

            if (!response.ok) {
                throw new Error(
                    `Crop API returned HTTP ${response.status}`
                );
            }

            data = normalizeArray(await response.json());

            console.log("Farmer crops loaded:", data);

        } else if (
            role === "officer" &&
            key === "supplyRequests"
        ) {

            data = normalizeArray(
                await apiRequest("farmer", "/api/FarmerRequest")
            ).filter(r =>
                !["approved", "rejected", "confirmed"].includes(
                    String(r.status || r.Status || "").toLowerCase()
                )
            );

        } else if (
            role === "officer" &&
            key === "supplyQuotations"
        ) {

            const requests = normalizeArray(
                await apiRequest("farmer", "/api/FarmerRequest")
            );

            for (const request of requests) {

                const id = request.requestId || request.RequestId;

                if (id) {

                    const quotations = normalizeArray(
                        await apiRequest(
                            "supplier",
                            `/api/Quotations/request/${encodeURIComponent(id)}`
                        )
                    );

                    data = data.concat(quotations);
                }
            }

            data = data.filter(q =>
                ![
                    "approved",
                    "rejected",
                    "accepted",
                    "confirmed"
                ].includes(
                    String(q.status || q.Status || "").toLowerCase()
                )
            );

        } else {

            data = normalizeArray(
                await apiRequest(
                    key === "marketplace" ? "farmer" : role,
                    cfg.path
                )
            );
        }

        if (role === "farmer") {

            if (key === "requests") {

                data = data.filter(r =>
                    String(r.farmerId || r.FarmerId || "") ===
                    String(user.userId || "")
                );
            }

            if (key === "crops") {

                data = data.filter(r =>
                    String(r.farmerId || r.FarmerId || "") ===
                    String(user.userId || "")
                );
            }

            if (key === "profile") {

                data = data.filter(r =>
                    String(r.farmerId || r.FarmerId || "") ===
                    String(user.userId || "")
                );
            }
        }

        renderRows(data, cfg, key);

    } catch (e) {

        $("tableBody").innerHTML = "";

        $("emptyState").textContent = e.message;

        $("emptyState").classList.remove("hidden");
    }
}


// ==========================================
// NEW AUTOMATIC PRODUCT IMAGE SYSTEM
// ==========================================

function renderProductPicture(td, value, key, col) {

    const isCrop =
        (key === "crops" || key === "marketplace") &&
        col === "cropName";

    const isInventory =
        key === "inventory" &&
        col === "productName";

    if (!isCrop && !isInventory) {
        return false;
    }

    const productName = String(value ?? "").trim();

    if (!productName) {
        return false;
    }

    // Automatically convert product name to image filename.
    // Example: King Coconut becomes king-coconut.jpg

    const fileName = productName
        .toLowerCase()
        .replace(/\s+/g, "-") + ".jpg";

    const wrap = document.createElement("span");

    wrap.style.cssText =
        "display:inline-flex;align-items:center;gap:12px";

    const img = document.createElement("img");

    img.alt = productName;

    img.loading = "lazy";

    img.style.cssText =
        "width:64px;height:64px;object-fit:cover;border-radius:10px;flex-shrink:0";

    // Hide missing images instead of showing broken icons.

    img.onerror = () => img.remove();

    // Load the image from the images folder.

    img.src = "images/" + encodeURIComponent(fileName);

    const label = document.createElement("span");

    label.textContent = productName;

    wrap.append(img, label);

    td.appendChild(wrap);

    return true;
}


// ==========================================
// RENDER TABLE ROWS
// ==========================================

function renderRows(rows, cfg, key) {

    const body = $("tableBody");

    body.innerHTML = "";

    if (!rows.length) {

        $("emptyState").textContent = "No records found.";

        $("emptyState").classList.remove("hidden");

        return;
    }

    $("emptyState").classList.add("hidden");

    rows.forEach(row => {

        const tr = document.createElement("tr");

        cfg.columns.forEach(col => {

            const td = document.createElement("td");

            let val = row[col];

            if (val === undefined) {

                val = row[
                    col.charAt(0).toUpperCase() + col.slice(1)
                ];
            }

            if (renderProductPicture(td, val, key, col)) {

                // Product image and name already rendered.

            } else if (val && /status/i.test(col)) {

                td.innerHTML =
                    `<span class="badge">${escapeHtml(val)}</span>`;

            } else if (
                typeof val === "object" &&
                val !== null
            ) {

                td.textContent = JSON.stringify(val);

            } else {

                td.textContent = val ?? "—";
            }

            tr.appendChild(td);
        });

        if (key === "users") {

            const td = document.createElement("td");
            const b = document.createElement("button");

            b.className = "table-action";

            const status =
                row.status || row.Status || "Active";

            b.textContent =
                String(status).toLowerCase() === "inactive"
                    ? "Activate"
                    : "Deactivate";

            b.onclick = () => updateUserStatus(row);

            td.appendChild(b);
            tr.appendChild(td);

        } else if (
            role === "farmer" &&
            key === "requests"
        ) {

            const td = document.createElement("td");
            const b = document.createElement("button");

            b.className = "table-action";
            b.textContent = "View quotations";

            b.onclick = () => viewFarmerQuotations(row);

            td.appendChild(b);
            tr.appendChild(td);

        } else if (
            role === "supplier" &&
            ["requests", "quotations"].includes(key)
        ) {

            const td = document.createElement("td");

            const add = (label, fn) => {

                const b = document.createElement("button");

                b.type = "button";
                b.className = "table-action";
                b.textContent = label;
                b.onclick = fn;

                td.appendChild(b);
            };

            const status =
                String(field(row, "status") || "").toLowerCase();

            if (key === "requests" && status === "approved") {

                add(
                    "Submit quotation",
                    () => quotationForm(row, false)
                );
            }

            if (key === "quotations" && status === "pending") {

                add("Edit", () => quotationForm(row, true));

                add("Delete", () => deleteQuotation(row));
            }

            if (!td.childNodes.length) {
                td.textContent = "—";
            }

            tr.appendChild(td);

        } else if (
            role === "supplier" &&
            key === "deliveries"
        ) {

            const td = document.createElement("td");
            const b = document.createElement("button");

            b.className = "table-action";
            b.textContent = "Update status";

            b.onclick = () => updateDeliveryStatus(row);

            td.appendChild(b);
            tr.appendChild(td);

        } else if (
            role === "officer" &&
            key === "verifications"
        ) {

            const td = document.createElement("td");
            const b = document.createElement("button");

            b.className = "table-action";
            b.textContent = "Review";

            b.onclick = () => reviewVerification(row);

            td.appendChild(b);
            tr.appendChild(td);

        } else if (
            role === "officer" &&
            key === "compliance"
        ) {

            const td = document.createElement("td");
            const b = document.createElement("button");

            b.className = "table-action";
            b.textContent = "Update";

            b.onclick = () => updateCompliance(row);

            td.appendChild(b);
            tr.appendChild(td);

        } else if (
            role === "officer" &&
            key === "supplyRequests"
        ) {

            const td = document.createElement("td");
            const b = document.createElement("button");

            b.className = "table-action";
            b.textContent = "Approve / Reject";

            b.onclick = () => reviewSupplyRequest(row);

            td.appendChild(b);
            tr.appendChild(td);

        } else if (
            role === "officer" &&
            key === "supplyQuotations"
        ) {

            const td = document.createElement("td");
            const b = document.createElement("button");

            b.className = "table-action";
            b.textContent = "Approve / Reject";

            b.onclick = () => reviewSupplyQuotation(row);

            td.appendChild(b);
            tr.appendChild(td);
        }

        body.appendChild(tr);
    });
}


// ==========================================
// ADMIN USER MANAGEMENT
// ==========================================

async function updateUserStatus(row) {

    const id =
        row.userAccountId ||
        row.UserAccountId ||
        row.userId ||
        row.UserId;

    if (!id) {
        return showNotice(
            "Could not find the user ID in this API response."
        );
    }

    const cfg = AGRI_CONFIG.resources.admin.users;

    const path = (
        cfg.updateStatusPath ||
        "/api/UserAccount/{id}"
    ).replace("{id}", encodeURIComponent(id));

    const currentStatus =
        row.status || row.Status || "Active";

    const payload = {
        name: row.name || row.Name || row.fullName || "",
        email: row.email || row.Email || "",
        role: row.role || row.Role || "",
        status:
            String(currentStatus).toLowerCase() === "inactive"
                ? "Active"
                : "Inactive"
    };

    try {

        await apiRequest(role, path, {
            method: "PUT",
            body: JSON.stringify(payload)
        });

        showResource("users");

    } catch (e) {

        showNotice(e.message);
    }
}


// ==========================================
// CREATE RECORD FORM
// ==========================================

function showCreateForm(cfg) {

    const wrap = $("resourceFormWrap");

    wrap.classList.remove("hidden");
    wrap.innerHTML = "";

    const form = document.createElement("form");

    form.className = "resource-form";

    form.innerHTML = `
        <div class="form-grid"></div>

        <div class="form-actions">

            <button class="btn btn-primary" type="submit">
                Save record
            </button>

            <button class="btn btn-light"
                    type="button"
                    id="cancelForm">
                Cancel
            </button>

        </div>

        <p class="form-message" id="createError"></p>
    `;

    const grid = form.querySelector(".form-grid");

    (cfg.fields || []).forEach(([name, label, type]) => {

        const l = document.createElement("label");

        l.textContent = label;

        let input;

        if (type === "textarea") {

            input = document.createElement("textarea");
            input.rows = 2;

        } else {

            input = document.createElement("input");
            input.type = type;
        }

        input.name = name;

        if (
            role === "farmer" &&
            name === "farmerId" &&
            user.userId
        ) {

            input.value = user.userId;
            input.readOnly = true;
        }

        if (
            role === "farmer" &&
            name === "requesterName" &&
            user.name
        ) {

            input.value = user.name;
        }

        if (
            role === "farmer" &&
            name === "requesterContact" &&
            user.email
        ) {

            input.value = user.email;
        }

        if (
            role === "officer" &&
            name === "officerName" &&
            user.name
        ) {

            input.value = user.name;
        }

        input.required = type !== "textarea";

        l.appendChild(input);
        grid.appendChild(l);
    });

    form.querySelector("#cancelForm").onclick = () =>
        wrap.classList.add("hidden");

    form.onsubmit = async e => {

        e.preventDefault();

        const payload = {};

        new FormData(form).forEach((v, k) => {

            const input = form.elements[k];

            payload[k] =
                input.type === "number"
                    ? Number(v)
                    : v;
        });

        if (
            role === "farmer" &&
            user.userId &&
            "farmerId" in payload
        ) {

            payload.farmerId = Number(user.userId);
        }

        try {

            await apiRequest(role, cfg.createPath, {
                method: "POST",
                body: JSON.stringify(payload)
            });

            wrap.classList.add("hidden");

            showResource(
                Object.keys(AGRI_CONFIG.resources[role])
                    .find(k =>
                        AGRI_CONFIG.resources[role][k] === cfg
                    )
            );

        } catch (err) {

            form.querySelector("#createError").textContent =
                err.message;
        }
    };

    wrap.appendChild(form);
}


// ==========================================
// FARMER REQUEST CONFIRMATION
// ==========================================

async function confirmFarmerRequest(
    id,
    supplierId,
    quotationId
) {

    if (!id) {
        return showNotice("Could not find the request ID.");
    }

    if (!supplierId || !quotationId) {

        supplierId = window.prompt(
            "Enter the selected Supplier ID:"
        );

        quotationId = window.prompt(
            "Enter the selected Quotation ID:"
        );
    }

    if (!supplierId || !quotationId) {
        return;
    }

    try {

        await apiRequest(
            role,
            `/api/FarmerRequest/Confirm/${encodeURIComponent(id)}/supplier`,
            {
                method: "PUT",
                body: JSON.stringify({
                    supplierId: Number(supplierId),
                    quotationId: Number(quotationId)
                })
            }
        );

        showResource("requests");

    } catch (e) {

        showNotice(e.message);
    }
}

async function viewFarmerQuotations(row) {

    const requestId = row.requestId || row.RequestId;

    if (!requestId) {
        return showNotice("Could not find the request ID.");
    }

    try {

        if (
            String(row.status || row.Status).toLowerCase()
            !== "approved"
        ) {

            return showNotice(
                "Request must be approved by the officer first."
            );
        }

        const quotations = normalizeArray(
            await apiRequest(
                "supplier",
                `/api/Quotations/request/${encodeURIComponent(requestId)}`
            )
        ).filter(q =>
            String(q.status || q.Status).toLowerCase() === "approved"
        );

        if (!quotations.length) {

            return showNotice(
                "No supplier quotations are available for this request."
            );
        }

        const list = quotations.map(q => {

            const id = q.quotationId || q.QuotationId;

            const supplier =
                q.supplierUserId || q.SupplierUserId || "?";

            const price =
                q.totalPrice || q.TotalPrice || "—";

            return `Quotation ${id}: Supplier ${supplier}, Total ${price}, Status ${q.status || q.Status || "Pending"}`;

        }).join("\n");

        const chosen = window.prompt(
            `${list}\n\nEnter the Quotation ID to confirm:`
        );

        if (!chosen) {
            return;
        }

        const quotation = quotations.find(q =>
            String(q.quotationId || q.QuotationId || "") ===
            String(chosen)
        );

        if (!quotation) {
            return showNotice("Invalid quotation ID.");
        }

        await confirmFarmerRequest(
            requestId,
            quotation.supplierId || quotation.SupplierId,
            chosen
        );

    } catch (e) {

        showNotice(e.message);
    }
}


// ==========================================
// SUPPLIER DELIVERY MANAGEMENT
// ==========================================

async function updateDeliveryStatus(row) {

    const id =
        field(row, "orderId") ||
        field(row, "deliveryId");

    if (!id) {
        return showNotice("Order ID missing.");
    }

    const current = String(
        field(row, "status") || "Pending"
    ).toLowerCase();

    const options = {
        pending: ["Processing", "Cancelled"],
        processing: ["Shipped", "Cancelled"],
        shipped: ["Delivered"]
    }[current] || [];

    if (!options.length) {

        return showNotice(
            "This delivery is already closed."
        );
    }

    const wrap = $("resourceFormWrap");

    wrap.classList.remove("hidden");
    wrap.innerHTML = "";

    const form = document.createElement("form");

    form.className = "resource-form";

    form.innerHTML = `
        <label>
            New delivery status
            <select name="status"></select>
        </label>

        <div class="form-actions">

            <button class="btn btn-primary">
                Update status
            </button>

            <button type="button" class="btn btn-light">
                Cancel
            </button>

        </div>

        <p class="form-message"></p>
    `;

    options.forEach(v =>
        form.elements.status.add(new Option(v, v))
    );

    form.querySelector('[type="button"]').onclick = () =>
        wrap.classList.add("hidden");

    form.onsubmit = async e => {

        e.preventDefault();

        const b = form.querySelector("button");

        b.disabled = true;

        try {

            await apiRequest(
                "supplier",
                `/api/Deliveries/${encodeURIComponent(id)}/status`,
                {
                    method: "PUT",
                    body: JSON.stringify({
                        status: form.elements.status.value
                    })
                }
            );

            await showResource("deliveries");

        } catch (err) {

            form.querySelector("p").textContent = err.message;

            b.disabled = false;
        }
    };

    wrap.appendChild(form);
}


// ==========================================
// AGRICULTURE OFFICER FUNCTIONS
// ==========================================

async function reviewVerification(row) {

    const id = row.id || row.Id;

    if (!id) {

        return showNotice(
            "Could not find the verification ID."
        );
    }

    const status = window.prompt(
        "Enter review status: Approved or Rejected",
        "Approved"
    );

    if (!status) {
        return;
    }

    const comments = window.prompt(
        "Enter review comments",
        ""
    ) || "";

    try {

        await apiRequest(
            "officer",
            `/api/Officer/verification/${encodeURIComponent(id)}/review`,
            {
                method: "PUT",
                body: JSON.stringify({
                    status,
                    officerName: user.name || "Agriculture Officer",
                    comments
                })
            }
        );

        showResource("verifications");

    } catch (e) {

        showNotice(e.message);
    }
}

async function updateCompliance(row) {

    const id = row.id || row.Id;

    if (!id) {

        return showNotice(
            "Could not find the compliance record ID."
        );
    }

    const status = window.prompt(
        "Enter compliance status: Open, UnderReview, or Resolved",
        "Resolved"
    );

    if (!status) {
        return;
    }

    try {

        await apiRequest(
            "officer",
            `/api/Officer/compliance/${encodeURIComponent(id)}`,
            {
                method: "PUT",
                body: JSON.stringify({ status })
            }
        );

        showResource("compliance");

    } catch (e) {

        showNotice(e.message);
    }
}

async function reviewSupplyRequest(row) {

    const id = row.requestId || row.RequestId;

    if (!id) {

        return showNotice(
            "Could not find the supply request ID."
        );
    }

    const status = window.prompt(
        "Enter review status: Approved, Rejected, or UnderReview",
        "Approved"
    );

    if (!status) {
        return;
    }

    const comments = window.prompt(
        "Enter review comments",
        ""
    ) || "";

    try {

        await apiRequest(
            "officer",
            `/api/Officer/supply-request/${encodeURIComponent(id)}/review`,
            {
                method: "PUT",
                body: JSON.stringify({
                    farmerId: Number(
                        row.farmerId || row.FarmerId || 0
                    ),
                    quotationId:
                        row.selectedQuotationId ||
                        row.SelectedQuotationId ||
                        null,
                    status,
                    officerName: user.name || "Agriculture Officer",
                    comments
                })
            }
        );

        showResource("supplyRequests");

    } catch (e) {

        showNotice(e.message);
    }
}

async function reviewSupplyQuotation(row) {

    const id = row.quotationId || row.QuotationId;

    if (!id) {

        return showNotice(
            "Could not find the quotation ID."
        );
    }

    const status = window.prompt(
        "Enter review status: Approved, Rejected, or UnderReview",
        "Approved"
    );

    if (!status) {
        return;
    }

    const comments = window.prompt(
        "Enter review comments",
        ""
    ) || "";

    try {

        await apiRequest(
            "officer",
            `/api/Officer/quotation/${encodeURIComponent(id)}/review`,
            {
                method: "PUT",
                body: JSON.stringify({
                    farmerId: Number(
                        row.farmerId || row.FarmerId || 0
                    ),
                    quotationId: id,
                    status,
                    officerName: user.name || "Agriculture Officer",
                    comments
                })
            }
        );

        showResource("supplyQuotations");

    } catch (e) {

        showNotice(e.message);
    }
}


// ==========================================
// SUPPLIER RESOURCE CONFIGURATION
// ==========================================

const supplierResources = {

    requests: {
        title: "Farmer requests",
        path: "/api/SupplierRequests",
        columns: [
            "requestId",
            "productName",
            "quantity",
            "farmerName",
            "description",
            "requestedAt",
            "status"
        ],
        description:
            "Submit quotations for approved farmer requests."
    },

    quotations: {
        title: "Quotations",
        path: "/api/Quotations",
        columns: [
            "quotationId",
            "requestId",
            "productName",
            "quantity",
            "availableStock",
            "unitPrice",
            "totalPrice",
            "estimatedDeliveryDate",
            "status"
        ],
        description:
            "Manage your quotations. Only pending quotations can be edited or deleted."
    },

    deliveries: {
        title: "Delivery status",
        path: "/api/Deliveries",
        columns: [
            "orderId",
            "productName",
            "quantity",
            "farmerName",
            "deliveryLocation",
            "preferredDeliveryDate",
            "status"
        ],
        description:
            "Manage confirmed orders assigned to your account."
    }
};


// ==========================================
// SUPPLIER QUOTATION FORM
// ==========================================

function quotationForm(row, editing) {

    const requestId = Number(field(row, "requestId"));

    const quotationId = field(row, "quotationId");

    if (!requestId || (editing && !quotationId)) {

        return showNotice(
            "Missing request or quotation ID."
        );
    }

    const wrap = $("resourceFormWrap");

    wrap.classList.remove("hidden");
    wrap.innerHTML = "";

    const form = document.createElement("form");

    form.className = "resource-form";

    form.innerHTML = `
        <h3>
            ${editing ? "Edit quotation" : "Submit quotation"}
        </h3>

        <div class="form-grid"></div>

        <p>
            Total price:
            <strong class="quotation-total">0.00</strong>
        </p>

        <div class="form-actions">

            <button class="btn btn-primary" type="submit">
                ${editing ? "Save changes" : "Submit quotation"}
            </button>

            <button class="btn btn-light" type="button">
                Cancel
            </button>

        </div>

        <p class="form-message"></p>
    `;

    const fields = [

        [
            "requestId",
            "Request ID",
            "number",
            requestId
        ],

        [
            "productName",
            "Product name",
            "text",
            field(row, "productName") ||
            field(row, "itemName") ||
            ""
        ],

        [
            "quantity",
            "Quantity",
            "number",
            field(row, "quantity") ??
            field(row, "requestedQuantity") ??
            1
        ],

        [
            "availableStock",
            "Available stock",
            "number",
            field(row, "availableStock") ?? ""
        ],

        [
            "unitPrice",
            "Unit price",
            "number",
            field(row, "unitPrice") ?? ""
        ],

        [
            "estimatedDeliveryDate",
            "Estimated delivery date",
            "date",
            String(
                field(row, "estimatedDeliveryDate") || ""
            ).slice(0, 10)
        ],

        [
            "message",
            "Message",
            "textarea",
            field(row, "message") || ""
        ]
    ];

    for (const [name, label, type, value] of fields) {

        const l = document.createElement("label");

        l.textContent = label;

        const input = document.createElement(
            type === "textarea" ? "textarea" : "input"
        );

        if (type !== "textarea") {

            input.type = type;
        }

        input.name = name;
        input.value = value;

        input.required = name !== "message";

        if (name === "requestId") {

            input.readOnly = true;
        }

        if (type === "number") {

            input.min =
                name === "unitPrice"
                    ? "0.01"
                    : name === "availableStock"
                        ? "0"
                        : "1";

            input.step =
                name === "unitPrice" ? "0.01" : "1";
        }

        l.appendChild(input);

        form.querySelector(".form-grid").appendChild(l);
    }

    const total = () => {

        form.querySelector(".quotation-total").textContent = (
            Number(form.elements.quantity.value) *
            Number(form.elements.unitPrice.value)
        ).toFixed(2);
    };

    form.addEventListener("input", total);

    total();

    form.querySelector('[type="button"]').onclick = () =>
        wrap.classList.add("hidden");

    form.onsubmit = async e => {

        e.preventDefault();

        const data = Object.fromEntries(
            new FormData(form)
        );

        for (const k of [
            "requestId",
            "quantity",
            "availableStock",
            "unitPrice"
        ]) {

            data[k] = Number(data[k]);
        }

        data.estimatedDeliveryDate =
            data.estimatedDeliveryDate
                ? data.estimatedDeliveryDate + "T00:00:00"
                : null;

        const msg = form.querySelector(".form-message");

        if (data.availableStock < data.quantity) {

            msg.textContent =
                "Available stock is insufficient.";

            return;
        }

        const b = form.querySelector('[type="submit"]');

        b.disabled = true;

        try {

            await apiRequest(
                "supplier",
                editing
                    ? `/api/Quotations/${encodeURIComponent(quotationId)}`
                    : "/api/Quotations",
                {
                    method: editing ? "PUT" : "POST",
                    body: JSON.stringify(data)
                }
            );

            await showResource("quotations");

            showNotice(
                editing
                    ? "Quotation updated."
                    : "Quotation submitted for officer approval."
            );

        } catch (err) {

            msg.textContent = err.message;

            b.disabled = false;
        }
    };

    wrap.appendChild(form);
}


// ==========================================
// DELETE QUOTATION
// ==========================================

async function deleteQuotation(row) {

    const id = field(row, "quotationId");

    if (
        !id ||
        !window.confirm("Delete this pending quotation?")
    ) {

        return;
    }

    try {

        await apiRequest(
            "supplier",
            `/api/Quotations/${encodeURIComponent(id)}`,
            {
                method: "DELETE"
            }
        );

        await showResource("quotations");

        showNotice("Quotation deleted.");

    } catch (e) {

        showNotice(e.message);
    }
}


// ==========================================
// INITIALIZE APPLICATION
// ==========================================

buildNav();
showDashboard();
