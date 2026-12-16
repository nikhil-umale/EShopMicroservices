# CreateProduct API - Line-by-Line Code Mapping

## 🎯 Complete Line-by-Line Breakdown

Here's exactly which lines of code do each step of the process:

---

## **STEP 1: HTTP Request → Client POSTs to /products with product data**

### **Lines 9-10:**
```csharp
app.MapPost("/products",                                           // Line 9
	async (CreateProductRequest request, ISender sender) =>       // Line 10
```

### **What This Does:**

#### **Line 9: `app.MapPost("/products",`**
- **Purpose:** Sets up HTTP endpoint listener
- **Framework:** Carter (ASP.NET addition)
- **Action:** Listens for POST requests to URL path `/products`
- **When Triggered:** When client sends `POST http://your-api/products`

#### **Line 10: `async (CreateProductRequest request, ISender sender) =>`**
- **Purpose:** Lambda function that handles POST requests
- **Parameters:**
  - `CreateProductRequest request` ← Receives the HTTP body (JSON) deserialized into this object
  - `ISender sender` ← MediatR's sender (injected automatically)
- **async keyword:** Allows asynchronous operation (non-blocking)
- **Flow:** ASP.NET automatically:
  1. Reads JSON from HTTP body
  2. Deserializes it to `CreateProductRequest` object
  3. Passes as `request` parameter

### **Example: What Client Sends**
```json
POST /products HTTP/1.1
Content-Type: application/json

{
  "name": "Laptop",
  "category": ["Electronics", "Computers"],
  "description": "High-performance laptop",
  "imageFile": "/images/laptop.jpg",
  "price": 999.99
}
```

### **In Code (Line 10 - request parameter):**
```
JSON ──(ASP.NET Deserializes)──→ CreateProductRequest object
									{
									  Name = "Laptop",
									  Category = ["Electronics", "Computers"],
									  Description = "High-performance laptop",
									  ImageFile = "/images/laptop.jpg",
									  Price = 999.99
									}
```

---

## **STEP 2: Request Mapping → Mapster converts JSON to CreateProductCommand**

### **Line 12:**
```csharp
var command = request.Adapt<CreateProductCommand>();
```

### **What This Does:**
- **Technology:** Mapster library
- **Source Object:** `request` (CreateProductRequest)
- **Target Object:** `CreateProductCommand`
- **Operation:** `.Adapt<T>()` method
  - Copies properties from request to command
  - Automatically matches property names
  - Handles type conversions

### **Property Mapping In Detail:**

```
CreateProductRequest (what HTTP sent)
	↓
	Property Name: "Name"           ──→  Copied to Command.Name
	Property Name: "Category"       ──→  Copied to Command.Category
	Property Name: "Description"    ──→  Copied to Command.Description
	Property Name: "ImageFile"      ──→  Copied to Command.ImageFile
	Property Name: "Price"          ──→  Copied to Command.Price
	↓
CreateProductCommand (what handler expects)
```

### **Code Comparison:**

**Before Line 12 (request object has what client sent):**
```csharp
CreateProductRequest 
{
  Name = "Laptop",
  Category = ["Electronics", "Computers"],
  Description = "High-performance laptop",
  ImageFile = "/images/laptop.jpg",
  Price = 999.99
}
```

**After Line 12 (command object is ready for handler):**
```csharp
CreateProductCommand
{
  Name = "Laptop",
  Category = ["Electronics", "Computers"],
  Description = "High-performance laptop",
  ImageFile = "/images/laptop.jpg",
  Price = 999.99
}
```

### **Why This Step?**
- API layer (HTTP) ≠ Domain layer (Business Logic)
- Allows different field names for API vs domain
- Acts as anti-corruption layer
- Example: API could have `product_name`, domain could have `Name`

---

## **STEP 3: MediatR Routing → Routes command to CreateProductCommandHandler**

### **Line 13:**
```csharp
var result = await sender.Send(command);
```

### **What This Does:**

