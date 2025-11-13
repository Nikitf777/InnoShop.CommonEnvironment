using System.Text;

namespace InnoShop.CommonEnvironment;

public class VariableNotFoundException(string message) : Exception(message);

public static class Env
{

#pragma warning disable CA1707 // Identifiers should not contain underscores

	public enum Vars
	{
		DB_HOST,
		DB_PORT,
		DB_NAME,
		DB_USER,
		DB_PASSWORD,
		JWT_SECRET_KEY,
		JWT_KEY_ISSUER,
		JWT_KEY_AUDIENCE,
	}

#pragma warning restore CA1707 // Identifiers should not contain underscores

	public static string DbHost { get; }
	public static string DbPort { get; }
	public static string DbName { get; }
	public static string DbUser { get; }
	public static string DbPassword { get; }

	public static byte[] JwtSecretKeyBytes { get; }
	public static string JwtKeyIssuer { get; }
	public static string JwtKeyAudience { get; }

	static Env()
	{
		DbHost = GetVar(nameof(Vars.DB_HOST));
		DbPort = GetVar(nameof(Vars.DB_PORT));
		DbName = GetVar(nameof(Vars.DB_NAME));
		DbUser = GetVar(nameof(Vars.DB_USER));
		DbPassword = GetVar(nameof(Vars.DB_PASSWORD));

		JwtSecretKeyBytes = Encoding.UTF8.GetBytes(GetVar(nameof(Vars.JWT_SECRET_KEY)));
		JwtKeyIssuer = GetVar(nameof(Vars.JWT_KEY_ISSUER));
		JwtKeyAudience = GetVar(nameof(Vars.JWT_KEY_AUDIENCE));
	}

	private static string GetVar(string variable)
	{
		return Environment.GetEnvironmentVariable(variable) ?? throw new VariableNotFoundException($"Environment variable '{variable}' does not exist.");
	}
}
