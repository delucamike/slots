using System;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Serialization;

[Token(Token = "0x2000940")]
internal class JsonSerializerProxy : JsonSerializer
{
	[Token(Token = "0x4002E5F")]
	[FieldOffset(Offset = "0x70")]
	private readonly JsonSerializerInternalReader _serializerReader;

	[Token(Token = "0x4002E60")]
	[FieldOffset(Offset = "0x78")]
	private readonly JsonSerializerInternalWriter _serializerWriter;

	[Token(Token = "0x4002E61")]
	[FieldOffset(Offset = "0x80")]
	private readonly JsonSerializer _serializer;

	[Token(Token = "0x1700076F")]
	public override IReferenceResolver ReferenceResolver
	{
		[Token(Token = "0x6003B96")]
		[Address(RVA = "0xBBA77C", Offset = "0xBBA77C", VA = "0xBBA77C", Slot = "6")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003B97")]
		[Address(RVA = "0xBBA7AC", Offset = "0xBBA7AC", VA = "0xBBA7AC", Slot = "7")]
		set
		{
		}
	}

	[Token(Token = "0x17000770")]
	public override JsonConverterCollection Converters
	{
		[Token(Token = "0x6003B98")]
		[Address(RVA = "0xBBA7E4", Offset = "0xBBA7E4", VA = "0xBBA7E4", Slot = "28")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000771")]
	public override DefaultValueHandling DefaultValueHandling
	{
		[Token(Token = "0x6003B99")]
		[Address(RVA = "0xBBA818", Offset = "0xBBA818", VA = "0xBBA818", Slot = "22")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003B9A")]
		[Address(RVA = "0xBBA84C", Offset = "0xBBA84C", VA = "0xBBA84C", Slot = "23")]
		set
		{
		}
	}

	[Token(Token = "0x17000772")]
	public override IContractResolver ContractResolver
	{
		[Token(Token = "0x6003B9B")]
		[Address(RVA = "0xBBA888", Offset = "0xBBA888", VA = "0xBBA888", Slot = "29")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003B9C")]
		[Address(RVA = "0xBBA8BC", Offset = "0xBBA8BC", VA = "0xBBA8BC", Slot = "30")]
		set
		{
		}
	}

	[Token(Token = "0x17000773")]
	public override MissingMemberHandling MissingMemberHandling
	{
		[Token(Token = "0x6003B9D")]
		[Address(RVA = "0xBBA8F8", Offset = "0xBBA8F8", VA = "0xBBA8F8", Slot = "18")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003B9E")]
		[Address(RVA = "0xBBA92C", Offset = "0xBBA92C", VA = "0xBBA92C", Slot = "19")]
		set
		{
		}
	}

	[Token(Token = "0x17000774")]
	public override NullValueHandling NullValueHandling
	{
		[Token(Token = "0x6003B9F")]
		[Address(RVA = "0xBBA968", Offset = "0xBBA968", VA = "0xBBA968", Slot = "20")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003BA0")]
		[Address(RVA = "0xBBA99C", Offset = "0xBBA99C", VA = "0xBBA99C", Slot = "21")]
		set
		{
		}
	}

	[Token(Token = "0x17000775")]
	public override ObjectCreationHandling ObjectCreationHandling
	{
		[Token(Token = "0x6003BA1")]
		[Address(RVA = "0xBBA9D8", Offset = "0xBBA9D8", VA = "0xBBA9D8", Slot = "24")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003BA2")]
		[Address(RVA = "0xBBAA0C", Offset = "0xBBAA0C", VA = "0xBBAA0C", Slot = "25")]
		set
		{
		}
	}

	[Token(Token = "0x17000776")]
	public override ReferenceLoopHandling ReferenceLoopHandling
	{
		[Token(Token = "0x6003BA3")]
		[Address(RVA = "0xBBAA48", Offset = "0xBBAA48", VA = "0xBBAA48", Slot = "16")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003BA4")]
		[Address(RVA = "0xBBAA7C", Offset = "0xBBAA7C", VA = "0xBBAA7C", Slot = "17")]
		set
		{
		}
	}

	[Token(Token = "0x17000777")]
	public override PreserveReferencesHandling PreserveReferencesHandling
	{
		[Token(Token = "0x6003BA5")]
		[Address(RVA = "0xBBAAB8", Offset = "0xBBAAB8", VA = "0xBBAAB8", Slot = "14")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003BA6")]
		[Address(RVA = "0xBBAAE8", Offset = "0xBBAAE8", VA = "0xBBAAE8", Slot = "15")]
		set
		{
		}
	}

	[Token(Token = "0x17000778")]
	public override TypeNameHandling TypeNameHandling
	{
		[Token(Token = "0x6003BA7")]
		[Address(RVA = "0xBBAB24", Offset = "0xBBAB24", VA = "0xBBAB24", Slot = "10")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003BA8")]
		[Address(RVA = "0xBBAB54", Offset = "0xBBAB54", VA = "0xBBAB54", Slot = "11")]
		set
		{
		}
	}

	[Token(Token = "0x17000779")]
	public override FormatterAssemblyStyle TypeNameAssemblyFormat
	{
		[Token(Token = "0x6003BA9")]
		[Address(RVA = "0xBBAB8C", Offset = "0xBBAB8C", VA = "0xBBAB8C", Slot = "12")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003BAA")]
		[Address(RVA = "0xBBABBC", Offset = "0xBBABBC", VA = "0xBBABBC", Slot = "13")]
		set
		{
		}
	}

	[Token(Token = "0x1700077A")]
	public override ConstructorHandling ConstructorHandling
	{
		[Token(Token = "0x6003BAB")]
		[Address(RVA = "0xBBABF4", Offset = "0xBBABF4", VA = "0xBBABF4", Slot = "26")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003BAC")]
		[Address(RVA = "0xBBAC28", Offset = "0xBBAC28", VA = "0xBBAC28", Slot = "27")]
		set
		{
		}
	}

	[Token(Token = "0x1700077B")]
	public override SerializationBinder Binder
	{
		[Token(Token = "0x6003BAD")]
		[Address(RVA = "0xBBAC64", Offset = "0xBBAC64", VA = "0xBBAC64", Slot = "8")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003BAE")]
		[Address(RVA = "0xBBAC94", Offset = "0xBBAC94", VA = "0xBBAC94", Slot = "9")]
		set
		{
		}
	}

	[Token(Token = "0x1700077C")]
	public override StreamingContext Context
	{
		[Token(Token = "0x6003BAF")]
		[Address(RVA = "0xBBACCC", Offset = "0xBBACCC", VA = "0xBBACCC", Slot = "31")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003BB0")]
		[Address(RVA = "0xBBAD00", Offset = "0xBBAD00", VA = "0xBBAD00", Slot = "32")]
		set
		{
		}
	}

	[Token(Token = "0x14000122")]
	public override event EventHandler<ErrorEventArgs> Error
	{
		[Token(Token = "0x6003B94")]
		[Address(RVA = "0xBBA70C", Offset = "0xBBA70C", VA = "0xBBA70C", Slot = "4")]
		add
		{
		}
		[Token(Token = "0x6003B95")]
		[Address(RVA = "0xBBA744", Offset = "0xBBA744", VA = "0xBBA744", Slot = "5")]
		remove
		{
		}
	}

	[Token(Token = "0x6003B92")]
	[Address(RVA = "0xBAEB98", Offset = "0xBAEB98", VA = "0xBAEB98")]
	public JsonSerializerProxy(JsonSerializerInternalReader serializerReader)
	{
	}

	[Token(Token = "0x6003B93")]
	[Address(RVA = "0xBB6410", Offset = "0xBB6410", VA = "0xBB6410")]
	public JsonSerializerProxy(JsonSerializerInternalWriter serializerWriter)
	{
	}

	[Token(Token = "0x6003BB1")]
	[Address(RVA = "0xBA70C8", Offset = "0xBA70C8", VA = "0xBA70C8")]
	internal JsonSerializerInternalBase GetInternalSerializer()
	{
		return null;
	}

	[Token(Token = "0x6003BB2")]
	[Address(RVA = "0xBBAD4C", Offset = "0xBBAD4C", VA = "0xBBAD4C", Slot = "34")]
	internal override object DeserializeInternal(JsonReader reader, Type objectType)
	{
		return null;
	}

	[Token(Token = "0x6003BB3")]
	[Address(RVA = "0xBBADB4", Offset = "0xBBADB4", VA = "0xBBADB4", Slot = "33")]
	internal override void PopulateInternal(JsonReader reader, object target)
	{
	}

	[Token(Token = "0x6003BB4")]
	[Address(RVA = "0xBBAE1C", Offset = "0xBBAE1C", VA = "0xBBAE1C", Slot = "35")]
	internal override void SerializeInternal(JsonWriter jsonWriter, object value)
	{
	}
}
