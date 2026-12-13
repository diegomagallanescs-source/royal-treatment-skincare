namespace RoyalTreatment.Core.Contracts;

/// <summary>The single error shape every endpoint returns.</summary>
public sealed record ErrorResponse(string Code, string Message, IReadOnlyDictionary<string, string>? Fields = null);
