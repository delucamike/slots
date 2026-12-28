using Il2CppDummyDll;

namespace MirrorsAccount;

[Token(Token = "0x200062B")]
public class User
{
	[Token(Token = "0x40023BD")]
	[FieldOffset(Offset = "0x10")]
	public string Id;

	[Token(Token = "0x40023BE")]
	[FieldOffset(Offset = "0x18")]
	public string Name;

	[Token(Token = "0x40023BF")]
	[FieldOffset(Offset = "0x20")]
	public string Username;

	[Token(Token = "0x40023C0")]
	[FieldOffset(Offset = "0x28")]
	public string Password;

	[Token(Token = "0x40023C1")]
	[FieldOffset(Offset = "0x30")]
	public string Email;

	[Token(Token = "0x600235B")]
	[Address(RVA = "0x18B7A4C", Offset = "0x18B7A4C", VA = "0x18B7A4C")]
	public User()
	{
	}

	[Token(Token = "0x600235C")]
	[Address(RVA = "0x18B7B08", Offset = "0x18B7B08", VA = "0x18B7B08")]
	public User(string userName, string password, string email)
	{
	}

	[Token(Token = "0x600235D")]
	[Address(RVA = "0x18B7B48", Offset = "0x18B7B48", VA = "0x18B7B48")]
	public bool IsValid()
	{
		return default;
	}
}
