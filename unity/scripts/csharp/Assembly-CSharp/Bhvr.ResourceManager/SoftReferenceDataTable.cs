using System;
using Il2CppDummyDll;

namespace Bhvr.ResourceManager;

[Serializable]
[Token(Token = "0x2000786")]
public class SoftReferenceDataTable : ResourcesDatabase.OwnerTable<SoftReferenceData>
{
	[Token(Token = "0x6002AB0")]
	[Address(RVA = "0x195C78C", Offset = "0x195C78C", VA = "0x195C78C")]
	public SoftReferenceDataTable()
	{
	}

	[Token(Token = "0x6002AB1")]
	[Address(RVA = "0x195C7DC", Offset = "0x195C7DC", VA = "0x195C7DC", Slot = "4")]
	protected override string GetSourceFileName()
	{
		return null;
	}
}
