using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace Bhvr;

[Token(Token = "0x20005E6")]
public class WaitForRealSeconds : CustomRoutine
{
	[Token(Token = "0x4002202")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
	private float _seconds;

	[Token(Token = "0x4002203")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	private double _endTime;

	[Token(Token = "0x17000300")]
	protected override bool MustFinish
	{
		[Token(Token = "0x600220B")]
		[Address(RVA = "0x19663D0", Offset = "0x19663D0", VA = "0x19663D0", Slot = "7")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6002209")]
	[Address(RVA = "0x196635C", Offset = "0x196635C", VA = "0x196635C")]
	public WaitForRealSeconds(float seconds, [Optional] string name)
	{
	}

	[Token(Token = "0x600220A")]
	[Address(RVA = "0x1966398", Offset = "0x1966398", VA = "0x1966398", Slot = "11")]
	protected override void OnStarted()
	{
	}
}
