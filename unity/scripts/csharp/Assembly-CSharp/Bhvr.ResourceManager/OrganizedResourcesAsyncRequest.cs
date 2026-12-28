using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace Bhvr.ResourceManager;

[Token(Token = "0x2000769")]
public sealed class OrganizedResourcesAsyncRequest : ResourcesAsyncRequest<OrganizedResources>
{
	[Token(Token = "0x6002A1A")]
	[Address(RVA = "0x192B68C", Offset = "0x192B68C", VA = "0x192B68C")]
	public OrganizedResourcesAsyncRequest(Context context, [Optional] HashSet<string> resourceKey)
	{
	}

	[Token(Token = "0x6002A1B")]
	[Address(RVA = "0x192B6F8", Offset = "0x192B6F8", VA = "0x192B6F8", Slot = "7")]
	internal override OrganizedResources CreateResources(ResourceAccess[] resourcesAccesses)
	{
		return null;
	}
}
