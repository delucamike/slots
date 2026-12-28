using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20003CA")]
public class ColorPresetAssetList : ScriptableObject
{
	[Token(Token = "0x400168F")]
	[FieldOffset(Offset = "0x18")]
	public List<ColorPresetAsset> Colors;

	[Token(Token = "0x60017E7")]
	[Address(RVA = "0x94363C", Offset = "0x94363C", VA = "0x94363C")]
	public ColorPresetAssetList()
	{
	}
}