#### **`sender.Send(command)`**
- **Technology:** MediatR library
- **Object:** `command` (CreateProductCommand) is sent to MediatR
- **MediatR's Job:** 
  1. Looks at the command type: `CreateProductCommand`
  2. Searches for handler: `ICommandHandler<CreateProductCommand, CreateProductResult>`
  3. Finds: `CreateProductCommandHandler` (auto-registered in Program.cs)
  4. Invokes: `CreateProductCommandHandler.Handle(command, cancellationToken)`
  5. Returns: `CreateProductResult` with product ID

#### **`await`** keyword
- Makes the call non-blocking (asynchronous)
- Thread is released during database operation
- Waits for handler to complete before continuing

### **Behind-the-Scenes Flow:**

```
Line 13: sender.Send(command)
	↓
MediatR looks at: command.GetType() ──→ CreateProductCommand
	↓
MediatR searches for handler:
	What interfaces does handler implement?
	→ ICommandHandler<CreateProductCommand, CreateProductResult>
	✓ Found the match!
	↓
MediatR invokes:
	CreateProductCommandHandler.Handle(command, cancellationToken)
	↓
Handler executes (Lines from CreateProductHandler.cs):
	1. Create Product entity
	2. session.Store(product)
	3. await session.SaveChangesAsync()
	↓
Handler returns:
	new CreateProductResult(product.Id)
	↓
Result returned to Line 13:
	result = CreateProductResult { Id = Guid123... }
```

### **What Gets Passed Through MediatR:**

**Input (command):**
```csharp
CreateProductCommand
{
  Name = "Laptop",
  Category = ["Electronics", "Computers"],
  Description = "High-performance laptop",
  ImageFile = "/images/laptop.jpg",
  Price = 999.99
}
```

**Output (result):**
```csharp
CreateProductResult
{
  Id = "a1b2c3d4-e5f6-7890-abcd-ef1234567890"
}
```

---

## **STEP 4: Handler Logic → Creates Product entity, stores it in database using Marten**

### **This Happens in CreateProductHandler.cs (NOT in CreateProductEndpoint.cs)**

However, for completeness, here's what executes when Line 13 (`sender.Send(command)`) is called:

### **CreateProductHandler.cs - Lines 16-27:**

```csharp
// Step 4A: Create Product entity
var product = new Product                              // Lines 16-23
{
	Name = command.Name,
	Category = command.Category,
	Description = command.Description,
	ImageFile = command.ImageFile,
	Price = command.Price
};

// Step 4B: Save to database
session.Store(product);                                 // Line 26
await session.SaveChangesAsync(cancellationToken);     // Line 27

// Step 4C: Return product ID
return new CreateProductResult(product.Id);            // Line 29
```

### **What Line 26 Does: `session.Store(product)`**
- **Technology:** Marten (Document Database ORM)
- **Input:** Product entity with all properties
- **Action:** 
  - Adds product to current session's unit of work
  - Does NOT save to database yet
  - Marks product as "needs to be inserted"
- **State:** Product is tracked but not persisted

### **What Line 27 Does: `await session.SaveChangesAsync(cancellationToken)`**
- **Technology:** Marten + PostgreSQL
- **Action:** 
  1. Flushes all pending operations from session
  2. Generates SQL INSERT statement
  3. Sends to PostgreSQL database
  4. Product becomes permanent in database
  5. `product.Id` (Guid) is auto-generated
- **Result:** Product now exists in database as JSON document

### **Database Behind-the-Scenes:**
```sql
-- Marten generates SQL similar to this:
INSERT INTO mt_doc_product (id, data, mt_last_modified) 
VALUES (
  'a1b2c3d4-e5f6-7890-abcd-ef1234567890',
  '{"name":"Laptop","category":["Electronics","Computers"],"description":"High-performance laptop","imageFile":"/images/laptop.jpg","price":999.99}',
  NOW()
);
```

### **Then Line 29 Returns:**
```csharp
return new CreateProductResult(product.Id);
```
Result: `CreateProductResult { Id = "a1b2c3d4-e5f6-7890-abcd-ef1234567890" }`

