using Hsm;
using Il2CppDummyDll;

[Token(Token = "0x200018B")]
public class FSM_TransitionState : StateT<GameFlowManager, FSMStateData>
{
	[Token(Token = "0x4000738")]
	[FieldOffset(Offset = "0x38")]
	private Transition _transition;

	[Token(Token = "0x4000739")]
	[FieldOffset(Offset = "0x50")]
	private Transition _none;

	[Token(Token = "0x60007FF")]
	[Address(RVA = "0x18F6A5C", Offset = "0x18F6A5C", VA = "0x18F6A5C")]
	public FSM_TransitionState()
	{
	}

	[Token(Token = "0x6000800")]
	[Address(RVA = "0x18F6AF8", Offset = "0x18F6AF8", VA = "0x18F6AF8", Slot = "5")]
	public override void OnEnter(object[] aArgs)
	{
	}

	[Token(Token = "0x6000801")]
	[Address(RVA = "0x18F6F50", Offset = "0x18F6F50", VA = "0x18F6F50", Slot = "7")]
	public override Transition EvaluateTransitions()
	{
		return default;
	}
}
