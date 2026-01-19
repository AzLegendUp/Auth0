# Auth0 + ASP.NET Core + PostgreSQL – OAuth Demo (GridLock)

This project is an **ASP.NET Core MVC application** that demonstrates how to integrate **Auth0 (OAuth 2.0 / OpenID Connect)** with **PostgreSQL**, focusing on how OAuth data can be captured, transformed, stored, and visualized.

The goal of the project is **not only authentication**, but also **understanding and manipulating OAuth data as a real object in C#**.

---

## Features

- Authenticate users using **Auth0** (Google or other providers)
- Retrieve **real user claims** after login
- Read OAuth-related data:
  - Access Token (when available)
  - ID Token
  - User identifiers (NameIdentifier, Email)
- Convert OAuth data into a **C# object (`OAuthData`)**
- Serialize and deserialize OAuth data to/from **JSON**
- Save OAuth data into a file (`oauthdata.json`)
- Load OAuth data back from the file
- Display OAuth data using a **GridLock-style table**
- Debug claims through a dedicated endpoint

---

## Authentication Flow

1. User navigates to `/Account/Login`
2. The application redirects the user to **Auth0**
3. Auth0 authenticates the user (e.g. Google login)
4. Auth0 redirects back to the application with user claims
5. The application:
   - Reads `NameIdentifier`, `Email`, and available token information
   - Builds an `OAuthData` object
   - Displays the data in:
     - A grid (column / value / masked value)
     - A JSON textarea

---

## OAuth Data Handling

Once the OAuth data is loaded:

- The JSON representation can be:
  1. **Deserialized** into an `OAuthData` object
  2. **Serialized again** from the object
  3. **Saved to a file**
  4. **Loaded back from the file**

This demonstrates how OAuth responses (often received as JSON strings) can be converted into **strongly typed C# objects** that can be reused across the system.

---

## GridLock Visualization

The GridLock-style table displays:

- Column name
- Real value
- Optional masked/encrypted representation (demo purpose)

This helps visualize which OAuth fields are available and how sensitive data can be partially hidden.

---

## Project Structure (Simplified)

