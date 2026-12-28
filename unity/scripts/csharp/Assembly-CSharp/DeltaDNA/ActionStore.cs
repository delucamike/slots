using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace DeltaDNA;

[Token(Token = "0x2000805")]
internal class ActionStore
{
	[Token(Token = "0x4002915")]
	[FieldOffset(Offset = "0x0")]
	private static object LOCK;

	[Token(Token = "0x4002916")]
	[FieldOffset(Offset = "0x10")]
	private readonly string location;

	[Token(Token = "0x4002917")]
	[FieldOffset(Offset = "0x18")]
	private byte[] salt;

	[Token(Token = "0x4002918")]
	[FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D9C8", Offset = "0x84D9C8")]
	private static Func<byte, bool> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x6002EFC")]
	[Address(RVA = "0x95D258", Offset = "0x95D258", VA = "0x95D258")]
	internal ActionStore(string location)
	{
	}

	[Token(Token = "0x6002EFD")]
	[Address(RVA = "0x95D5B8", Offset = "0x95D5B8", VA = "0x95D5B8", Slot = "4")]
	internal virtual Dictionary<string, object> Get(EventTrigger trigger)
	{
		return null;
	}

	[Token(Token = "0x6002EFE")]
	[Address(RVA = "0x95DD2C", Offset = "0x95DD2C", VA = "0x95DD2C", Slot = "5")]
	internal virtual void Put(EventTrigger trigger, Dictionary<string, object> action)
	{
	}

	[Token(Token = "0x6002EFF")]
	[Address(RVA = "0x95E118", Offset = "0x95E118", VA = "0x95E118", Slot = "6")]
	internal virtual void Remove(EventTrigger trigger)
	{
	}

	[Token(Token = "0x6002F00")]
	[Address(RVA = "0x95E280", Offset = "0x95E280", VA = "0x95E280", Slot = "7")]
	internal virtual void Clear()
	{
	}

	[Token(Token = "0x6002F01")]
	[Address(RVA = "0x95D398", Offset = "0x95D398", VA = "0x95D398")]
	private void InitialiseSalt()
	{
	}

	[Token(Token = "0x6002F02")]
	[Address(RVA = "0x95DB7C", Offset = "0x95DB7C", VA = "0x95DB7C")]
	private static byte[] GeneratedSaltedHash(byte[] text, byte[] salt)
	{
		return null;
	}

	[Token(Token = "0x6002F04")]
	[Address(RVA = "0x95E494", Offset = "0x95E494", VA = "0x95E494")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D9D8", Offset = "0x84D9D8")]
	private static bool _003CInitialiseSalt_003Em__0(byte e)
	{
		return default;
	}
}
