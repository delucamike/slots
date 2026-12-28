using System;
using System.ComponentModel;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Linq;

[Token(Token = "0x20008FB")]
public class JPropertyDescriptor : PropertyDescriptor
{
	[Token(Token = "0x4002D31")]
	[FieldOffset(Offset = "0x30")]
	private readonly Type _propertyType;

	[Token(Token = "0x170006D3")]
	public override Type ComponentType
	{
		[Token(Token = "0x6003872")]
		[Address(RVA = "0xDEC9B0", Offset = "0xDEC9B0", VA = "0xDEC9B0", Slot = "10")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170006D4")]
	public override bool IsReadOnly
	{
		[Token(Token = "0x6003873")]
		[Address(RVA = "0xDECA24", Offset = "0xDECA24", VA = "0xDECA24", Slot = "11")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170006D5")]
	public override Type PropertyType
	{
		[Token(Token = "0x6003874")]
		[Address(RVA = "0xDECA2C", Offset = "0xDECA2C", VA = "0xDECA2C", Slot = "12")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170006D6")]
	protected override int NameHashCode
	{
		[Token(Token = "0x6003875")]
		[Address(RVA = "0xDECA34", Offset = "0xDECA34", VA = "0xDECA34", Slot = "9")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x600386B")]
	[Address(RVA = "0xDE9DD0", Offset = "0xDE9DD0", VA = "0xDE9DD0")]
	public JPropertyDescriptor(string name, Type propertyType)
	{
	}

	[Token(Token = "0x600386C")]
	[Address(RVA = "0xDEC790", Offset = "0xDEC790", VA = "0xDEC790")]
	private static JObject CastInstance(object instance)
	{
		return null;
	}

	[Token(Token = "0x600386D")]
	[Address(RVA = "0xDEC850", Offset = "0xDEC850", VA = "0xDEC850", Slot = "17")]
	public override bool CanResetValue(object component)
	{
		return default;
	}

	[Token(Token = "0x600386E")]
	[Address(RVA = "0xDEC858", Offset = "0xDEC858", VA = "0xDEC858", Slot = "14")]
	public override object GetValue(object component)
	{
		return null;
	}

	[Token(Token = "0x600386F")]
	[Address(RVA = "0xDEC8A0", Offset = "0xDEC8A0", VA = "0xDEC8A0", Slot = "16")]
	public override void ResetValue(object component)
	{
	}

	[Token(Token = "0x6003870")]
	[Address(RVA = "0xDEC8A4", Offset = "0xDEC8A4", VA = "0xDEC8A4", Slot = "15")]
	public override void SetValue(object component, object value)
	{
	}

	[Token(Token = "0x6003871")]
	[Address(RVA = "0xDEC9A8", Offset = "0xDEC9A8", VA = "0xDEC9A8", Slot = "18")]
	public override bool ShouldSerializeValue(object component)
	{
		return default;
	}
}
