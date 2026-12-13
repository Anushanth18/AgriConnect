/* API endpoints are centralized here. Backend settings are kept out of this file. */
window.AGRI_CONFIG = {
  apis: {
    farmer: "http://localhost:5183",
    supplier: "http://localhost:5093",
    officer: "http://localhost:5100",
    admin: "http://localhost:5033"
  },
  auth: {
    farmer: { baseUrl: "http://localhost:5183", loginPath: "/api/Auth/login", registerPath: "/api/Auth/register", credentialField: "email", role: "farmer" },
    supplier: { baseUrl: "http://localhost:5093", loginPath: "/api/Auth/login", registerPath: "/api/Auth/register", credentialField: "userId", role: "supplier" },
    officer: { baseUrl: "http://localhost:5100", loginPath: "/api/Auth/login", registerPath: "/api/Auth/register", credentialField: "email", role: "officer" },
    admin: { baseUrl: "http://localhost:5033", loginPath: "/api/Auth/login", registerPath: "/api/Auth/register", credentialField: "email", role: "admin" }
  },
  resources: {
    farmer: {
      profile: { title:"Farmer profile", path:"/api/Farmer", method:"GET", columns:["farmerId","fullName","email","phoneNumber"], description:"Registered farmer records and account identifiers." },
      requests: { title:"My requests", path:"/api/FarmerRequest", method:"GET", columns:["requestId","itemName","farmerId","cropId","deliveryLocation","preferredDeliveryDate","requestedQuantity","status","selectedSupplierId","selectedQuotationId"], description:"Create supply requests, compare quotations, and confirm a supplier.", createPath:"/api/FarmerRequest", fields:[["farmerId","Farmer ID","number"],["cropId","Crop ID","number"],["itemName","Supply item name","text"],["deliveryLocation","Delivery location","text"],["preferredDeliveryDate","Preferred delivery date","date"],["requesterName","Requester name","text"],["requesterContact","Requester contact","text"],["requestedQuantity","Requested quantity","number"]] },
      crops: { title:"Crops", path:"/api/Crop", method:"GET", columns:["cropId","cropName","description","quantity","price","farmerId"], description:"Add and view crop listings.", createPath:"/api/Crop", fields:[["cropName","Crop name","text"],["description","Description","textarea"],["quantity","Quantity","number"],["price","Price","number"],["farmerId","Farmer ID","number"]] }
    },
    supplier: {
      marketplace: { title:"Crop marketplace", path:"/api/Crop", columns:["cropId","cropName","description","quantity","price","farmerId"], description:"Browse harvested crops and contact the farmer using the farmer ID." },
      inventory: { title:"Inventory", path:"/api/Inventory", method:"GET", columns:["inventoryId","productName","category","quantity","unitPrice","description"], description:"Manage your supplier inventory.", createPath:"/api/Inventory", fields:[["productName","Product name","text"],["category","Category","text"],["quantity","Quantity","number"],["unitPrice","Unit price","number"],["description","Description","textarea"]] },
      requests: { title:"Farmer requests", path:"/api/SupplierRequests", method:"GET", columns:["requestId","productName","quantity","description","farmerName","status","requestedAt"], description:"Farmer requests available to suppliers." },
      quotations: { title:"My quotations", path:"/api/Quotations", method:"GET", columns:["quotationId","requestId","supplierUserId","productName","quantity","availableStock","unitPrice","totalPrice","estimatedDeliveryDate","status","createdAt"], description:"Submit and compare supplier quotations.", createPath:"/api/Quotations", fields:[["requestId","Request ID","number"],["productName","Product name","text"],["quantity","Quoted quantity","number"],["availableStock","Available stock","number"],["unitPrice","Unit price","number"],["estimatedDeliveryDate","Estimated delivery date","date"],["message","Message","textarea"]] },
      deliveries: { title:"Delivery status", path:"/api/Deliveries", method:"GET", columns:["deliveryId","orderId","status","updatedAt"], description:"Update the delivery status for confirmed orders." }
    },
    officer: {
      verifications: { title:"Verifications", path:"/api/Officer/verifications", method:"GET", columns:["id","farmerId","farmerName","email","address","documentReference","status","submittedAt","reviewedAt"], description:"Create and review farmer verification records.", createPath:"/api/Officer/verification", fields:[["farmerId","Farmer ID","number"],["farmerName","Farmer name","text"],["email","Email","email"],["address","Address","textarea"],["documentReference","Document reference","text"]] },
      compliance: { title:"Compliance", path:"/api/Officer/compliance", method:"GET", columns:["id","farmerId","category","description","status","officerName","createdAt","resolvedAt"], description:"Create and monitor compliance records.", createPath:"/api/Officer/compliance", fields:[["farmerId","Farmer ID","number"],["category","Category","text"],["description","Description","textarea"],["officerName","Officer name","text"]] },
      recommendations: { title:"Recommendations", path:"/api/Officer/recommendations", method:"GET", columns:["id","farmerId","cropName","category","message","officerName","createdAt"], description:"Create agricultural recommendations.", createPath:"/api/Officer/recommendations", fields:[["farmerId","Farmer ID","number"],["cropName","Crop name","text"],["category","Category","text"],["message","Message","textarea"],["officerName","Officer name","text"]] },
      records: { title:"Verification records", path:"/api/Officer/verification-records", method:"GET", columns:["id","verificationId","farmerId","previousStatus","newStatus","officerName","comments","actionDate"], description:"Historical verification review records." },
      supplyRequests: { title:"Supply requests", path:"/api/FarmerRequest", method:"GET", columns:["requestId","itemName","farmerId","cropId","deliveryLocation","preferredDeliveryDate","requestedQuantity","status","selectedSupplierId","selectedQuotationId"], description:"Review farmer supply requests and approve or reject them." },
      supplyQuotations: { title:"Supplier quotations", path:"/api/Quotations", method:"GET", columns:["quotationId","requestId","supplierUserId","productName","quantity","availableStock","unitPrice","totalPrice","estimatedDeliveryDate","status","createdAt"], description:"Review supplier quotations and approve or reject them." },
      supplyReviews: { title:"Supply workflow reviews", path:"/api/Officer/supply-workflow-reviews", method:"GET", columns:["id","reviewType","referenceId","farmerId","quotationId","status","officerName","comments","reviewedAt"], description:"Recorded supply request and quotation reviews." }
    },
    admin: {
      users: { title:"Users", path:"/api/UserAccount", method:"GET", columns:["userAccountId","name","email","role","status"], description:"View, create, activate, and deactivate user records.", createPath:"/api/UserAccount", fields:[["name","Full name","text"],["email","Email","email"],["role","Role","text"],["status","Status","text"]], updateStatusPath:"/api/UserAccount/{id}" },
      analytics: { title:"Analytics", path:"/api/Analytics", method:"GET", columns:["totalFarmers","totalSuppliers","totalOfficers","totalUserAccounts","activeUsers","inactiveUsers","recentUsers"], description:"Platform analytics." },
      activity: { title:"Activity", path:"/api/Activity", method:"GET", columns:["activityId","description","action","createdAt"], description:"Recent platform activity." },
      admins: { title:"Administrators", path:"/api/Admin", method:"GET", columns:["adminId","name","email","phoneNumber"], description:"Administrator records." }
    }
  },
  dashboardPaths: {
    farmer: "/api/Farmer/Dashboard/{userId}",
    supplier: "/api/SupplierDashboard",
    officer: "/api/Officer/dashboard",
    admin: "/api/Analytics"
  }
};
