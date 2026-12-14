namespace CooperativeProcurement.Core.Models;

/// <summary>
/// Represents the processing status of an order.
/// </summary>
public enum OrderStatus
{
    /// <summary>
    /// The order is a draft and has not been submitted.
    /// </summary>
    Draft,

    /// <summary>
    /// The order has been submitted.
    /// </summary>
    Submitted,

    /// <summary>
    /// The order has been received.
    /// </summary>
    Received,
}
