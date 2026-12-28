using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters;
using Il2CppDummyDll;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json;

[Token(Token = "0x20008E4")]
public class JsonSerializer
{
	[Token(Token = "0x4002CA3")]
	[FieldOffset(Offset = "0x10")]
	private TypeNameHandling _typeNameHandling;

	[Token(Token = "0x4002CA4")]
	[FieldOffset(Offset = "0x14")]
	private FormatterAssemblyStyle _typeNameAssemblyFormat;

	[Token(Token = "0x4002CA5")]
	[FieldOffset(Offset = "0x18")]
	private PreserveReferencesHandling _preserveReferencesHandling;

	[Token(Token = "0x4002CA6")]
	[FieldOffset(Offset = "0x1C")]
	private ReferenceLoopHandling _referenceLoopHandling;

	[Token(Token = "0x4002CA7")]
	[FieldOffset(Offset = "0x20")]
	private MissingMemberHandling _missingMemberHandling;

	[Token(Token = "0x4002CA8")]
	[FieldOffset(Offset = "0x24")]
	private ObjectCreationHandling _objectCreationHandling;

	[Token(Token = "0x4002CA9")]
	[FieldOffset(Offset = "0x28")]
	private NullValueHandling _nullValueHandling;

	[Token(Token = "0x4002CAA")]
	[FieldOffset(Offset = "0x2C")]
	private DefaultValueHandling _defaultValueHandling;

	[Token(Token = "0x4002CAB")]
	[FieldOffset(Offset = "0x30")]
	private ConstructorHandling _constructorHandling;

	[Token(Token = "0x4002CAC")]
	[FieldOffset(Offset = "0x38")]
	private JsonConverterCollection _converters;

	[Token(Token = "0x4002CAD")]
	[FieldOffset(Offset = "0x40")]
	private IContractResolver _contractResolver;

	[Token(Token = "0x4002CAE")]
	[FieldOffset(Offset = "0x48")]
	private IReferenceResolver _referenceResolver;

	[Token(Token = "0x4002CAF")]
	[FieldOffset(Offset = "0x50")]
	private SerializationBinder _binder;

	[Token(Token = "0x4002CB0")]
	[FieldOffset(Offset = "0x58")]
	private StreamingContext _context;

