using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters;
using Il2CppDummyDll;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json;

[Token(Token = "0x20008E5")]
public class JsonSerializerSettings
{
	[Token(Token = "0x4002CB2")]
	internal const ReferenceLoopHandling DefaultReferenceLoopHandling = ReferenceLoopHandling.Error;

	[Token(Token = "0x4002CB3")]
	internal const MissingMemberHandling DefaultMissingMemberHandling = MissingMemberHandling.Ignore;

	[Token(Token = "0x4002CB4")]
	internal const NullValueHandling DefaultNullValueHandling = NullValueHandling.Include;

	[Token(Token = "0x4002CB5")]
	internal const DefaultValueHandling DefaultDefaultValueHandling = DefaultValueHandling.Include;

	[Token(Token = "0x4002CB6")]
	internal const ObjectCreationHandling DefaultObjectCreationHandling = ObjectCreationHandling.Auto;

	[Token(Token = "0x4002CB7")]
	internal const PreserveReferencesHandling DefaultPreserveReferencesHandling = PreserveReferencesHandling.None;

	[Token(Token = "0x4002CB8")]
	internal const ConstructorHandling DefaultConstructorHandling = ConstructorHandling.Default;

	[Token(Token = "0x4002CB9")]
	internal const TypeNameHandling DefaultTypeNameHandling = TypeNameHandling.None;

	[Token(Token = "0x4002CBA")]
	internal const FormatterAssemblyStyle DefaultTypeNameAssemblyFormat = FormatterAssemblyStyle.Simple;

	[Token(Token = "0x4002CBB")]
	[FieldOffset(Offset = "0x0")]
	internal static readonly StreamingContext DefaultContext;

