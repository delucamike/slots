using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000845")]
public class HelpshiftConfig : ScriptableObject
{
	[Token(Token = "0x4002A48")]
	[FieldOffset(Offset = "0x0")]
	private static HelpshiftConfig instance;

	[Token(Token = "0x4002A49")]
	private const string helpshiftConfigAssetName = "HelpshiftConfig";

	[Token(Token = "0x4002A4A")]
	private const string helpshiftConfigPath = "Helpshift/Resources";

	[Token(Token = "0x4002A4B")]
	public const string pluginVersion = "5.2.0";

	[Token(Token = "0x1700053B")]
	public static HelpshiftConfig Instance
	{
		[Token(Token = "0x6003126")]
		[Address(RVA = "0x9BB954", Offset = "0x9BB954", VA = "0x9BB954")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6003125")]
	[Address(RVA = "0x9BB94C", Offset = "0x9BB94C", VA = "0x9BB94C")]
	public HelpshiftConfig()
	{
	}
}
