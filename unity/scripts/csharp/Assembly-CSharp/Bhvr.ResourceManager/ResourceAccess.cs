using Il2CppDummyDll;
using UnityEngine;

namespace Bhvr.ResourceManager;

[Token(Token = "0x2000754")]
public class ResourceAccess : ScriptableObject
{
	[Token(Token = "0x40026C9")]
	[FieldOffset(Offset = "0x18")]
	[ReadOnly]
	public Object Resource;

	[Token(Token = "0x40026CA")]
	[FieldOffset(Offset = "0x20")]
	private string _resourceKey;

	[Token(Token = "0x1700040B")]
	public string ResourceKey
	{
		[Token(Token = "0x600297F")]
		[Address(RVA = "0x192B704", Offset = "0x192B704", VA = "0x192B704")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x600297E")]
	[Address(RVA = "0x192B6FC", Offset = "0x192B6FC", VA = "0x192B6FC")]
	public ResourceAccess()
	{
	}
}
