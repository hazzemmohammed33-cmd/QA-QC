# Transactions and Worksharing

## Transaction Rules

- Start a transaction only after validation.
- Name transactions with the user-visible action.
- Use one transaction for one logical undo action.
- Use `TransactionGroup` when multiple transactions should become one undo item.
- Check transaction commit status.
- Use failure handling when warnings are expected or need custom processing.

## Safe Write Workflow

```text
Validate context
Resolve target elements
Check parameters and worksharing
Show preview when changing data
Start transaction
Apply changes
Commit and check status
Report changed, skipped, failed
```

## Worksharing Checks

- Check whether the document is workshared.
- Check checkout status before modifying existing elements.
- Record owner/last changed by when available.
- Skip elements the user cannot borrow.
- Do not silently force ownership changes.
- Avoid actions that require central synchronization unless explicitly requested.

## User Messages

Use direct, recoverable messages:

- "Element 12345 is owned by another user and was skipped."
- "This parameter is read-only for the selected element."
- "The selected record is stale because the element no longer exists."
- "This command must run from a project model, not a family document."
