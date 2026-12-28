using System;
using Il2CppDummyDll;

namespace FullSerializer.Internal;

[Token(Token = "0x200000A")]
public class fsDateConverter : fsConverter
{
	[Token(Token = "0x4000010")]
	private const string DefaultDateTimeFormatString = "o";

	[Token(Token = "0x4000011")]
	private const string DateTimeOffsetFormatString = "o";

	[Token(Token = "0x17000003")]
	private string DateTimeFormatString
	{
		[Token(Token = "0x600001E")]
		[Address(RVA = "0xD328D8", Offset = "0xD328D8", VA = "0xD328D8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x600001D")]
	[Address(RVA = "0xD2989C", Offset = "0xD2989C", VA = "0xD2989C")]
	public fsDateConverter()
	{
	}

	[Token(Token = "0x600001F")]
	[Address(RVA = "0xD32948", Offset = "0xD32948", VA = "0xD32948", Slot = "9")]
	public override bool CanProcess(Type type)
	{
		return default;
	}

	[Token(Token = "0x6000020")]
	[Address(RVA = "0xD32A54", Offset = "0xD32A54", VA = "0xD32A54", Slot = "7")]
	public override fsResult TrySerialize(object instance, out fsData serialized, Type storageType)
	{
		return default;
	}

	[Token(Token = "0x6000021")]
	[Address(RVA = "0xD32C18", Offset = "0xD32C18", VA = "0xD32C18", Slot = "8")]
	public override fsResult TryDeserialize(fsData data, ref object instance, Type storageType)
	{
		return default;
	}
}
