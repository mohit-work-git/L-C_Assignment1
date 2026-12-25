# Clean Code Review

This review compares the original assignment on `main` with the refactored code on `refactor`. Claims below match the current source; they are not aspirational.

## Chapter 1: Clean Code

**Problems in the original implementation**
- One class and one method owned validation, pricing, printing, inventory, file I/O, email, and history.
- The happy path and every failure path were mixed together in `ProcessOrder`.
- Dead placeholder logic (`_totalAmount += 0`) added noise without changing the result.

**Changes made**
- Split the application into domain, application, presentation, and infrastructure modules.
- Made `ProcessOrder` an orchestration method that delegates each step.
- Removed the no-op additional-charge block.

**Principles applied**
- Readability over cleverness, one responsibility per module, remove unnecessary complexity, DRY.

**Files affected**
- Entire original `Program.cs` replaced by `src/OrderManagement/**`.

**Improvements**
- A reader can follow order processing from `Program.Main` through `OrderProcessor` without scanning unrelated I/O details.

**Principles that could not reasonably be applied**
- None for this chapter. The sample remains a small console app; extra layers beyond the current split would be speculative.

## Chapter 2: Meaningful Names

**Problems in the original implementation**
- Names such as `_totalAmount`, `items`, `sendEmail`, and `updateInventory` described storage or flags more than intent.
- Discount rates `0.10m`, `0.20m`, and `0.05m` were magic numbers.
- Payment strings `"Cash"`, `"Card"`, and `"UPI"` were repeated literals.

**Changes made**
- Renamed price to `UnitPrice`, flags to `ShouldSendConfirmationEmail` and `ShouldUpdateInventory`.
- Introduced `SaveTenPercentCode`, `SaveTwentyPercentRate`, and payment constants on `PaymentMethod`.
- Used intention-revealing method names: `DeductOrderedQuantityFromStock`, `ShowProcessingStarted`, `CalculateDiscount`.

**Principles applied**
- Intention-revealing names, no magic numbers, pronounceable names, consistent vocabulary (`Show`, `Calculate`, `Record`).

**Files affected**
- `Domain/*`, `Application/*`, `Presentation/*`, `Infrastructure/*`, `Program.cs`.

**Improvements**
- Discount, payment, and inventory behavior can be understood from names without reading comments.

**Principles that could not reasonably be applied**
- Public console text still uses the original wording (`ORDER PROCESSING`, `SAVE10`) because changing those strings would change observable behavior.

## Chapter 3: Functions

**Problems in the original implementation**
- `ProcessOrder` took eight arguments, including two boolean flags, and performed every step of the use case.
- Validation used nested sequential `if` blocks inside one long method.
- The same item loop mixed printing with inventory mutation.

**Changes made**
- Replaced the long argument list with `OrderRequest`.
- Extracted `OrderValidator`, `OrderPricingCalculator`, presentation helpers, and recording helpers.
- Used guard clauses that throw `OrderValidationException`.
- Separated item presentation from inventory updates.

**Principles applied**
- Small functions, one task per function, few arguments, no flag arguments on the public processing API, early returns, one level of abstraction in `ProcessOrder`.

**Files affected**
- `Application/OrderProcessor.cs`, `Application/OrderValidator.cs`, `Application/OrderPricingCalculator.cs`, `Domain/OrderRequest.cs`, `Program.cs`.

**Improvements**
- Each extracted method can be read and tested independently of console formatting.

**Principles that could not reasonably be applied**
- `ProcessOrder` still returns `0` on failure because that is the original public result. The failure is also reported through the original console message.
- `OrderRequest` still carries two independent options. They are named properties rather than positional boolean arguments.

## Chapter 4: Comments

**Problems in the original implementation**
- `// Placeholder for additional charges` documented dead code.
- `// Simulating email sending` restated the following console writes.
- The code otherwise relied on comments-by-omission: names did not explain the flow.

**Changes made**
- Deleted both original comments.
- Relied on type and method names for the processing flow.
- Left one comment in `Directory.Build.props` explaining why source-control queries are disabled in this Git environment.

**Principles applied**
- Prefer expressive code, remove redundant comments, keep only comments that explain a non-obvious constraint.

