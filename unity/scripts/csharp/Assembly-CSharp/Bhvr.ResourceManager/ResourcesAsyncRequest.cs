using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace Bhvr.ResourceManager;

[Token(Token = "0x2000767")]
public abstract class ResourcesAsyncRequest : IEnumerator
{
	[Token(Token = "0x4002723")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	private float _progression;

	[Token(Token = "0x17000432")]
	[field: Token(Token = "0x4002720")]
	[field: Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848DD0", Offset = "0x848DD0")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x848DD0", Offset = "0x848DD0")]
	public Context Context
	{
		[Token(Token = "0x6002A03")]
		[Address(RVA = "0x192C3D0", Offset = "0x192C3D0", VA = "0x192C3D0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848F74", Offset = "0x848F74")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002A04")]
		[Address(RVA = "0x192C3B8", Offset = "0x192C3B8", VA = "0x192C3B8")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848F84", Offset = "0x848F84")]
		private set
		{
		}
	}

	[Token(Token = "0x17000433")]
	[field: Token(Token = "0x4002721")]
	[field: Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848E0C", Offset = "0x848E0C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x848E0C", Offset = "0x848E0C")]
	public ResourceDatabaseNotification Callback
	{
		[Token(Token = "0x6002A05")]
		[Address(RVA = "0x192C3D8", Offset = "0x192C3D8", VA = "0x192C3D8")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848F94", Offset = "0x848F94")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002A06")]
		[Address(RVA = "0x192C3C8", Offset = "0x192C3C8", VA = "0x192C3C8")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848FA4", Offset = "0x848FA4")]
		private set
		{
		}
	}

	[Token(Token = "0x17000434")]
	[field: Token(Token = "0x4002722")]
	[field: Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848E48", Offset = "0x848E48")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x848E48", Offset = "0x848E48")]
	public HashSet<string> ResourceKeys
	{
		[Token(Token = "0x6002A07")]
		[Address(RVA = "0x192C3E0", Offset = "0x192C3E0", VA = "0x192C3E0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848FB4", Offset = "0x848FB4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002A08")]
		[Address(RVA = "0x192C3C0", Offset = "0x192C3C0", VA = "0x192C3C0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848FC4", Offset = "0x848FC4")]
		private set
		{
		}
	}

	[Token(Token = "0x17000435")]
	public float Progression
	{
		[Token(Token = "0x6002A09")]
		[Address(RVA = "0x192C3E8", Offset = "0x192C3E8", VA = "0x192C3E8")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002A0A")]
		[Address(RVA = "0x192C3F0", Offset = "0x192C3F0", VA = "0x192C3F0")]
		internal set
		{
		}
	}

	[Token(Token = "0x17000436")]
	[field: Token(Token = "0x4002724")]
	[field: Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848E84", Offset = "0x848E84")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x848E84", Offset = "0x848E84")]
	public float TotalLoadingTime
	{
		[Token(Token = "0x6002A0B")]
		[Address(RVA = "0x192C484", Offset = "0x192C484", VA = "0x192C484")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848FD4", Offset = "0x848FD4")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002A0C")]
		[Address(RVA = "0x192C48C", Offset = "0x192C48C", VA = "0x192C48C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848FE4", Offset = "0x848FE4")]
		internal set
		{
		}
	}

	[Token(Token = "0x17000437")]
	[field: Token(Token = "0x4002725")]
	[field: Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848EC0", Offset = "0x848EC0")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x848EC0", Offset = "0x848EC0")]
	public bool IsDone
	{
		[Token(Token = "0x6002A0D")]
		[Address(RVA = "0x192C494", Offset = "0x192C494", VA = "0x192C494")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848FF4", Offset = "0x848FF4")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002A0E")]
		[Address(RVA = "0x192C49C", Offset = "0x192C49C", VA = "0x192C49C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x849004", Offset = "0x849004")]
		internal set
		{
		}
	}

	[Token(Token = "0x17000438")]
	[field: Token(Token = "0x4002726")]
	[field: Il2CppDummyDll.FieldOffset(Offset = "0x31")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848EFC", Offset = "0x848EFC")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x848EFC", Offset = "0x848EFC")]
	public bool IsError
	{
		[Token(Token = "0x6002A0F")]
		[Address(RVA = "0x192C4A8", Offset = "0x192C4A8", VA = "0x192C4A8")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x849014", Offset = "0x849014")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002A10")]
		[Address(RVA = "0x192C4B0", Offset = "0x192C4B0", VA = "0x192C4B0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x849024", Offset = "0x849024")]
		internal set
		{
		}
	}

	[Token(Token = "0x17000439")]
	[field: Token(Token = "0x4002727")]
	[field: Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848F38", Offset = "0x848F38")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x848F38", Offset = "0x848F38")]
	public string Error
	{
		[Token(Token = "0x6002A11")]
		[Address(RVA = "0x192C4BC", Offset = "0x192C4BC", VA = "0x192C4BC")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x849034", Offset = "0x849034")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002A12")]
		[Address(RVA = "0x192C4C4", Offset = "0x192C4C4", VA = "0x192C4C4")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x849044", Offset = "0x849044")]
		internal set
		{
		}
	}

	[Token(Token = "0x1700043A")]
	public object Current
	{
		[Token(Token = "0x6002A13")]
		[Address(RVA = "0x192C4CC", Offset = "0x192C4CC", VA = "0x192C4CC", Slot = "4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6002A02")]
	[Address(RVA = "0x192C378", Offset = "0x192C378", VA = "0x192C378")]
	public ResourcesAsyncRequest(Context context, [Optional] HashSet<string> resourceKeys, [Optional] ResourceDatabaseNotification callback)
	{
	}

	[Token(Token = "0x6002A14")]
	[Address(RVA = "0x192C4D4", Offset = "0x192C4D4", VA = "0x192C4D4", Slot = "5")]
	public bool MoveNext()
	{
		return default;
	}

	[Token(Token = "0x6002A15")]
	[Address(RVA = "0x192C4E4", Offset = "0x192C4E4", VA = "0x192C4E4", Slot = "6")]
	public void Reset()
	{
	}
}
[Token(Token = "0x2000768")]
public abstract class ResourcesAsyncRequest<T> : ResourcesAsyncRequest where T : Resources<T>
{
	[Token(Token = "0x1700043B")]
	[field: Token(Token = "0x4002728")]
	[field: Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x849054", Offset = "0x849054")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x849054", Offset = "0x849054")]
	public T Resources
	{
		[Token(Token = "0x6002A17")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x849090", Offset = "0x849090")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002A18")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8490A0", Offset = "0x8490A0")]
		internal set
		{
		}
	}

	[Token(Token = "0x6002A16")]
	public ResourcesAsyncRequest(Context context, [Optional] HashSet<string> resourceKey, [Optional] ResourceDatabaseNotification callback)
	{
	}

	[Token(Token = "0x6002A19")]
	internal abstract T CreateResources(ResourceAccess[] resourcesAccesses);
}
