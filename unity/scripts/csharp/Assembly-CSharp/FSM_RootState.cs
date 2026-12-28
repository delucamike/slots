using Hsm;
using Il2CppDummyDll;

[Token(Token = "0x2000188")]
public class FSM_RootState : StateT<GameFlowManager, FSMStateData>
{
	[Token(Token = "0x4000722")]
	[FieldOffset(Offset = "0x38")]
	private Transition _innerCheckUpdate;

	[Token(Token = "0x4000723")]
	[FieldOffset(Offset = "0x50")]
	private Transition _noneTransition;

	[Token(Token = "0x60007D5")]
	[Address(RVA = "0x18F1EC0", Offset = "0x18F1EC0", VA = "0x18F1EC0")]
	public FSM_RootState()
	{
	}

	[Token(Token = "0x60007D6")]
	[Address(RVA = "0x18F1F88", Offset = "0x18F1F88", VA = "0x18F1F88", Slot = "4")]
	public override void OnEnter()
	{
	}

	[Token(Token = "0x60007D7")]
	[Address(RVA = "0x18F1F90", Offset = "0x18F1F90", VA = "0x18F1F90", Slot = "6")]
	public override void OnExit()
	{
	}

	[Token(Token = "0x60007D8")]
	[Address(RVA = "0x18F1F98", Offset = "0x18F1F98", VA = "0x18F1F98", Slot = "7")]
	public override Transition EvaluateTransitions()
	{
		return default;
	}

	[Token(Token = "0x60007D9")]
	[Address(RVA = "0x18F2048", Offset = "0x18F2048", VA = "0x18F2048", Slot = "8")]
	public override void PerformStateActions(float aDeltaTime)
	{
	}
}