**This result object is returned through MediatR back to Line 13 in CreateProductEndpoint.cs**

---

## **STEP 5: Response Mapping → Converts result back to CreateProductResponse**

### **Line 14:**
```csharp
var response = result.Adapt<CreateProductResponse>();
```

### **What This Does:**
- **Technology:** Mapster library (again)
- **Source Object:** `result` (CreateProductResult)
- **Target Object:** `CreateProductResponse`
- **Operation:** Copies the `Id` property

### **Data Transformation:**

**Before Line 14:**
```csharp
CreateProductResult
{
  Id = "a1b2c3d4-e5f6-7890-abcd-ef1234567890"
}
```

**After Line 14:**
```csharp
CreateProductResponse
{
  Id = "a1b2c3d4-e5f6-7890-abcd-ef1234567890"
}
```

### **Why This Step?**
- Separation of concerns: Domain result ≠ HTTP response
- Hides internal domain details from API consumers
- Allows changing domain logic without affecting API contracts

---

## **STEP 6: HTTP Response → Returns 201 Created with product ID and Location header**

### **Line 15:**
```csharp
return Results.Created($"/products/{response.Id}", response);
```

### **What This Does:**

#### **`Results.Created(...)`**
- **Framework:** ASP.NET Core Minimal APIs
- **HTTP Status Code:** 201 (Created)
- **Meaning:** Resource successfully created

#### **Parameter 1: ``$"/products/{response.Id}"``**
- **Purpose:** Location header value
- **Value:** The URI where the newly created resource can be accessed
- **Example:** `/products/a1b2c3d4-e5f6-7890-abcd-ef1234567890`
- **HTTP Header:** `Location: /products/a1b2c3d4-e5f6-7890-abcd-ef1234567890`
- **Use Case:** Client can retrieve the product via GET to this URL

#### **Parameter 2: `response`**
- **Purpose:** Response body
- **Content:** `CreateProductResponse` object
- **Serialization:** Object serialized to JSON automatically
- **Data Sent:** `{ "id": "a1b2c3d4-e5f6-7890-abcd-ef1234567890" }`

### **Complete HTTP Response Sent to Client:**

```http
HTTP/1.1 201 Created
Content-Type: application/json
Location: /products/a1b2c3d4-e5f6-7890-abcd-ef1234567890
Content-Length: 55

{
  "id": "a1b2c3d4-e5f6-7890-abcd-ef1234567890"
}
```

### **Breaking Down the Response Object:**
```csharp
Results.Created(
	location: "/products/a1b2c3d4-e5f6-7890-abcd-ef1234567890",  // Header
	value: response                                                 // Body
)
```

---

## **📝 Complete Code Summary - All 6 Steps**

```csharp
namespace Catalog.API.Products.CreateProduct
{
	public record CreateProductRequest(string Name, List<string> Category, string Description, string ImageFile, decimal Price);
	// ↑ Used to receive JSON (Step 1)

	public record CreateProductResponse(Guid Id);
	// ↑ Used to send JSON (Step 6)

	public class CreateProductEndpoint : ICarterModule
	{
		public void AddRoutes(IEndpointRouteBuilder app)
		{
			app.MapPost("/products",                                        // Step 1️⃣: Listen for POST /products
				async (CreateProductRequest request, ISender sender) =>    // Step 1️⃣: Receive request (auto-deserialized)
				{
					var command = request.Adapt<CreateProductCommand>();  // Step 2️⃣: Map to Command (Mapster)
					var result = await sender.Send(command);               // Step 3️⃣: Send to Handler (MediatR)
																			 // Step 4️⃣: Handler creates & saves (in CreateProductHandler.cs)
					var response = result.Adapt<CreateProductResponse>();  // Step 5️⃣: Map to Response (Mapster)
					return Results.Created(                                 // Step 6️⃣: Return 201 Created
						$"/products/{response.Id}",                         // Step 6️⃣: Location header
						response                                            // Step 6️⃣: Response body
					);
				})
				.WithName("CreateProduct")                                  // OpenAPI metadata
				.Produces<CreateProductResponse>(StatusCodes.Status201Created)  // OpenAPI metadata
				.WithSummary("Creates a new product")                       // OpenAPI metadata
				.WithDescription("Creates a new product with the specified details and returns the created product's ID.");
				// ↑ OpenAPI metadata
		}
	}
}
```

