namespace Library_Management_System_v0._1.Domain;

/// <summary>A fixed, non-sensitive business explanation that can be shown to an operator.</summary>
public sealed class BusinessRuleException(string message) : InvalidOperationException(message);
