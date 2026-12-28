using Il2CppDummyDll;

namespace RestSharp;

[Token(Token = "0x2000002")]
public static class RestClientExtensions
{
	[Token(Token = "0x6000001")]
	[Address(RVA = "0x174D70C", Offset = "0x174D70C", VA = "0x174D70C")]
	public static void AddDefaultParameter(this IRestClient restClient, Parameter p)
	{
	}

	[Token(Token = "0x6000002")]
	[Address(RVA = "0x1747EC0", Offset = "0x1747EC0", VA = "0x1747EC0")]
	public static void RemoveDefaultParameter(this IRestClient restClient, string name)
	{
	}

	[Token(Token = "0x6000003")]
	[Address(RVA = "0x1748104", Offset = "0x1748104", VA = "0x1748104")]
	public static void AddDefaultParameter(this IRestClient restClient, string name, object value, ParameterType type)
	{
	}
}
