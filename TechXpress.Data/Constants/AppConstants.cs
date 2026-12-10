namespace TechXpress.Data.Constants;

/// <summary>
/// Central place for fixed string constants used across Data, Services, and Web layers.
/// Keeps role names and status values consistent and avoids typos.
/// </summary>
public static class AppConstants
{
    public static class Roles
    {
        public const string Admin = "Admin";
        public const string Customer = "Customer";
    }

    public static class OrderStatuses
    {
        public const string Pending = "Pending";
        public const string Confirmed = "Confirmed";
        public const string Processing = "Processing";
        public const string Completed = "Completed";
        public const string Cancelled = "Cancelled";

        // Allowed next transitions for Admin order management (UC-20)
        public static readonly Dictionary<string, string[]> AllowedTransitions = new()
        {
            [Pending] = [Confirmed, Cancelled],
            [Confirmed] = [Processing, Cancelled],
            [Processing] = [Completed, Cancelled],
            [Completed] = [],
            [Cancelled] = []
        };
    }

    public static class PaymentStatuses
    {
        public const string Unpaid = "Unpaid";
        public const string Pending = "Pending";
        public const string Paid = "Paid";
        public const string Failed = "Failed";
    }

    public static class PaymentAttemptStatuses
    {
        public const string Pending = "Pending";
        public const string Succeeded = "Succeeded";
        public const string Failed = "Failed";
    }

    public static class DiscountTypes
    {
        public const string Percentage = "Percentage";
        public const string FixedAmount = "FixedAmount";
    }

    public static class MessageTypes
    {
        public const string Inquiry = "Inquiry";
        public const string Complaint = "Complaint";
        public const string LoginSupport = "LoginSupport";
    }

    public static class FeedbackTypes
    {
        public const string Rating = "Rating";
        public const string Feedback = "Feedback";
        public const string Suggestion = "Suggestion";
    }
}
