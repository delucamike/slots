using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

[Token(Token = "0x20004BF")]
public class TooltipController : MonoBehaviour
{
	[Token(Token = "0x4001D15")]
	[FieldOffset(Offset = "0x0")]
	private static TooltipController _sCurrentTooltip;

	[Token(Token = "0x4001D16")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private UnityEvent _onClose;

	[Token(Token = "0x6001DB8")]
	[Address(RVA = "0xAEA900", Offset = "0xAEA900", VA = "0xAEA900")]
	public TooltipController()
	{
	}

	[Token(Token = "0x6001DB9")]
	[Address(RVA = "0xAEA908", Offset = "0xAEA908", VA = "0xAEA908")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6001DBA")]
	[Address(RVA = "0xAEAA30", Offset = "0xAEAA30", VA = "0xAEAA30")]
	private void OnDisable()
	{
	}
}
