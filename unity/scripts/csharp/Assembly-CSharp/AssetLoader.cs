using System;
using Il2CppDummyDll;

[Token(Token = "0x20004ED")]
public static class AssetLoader
{
	[Token(Token = "0x6001ECC")]
	public static bool TryDeserialize<X>(string jSONstring, out X resultObject) where X : new()
	{
		return default;
	}

	[Token(Token = "0x6001ECD")]
	[Address(RVA = "0x18DAE78", Offset = "0x18DAE78", VA = "0x18DAE78")]
	public static bool TryDeserialize(string jSONstring, ref object resultObject, Type t)
	{
		return default;
	}

	[Token(Token = "0x6001ECE")]
	public static X Deserialize<X>(string jSONstring) where X : new()
	{
		//IL_0002: Expected VT, but got Obj
		return (X)null;
	}

	[Token(Token = "0x6001ECF")]
	public static string Serialize<X>(X dataType)
	{
		return null;
	}
}
