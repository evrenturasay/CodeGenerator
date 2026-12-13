namespace CodeGenApi.Common.Dto;

public record DatabaseConnectionRequest(string Host, int Port, string Database, string Username, string Password);

public record DatabaseOperationResult(bool Success, string Message, IReadOnlyList<string> Tables);
