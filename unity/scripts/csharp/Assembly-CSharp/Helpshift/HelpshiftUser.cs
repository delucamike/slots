using Il2CppDummyDll;

namespace Helpshift;

[Token(Token = "0x2000847")]
public class HelpshiftUser
{
	[Token(Token = "0x2000848")]
	public sealed class Builder
	{
		[Token(Token = "0x4002A50")]
		[FieldOffset(Offset = "0x10")]
		private string identifier;

		[Token(Token = "0x4002A51")]
		[FieldOffset(Offset = "0x18")]
		private string email;

		[Token(Token = "0x4002A52")]
		[FieldOffset(Offset = "0x20")]
		private string name;

		[Token(Token = "0x4002A53")]
		[FieldOffset(Offset = "0x28")]
		private string authToken;

		[Token(Token = "0x600312A")]
		[Address(RVA = "0x9B615C", Offset = "0x9B615C", VA = "0x9B615C")]
		public Builder(string identifier, string email)
		{
		}

		[Token(Token = "0x600312B")]
		[Address(RVA = "0x9B6194", Offset = "0x9B6194", VA = "0x9B6194")]
		public Builder setName(string name)
		{
			return null;
		}

		[Token(Token = "0x600312C")]
		[Address(RVA = "0x9B619C", Offset = "0x9B619C", VA = "0x9B619C")]
		public Builder setAuthToken(string authToken)
		{
			return null;
		}

		[Token(Token = "0x600312D")]
		[Address(RVA = "0x9B61A4", Offset = "0x9B61A4", VA = "0x9B61A4")]
		public HelpshiftUser build()
		{
			return null;
		}
	}

	[Token(Token = "0x4002A4C")]
	[FieldOffset(Offset = "0x10")]
	public readonly string identifier;

	[Token(Token = "0x4002A4D")]
	[FieldOffset(Offset = "0x18")]
	public readonly string email;

	[Token(Token = "0x4002A4E")]
	[FieldOffset(Offset = "0x20")]
	public readonly string name;

	[Token(Token = "0x4002A4F")]
	[FieldOffset(Offset = "0x28")]
	public readonly string authToken;

	[Token(Token = "0x6003129")]
	[Address(RVA = "0x9B75C0", Offset = "0x9B75C0", VA = "0x9B75C0")]
	private HelpshiftUser(string identifier, string email, string name, string authToken)
	{
	}
}
