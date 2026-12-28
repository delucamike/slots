using Il2CppDummyDll;

[Token(Token = "0x20001C4")]
public static class LimitedQuantityRequests
{
	[Token(Token = "0x20001C5")]
	public class GetQuantityLeftRequest : BaseRequest<GetQuantityLeftRequest>
	{
		[Token(Token = "0x6000A07")]
		[Address(RVA = "0x911D30", Offset = "0x911D30", VA = "0x911D30")]
		public GetQuantityLeftRequest()
		{
		}

		[Token(Token = "0x6000A08")]
		[Address(RVA = "0x911D80", Offset = "0x911D80", VA = "0x911D80")]
		public void SetupRequest(string id)
		{
		}
	}

	[Token(Token = "0x20001C6")]
	public class DecreaseQuantityLeftRequest : BaseRequest<DecreaseQuantityLeftRequest>
	{
		[Token(Token = "0x6000A09")]
		[Address(RVA = "0x911BBC", Offset = "0x911BBC", VA = "0x911BBC")]
		public DecreaseQuantityLeftRequest()
		{
		}

		[Token(Token = "0x6000A0A")]
		[Address(RVA = "0x911C0C", Offset = "0x911C0C", VA = "0x911C0C")]
		public void SetupRequest(string id)
		{
		}
	}

	[Token(Token = "0x4000888")]
	[FieldOffset(Offset = "0x0")]
	public static readonly string QuantitySoldName;

	[Token(Token = "0x4000889")]
	[FieldOffset(Offset = "0x8")]
	public static readonly string MaximumQuantityName;
}
