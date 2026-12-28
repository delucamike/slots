using System.Collections;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

[Token(Token = "0x2000330")]
public class UnityEventHandler : MonoBehaviour, IStartSpinHandler, IStopSpinHandler, ISpinHandler
{
	[Token(Token = "0x4001309")]
	[FieldOffset(Offset = "0x18")]
	public UnityEvent OnStartSpin;

	[Token(Token = "0x400130A")]
	[FieldOffset(Offset = "0x20")]
	public UnityEvent OnStopSpin;

	[Token(Token = "0x6001417")]
	[Address(RVA = "0x8E9760", Offset = "0x8E9760", VA = "0x8E9760")]
	public UnityEventHandler()
	{
	}

	[Token(Token = "0x6001418")]
	[Address(RVA = "0x8E9768", Offset = "0x8E9768", VA = "0x8E9768", Slot = "4")]
	public IEnumerator HandleSpinStart(SpinOutcome spinOutcome)
	{
		return null;
	}

	[Token(Token = "0x6001419")]
	[Address(RVA = "0x8E97E0", Offset = "0x8E97E0", VA = "0x8E97E0", Slot = "6")]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x600141A")]
	[Address(RVA = "0x8E9858", Offset = "0x8E9858", VA = "0x8E9858", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
