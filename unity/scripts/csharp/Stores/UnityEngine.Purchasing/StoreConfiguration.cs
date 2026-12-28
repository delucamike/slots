using Il2CppDummyDll;

namespace UnityEngine.Purchasing;

[Token(Token = "0x200006F")]
internal class StoreConfiguration
{
	[Token(Token = "0x17000025")]
	[field: Token(Token = "0x4000154")]
	[field: FieldOffset(Offset = "0x10")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x811348", Offset = "0x811348")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x811348", Offset = "0x811348")]
	public AppStore androidStore
	{
		[Token(Token = "0x6000193")]
		[Address(RVA = "0x19AA578", Offset = "0x19AA578", VA = "0x19AA578")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x811384", Offset = "0x811384")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000194")]
		[Address(RVA = "0x19ABC0C", Offset = "0x19ABC0C", VA = "0x19ABC0C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x811394", Offset = "0x811394")]
		private set
		{
		}
	}

	[Token(Token = "0x6000195")]
	[Address(RVA = "0x19ABC14", Offset = "0x19ABC14", VA = "0x19ABC14")]
	public StoreConfiguration(AppStore store)
	{
	}

	[Token(Token = "0x6000196")]
	[Address(RVA = "0x19AA22C", Offset = "0x19AA22C", VA = "0x19AA22C")]
	public static StoreConfiguration Deserialize(string json)
	{
		return null;
	}
}
