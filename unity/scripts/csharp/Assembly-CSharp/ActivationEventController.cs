using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

[Token(Token = "0x2000019")]
public class ActivationEventController : MonoBehaviour
{
	[Token(Token = "0x4000076")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private UnityEvent _activationEvents;

	[Token(Token = "0x600009F")]
	[Address(RVA = "0x1976D4C", Offset = "0x1976D4C", VA = "0x1976D4C")]
	public ActivationEventController()
	{
	}

	[Token(Token = "0x60000A0")]
	[Address(RVA = "0x1976D54", Offset = "0x1976D54", VA = "0x1976D54")]
	private void OnEnable()
	{
	}
}
