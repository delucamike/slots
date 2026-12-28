using Hsm;
using Il2CppDummyDll;

[Token(Token = "0x2000182")]
public class FSM_ForceCDNUpdateState : StateT<GameFlowManager, FSMStateData>
{
	[Token(Token = "0x60007AA")]
	[Address(RVA = "0x18EBB7C", Offset = "0x18EBB7C", VA = "0x18EBB7C")]
	public FSM_ForceCDNUpdateState()
	{
	}

	[Token(Token = "0x60007AB")]
	[Address(RVA = "0x18EBBCC", Offset = "0x18EBBCC", VA = "0x18EBBCC", Slot = "7")]
	public override Transition EvaluateTransitions()
	{
		return default;
	}
}
