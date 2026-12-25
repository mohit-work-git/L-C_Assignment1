# Order Management Console

Console application that processes a sample customer order: validates the request, applies a discount, prints a receipt, updates stock, records history, and optionally sends a confirmation email.

The original assignment lives on `main`. This `refactor` branch keeps the same behavior and restructures the code using Clean Code practices.

## Project structure

```
OrderManagement.sln
src/OrderManagement/
  Program.cs                      Composition root and sample order
  Application/                    Use-case orchestration, validation, pricing
  Domain/                         Order items, discounts, payment methods, history
  Presentation/                   Console output
  Infrastructure/                 File history, simulated email, order IDs
tests/OrderManagement.Tests/      Unit tests and fakes
```

## Setup

Requires the .NET 9 SDK.

```bash
dotnet restore OrderManagement.sln
```

## Run the application

```bash
dotnet run --project src/OrderManagement/OrderManagement.csproj
```

The sample order is for customer Rahul, paid with UPI, using discount code `SAVE10`. Successful runs append a line to `order-history.txt` in the current working directory.

## Run tests

```bash
dotnet test OrderManagement.sln
```

Formatting and style:

```bash
dotnet format OrderManagement.sln --verify-no-changes
```

## Architecture

`Program` wires concrete console, file, email, and ID implementations into `OrderProcessor`. Business rules live in domain types and application services. Console I/O, file writes, email, and GUID generation sit behind small interfaces so tests can run without touching the real console or disk.

`OrderProcessor.ProcessOrder` still returns `0` when validation fails, matching the original contract. Internally, validation throws `OrderValidationException`; the processor catches that at the boundary and prints the original error text.

## Major refactoring changes

- Split the single 200-line `ProcessOrder` method into validation, pricing, presentation, persistence, and notification steps.
- Replaced the eight-argument method with `OrderRequest`.
- Encapsulated `OrderItem` stock updates behind `DeductOrderedQuantityFromStock`.
- Replaced discount and payment `if/else` chains with `DiscountCatalog` and `PaymentMethod`.
- Wrapped `Console`, `File`, and `Guid` behind presentation and infrastructure adapters.
- Added unit tests for happy paths, validation failures, discounts, inventory, email, and history.
- Removed the no-op `_totalAmount += 0` placeholder; it did not change the charged amount.

Validation messages, receipt layout, discount amounts, history formats, and the sample-order total (`46800.00`) are unchanged.
