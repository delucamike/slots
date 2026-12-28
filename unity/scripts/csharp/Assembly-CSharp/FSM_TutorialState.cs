using Hsm;
using Il2CppDummyDll;
using UnityEngine.Video;

[Token(Token = "0x200018C")]
public class FSM_TutorialState : StateT<GameFlowManager, FSMStateData>
{
	[Token(Token = "0x400073A")]
	[FieldOffset(Offset = "0x38")]
	private Transition _noneTransition;

	[Token(Token = "0x400073B")]
	[FieldOffset(Offset = "0x50")]
	private Transition _goToInGameTransition;

	[Token(Token = "0x400073C")]
	[FieldOffset(Offset = "0x68")]
	private VideoPlayer _videoPlayer;

	[Token(Token = "0x400073D")]
	[FieldOffset(Offset = "0x70")]
	private float _pausedTimestamp;

	[Token(Token = "0x400073E")]
	[FieldOffset(Offset = "0x74")]
	private float _idleTimestamp;

	[Token(Token = "0x6000802")]
	[Address(RVA = "0x18F6F88", Offset = "0x18F6F88", VA = "0x18F6F88")]
	public FSM_TutorialState()
	{
	}

	[Token(Token = "0x6000803")]
	[Address(RVA = "0x18F7050", Offset = "0x18F7050", VA = "0x18F7050", Slot = "4")]
	public override void OnEnter()
	{
	}

	[Token(Token = "0x6000804")]
	[Address(RVA = "0x18F7BCC", Offset = "0x18F7BCC", VA = "0x18F7BCC", Slot = "6")]
	public override void OnExit()
	{
	}

	[Token(Token = "0x6000805")]
	[Address(RVA = "0x18F7E50", Offset = "0x18F7E50", VA = "0x18F7E50", Slot = "7")]
	public override Transition EvaluateTransitions()
	{
		return default;
	}

	[Token(Token = "0x6000806")]
	[Address(RVA = "0x18F7EC0", Offset = "0x18F7EC0", VA = "0x18F7EC0")]
	private void TryFinishTutorial(bool forceFinish)
	{
	}

	[Token(Token = "0x6000807")]
	[Address(RVA = "0x18F8060", Offset = "0x18F8060", VA = "0x18F8060", Slot = "8")]
	public override void PerformStateActions(float aDeltaTime)
	{
	}

	[Token(Token = "0x6000808")]
	[Address(RVA = "0x18F8068", Offset = "0x18F8068", VA = "0x18F8068")]
	private void OnLeavingLobby(string sceneId)
	{
	}

	[Token(Token = "0x6000809")]
	[Address(RVA = "0x18F81C0", Offset = "0x18F81C0", VA = "0x18F81C0")]
	private void OnSceneTransitionCompleted()
	{
	}

	[Token(Token = "0x600080A")]
	[Address(RVA = "0x18F8504", Offset = "0x18F8504", VA = "0x18F8504")]
	private void OnApplicationPause(bool paused)
	{
	}

	[Token(Token = "0x600080B")]
	[Address(RVA = "0x18F866C", Offset = "0x18F866C", VA = "0x18F866C")]
	private void OnApplicationFocus(bool focus)
	{
	}

	[Token(Token = "0x600080C")]
	[Address(RVA = "0x18F8760", Offset = "0x18F8760", VA = "0x18F8760")]
	private bool CheckAwayTime(bool paused)
	{
		return default;
	}

	[Token(Token = "0x600080D")]
	[Address(RVA = "0x18F7A90", Offset = "0x18F7A90", VA = "0x18F7A90")]
	private bool ExpiredAppCheck()
	{
		return default;
	}
}
