using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x2000645")]
public class MirrorsError
{
	[Token(Token = "0x4002430")]
	private const string kErrorMsgIdPrefix = "id_error_";

	[Token(Token = "0x4002431")]
	private const string kDefaultErrorMsgId = "id_error_www_error";

	[Token(Token = "0x4002432")]
	[FieldOffset(Offset = "0x10")]
	private Dictionary<string, RequestErrorCode> _httpErrorToRequestErrorMap;

	[Token(Token = "0x4002433")]
	[FieldOffset(Offset = "0x18")]
	private List<string> _httpBypassErrorStatusList;

	[Token(Token = "0x4002434")]
	[FieldOffset(Offset = "0x20")]
	private Dictionary<RequestErrorCode, string> _requestErrorToMsgIdMap;

	[Token(Token = "0x4002435")]
	[FieldOffset(Offset = "0x0")]
	private static MirrorsError _instance;

	[Token(Token = "0x1700032D")]
	public static MirrorsError Instance
	{
		[Token(Token = "0x6002416")]
		[Address(RVA = "0x18B9794", Offset = "0x18B9794", VA = "0x18B9794")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6002415")]
	[Address(RVA = "0x18B9364", Offset = "0x18B9364", VA = "0x18B9364")]
	private MirrorsError()
	{
	}

	[Token(Token = "0x6002417")]
	[Address(RVA = "0x18B943C", Offset = "0x18B943C", VA = "0x18B943C")]
	private void SetupHttpErrorToRequestErrorMap()
	{
	}

	[Token(Token = "0x6002418")]
	[Address(RVA = "0x18B95C8", Offset = "0x18B95C8", VA = "0x18B95C8")]
	private void SetupHttpBypassErrorStatusList()
	{
	}

	[Token(Token = "0x6002419")]
	[Address(RVA = "0x18B965C", Offset = "0x18B965C", VA = "0x18B965C")]
	private void SetupRequestErrorToMsgIdMap()
	{
	}

	[Token(Token = "0x600241A")]
	[Address(RVA = "0x18B9854", Offset = "0x18B9854", VA = "0x18B9854")]
	public RequestErrorCode GetErrorCode(string mirrorsError)
	{
		return default;
	}

	[Token(Token = "0x600241B")]
	[Address(RVA = "0x18B99CC", Offset = "0x18B99CC", VA = "0x18B99CC")]
	public bool IsStatusToBypassError(string httpStatus)
	{
		return default;
	}

	[Token(Token = "0x600241C")]
	[Address(RVA = "0x18B98F0", Offset = "0x18B98F0", VA = "0x18B98F0")]
	public string GetHttpCode(string str)
	{
		return null;
	}
}
