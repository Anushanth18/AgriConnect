function getToken(){return localStorage.getItem("agriToken");}
function logout(){localStorage.removeItem("agriToken");localStorage.removeItem("agriRole");localStorage.removeItem("agriUser");window.location.href="index.html";}
function apiBase(role){return AGRI_CONFIG.apis[role];}
async function apiRequest(role,path,options={}){
  const token=getToken(); if(!token) logout();
  let response;
  try {
    response=await fetch(apiBase(role)+path,{...options,headers:{...(options.headers||{}),"Authorization":`Bearer ${token}`,...(options.body?{"Content-Type":"application/json"}:{})}});
  } catch (_) {
    throw new Error(`Failed to fetch ${apiBase(role)}${path}. Start the ${role} API and ensure it is using the configured port.`);
  }
  if(response.status===401) throw new Error("Your session is missing or expired. Sign out and sign in again.");
  if(response.status===403) throw new Error("You do not have permission to perform this action with the current account role.");
  if(response.status===404) throw new Error(`Endpoint not found (404): ${apiBase(role)}${path}. Confirm the API is running and the route exists.`);
  if(!response.ok){
    const body=await response.json().catch(()=>({}));
    throw new Error(body.message||body.title||(typeof body=== "string"?body:null)||`API request failed (${response.status}). Check the endpoint and API server.`);
  }
  if(response.status===204)return null;
  return response.json().catch(()=>null);
}
function normalizeArray(data){if(Array.isArray(data))return data;if(data&&Array.isArray(data.data))return data.data;if(data&&Array.isArray(data.items))return data.items;return data?[data]:[];}
