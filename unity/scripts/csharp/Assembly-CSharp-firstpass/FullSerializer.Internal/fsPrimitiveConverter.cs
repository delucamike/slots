using System;
using Il2CppDummyDll;

namespace FullSerializer.Internal;

[Token(Token = "0x2000013")]
public class fsPrimitiveConverter : fsConverter
{
	[Token(Token = "0x6000055")]
	[Address(RVA = "0xD298AC", Offset = "0xD298AC", VA = "0xD298AC")]
	public fsPrimitiveConverter()
	{
	}

	[Token(Token = "0x6000056")]
	[Address(RVA = "0xD3931C", Offset = "0xD3931C", VA = "0xD3931C", Slot = "9")]
	public override bool CanProcess(Type type)
	{
		return default;
	}

	[Token(Token = "0x6000057")]
	[Address(RVA = "0xD39428", Offset = "0xD39428", VA = "0xD39428", Slot = "5")]
	public override bool RequestCycleSupport(Type storageType)
	{
		return default;
	}

	[Token(Token = "0x6000058")]
	[Address(RVA = "0xD39430", Offset = "0xD39430", VA = "0xD39430", Slot = "6")]
	public override bool RequestInheritanceSupport(Type storageType)
	{
		return default;
	}

	[Token(Token = "0x6000059")]
	[Address(RVA = "0xD39438", Offset = "0xD39438", VA = "0xD39438")]
	private static bool UseBool(Type type)
	{
		return default;
	}

	[Token(Token = "0x600005A")]
	[Address(RVA = "0xD394BC", Offset = "0xD394BC", VA = "0xD394BC")]
	private static bool UseInt64(Type type)
	{
		return default;
	}

	[Token(Token = "0x600005B")]
	[Address(RVA = "0xD396F4", Offset = "0xD396F4", VA = "0xD396F4")]
	private static bool UseDouble(Type type)
	{
		return default;
	}

	[Token(Token = "0x600005C")]
	[Address(RVA = "0xD39800", Offset = "0xD39800", VA = "0xD39800")]
	private static bool UseString(Type type)
	{
		return default;
	}

	[Token(Token = "0x600005D")]
	[Address(RVA = "0xD398D0", Offset = "0xD398D0", VA = "0xD398D0", Slot = "7")]
	public override fsResult TrySerialize(object instance, out fsData serialized, Type storageType)
	{
		return default;
	}

	[Token(Token = "0x600005E")]
	[Address(RVA = "0xD3A204", Offset = "0xD3A204", VA = "0xD3A204", Slot = "8")]
	public override fsResult TryDeserialize(fsData storage, ref object instance, Type storageType)
	{
		return default;
	}
}
