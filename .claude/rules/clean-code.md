---
paths:
  - "**/*.cs"
---

# Clean code rules (C#)

Apply these rules to all C# code you write or change in this solution. For endpoint design (REST, status codes, async/await), follow the `rest-async-endpoints` skill as well.

## Naming
- Classes, methods, properties and public members use PascalCase: `Login`, not `login`. Async methods end with `Async`: `GetByIdAsync`.
- Local variables and parameters use camelCase: `updateUser`, not `updateuser`.
- Private fields use `_camelCase`, and the name says what the field holds: `_userService` and `_mapper`, not `classService`.
- An interface starts with `I` and matches its implementation: `IUserService` / `UserService`.
- Choose descriptive names over abbreviations: `pageNumber` and `pageSize`, not `position` and `skip`. Boolean names read as a question: `isActive`, `hasItems`.

## Classes and dependencies
- Declare injected dependencies as `private readonly` fields, assigned once in the constructor.
- A class has one responsibility:
  - Controllers handle HTTP and mapping.
  - Services hold business rules.
  - Repositories handle data access.
  - Do not let logic leak across layers.
- Depend on interfaces (`IUserRepository`), never on concrete classes.

## Methods
- Keep methods short and focused on one task. If a method needs a comment to explain its sections, split it.
- Prefer early returns (guard clauses) over deep nesting:
  ```csharp
  if (user == null)
      return NotFound();
  return Ok(_mapper.Map<UserDtoGet>(user));
  ```
- Keep parameter lists short. Once a method takes more than about 4 parameters, group them into a record, for example a query or filter DTO.
- Do not leave unused parameters, variables or private methods.

## Readability
- Format consistently:
  - one space around operators and after `=`: `var user = await ...`, not `var user =await ...`
  - Allman braces, as in the existing code
  - no runs of blank lines
- Remove unused `using` directives. Remove template comments such as `// For more information on enabling Web API...`.
- Write comments only for *why* something is done, not *what* the code does. Delete commented-out code instead of keeping it.
- Replace magic numbers and strings with named constants or configuration values.
- Use nullable reference types honestly. A method that can return `null` declares `Task<User?>`, and callers check for `null`.

## Leftovers and safety
- Do not leave `Console.WriteLine` or debug output in committed code. Use `ILogger<T>` if logging is needed.
- Do not catch exceptions only to swallow them. Catch an exception only to handle it or to add context.
- Never store or compare passwords as plain text in new code.
- Do not hard-code secrets or connection strings in new code. The existing one in `Program.cs` is a known exception.

## Before finishing
- `dotnet build WebApi.slnx` succeeds, and the change adds no new warnings.
- The code touched follows the naming and formatting rules above.
- Keep changes focused. Do not reformat or rename unrelated code in the same change, unless the user asks.
