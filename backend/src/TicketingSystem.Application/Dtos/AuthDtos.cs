namespace TicketingSystem.Application.Dtos;

public record SignupRequest(string Name, string Username, string Email, string Password);

public record LoginRequest(string Email, string Password);

public record LoginResponse(string Token, DateTime ExpiresAt, UserDto User);

public record UserDto(Guid Id, string Name, string Username, string Email);

public record VerifyEmailRequest(string Token);

public record ResendVerificationRequest(string Email);
