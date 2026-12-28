using System;
using Il2CppDummyDll;

namespace Bhvr.ResourceManager;

[Serializable]
[Token(Token = "0x2000784")]
public class AudioTable : ResourcesDatabase.OwnerTable<Audio>
{
	[Token(Token = "0x1700045D")]
	public Audio AudioUniqueOwner
	{
		[Token(Token = "0x6002AAE")]
		[Address(RVA = "0x1926154", Offset = "0x1926154", VA = "0x1926154")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6002AAC")]
	[Address(RVA = "0x19260B4", Offset = "0x19260B4", VA = "0x19260B4")]
	public AudioTable()
	{
	}

	[Token(Token = "0x6002AAD")]
	[Address(RVA = "0x1926104", Offset = "0x1926104", VA = "0x1926104", Slot = "4")]
	protected override string GetSourceFileName()
	{
		return null;
	}
}
