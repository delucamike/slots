using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace Bhvr.ResourceManager;

[Token(Token = "0x2000772")]
public class ResourceDatabaseNotification
{
	[Token(Token = "0x2000773")]
	public delegate void StartLoadingCallback(string id, string parent);

	[Token(Token = "0x2000774")]
	public delegate void EndLoadingCallback(string id);

	[Token(Token = "0x400274B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	private string _id;

	[Token(Token = "0x400274C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	private string _parent;

	[Token(Token = "0x400274D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	private StartLoadingCallback _startCallback;

	[Token(Token = "0x400274E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	private EndLoadingCallback _endCallback;

	[Token(Token = "0x6002A52")]
	[Address(RVA = "0x192B7DC", Offset = "0x192B7DC", VA = "0x192B7DC")]
	public ResourceDatabaseNotification(string id, [Optional] StartLoadingCallback startCallback, [Optional] EndLoadingCallback endCallback, [Optional] string parent)
	{
	}

	[Token(Token = "0x6002A53")]
	[Address(RVA = "0x192B828", Offset = "0x192B828", VA = "0x192B828")]
	private ResourceDatabaseNotification()
	{
	}

	[Token(Token = "0x6002A54")]
	[Address(RVA = "0x192B830", Offset = "0x192B830", VA = "0x192B830")]
	public ResourceDatabaseNotification GenerateChild(string childName)
	{
		return null;
	}

	[Token(Token = "0x6002A55")]
	[Address(RVA = "0x192B8B4", Offset = "0x192B8B4", VA = "0x192B8B4")]
	public void StartLoading([Optional] string newId, [Optional] string newParent)
	{
	}

	[Token(Token = "0x6002A56")]
	[Address(RVA = "0x192BE00", Offset = "0x192BE00", VA = "0x192BE00")]
	public void EndLoading([Optional] string newID)
	{
	}
}
