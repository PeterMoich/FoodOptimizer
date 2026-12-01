# FoodOptimizer

Given a set of recipes and the ingredients in stock, this app finds **every combination of dishes that feeds the most people**.

- **Backend:** ASP.NET Core Web API on .NET 10, EF Core 10, SQL Server LocalDB, JWT auth
- **Frontend:** Angular 22 (standalone components, signals, `httpResource`, zoneless)
- **Tests:** xUnit tests for the solver

## The answer for the brief

With the stock in the brief, the **most people that can be fed is 12**. Five combinations reach 12. The app lists them all, with the least waste first:

| # | Combination | People fed | Units left over |
|---|---|---|---|
| 1 | 1 Burger, 2 Pie, 1 Pasta, 1 Salad, 1 Pizza | 12 | 1 |
| 2 | 1 Burger, 1 Pie, 1 Sandwich, 1 Pasta, 1 Salad, 1 Pizza | 12 | 3 |
| 3 | 2 Pie, 1 Sandwich, 1 Pasta, 1 Salad, 1 Pizza | 12 | 4 |
| 4 | 2 Burger, 2 Sandwich, 2 Pizza | 12 | 5 |
| 5 | 2 Sandwich, 1 Pasta, 2 Pizza | 12 | 9 |

Olives are the real limit: there are only 2, and both Pizza (feeds 4) and Salad (feeds 3) need one each.

---

## Prerequisites

| Tool | Version |
|---|---|
| .NET SDK | 10.0 |
| SQL Server LocalDB | Installed with Visual Studio, or with the SQL Server Express installer (Windows) |
| Node.js | 22.12 or newer |

Check that LocalDB is running:

```bash
sqllocaldb info              # should list MSSQLLocalDB
sqllocaldb start MSSQLLocalDB
```

## Run it

### 1. API

```bash
cd backend
dotnet tool restore
dotnet restore
dotnet run --project src/FoodOptimizer.Api --launch-profile https
```

On start-up the API applies the migration. That creates `FoodOptimizerDb` on LocalDB, seeds the recipes and stock from the brief, and adds a demo user.

- Swagger UI: https://localhost:7215/swagger
- Sample requests: `src/FoodOptimizer.Api/FoodOptimizer.Api.http` (opens in Visual Studio)

If the browser warns about the HTTPS certificate, run `dotnet dev-certs https --trust` once.

### 2. Angular app

```bash
cd frontend
npm install
npm start
```

Open http://localhost:4200. The dev server sends `/api` calls to the API through `proxy.conf.json`.

### 3. Sign in

| Username | Password |
|---|---|
| `DemoUser` | `Demo@2026` |

You can also create your own account on the sign-in page.

### 4. Tests

```bash
cd backend
dotnet test
```

---

## How the solver works

`MealPlanOptimizer` (in `FoodOptimizer.Application/Optimization`) is an exact **branch and bound** search:

1. It tries recipes in order, highest-feeding first, so a strong answer is found early.
2. For each recipe it tries every batch count, from the most the remaining stock allows down to zero.
3. Before going deeper, it works out an optimistic upper bound: what the remaining recipes could feed if each could use all the remaining stock. If even that can't reach the best total found so far, the branch is skipped.
4. Branches that could only **tie** the best are kept. That's how every tied combination is found, not just one.

Tied plans are sorted by the fewest ingredients left over, then by the most variety. With the brief's data, the search visits about 75 nodes, so it is instant.

**Why not greedy?** Picking the dish that feeds the most first can lose. There is a unit test showing this (`GreedyChoice_IsNotAlwaysBest`).

The optimizer is pure C# with no database or HTTP code inside it, so it is easy to test and reuse.

## Project structure

```
backend/
  src/
    FoodOptimizer.Domain/          Entities: Ingredient, Recipe, RecipeIngredient, AppUser
    FoodOptimizer.Application/     Solver, services, DTOs, interfaces (no EF or HTTP code)
    FoodOptimizer.Infrastructure/  EF Core DbContext, seed data, JWT and password hashing
    FoodOptimizer.Api/             Controllers, error handling, Swagger, rate limiting
  tests/
    FoodOptimizer.Tests/           Solver tests (also check the seed data matches the brief)
frontend/
  src/app/
    core/        API client, models, auth (session store, interceptor, guards)
    layout/      App shell with navigation
    features/
      login/     Sign in and register
      planner/   Stock panel, results, recipe cards
      manage/    "Coming soon" page (planned code is commented out)
```

## API

| Method | Route | Auth | Description |
|---|---|---|---|
| POST | `/api/auth/login` | – | Returns a JWT |
| POST | `/api/auth/register` | – | Creates an account and returns a JWT |
| GET | `/api/recipes` | ✔ | Recipes with their ingredients |
| GET | `/api/ingredients` | ✔ | Ingredients with stock levels |
| POST | `/api/optimize` | ✔ | Best combinations. Body `{}` uses the database stock; `{ "inventory": [{ "ingredientId": 2, "quantity": 4 }] }` tries "what if" amounts without saving |

Errors are returned as RFC 7807 problem details.

## Design decisions

- **Seeded data.** The recipes and stock are seeded through EF Core `HasData`, so they are part of the initial migration.
- **"What if" stock.** On the Planner you can change the stock amounts and re-run the search. Nothing is saved; the changes are only sent with the optimize request. Results are marked out of date when the stock changes.
- **Managing recipes is "coming soon".** The add and edit code is written but commented out, in both `RecipesController` / `IngredientsController` and `features/manage`. The Manage page shows a "Feature coming soon" notice.
- **Security.**
  - Passwords are hashed with ASP.NET Core Identity's `PasswordHasher` (PBKDF2).
  - Tokens are HS256 JWTs with issuer, audience and lifetime checks.
  - The auth endpoints are rate limited.
  - The JWT key in `appsettings.Development.json` is for development only. Use `dotnet user-secrets set "Jwt:Key" "<32+ chars>"` or a key vault anywhere else.
- **Safety limits.** "What if" quantities are capped at 500 per ingredient, and at most 100 tied plans are returned (the response says when it was cut short).

## Assumptions

- Each recipe can be made any whole number of times, including zero.
- Ingredients can't be split between dishes; a recipe uses whole units.
- "Feed as many people as possible" is the only goal. Waste and variety only decide the order of tied plans.