**Files affected**
- Original `Program.cs`, `Directory.Build.props`.

**Improvements**
- No commented-out code remains, and the remaining comment states a tooling reason the code cannot show.

**Principles that could not reasonably be applied**
- No public API XML documentation was added; this is a console assignment, not a published library.

## Chapter 5: Formatting

**Problems in the original implementation**
- The entire program lived in one file.
- Related ideas (validation, pricing, printing, persistence) were interleaved rather than grouped.

**Changes made**
- Split types into folders by responsibility.
- Added `.editorconfig` and enabled analyzers plus `dotnet format`.
- Kept vertical spacing between methods and grouped presentation lines that belong together.

**Principles applied**
- Consistent indentation, one primary type per file, related code kept together, language-standard formatting.

**Files affected**
- All source files, `.editorconfig`, project files.

**Improvements**
- `dotnet format --verify-no-changes` passes, and a reader can open one type without scrolling through the whole application.

**Principles that could not reasonably be applied**
- The Visual Studio solution file keeps its generated backslash paths; that is the SDK output format.

## Chapter 6: Objects and Data Structures

**Problems in the original implementation**
- `OrderItem` was a bag of public setters.
- `OrderProcessor` mixed mutable process state (`_totalAmount`) with I/O.
- History entries were preformatted strings rather than a record of order data.

**Changes made**
- `OrderItem` now exposes read-only product data and a stock operation.
- `OrderRequest`, `OrderTotals`, and `OrderHistoryRecord` are data structures with no behavior.
- `OrderHistory` owns the in-memory list and records entries through `Record`.

**Principles applied**
- Objects hide internals and expose behavior; DTOs expose data; avoid hybrid types; keep domain data separate from console strings where practical.

**Files affected**
- `Domain/OrderItem.cs`, `Domain/OrderRequest.cs`, `Domain/OrderTotals.cs`, `Domain/OrderHistory.cs`, `Domain/OrderHistoryRecord.cs`.

**Improvements**
- Callers cannot assign `AvailableStock` directly; they must go through the deduct operation.

**Principles that could not reasonably be applied**
- In-memory history is still stored as the original display strings so `ShowOrderHistory` output stays identical. The file store uses `OrderHistoryRecord`.
- `OrderItem` still allows invalid quantities at construction so processing can emit the original `"Invalid product details."` message instead of failing earlier.

## Chapter 7: Error Handling

**Problems in the original implementation**
- Every validation failure returned `0`, the same value a free order would return.
- Errors were printed inside business logic.
- File I/O exceptions were unhandled, which the original also did, but validation and I/O failures were not distinguished in code structure.

**Changes made**
- Validation throws `OrderValidationException` with the original user-facing message.
- `OrderProcessor.ProcessOrder` catches only that exception, prints it, and returns `0` to preserve the original contract.
- File and unexpected failures still propagate; they are not swallowed.

**Principles applied**
- Exceptions instead of silent failure codes inside domain logic, specific exception type, error handling separated from the happy path, input checks at the processing boundary.

**Files affected**
- `Application/OrderValidationException.cs`, `Application/OrderValidator.cs`, `Application/OrderProcessor.cs`.

**Improvements**
- The happy path in `ProcessValidatedOrder` no longer contains error printing.

**Principles that could not reasonably be applied**
- The public method still returns `0` after a validation error. Changing that to a result type would change the original caller contract and console program flow.
- Empty-string checks still use `string.IsNullOrEmpty`, so whitespace-only names remain accepted, matching the original.

## Chapter 8: Boundaries

**Problems in the original implementation**
- Business logic called `Console`, `File.AppendAllText`, and `Guid.NewGuid` directly.
- Tests could not run order processing without capturing standard output and writing `order-history.txt`.

**Changes made**
- Added `IOrderView`, `IOrderHistoryStore`, `IEmailNotifier`, and `IOrderIdGenerator`.
- `ConsoleOrderView`, `FileOrderHistoryStore`, `ConsoleEmailNotifier`, and `GuidOrderIdGenerator` are the adapters.
- `Program` is the composition root.

**Principles applied**
- Isolate third-party and platform APIs, depend on small interfaces, keep adapters replaceable for tests.

