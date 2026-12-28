namespace InvoiceOps.Core;

public enum InvoiceStatus
{
    UPLOADING,
    PROCESSING,
    PROCESSING_FAILED,
    REVIEW_REQUIRED,
    RETURNED,
    PENDING_APPROVAL,
    APPROVED,
    VOIDED
}
