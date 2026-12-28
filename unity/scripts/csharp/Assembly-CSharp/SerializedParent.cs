using FullSerializer;
using Il2CppDummyDll;

[Token(Token = "0x20001DF")]
public abstract class SerializedParent
{
	[Token(Token = "0x4000A3F")]
	[FieldOffset(Offset = "0x14")]
	[Attribute(Name = "SerializedAsAttribute", RVA = "0x822BA8", Offset = "0x822BA8")]
	public int CloudVersion;

	[Token(Token = "0x4000A40")]
	[FieldOffset(Offset = "0x18")]
	[Attribute(Name = "SerializedAsAttribute", RVA = "0x822BE0", Offset = "0x822BE0")]
	public bool IsCloudDirty;

	[Token(Token = "0x4000A41")]
	[FieldOffset(Offset = "0x1C")]
	[Attribute(Name = "SerializedAsAttribute", RVA = "0x822C18", Offset = "0x822C18")]
	public int SchemaVersion;

	[Token(Token = "0x4000A42")]
	[FieldOffset(Offset = "0x20")]
	private bool _isDirty;

	[Token(Token = "0x170000F9")]
	[fsIgnore]
	[field: Token(Token = "0x4000A3E")]
	[field: FieldOffset(Offset = "0x10")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x822B6C", Offset = "0x822B6C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x822B6C", Offset = "0x822B6C")]
	public bool IsLoaded
	{
		[Token(Token = "0x6000AA0")]
		[Address(RVA = "0x972B00", Offset = "0x972B00", VA = "0x972B00")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x822C50", Offset = "0x822C50")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000AA1")]
		[Address(RVA = "0x972B08", Offset = "0x972B08", VA = "0x972B08")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x822C60", Offset = "0x822C60")]
		protected set
		{
		}
	}

	[Token(Token = "0x6000A9F")]
	[Address(RVA = "0x972AF8", Offset = "0x972AF8", VA = "0x972AF8")]
	protected SerializedParent()
	{
	}

	[Token(Token = "0x6000AA2")]
	[Address(RVA = "0x96A3C4", Offset = "0x96A3C4", VA = "0x96A3C4")]
	public void SetDirty()
	{
	}

	[Token(Token = "0x6000AA3")]
	[Address(RVA = "0x972B14", Offset = "0x972B14", VA = "0x972B14", Slot = "4")]
	public virtual int GetCurrentSchemaVersion()
	{
		return default;
	}

	[Token(Token = "0x6000AA4")]
	[Address(RVA = "0x972B1C", Offset = "0x972B1C", VA = "0x972B1C")]
	public bool PreSaveData()
	{
		return default;
	}

	[Token(Token = "0x6000AA5")]
	[Address(RVA = "0x96C854", Offset = "0x96C854", VA = "0x96C854", Slot = "5")]
	protected virtual bool PreSave()
	{
		return default;
	}

	[Token(Token = "0x6000AA6")]
	[Address(RVA = "0x972B38", Offset = "0x972B38", VA = "0x972B38")]
	public void PostSaveData()
	{
	}

	[Token(Token = "0x6000AA7")]
	[Address(RVA = "0x972B48", Offset = "0x972B48", VA = "0x972B48", Slot = "6")]
	protected virtual void PostSave()
	{
	}

	[Token(Token = "0x6000AA8")]
	[Address(RVA = "0x972B4C", Offset = "0x972B4C", VA = "0x972B4C")]
	public void PreLoadData()
	{
	}

	[Token(Token = "0x6000AA9")]
	[Address(RVA = "0x972B78", Offset = "0x972B78", VA = "0x972B78", Slot = "7")]
	protected virtual void PreLoad()
	{
	}

	[Token(Token = "0x6000AAA")]
	[Address(RVA = "0x972B7C", Offset = "0x972B7C", VA = "0x972B7C")]
	public void PostLoadData()
	{
	}

	[Token(Token = "0x6000AAB")]
	[Address(RVA = "0x972BE8", Offset = "0x972BE8", VA = "0x972BE8", Slot = "8")]
	protected virtual void PostLoad()
	{
	}

	[Token(Token = "0x6000AAC")]
	[Address(RVA = "0x972BEC", Offset = "0x972BEC", VA = "0x972BEC")]
	public void CreateDefaultData()
	{
	}

	[Token(Token = "0x6000AAD")]
	protected abstract void CreateDefault();

	[Token(Token = "0x6000AAE")]
	[Address(RVA = "0x96C090", Offset = "0x96C090", VA = "0x96C090", Slot = "10")]
	protected virtual void OnDeprecatedSchemaLoaded()
	{
	}
}
[Token(Token = "0x20001E0")]
public abstract class SerializedParent<T> : SerializedParent where T : SerializedParent<T>, new()
{
	[Token(Token = "0x170000FA")]
	public static T Instance
	{
		[Token(Token = "0x6000AB0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170000FB")]
	public static bool Exists
	{
		[Token(Token = "0x6000AB1")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6000AAF")]
	protected SerializedParent()
	{
	}

	[Token(Token = "0x6000AB2")]
	public static T Create()
	{
		return null;
	}
}
