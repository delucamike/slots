using System.Collections.Specialized;
using System.Net;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace DDI.Networking;

[Token(Token = "0x20007E4")]
public class HttpHelper
{
	[Token(Token = "0x4002869")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	private static HttpHelper httpHelper;

	[Token(Token = "0x170004A4")]
	public static HttpHelper instance
	{
		[Token(Token = "0x6002CDA")]
		[Address(RVA = "0x958E00", Offset = "0x958E00", VA = "0x958E00")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6002CD9")]
	[Address(RVA = "0x958DF8", Offset = "0x958DF8", VA = "0x958DF8")]
	private HttpHelper()
	{
	}

	[Token(Token = "0x6002CDB")]
	[Address(RVA = "0x958E80", Offset = "0x958E80", VA = "0x958E80")]
	public static void Post(string url, OnRequestCompleteDelegate onComplete, [Optional] object data, [Optional][DefaultParameterValue("application/json")] string contentType, [Optional][DefaultParameterValue(3)] EncodingType encoding, [Optional] ICredentials credentials, [Optional] NameValueCollection customHeaders)
	{
	}

	[Token(Token = "0x6002CDC")]
	public static void Post<T>(string url, OnRequestCompleteDelegate<T> onComplete, [Optional] object data, [Optional][DefaultParameterValue("application/json")] string contentType, [Optional][DefaultParameterValue(3)] EncodingType encoding, [Optional] ICredentials credentials, [Optional] NameValueCollection customHeaders) where T : new()
	{
	}

	[Token(Token = "0x6002CDD")]
	[Address(RVA = "0x958FE0", Offset = "0x958FE0", VA = "0x958FE0")]
	public static void Get(string url, OnRequestCompleteDelegate onComplete, [Optional][DefaultParameterValue(3)] EncodingType encoding, [Optional] NameValueCollection customHeaders)
	{
	}

	[Token(Token = "0x6002CDE")]
	public static void Get<T>(string url, OnRequestCompleteDelegate<T> onComplete, [Optional][DefaultParameterValue(3)] EncodingType encoding, [Optional] NameValueCollection customHeaders) where T : new()
	{
	}

	[Token(Token = "0x6002CDF")]
	[Address(RVA = "0x959070", Offset = "0x959070", VA = "0x959070")]
	public static void Put(string url, OnRequestCompleteDelegate onComplete, [Optional] object data, [Optional][DefaultParameterValue("application/json")] string contentType, [Optional][DefaultParameterValue(3)] EncodingType encoding, [Optional] ICredentials credentials, [Optional] NameValueCollection customHeaders)
	{
	}

	[Token(Token = "0x6002CE0")]
	public static void Put<T>(string url, OnRequestCompleteDelegate<T> onComplete, [Optional] object data, [Optional][DefaultParameterValue("application/json")] string contentType, [Optional][DefaultParameterValue(3)] EncodingType encoding, [Optional] ICredentials credentials, [Optional] NameValueCollection customHeaders) where T : new()
	{
	}

	[Token(Token = "0x6002CE1")]
	[Address(RVA = "0x959114", Offset = "0x959114", VA = "0x959114")]
	public static void Patch(string url, OnRequestCompleteDelegate onComplete, [Optional] object data, [Optional][DefaultParameterValue("application/json")] string contentType, [Optional][DefaultParameterValue(3)] EncodingType encoding, [Optional] ICredentials credentials, [Optional] NameValueCollection customHeaders)
	{
	}

	[Token(Token = "0x6002CE2")]
	public static void Patch<T>(string url, OnRequestCompleteDelegate<T> onComplete, [Optional] object data, [Optional][DefaultParameterValue("application/json")] string contentType, [Optional][DefaultParameterValue(3)] EncodingType encoding, [Optional] ICredentials credentials, [Optional] NameValueCollection customHeaders) where T : new()
	{
	}

	[Token(Token = "0x6002CE3")]
	[Address(RVA = "0x958F24", Offset = "0x958F24", VA = "0x958F24")]
	private static void Invoke(string url, OnRequestCompleteDelegate onComplete, [Optional] object data, [Optional][DefaultParameterValue("application/json")] string contentType, [Optional][DefaultParameterValue("GET")] string methodType, [Optional][DefaultParameterValue(3)] EncodingType encodingType, [Optional] ICredentials credentials, [Optional] NameValueCollection customHeaders)
	{
	}

	[Token(Token = "0x6002CE4")]
	public static HttpHelperResponse<T> GetDeserializedResponse<T>(HttpHelperResponse httpHelperResponse) where T : new()
	{
		return null;
	}
}
