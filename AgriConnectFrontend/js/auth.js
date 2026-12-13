const form = document.getElementById("loginForm");
const modeSelect = document.getElementById("authMode");
const roleSelect = document.getElementById("role");

function updateCredentialFields() {
  const role = roleSelect.value;
  const isSupplier = role === "supplier";
  const isRegister = modeSelect.value === "register";
  document.getElementById("credentialLabel").innerHTML = isSupplier
    ? 'User ID<input id="email" type="text" autocomplete="username" placeholder="Choose a user ID" required>'
    : 'Email address<input id="email" type="email" autocomplete="username" placeholder="you@example.com" required>';

  document.getElementById("nameRow").classList.toggle("hidden", !isRegister);
  document.getElementById("passwordHelp").textContent = isRegister ? "Password must contain at least 8 characters." : "";
  document.getElementById("loginButton").textContent = isRegister ? "Create account" : "Sign in";
}

modeSelect.addEventListener("change", updateCredentialFields);
roleSelect.addEventListener("change", updateCredentialFields);

form.addEventListener("submit", async (event) => {
  event.preventDefault();
  const button = document.getElementById("loginButton");
  const error = document.getElementById("loginError");
  button.disabled = true;
  error.textContent = "";

  try {
    const role = roleSelect.value;
    const auth = AGRI_CONFIG.auth[role];
    if (!auth) throw new Error("This role is not configured.");

    const credential = document.getElementById("email").value.trim();
    const password = document.getElementById("password").value;
    const isRegister = modeSelect.value === "register";

    let payload;
    if (role === "supplier") {
      payload = isRegister
        ? { userId: credential, password, businessName: document.getElementById("fullName").value.trim(), email: "", contactNumber: "", address: "", description: "" }
        : { userId: credential, password };
    } else if (role === "admin") {
      payload = isRegister
        ? { name: document.getElementById("fullName").value.trim(), email: credential, password, phoneNumber: "" }
        : { email: credential, password };
    } else if (role === "officer") {
      payload = { email: credential, password };
    } else {
      payload = isRegister
        ? { fullName: document.getElementById("fullName").value.trim(), email: credential, password, phoneNumber: "" }
        : { email: credential, password };
    }

    const path = isRegister ? auth.registerPath : auth.loginPath;
    button.textContent = isRegister ? "Creating account..." : "Signing in...";
    const response = await fetch(auth.baseUrl + path, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(payload)
    }).catch(() => {
      throw new Error(`Cannot reach ${auth.baseUrl}. Start the ${role} API and open the website through Live Server.`);
    });

    const data = await response.json().catch(() => ({}));
    if (!response.ok) throw new Error(data.message || data.title || (typeof data === "string" ? data : "Request failed."));

    if (isRegister) {
      modeSelect.value = "login";
      updateCredentialFields();
      error.style.color = "#16865b";
      error.textContent = data.message || "Account created successfully. You can now sign in.";
      return;
    }

    const token = data.token || data.accessToken || data.AccessToken || data.jwtToken;
    if (!token) throw new Error("Login succeeded but no token was returned.");

    const name = data.fullName || data.name || credential;
    localStorage.setItem("agriToken", token);
    localStorage.setItem("agriRole", role);

    let subjectId = "";
    try {
      const payloadPart = token.split(".")[1];
      const payload = JSON.parse(atob(payloadPart.replace(/-/g,"+").replace(/_/g,"/")));
      subjectId = payload.sub || payload.nameid || "";
    } catch (_) {}

    localStorage.setItem("agriUser", JSON.stringify({ name, email: role === "supplier" ? "" : credential, userId: role === "supplier" ? credential : subjectId }));
    window.location.href = "dashboard.html";
  } catch (err) {
    error.style.color = "#c14e45";
    error.textContent = err.message;
  } finally {
    button.disabled = false;
    updateCredentialFields();
  }
});

updateCredentialFields();
