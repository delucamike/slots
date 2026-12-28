using System;
using System.Reflection;
using System.Runtime.Serialization;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Serialization;

[Token(Token = "0x2000932")]
public abstract class JsonContract
{
	[Token(Token = "0x17000742")]
	[field: Token(Token = "0x4002E1F")]
	[field: FieldOffset(Offset = "0x10")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x858F60", Offset = "0x858F60")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x858F60", Offset = "0x858F60")]
	public Type UnderlyingType
	{
		[Token(Token = "0x6003AC5")]
		[Address(RVA = "0xBA840C", Offset = "0xBA840C", VA = "0xBA840C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x859230", Offset = "0x859230")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003AC6")]
		[Address(RVA = "0xBA9390", Offset = "0xBA9390", VA = "0xBA9390")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x859240", Offset = "0x859240")]
		private set
		{
		}
	}

	[Token(Token = "0x17000743")]
	[field: Token(Token = "0x4002E20")]
	[field: FieldOffset(Offset = "0x18")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x858F9C", Offset = "0x858F9C")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x858F9C", Offset = "0x858F9C")]
	public Type CreatedType
	{
		[Token(Token = "0x6003AC7")]
		[Address(RVA = "0xBA9398", Offset = "0xBA9398", VA = "0xBA9398")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x859250", Offset = "0x859250")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003AC8")]
		[Address(RVA = "0xBA8A78", Offset = "0xBA8A78", VA = "0xBA8A78")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x859260", Offset = "0x859260")]
		set
		{
		}
	}

	[Token(Token = "0x17000744")]
	[field: Token(Token = "0x4002E21")]
	[field: FieldOffset(Offset = "0x20")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x858FD8", Offset = "0x858FD8")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x858FD8", Offset = "0x858FD8")]
	public bool? IsReference
	{
		[Token(Token = "0x6003AC9")]
		[Address(RVA = "0xBA93A0", Offset = "0xBA93A0", VA = "0xBA93A0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x859270", Offset = "0x859270")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003ACA")]
		[Address(RVA = "0xBA93A8", Offset = "0xBA93A8", VA = "0xBA93A8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x859280", Offset = "0x859280")]
		set
		{
		}
	}

	[Token(Token = "0x17000745")]
	[field: Token(Token = "0x4002E22")]
	[field: FieldOffset(Offset = "0x28")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x859014", Offset = "0x859014")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x859014", Offset = "0x859014")]
	public JsonConverter Converter
	{
		[Token(Token = "0x6003ACB")]
		[Address(RVA = "0xBA93B0", Offset = "0xBA93B0", VA = "0xBA93B0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x859290", Offset = "0x859290")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003ACC")]
		[Address(RVA = "0xBA93B8", Offset = "0xBA93B8", VA = "0xBA93B8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8592A0", Offset = "0x8592A0")]
		set
		{
		}
	}

	[Token(Token = "0x17000746")]
	[field: Token(Token = "0x4002E23")]
	[field: FieldOffset(Offset = "0x30")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x859050", Offset = "0x859050")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x859050", Offset = "0x859050")]
	internal JsonConverter InternalConverter
	{
		[Token(Token = "0x6003ACD")]
		[Address(RVA = "0xBA93C0", Offset = "0xBA93C0", VA = "0xBA93C0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8592B0", Offset = "0x8592B0")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003ACE")]
		[Address(RVA = "0xBA93C8", Offset = "0xBA93C8", VA = "0xBA93C8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8592C0", Offset = "0x8592C0")]
		set
		{
		}
	}

	[Token(Token = "0x17000747")]
	[field: Token(Token = "0x4002E24")]
	[field: FieldOffset(Offset = "0x38")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85908C", Offset = "0x85908C")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x85908C", Offset = "0x85908C")]
	public MethodInfo OnDeserialized
	{
		[Token(Token = "0x6003ACF")]
		[Address(RVA = "0xBA93D0", Offset = "0xBA93D0", VA = "0xBA93D0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8592D0", Offset = "0x8592D0")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003AD0")]
		[Address(RVA = "0xBA93D8", Offset = "0xBA93D8", VA = "0xBA93D8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8592E0", Offset = "0x8592E0")]
		set
		{
		}
	}

	[Token(Token = "0x17000748")]
	[field: Token(Token = "0x4002E25")]
	[field: FieldOffset(Offset = "0x40")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8590C8", Offset = "0x8590C8")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8590C8", Offset = "0x8590C8")]
	public MethodInfo OnDeserializing
	{
		[Token(Token = "0x6003AD1")]
		[Address(RVA = "0xBA93E0", Offset = "0xBA93E0", VA = "0xBA93E0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8592F0", Offset = "0x8592F0")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003AD2")]
		[Address(RVA = "0xBA93E8", Offset = "0xBA93E8", VA = "0xBA93E8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x859300", Offset = "0x859300")]
		set
		{
		}
	}

	[Token(Token = "0x17000749")]
	[field: Token(Token = "0x4002E26")]
	[field: FieldOffset(Offset = "0x48")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x859104", Offset = "0x859104")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x859104", Offset = "0x859104")]
	public MethodInfo OnSerialized
	{
		[Token(Token = "0x6003AD3")]
		[Address(RVA = "0xBA93F0", Offset = "0xBA93F0", VA = "0xBA93F0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x859310", Offset = "0x859310")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003AD4")]
		[Address(RVA = "0xBA93F8", Offset = "0xBA93F8", VA = "0xBA93F8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x859320", Offset = "0x859320")]
		set
		{
		}
	}

	[Token(Token = "0x1700074A")]
	[field: Token(Token = "0x4002E27")]
	[field: FieldOffset(Offset = "0x50")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x859140", Offset = "0x859140")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x859140", Offset = "0x859140")]
	public MethodInfo OnSerializing
	{
		[Token(Token = "0x6003AD5")]
		[Address(RVA = "0xBA9400", Offset = "0xBA9400", VA = "0xBA9400")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x859330", Offset = "0x859330")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003AD6")]
		[Address(RVA = "0xBA9408", Offset = "0xBA9408", VA = "0xBA9408")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x859340", Offset = "0x859340")]
		set
		{
		}
	}

	[Token(Token = "0x1700074B")]
	[field: Token(Token = "0x4002E28")]
	[field: FieldOffset(Offset = "0x58")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85917C", Offset = "0x85917C")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x85917C", Offset = "0x85917C")]
	public Func<object> DefaultCreator
	{
		[Token(Token = "0x6003AD7")]
		[Address(RVA = "0xBA9410", Offset = "0xBA9410", VA = "0xBA9410")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x859350", Offset = "0x859350")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003AD8")]
		[Address(RVA = "0xBA9418", Offset = "0xBA9418", VA = "0xBA9418")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x859360", Offset = "0x859360")]
		set
		{
		}
	}

	[Token(Token = "0x1700074C")]
	[field: Token(Token = "0x4002E29")]
	[field: FieldOffset(Offset = "0x60")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8591B8", Offset = "0x8591B8")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8591B8", Offset = "0x8591B8")]
	public bool DefaultCreatorNonPublic
	{
		[Token(Token = "0x6003AD9")]
		[Address(RVA = "0xBA9420", Offset = "0xBA9420", VA = "0xBA9420")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x859370", Offset = "0x859370")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003ADA")]
		[Address(RVA = "0xBA9428", Offset = "0xBA9428", VA = "0xBA9428")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x859380", Offset = "0x859380")]
		set
		{
		}
	}

	[Token(Token = "0x1700074D")]
	[field: Token(Token = "0x4002E2A")]
	[field: FieldOffset(Offset = "0x68")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8591F4", Offset = "0x8591F4")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8591F4", Offset = "0x8591F4")]
	public MethodInfo OnError
	{
		[Token(Token = "0x6003ADB")]
		[Address(RVA = "0xBA9434", Offset = "0xBA9434", VA = "0xBA9434")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x859390", Offset = "0x859390")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003ADC")]
		[Address(RVA = "0xBA943C", Offset = "0xBA943C", VA = "0xBA943C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8593A0", Offset = "0x8593A0")]
		set
		{
		}
	}

	[Token(Token = "0x6003AC4")]
	[Address(RVA = "0xBA80D8", Offset = "0xBA80D8", VA = "0xBA80D8")]
	internal JsonContract(Type underlyingType)
	{
	}

	[Token(Token = "0x6003ADD")]
	[Address(RVA = "0xBA9444", Offset = "0xBA9444", VA = "0xBA9444")]
	internal void InvokeOnSerializing(object o, StreamingContext context)
	{
	}

	[Token(Token = "0x6003ADE")]
	[Address(RVA = "0xBA954C", Offset = "0xBA954C", VA = "0xBA954C")]
	internal void InvokeOnSerialized(object o, StreamingContext context)
	{
	}

	[Token(Token = "0x6003ADF")]
	[Address(RVA = "0xBA9654", Offset = "0xBA9654", VA = "0xBA9654")]
	internal void InvokeOnDeserializing(object o, StreamingContext context)
	{
	}

	[Token(Token = "0x6003AE0")]
	[Address(RVA = "0xBA975C", Offset = "0xBA975C", VA = "0xBA975C")]
	internal void InvokeOnDeserialized(object o, StreamingContext context)
	{
	}

	[Token(Token = "0x6003AE1")]
	[Address(RVA = "0xBA9864", Offset = "0xBA9864", VA = "0xBA9864")]
	internal void InvokeOnError(object o, StreamingContext context, ErrorContext errorContext)
	{
	}
}
