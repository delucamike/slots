using Hsm;
using Il2CppDummyDll;

[Token(Token = "0x2000187")]
public class FSM_ResetProfileState : StateT<GameFlowManager, FSMStateData>
{
	[Token(Token = "0x60007D3")]
	[Address(RVA = "0x18F1DB8", Offset = "0x18F1DB8", VA = "0x18F1DB8")]
	public FSM_ResetProfileState()
	{
	}

	[Token(Token = "0x60007D4")]
	[Address(RVA = "0x18F1E08", Offset = "0x18F1E08", VA = "0x18F1E08", Slot = "7")]
	public override Transition EvaluateTransitions()
	{
		return default;
	}
}
