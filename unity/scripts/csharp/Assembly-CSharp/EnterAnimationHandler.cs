using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200022A")]
public class EnterAnimationHandler : MonoBehaviour, IEnterSectionHandler, ISpinHandler
{
	[Token(Token = "0x4000C34")]
	[FieldOffset(Offset = "0x18")]
	private SchedulerEvent _animEvent;

	[Token(Token = "0x4000C35")]
	[FieldOffset(Offset = "0x20")]
	private SpinController _spinController;

	[Token(Token = "0x6000DC3")]
	[Address(RVA = "0x939D00", Offset = "0x939D00", VA = "0x939D00")]
	public EnterAnimationHandler()
	{
	}

	[Token(Token = "0x6000DC4")]
	[Address(RVA = "0x939D68", Offset = "0x939D68", VA = "0x939D68")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000DC5")]
	[Address(RVA = "0x939DC0", Offset = "0x939DC0", VA = "0x939DC0", Slot = "4")]
	public void HandleEnterSection()
	{
	}

	[Token(Token = "0x6000DC6")]
	[Address(RVA = "0x939E78", Offset = "0x939E78", VA = "0x939E78", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
