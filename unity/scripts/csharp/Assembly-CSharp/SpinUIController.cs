using System.Collections;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20004B2")]
public class SpinUIController : MonoBehaviour, IStartSpinHandler, IStopSpinHandler, ISpinHandler
{
	[Token(Token = "0x4001CDD")]
	[FieldOffset(Offset = "0x18")]
	public Text Credits;

	[Token(Token = "0x6001D75")]
	[Address(RVA = "0xA9799C", Offset = "0xA9799C", VA = "0xA9799C")]
	public SpinUIController()
	{
	}

	[Token(Token = "0x6001D76")]
	[Address(RVA = "0xA979A4", Offset = "0xA979A4", VA = "0xA979A4", Slot = "4")]
	public IEnumerator HandleSpinStart(SpinOutcome spinOutcome)
	{
		return null;
	}

	[Token(Token = "0x6001D77")]
	[Address(RVA = "0xA97A4C", Offset = "0xA97A4C", VA = "0xA97A4C", Slot = "6")]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x6001D78")]
	[Address(RVA = "0xA97B30", Offset = "0xA97B30", VA = "0xA97B30", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
