using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace FullSerializer;

[Token(Token = "0x2000029")]
public abstract class fsDirectConverter : fsBaseConverter
{
	[Token(Token = "0x17000012")]
	public abstract Type ModelType
	{
		[Token(Token = "0x60000D7")]
		get;
	}

	[Token(Token = "0x60000D6")]
	[Address(RVA = "0xD22CB8", Offset = "0xD22CB8", VA = "0xD22CB8")]
	protected fsDirectConverter()
	{
	}
}
[Token(Token = "0x200002A")]
public abstract class fsDirectConverter<TModel> : fsDirectConverter
{
	[Token(Token = "0x17000013")]
	public override Type ModelType
	{
		[Token(Token = "0x60000D9")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60000D8")]
	protected fsDirectConverter()
	{
	}

	[Token(Token = "0x60000DA")]
	public sealed override fsResult TrySerialize(object instance, out fsData serialized, Type storageType)
	{
		return default;
	}

	[Token(Token = "0x60000DB")]
	public sealed override fsResult TryDeserialize(fsData data, ref object instance, Type storageType)
	{
		return default;
	}

	[Token(Token = "0x60000DC")]
	protected abstract fsResult DoSerialize(TModel model, Dictionary<string, fsData> serialized);

	[Token(Token = "0x60000DD")]
	protected abstract fsResult DoDeserialize(Dictionary<string, fsData> data, ref TModel model);
}
