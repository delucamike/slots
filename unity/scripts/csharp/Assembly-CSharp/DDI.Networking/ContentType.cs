using Il2CppDummyDll;

namespace DDI.Networking;

[Token(Token = "0x20007E2")]
public static class ContentType
{
	[Token(Token = "0x4002859")]
	public const string ApplicationFormEncodedData = "application/x-www-form-urlencoded";

	[Token(Token = "0x400285A")]
	public const string ApplicationAtomFeeds = "application/atom+xml";

	[Token(Token = "0x400285B")]
	public const string ApplicationJson = "application/json";

	[Token(Token = "0x400285C")]
	public const string ApplicationJavascript = "application/javascript";

	[Token(Token = "0x400285D")]
	public const string ApplicationSoap = "application/soap+xml";

	[Token(Token = "0x400285E")]
	public const string ApplicationOctetStream = "application/octet-stream";

	[Token(Token = "0x400285F")]
	public const string TextXml = "text/xml";

	[Token(Token = "0x4002860")]
	public const string TextHtml = "text/html";

	[Token(Token = "0x4002861")]
	public const string TextCsv = "text/csv";

	[Token(Token = "0x4002862")]
	public const string MultiPartFormData = "multipart/form-data";
}