	[Token(Token = "0x4002CB1")]
	[FieldOffset(Offset = "0x68")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8560E4", Offset = "0x8560E4")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8560E4", Offset = "0x8560E4")]
	private EventHandler<ErrorEventArgs> m_Error;

	[Token(Token = "0x17000676")]
	public virtual IReferenceResolver ReferenceResolver
	{
		[Token(Token = "0x6003672")]
		[Address(RVA = "0xE8A554", Offset = "0xE8A554", VA = "0xE8A554", Slot = "6")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003673")]
		[Address(RVA = "0xE8A5C0", Offset = "0xE8A5C0", VA = "0xE8A5C0", Slot = "7")]
		set
		{
		}
	}

	[Token(Token = "0x17000677")]
	public virtual SerializationBinder Binder
	{
		[Token(Token = "0x6003674")]
		[Address(RVA = "0xE8A660", Offset = "0xE8A660", VA = "0xE8A660", Slot = "8")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003675")]
		[Address(RVA = "0xE8A668", Offset = "0xE8A668", VA = "0xE8A668", Slot = "9")]
		set
		{
		}
	}

	[Token(Token = "0x17000678")]
	public virtual TypeNameHandling TypeNameHandling
	{
		[Token(Token = "0x6003676")]
		[Address(RVA = "0xE8A708", Offset = "0xE8A708", VA = "0xE8A708", Slot = "10")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003677")]
		[Address(RVA = "0xE8A710", Offset = "0xE8A710", VA = "0xE8A710", Slot = "11")]
		set
		{
		}
	}

	[Token(Token = "0x17000679")]
	public virtual FormatterAssemblyStyle TypeNameAssemblyFormat
	{
		[Token(Token = "0x6003678")]
		[Address(RVA = "0xE8A7A8", Offset = "0xE8A7A8", VA = "0xE8A7A8", Slot = "12")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003679")]
		[Address(RVA = "0xE8A7B0", Offset = "0xE8A7B0", VA = "0xE8A7B0", Slot = "13")]
		set
		{
		}
	}

	[Token(Token = "0x1700067A")]
	public virtual PreserveReferencesHandling PreserveReferencesHandling
	{
		[Token(Token = "0x600367A")]
		[Address(RVA = "0xE8A848", Offset = "0xE8A848", VA = "0xE8A848", Slot = "14")]
		get
		{
			return default;
		}
		[Token(Token = "0x600367B")]
		[Address(RVA = "0xE8A850", Offset = "0xE8A850", VA = "0xE8A850", Slot = "15")]
		set
		{
		}
	}

	[Token(Token = "0x1700067B")]
	public virtual ReferenceLoopHandling ReferenceLoopHandling
	{
		[Token(Token = "0x600367C")]
		[Address(RVA = "0xE8A8E8", Offset = "0xE8A8E8", VA = "0xE8A8E8", Slot = "16")]
		get
		{
			return default;
		}
		[Token(Token = "0x600367D")]
		[Address(RVA = "0xE8A8F0", Offset = "0xE8A8F0", VA = "0xE8A8F0", Slot = "17")]
		set
		{
		}
	}

	[Token(Token = "0x1700067C")]
	public virtual MissingMemberHandling MissingMemberHandling
	{
		[Token(Token = "0x600367E")]
		[Address(RVA = "0xE8A988", Offset = "0xE8A988", VA = "0xE8A988", Slot = "18")]
		get
		{
			return default;
		}
		[Token(Token = "0x600367F")]
		[Address(RVA = "0xE8A990", Offset = "0xE8A990", VA = "0xE8A990", Slot = "19")]
		set
		{
		}
	}

	[Token(Token = "0x1700067D")]
	public virtual NullValueHandling NullValueHandling
	{
		[Token(Token = "0x6003680")]
		[Address(RVA = "0xE8AA28", Offset = "0xE8AA28", VA = "0xE8AA28", Slot = "20")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003681")]
		[Address(RVA = "0xE8AA30", Offset = "0xE8AA30", VA = "0xE8AA30", Slot = "21")]
		set
		{
		}
	}

	[Token(Token = "0x1700067E")]
	public virtual DefaultValueHandling DefaultValueHandling
	{
		[Token(Token = "0x6003682")]
		[Address(RVA = "0xE8AAC8", Offset = "0xE8AAC8", VA = "0xE8AAC8", Slot = "22")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003683")]
		[Address(RVA = "0xE8AAD0", Offset = "0xE8AAD0", VA = "0xE8AAD0", Slot = "23")]
		set
		{
		}
	}

	[Token(Token = "0x1700067F")]
	public virtual ObjectCreationHandling ObjectCreationHandling
	{
		[Token(Token = "0x6003684")]
		[Address(RVA = "0xE8AB68", Offset = "0xE8AB68", VA = "0xE8AB68", Slot = "24")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003685")]
		[Address(RVA = "0xE8AB70", Offset = "0xE8AB70", VA = "0xE8AB70", Slot = "25")]
		set
		{
		}
	}

	[Token(Token = "0x17000680")]
	public virtual ConstructorHandling ConstructorHandling
	{
		[Token(Token = "0x6003686")]
		[Address(RVA = "0xE8AC08", Offset = "0xE8AC08", VA = "0xE8AC08", Slot = "26")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003687")]
		[Address(RVA = "0xE8AC10", Offset = "0xE8AC10", VA = "0xE8AC10", Slot = "27")]
		set
		{
		}
	}

	[Token(Token = "0x17000681")]
	public virtual JsonConverterCollection Converters
	{
		[Token(Token = "0x6003688")]
		[Address(RVA = "0xE8ACA8", Offset = "0xE8ACA8", VA = "0xE8ACA8", Slot = "28")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000682")]
	public virtual IContractResolver ContractResolver
	{
		[Token(Token = "0x6003689")]
		[Address(RVA = "0xE8AD10", Offset = "0xE8AD10", VA = "0xE8AD10", Slot = "29")]
		get
		{
			return null;
		}
		[Token(Token = "0x600368A")]
		[Address(RVA = "0xE8AD88", Offset = "0xE8AD88", VA = "0xE8AD88", Slot = "30")]
		set
		{
		}
	}

	[Token(Token = "0x17000683")]
	public virtual StreamingContext Context
	{
		[Token(Token = "0x600368B")]
		[Address(RVA = "0xE8AD90", Offset = "0xE8AD90", VA = "0xE8AD90", Slot = "31")]
		get
		{
			return default;
		}
		[Token(Token = "0x600368C")]
		[Address(RVA = "0xE8AD9C", Offset = "0xE8AD9C", VA = "0xE8AD9C", Slot = "32")]
		set
		{
		}
	}

	[Token(Token = "0x1400011D")]
	public virtual event EventHandler<ErrorEventArgs> Error
	{
		[Token(Token = "0x6003670")]
		[Address(RVA = "0xE8A384", Offset = "0xE8A384", VA = "0xE8A384", Slot = "4")]
		add
		{
		}
		[Token(Token = "0x6003671")]
		[Address(RVA = "0xE8A46C", Offset = "0xE8A46C", VA = "0xE8A46C", Slot = "5")]
		remove
		{
		}
	}

	[Token(Token = "0x600366F")]
	[Address(RVA = "0xE8A2C8", Offset = "0xE8A2C8", VA = "0xE8A2C8")]
	public JsonSerializer()
	{
	}

	[Token(Token = "0x600368D")]
	[Address(RVA = "0xE87C78", Offset = "0xE87C78", VA = "0xE87C78")]
	public static JsonSerializer Create(JsonSerializerSettings settings)
	{
		return null;
	}

	[Token(Token = "0x600368E")]
	[Address(RVA = "0xE8AE20", Offset = "0xE8AE20", VA = "0xE8AE20")]
	public void Populate(TextReader reader, object target)
	{
	}

	[Token(Token = "0x600368F")]
	[Address(RVA = "0xE88738", Offset = "0xE88738", VA = "0xE88738")]
	public void Populate(JsonReader reader, object target)
	{
	}

	[Token(Token = "0x6003690")]
	[Address(RVA = "0xE8AEA4", Offset = "0xE8AEA4", VA = "0xE8AEA4", Slot = "33")]
	internal virtual void PopulateInternal(JsonReader reader, object target)
	{
	}

	[Token(Token = "0x6003691")]
	[Address(RVA = "0xE8AF64", Offset = "0xE8AF64", VA = "0xE8AF64")]
	public object Deserialize(JsonReader reader)
	{
		return null;
	}

	[Token(Token = "0x6003692")]
	[Address(RVA = "0xE8AF78", Offset = "0xE8AF78", VA = "0xE8AF78")]
	public object Deserialize(TextReader reader, Type objectType)
	{
		return null;
	}

	[Token(Token = "0x6003693")]
	public T Deserialize<T>(JsonReader reader)
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6003694")]
	[Address(RVA = "0xE7B578", Offset = "0xE7B578", VA = "0xE7B578")]
	public object Deserialize(JsonReader reader, Type objectType)
	{
		return null;
	}

	[Token(Token = "0x6003695")]
	[Address(RVA = "0xE8AFFC", Offset = "0xE8AFFC", VA = "0xE8AFFC", Slot = "34")]
	internal virtual object DeserializeInternal(JsonReader reader, Type objectType)
	{
		return null;
	}

	[Token(Token = "0x6003696")]
	[Address(RVA = "0xE8B0A0", Offset = "0xE8B0A0", VA = "0xE8B0A0")]
	public void Serialize(TextWriter textWriter, object value)
	{
	}

	[Token(Token = "0x6003697")]
	[Address(RVA = "0xE7B298", Offset = "0xE7B298", VA = "0xE7B298")]
	public void Serialize(JsonWriter jsonWriter, object value)
	{
	}

	[Token(Token = "0x6003698")]
	[Address(RVA = "0xE8B124", Offset = "0xE8B124", VA = "0xE8B124", Slot = "35")]
	internal virtual void SerializeInternal(JsonWriter jsonWriter, object value)
	{
	}

	[Token(Token = "0x6003699")]
	[Address(RVA = "0xE8B1C8", Offset = "0xE8B1C8", VA = "0xE8B1C8")]
	internal JsonConverter GetMatchingConverter(Type type)
	{
		return null;
	}

	[Token(Token = "0x600369A")]
	[Address(RVA = "0xE8B1DC", Offset = "0xE8B1DC", VA = "0xE8B1DC")]
	internal static JsonConverter GetMatchingConverter(IList<JsonConverter> converters, Type objectType)
	{
		return null;
	}

	[Token(Token = "0x600369B")]
	[Address(RVA = "0xE8B370", Offset = "0xE8B370", VA = "0xE8B370")]
	internal void OnError(ErrorEventArgs e)
	{
	}
}
