using Il2CppDummyDll;

[Token(Token = "0x20001F0")]
public class SerializedConfiguration : SerializedParent<SerializedConfiguration>
{
	[Token(Token = "0x4000A7F")]
	[FieldOffset(Offset = "0x28")]
	[Attribute(Name = "SerializedAsAttribute", RVA = "0x822D58", Offset = "0x822D58")]
	public string ConfigurationSave;

	[Token(Token = "0x6000AFB")]
	[Address(RVA = "0x96C7BC", Offset = "0x96C7BC", VA = "0x96C7BC")]
	public SerializedConfiguration()
	{
	}

	[Token(Token = "0x6000AFC")]
	[Address(RVA = "0x96C80C", Offset = "0x96C80C", VA = "0x96C80C", Slot = "9")]
	protected override void CreateDefault()
	{
	}

	[Token(Token = "0x6000AFD")]
	[Address(RVA = "0x96C814", Offset = "0x96C814", VA = "0x96C814", Slot = "5")]
	protected override bool PreSave()
	{
		return default;
	}

	[Token(Token = "0x6000AFE")]
	[Address(RVA = "0x96C85C", Offset = "0x96C85C", VA = "0x96C85C", Slot = "8")]
	protected override void PostLoad()
	{
	}

	[Token(Token = "0x6000AFF")]
	[Address(RVA = "0x96C894", Offset = "0x96C894", VA = "0x96C894", Slot = "10")]
	protected override void OnDeprecatedSchemaLoaded()
	{
	}

	[Token(Token = "0x6000B00")]
	[Address(RVA = "0x96C89C", Offset = "0x96C89C", VA = "0x96C89C", Slot = "4")]
	public override int GetCurrentSchemaVersion()
	{
		return default;
	}
}