---

## **🔍 Visual Step Flow with Line Numbers**

```
CLIENT SENDS POST /products with JSON
		 ↓
		 ↓
	 Line 9-10
   app.MapPost("/products", 
   async (CreateProductRequest request, ISender sender) =>
		 ↓
	  STEP 1️⃣: Request received & deserialized
		 ↓
	 Line 12
   var command = request.Adapt<CreateProductCommand>()
		 ↓
	  STEP 2️⃣: JSON mapped to Command
		 ↓
	 Line 13
   var result = await sender.Send(command)
		 ↓
	  STEP 3️⃣: MediatR routes to CreateProductCommandHandler
		 ↓
	  STEP 4️⃣: Handler executes (CreateProductHandler.cs)
		 - Creates Product entity
		 - session.Store(product)
		 - await session.SaveChangesAsync()
		 - return new CreateProductResult(product.Id)
		 ↓
	 Line 14
   var response = result.Adapt<CreateProductResponse>()
		 ↓
	  STEP 5️⃣: Result mapped to Response
		 ↓
	 Line 15
   return Results.Created($"/products/{response.Id}", response)
		 ↓
	  STEP 6️⃣: HTTP 201 created response sent
		 ↓
CLIENT RECEIVES: 
  HTTP 201 Created
  Location: /products/a1b2c3d4-e5f6-7890-abcd-ef1234567890
  Body: { "id": "a1b2c3d4-e5f6-7890-abcd-ef1234567890" }
```

---

## **📊 Line-by-Line Reference Table**

| Step | Lines | Code | Technology | Purpose |
|------|-------|------|-----------|---------|
| 1️⃣ | 9-10 | `MapPost("/products", async (CreateProductRequest request, ISender sender) =>` | Carter/ASP.NET | Receive HTTP POST |
| 2️⃣ | 12 | `var command = request.Adapt<CreateProductCommand>()` | Mapster | Map request to command |
| 3️⃣ | 13 | `var result = await sender.Send(command)` | MediatR | Route to handler |
| 4️⃣ | Handler.cs | `session.Store(product)` + `SaveChangesAsync()` | Marten | Save to database |
| 5️⃣ | 14 | `var response = result.Adapt<CreateProductResponse>()` | Mapster | Map result to response |
| 6️⃣ | 15 | `return Results.Created($"/products/{response.Id}", response)` | ASP.NET | Return 201 response |

---

## **🎯 Quick Reference: What Each Line Does**

```csharp
// LINE 9: Tell ASP.NET to listen for POST requests to /products
app.MapPost("/products",

// LINE 10: Create handler function that receives request + MediatR sender
	async (CreateProductRequest request, ISender sender) =>

	// LINE 12: Convert HTTP data (request) to business command
	var command = request.Adapt<CreateProductCommand>();

	// LINE 13: Send command to MediatR, which routes to handler
	var result = await sender.Send(command);

	// LINE 14: Convert handler result to HTTP response format
	var response = result.Adapt<CreateProductResponse>();

	// LINE 15: Return HTTP 201 with location header + response body
	return Results.Created($"/products/{response.Id}", response);
```

---

## **💡 Key Points**

✅ **Line 9-10:** Sets up the HTTP endpoint listener  
✅ **Line 12:** Mapster converts request → command  
✅ **Line 13:** MediatR sends command to handler  
✅ **Line 14:** Mapster converts result → response  
✅ **Line 15:** Returns 201 Created with Location header + body  
✅ **Step 4** happens inside `CreateProductHandler.cs` (not shown here)  

---

## **📌 Remember**

- **CreateProductEndpoint.cs** = HTTP layer (Lines 1-23)
- **CreateProductHandler.cs** = Business logic layer (Step 4)
- Both work together through MediatR to complete the full flow