**Files affected**
- `Presentation/*`, `Infrastructure/*`, `Program.cs`, `Application/OrderProcessor.cs`.

**Improvements**
- Unit tests process orders with fakes and a `StringWriter`.

**Principles that could not reasonably be applied**
- There is no real email provider or database. Wrapping the simulated console email and local text file is the actual boundary in this assignment.

## Chapter 9: Unit Tests

**Problems in the original implementation**
- There were no tests.

**Changes made**
- Added 51 xUnit tests covering sample-order totals, missing fields, invalid payment methods, invalid product details, insufficient stock, discount codes, inventory flags, email flags, history recording, and adapter formatting.
- Tests use Arrange-Act-Assert, fakes for I/O, and a fixed order ID.

**Principles applied**
- FIRST: tests are in-process, independent, deterministic, self-validating, and written with the refactor. External file I/O is isolated to one temp-file test.

**Files affected**
- `tests/OrderManagement.Tests/**`.

**Improvements**
- Behavior that used to be inspectable only by running `Main` is now locked by tests.

**Principles that could not reasonably be applied**
- `Program.Main` itself is not unit-tested because it calls `Console.ReadLine`. The sample flow was verified by running the original and refactored programs and comparing normalized output.
- TDD "test first" was not followed historically because this is a refactor of existing code; tests were added with the new design.

## Chapter 10: Classes

**Problems in the original implementation**
- `OrderProcessor` was a god class: validation, pricing, printing, inventory, history, files, and email.
- `Program` and domain types shared one file.

**Changes made**
- `OrderValidator` validates.
- `OrderPricingCalculator` prices.
- `ConsoleOrderView` prints.
- `FileOrderHistoryStore` persists.
- `ConsoleEmailNotifier` sends the simulated email.
- `OrderProcessor` orchestrates those collaborators.
- `PaymentMethod` and `DiscountCatalog` own their rules.

**Principles applied**
- Single responsibility, high cohesion, constructor/composition wiring, small classes.

**Files affected**
- All production types under `src/OrderManagement`.

**Improvements**
- Each class can be described in one sentence without listing unrelated duties.

**Principles that could not reasonably be applied**
- Inheritance was not introduced; the original design had no type hierarchy worth preserving, and composition is the better fit.
- `OrderProcessorDependencies` is a wiring object, not a domain concept. It exists so `OrderProcessor` can receive its collaborators without a long constructor.

## Before vs after project structure

**Before (`main`)**

```
README.md
Program.cs
```

**After (`refactor`)**

```
.editorconfig
.gitignore
CLEAN_CODE_REVIEW.md
Directory.Build.props
OrderManagement.sln
README.md
src/OrderManagement/
  Application/
  Domain/
  Infrastructure/
  Presentation/
  Program.cs
tests/OrderManagement.Tests/
```

## Major improvements

- God method replaced with a readable processing pipeline.
- Domain rules named and isolated.
- Console, file, email, and ID generation sit behind adapters.
- Original console output, totals, history format, and validation messages preserved.
- Automated tests now cover the important success and failure paths.

## Testing results

Commands run on this branch:

- `dotnet build OrderManagement.sln -warnaserror` — succeeded, 0 warnings
- `dotnet test OrderManagement.sln` — 51 passed, 0 failed
- `dotnet format OrderManagement.sln --verify-no-changes` — succeeded
- `dotnet build OrderManagement.sln -c Release -warnaserror` — succeeded
- Sample-order run of original vs refactored console output and `order-history.txt`, with GUIDs normalized — matched

## Remaining technical debt

- Validation failure still returns `0` to preserve the original contract.
- `OrderProcessor` still uses null-forgiving operators after validation because `OrderRequest.Items` remains nullable to accept the original empty-input case.
- Email sending is still a console simulation.
- History is a local text file with no concurrency protection, same as the original.

## Known limitations

- `Main` still ends with `Console.ReadLine()`, matching the original.
- Discount codes remain case-sensitive (`save10` is ignored).
- Payment method matching remains case-sensitive (`upi` is invalid).
- The original `if (_totalAmount > 5000) _totalAmount += 0` block was removed because it did not change any amount.
