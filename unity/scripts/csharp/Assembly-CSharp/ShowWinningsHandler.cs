using System.Collections;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002F6")]
public class ShowWinningsHandler : MonoBehaviour, IStopSpinHandler, ISpinHandler
{
	[Token(Token = "0x4001176")]
	[FieldOffset(Offset = "0x18")]
	private SpinController _spinController;

	[Token(Token = "0x6001243")]
	[Address(RVA = "0x1880168", Offset = "0x1880168", VA = "0x1880168")]
	public ShowWinningsHandler()
	{
	}

	[Token(Token = "0x6001244")]
	[Address(RVA = "0x1880170", Offset = "0x1880170", VA = "0x1880170")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001245")]
	[Address(RVA = "0x18801C8", Offset = "0x18801C8", VA = "0x18801C8", Slot = "4")]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x6001246")]
	[Address(RVA = "0x1880300", Offset = "0x1880300", VA = "0x1880300", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
