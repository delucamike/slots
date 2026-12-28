using System;
using Il2CppDummyDll;

namespace FullSerializer;

[Token(Token = "0x2000035")]
public abstract class fsObjectProcessor
{
	[Token(Token = "0x6000112")]
	[Address(RVA = "0xD28504", Offset = "0xD28504", VA = "0xD28504")]
	protected fsObjectProcessor()
	{
	}

	[Token(Token = "0x6000113")]
	[Address(RVA = "0xD2850C", Offset = "0xD2850C", VA = "0xD2850C", Slot = "4")]
	public virtual bool CanProcess(Type type)
	{
		return default;
	}

	[Token(Token = "0x6000114")]
	[Address(RVA = "0xD28570", Offset = "0xD28570", VA = "0xD28570", Slot = "5")]
	public virtual void OnBeforeSerialize(Type storageType, object instance)
	{
	}

	[Token(Token = "0x6000115")]
	[Address(RVA = "0xD28574", Offset = "0xD28574", VA = "0xD28574", Slot = "6")]
	public virtual void OnAfterSerialize(Type storageType, object instance, ref fsData data)
	{
	}

	[Token(Token = "0x6000116")]
	[Address(RVA = "0xD28578", Offset = "0xD28578", VA = "0xD28578", Slot = "7")]
	public virtual void OnBeforeDeserialize(Type storageType, ref fsData data)
	{
	}

	[Token(Token = "0x6000117")]
	[Address(RVA = "0xD2857C", Offset = "0xD2857C", VA = "0xD2857C", Slot = "8")]
	public virtual void OnBeforeDeserializeAfterInstanceCreation(Type storageType, object instance, ref fsData data)
	{
	}

	[Token(Token = "0x6000118")]
	[Address(RVA = "0xD28580", Offset = "0xD28580", VA = "0xD28580", Slot = "9")]
	public virtual void OnAfterDeserialize(Type storageType, object instance)
	{
	}
}
