using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace Bhvr.ResourceManager;

[Serializable]
[Token(Token = "0x200076D")]
public class ResourcesDefinition
{
	[Token(Token = "0x400273F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	[ReadOnly]
	public int Id;

	[Token(Token = "0x4002740")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	[ReadOnly]
	public string Name;

	[Token(Token = "0x4002741")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	[ReadOnly]
	public string[] Packages;

	[Token(Token = "0x6002A38")]
	[Address(RVA = "0x1958ED0", Offset = "0x1958ED0", VA = "0x1958ED0")]
	public ResourcesDefinition()
	{
	}

	[Token(Token = "0x6002A39")]
	[Address(RVA = "0x1958ED8", Offset = "0x1958ED8", VA = "0x1958ED8")]
	public OrganizedResourcesAsyncRequest LoadOrganizedResourcesAsync(Context context, [Optional] HashSet<string> resourceKey)
	{
		return null;
	}

	[Token(Token = "0x6002A3A")]
	[Address(RVA = "0x1959004", Offset = "0x1959004", VA = "0x1959004")]
	public DownloadResourcesRequest DownloadResourcesAsync()
	{
		return null;
	}

	[Token(Token = "0x6002A3B")]
	[Address(RVA = "0x1959108", Offset = "0x1959108", VA = "0x1959108")]
	public bool IsCached()
	{
		return default;
	}

	[Token(Token = "0x6002A3C")]
	[Address(RVA = "0x19595A8", Offset = "0x19595A8", VA = "0x19595A8")]
	public long GetUnCachedSize()
	{
		return default;
	}

	[Token(Token = "0x6002A3D")]
	[Address(RVA = "0x19595CC", Offset = "0x19595CC", VA = "0x19595CC")]
	public long GetUnCachedSize(out HashSet<string> unCachedAssetBundles)
	{
		return default;
	}

	[Token(Token = "0x6002A3E")]
	[Address(RVA = "0x1959A90", Offset = "0x1959A90", VA = "0x1959A90")]
	public static long GetUnCachedSize(IEnumerable<ResourcesDefinition> allDefinitions)
	{
		return default;
	}
}
