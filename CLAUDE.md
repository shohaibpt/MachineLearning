# MLHub backend

- Target framework is .NET 6 (changed on 2026-12-28 at the owner's request). .NET 6 is out of support.
- Exception to the global "API reference UI" rule: `Microsoft.AspNetCore.OpenApi` and `Scalar.AspNetCore`
  do not support .NET 6, so the API uses `Swashbuckle.AspNetCore`. In development, Scalar's UI is at `/scalar/v1` (loaded from a CDN)
  and Swagger UI is at `/swagger`.
- Code must stay within C# 10: no primary constructors, `[]` collection expressions or `Lock`.