	[Token(Token = "0x17000684")]
	[field: Token(Token = "0x4002CBC")]
	[field: FieldOffset(Offset = "0x10")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856120", Offset = "0x856120")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x856120", Offset = "0x856120")]
	public ReferenceLoopHandling ReferenceLoopHandling
	{
		[Token(Token = "0x600369D")]
		[Address(RVA = "0xE8ADC4", Offset = "0xE8ADC4", VA = "0xE8ADC4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8564A4", Offset = "0x8564A4")]
		get
		{
			return default;
		}
		[Token(Token = "0x600369E")]
		[Address(RVA = "0xE8B3E8", Offset = "0xE8B3E8", VA = "0xE8B3E8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8564B4", Offset = "0x8564B4")]
		set
		{
		}
	}

	[Token(Token = "0x17000685")]
	[field: Token(Token = "0x4002CBD")]
	[field: FieldOffset(Offset = "0x14")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85615C", Offset = "0x85615C")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x85615C", Offset = "0x85615C")]
	public MissingMemberHandling MissingMemberHandling
	{
		[Token(Token = "0x600369F")]
		[Address(RVA = "0xE8ADCC", Offset = "0xE8ADCC", VA = "0xE8ADCC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8564C4", Offset = "0x8564C4")]
		get
		{
			return default;
		}
		[Token(Token = "0x60036A0")]
		[Address(RVA = "0xE8B3F0", Offset = "0xE8B3F0", VA = "0xE8B3F0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8564D4", Offset = "0x8564D4")]
		set
		{
		}
	}

	[Token(Token = "0x17000686")]
	[field: Token(Token = "0x4002CBE")]
	[field: FieldOffset(Offset = "0x18")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856198", Offset = "0x856198")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x856198", Offset = "0x856198")]
	public ObjectCreationHandling ObjectCreationHandling
	{
		[Token(Token = "0x60036A1")]
		[Address(RVA = "0xE8ADD4", Offset = "0xE8ADD4", VA = "0xE8ADD4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8564E4", Offset = "0x8564E4")]
		get
		{
			return default;
		}
		[Token(Token = "0x60036A2")]
		[Address(RVA = "0xE8B3F8", Offset = "0xE8B3F8", VA = "0xE8B3F8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8564F4", Offset = "0x8564F4")]
		set
		{
		}
	}

	[Token(Token = "0x17000687")]
	[field: Token(Token = "0x4002CBF")]
	[field: FieldOffset(Offset = "0x1C")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8561D4", Offset = "0x8561D4")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8561D4", Offset = "0x8561D4")]
	public NullValueHandling NullValueHandling
	{
		[Token(Token = "0x60036A3")]
		[Address(RVA = "0xE8ADDC", Offset = "0xE8ADDC", VA = "0xE8ADDC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856504", Offset = "0x856504")]
		get
		{
			return default;
		}
		[Token(Token = "0x60036A4")]
		[Address(RVA = "0xE8B400", Offset = "0xE8B400", VA = "0xE8B400")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856514", Offset = "0x856514")]
		set
		{
		}
	}

	[Token(Token = "0x17000688")]
	[field: Token(Token = "0x4002CC0")]
	[field: FieldOffset(Offset = "0x20")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856210", Offset = "0x856210")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x856210", Offset = "0x856210")]
	public DefaultValueHandling DefaultValueHandling
	{
		[Token(Token = "0x60036A5")]
		[Address(RVA = "0xE8ADE4", Offset = "0xE8ADE4", VA = "0xE8ADE4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856524", Offset = "0x856524")]
		get
		{
			return default;
		}
		[Token(Token = "0x60036A6")]
		[Address(RVA = "0xE8B408", Offset = "0xE8B408", VA = "0xE8B408")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856534", Offset = "0x856534")]
		set
		{
		}
	}

	[Token(Token = "0x17000689")]
	[field: Token(Token = "0x4002CC1")]
	[field: FieldOffset(Offset = "0x28")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85624C", Offset = "0x85624C")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x85624C", Offset = "0x85624C")]
	public IList<JsonConverter> Converters
	{
		[Token(Token = "0x60036A7")]
		[Address(RVA = "0xE8ADA4", Offset = "0xE8ADA4", VA = "0xE8ADA4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856544", Offset = "0x856544")]
		get
		{
			return null;
		}
		[Token(Token = "0x60036A8")]
		[Address(RVA = "0xE87C70", Offset = "0xE87C70", VA = "0xE87C70")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856554", Offset = "0x856554")]
		set
		{
		}
	}

	[Token(Token = "0x1700068A")]
	[field: Token(Token = "0x4002CC2")]
	[field: FieldOffset(Offset = "0x30")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856288", Offset = "0x856288")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x856288", Offset = "0x856288")]
	public PreserveReferencesHandling PreserveReferencesHandling
	{
		[Token(Token = "0x60036A9")]
		[Address(RVA = "0xE8ADBC", Offset = "0xE8ADBC", VA = "0xE8ADBC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856564", Offset = "0x856564")]
		get
		{
			return default;
		}
		[Token(Token = "0x60036AA")]
		[Address(RVA = "0xE8B410", Offset = "0xE8B410", VA = "0xE8B410")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856574", Offset = "0x856574")]
		set
		{
		}
	}

	[Token(Token = "0x1700068B")]
	[field: Token(Token = "0x4002CC3")]
	[field: FieldOffset(Offset = "0x34")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8562C4", Offset = "0x8562C4")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8562C4", Offset = "0x8562C4")]
	public TypeNameHandling TypeNameHandling
	{
		[Token(Token = "0x60036AB")]
		[Address(RVA = "0xE8ADAC", Offset = "0xE8ADAC", VA = "0xE8ADAC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856584", Offset = "0x856584")]
		get
		{
			return default;
		}
		[Token(Token = "0x60036AC")]
		[Address(RVA = "0xE8B418", Offset = "0xE8B418", VA = "0xE8B418")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856594", Offset = "0x856594")]
		set
		{
		}
	}

	[Token(Token = "0x1700068C")]
	[field: Token(Token = "0x4002CC4")]
	[field: FieldOffset(Offset = "0x38")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856300", Offset = "0x856300")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x856300", Offset = "0x856300")]
	public FormatterAssemblyStyle TypeNameAssemblyFormat
	{
		[Token(Token = "0x60036AD")]
		[Address(RVA = "0xE8ADB4", Offset = "0xE8ADB4", VA = "0xE8ADB4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8565A4", Offset = "0x8565A4")]
		get
		{
			return default;
		}
		[Token(Token = "0x60036AE")]
		[Address(RVA = "0xE8B420", Offset = "0xE8B420", VA = "0xE8B420")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8565B4", Offset = "0x8565B4")]
		set
		{
		}
	}

	[Token(Token = "0x1700068D")]
	[field: Token(Token = "0x4002CC5")]
	[field: FieldOffset(Offset = "0x3C")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85633C", Offset = "0x85633C")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x85633C", Offset = "0x85633C")]
	public ConstructorHandling ConstructorHandling
	{
		[Token(Token = "0x60036AF")]
		[Address(RVA = "0xE8ADEC", Offset = "0xE8ADEC", VA = "0xE8ADEC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8565C4", Offset = "0x8565C4")]
		get
		{
			return default;
		}
		[Token(Token = "0x60036B0")]
		[Address(RVA = "0xE8B430", Offset = "0xE8B430", VA = "0xE8B430")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8565D4", Offset = "0x8565D4")]
		set
		{
		}
	}

	[Token(Token = "0x1700068E")]
	[field: Token(Token = "0x4002CC6")]
	[field: FieldOffset(Offset = "0x40")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856378", Offset = "0x856378")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x856378", Offset = "0x856378")]
	public IContractResolver ContractResolver
	{
		[Token(Token = "0x60036B1")]
		[Address(RVA = "0xE8AE08", Offset = "0xE8AE08", VA = "0xE8AE08")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8565E4", Offset = "0x8565E4")]
		get
		{
			return null;
		}
		[Token(Token = "0x60036B2")]
		[Address(RVA = "0xE8B438", Offset = "0xE8B438", VA = "0xE8B438")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8565F4", Offset = "0x8565F4")]
		set
		{
		}
	}

	[Token(Token = "0x1700068F")]
	[field: Token(Token = "0x4002CC7")]
	[field: FieldOffset(Offset = "0x48")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8563B4", Offset = "0x8563B4")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8563B4", Offset = "0x8563B4")]
	public IReferenceResolver ReferenceResolver
	{
		[Token(Token = "0x60036B3")]
		[Address(RVA = "0xE8AE10", Offset = "0xE8AE10", VA = "0xE8AE10")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856604", Offset = "0x856604")]
		get
		{
			return null;
		}
		[Token(Token = "0x60036B4")]
		[Address(RVA = "0xE8B440", Offset = "0xE8B440", VA = "0xE8B440")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856614", Offset = "0x856614")]
		set
		{
		}
	}

	[Token(Token = "0x17000690")]
	[field: Token(Token = "0x4002CC8")]
	[field: FieldOffset(Offset = "0x50")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8563F0", Offset = "0x8563F0")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8563F0", Offset = "0x8563F0")]
	public SerializationBinder Binder
	{
		[Token(Token = "0x60036B5")]
		[Address(RVA = "0xE8AE18", Offset = "0xE8AE18", VA = "0xE8AE18")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856624", Offset = "0x856624")]
		get
		{
			return null;
		}
		[Token(Token = "0x60036B6")]
		[Address(RVA = "0xE8B448", Offset = "0xE8B448", VA = "0xE8B448")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856634", Offset = "0x856634")]
		set
		{
		}
	}

	[Token(Token = "0x17000691")]
	[field: Token(Token = "0x4002CC9")]
	[field: FieldOffset(Offset = "0x58")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85642C", Offset = "0x85642C")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x85642C", Offset = "0x85642C")]
	public EventHandler<ErrorEventArgs> Error
	{
		[Token(Token = "0x60036B7")]
		[Address(RVA = "0xE8AE00", Offset = "0xE8AE00", VA = "0xE8AE00")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856644", Offset = "0x856644")]
		get
		{
			return null;
		}
		[Token(Token = "0x60036B8")]
		[Address(RVA = "0xE8B450", Offset = "0xE8B450", VA = "0xE8B450")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856654", Offset = "0x856654")]
		set
		{
		}
	}

	[Token(Token = "0x17000692")]
	[field: Token(Token = "0x4002CCA")]
	[field: FieldOffset(Offset = "0x60")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856468", Offset = "0x856468")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x856468", Offset = "0x856468")]
	public StreamingContext Context
	{
		[Token(Token = "0x60036B9")]
		[Address(RVA = "0xE8ADF4", Offset = "0xE8ADF4", VA = "0xE8ADF4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856664", Offset = "0x856664")]
		get
		{
			return default;
		}
		[Token(Token = "0x60036BA")]
		[Address(RVA = "0xE8B428", Offset = "0xE8B428", VA = "0xE8B428")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856674", Offset = "0x856674")]
		set
		{
		}
	}

	[Token(Token = "0x600369C")]
	[Address(RVA = "0xE87BBC", Offset = "0xE87BBC", VA = "0xE87BBC")]
	public JsonSerializerSettings()
	{
	}
}
