AGRICONNECT FRONTEND - SETUP

1. Extract the AgriConnectFrontend folder into your existing AgriConnect repository.
2. Open the AgriConnect folder in Visual Studio Code.
3. Open AgriConnectFrontend/js/config.js.
4. Replace the example API base URLs and endpoint paths with the actual URLs/routes from your APIs.
5. Open AgriConnectFrontend/index.html using the VS Code Live Server extension (recommended).
   Do not open it by double-clicking if your browser blocks cross-origin requests.
6. Sign in with an account created in your Auth API.

IMPORTANT BACKEND CONTRACT NOTES
- The login request currently sends: { "email": "...", "password": "..." }.
- Login response should include token/accessToken and role (or user.role).
- Supported role values: Farmer, Supplier/AgriSupplier, Officer/AgriOfficer, Admin/Administrator.
- Requests send Authorization: Bearer <token>.
- Endpoint paths in js/config.js are EXAMPLES and must match your actual controller routes.
- The frontend expects list endpoints to return either a JSON array, { "data": [...] }, or { "items": [...] }.
- Create forms send the listed fields as JSON. Match DTO property names and required fields in config.js.
- The frontend does not replace backend authorization. Protect API endpoints with JWT and role policies.
- Do not store passwords or JWT signing secrets in frontend files.
- localStorage is used here for a simple coursework demo. For a production app, consider secure HttpOnly cookies and a backend-for-frontend approach.

If the browser reports CORS errors, configure CORS in each ASP.NET Core API to allow the frontend development origin (for example http://127.0.0.1:5500), and ensure HTTPS certificates are trusted.
