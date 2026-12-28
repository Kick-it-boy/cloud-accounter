# IO-00 contract
[OpenAPI draft](openapi.json) describes the future IO-02 GET endpoints. Use [list](../fixtures/list.json), [valid](../fixtures/invoices/valid.json) and [exceeded](../fixtures/invoices/exceeded.json) as mock responses. Each detail combines one synthetic PO, one receipt, one invoice line and its expected result. The IDs are independent. Seed these records idempotently in IO-01.

JSON uses camelCase, UUIDs, ISO dates and UTC timestamps. Use decimal strings for quantities and CAD amounts (two decimal places for money), C# decimal and snake_case SQL. Difference amounts in the examples are pre-tax. Both invoices require review even when matching passes.

Lifecycle: UPLOADING → PROCESSING → REVIEW_REQUIRED → PENDING_APPROVAL → APPROVED. PROCESSING_FAILED can retry. RETURNED requires revision before resubmission. VOIDED is terminal.
The initial issue codes are RECEIPT_QTY_EXCEEDED, UNIT_PRICE_MISMATCH, TOTAL_MISMATCH, DUPLICATE_APPROVED and FIELD_UNCONFIRMED. IO-02 should extend the single-line examples for line-level evidence and error responses before integration.
