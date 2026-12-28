using System;
using Hsm;
using Il2CppDummyDll;

[Token(Token = "0x2000186")]
public class FSM_ManageConnectionState : StateT<GameFlowManager, FSMStateData>
{
	[Token(Token = "0x400071D")]
	[FieldOffset(Offset = "0x38")]
	private Transition _nextState;

	[Token(Token = "0x400071E")]
	[FieldOffset(Offset = "0x50")]
	private Transition _noneState;

	[Token(Token = "0x400071F")]
	[FieldOffset(Offset = "0x68")]
	private bool _shouldReset;

	[Token(Token = "0x4000720")]
	[FieldOffset(Offset = "0x69")]
	private bool _isEmailMarketingConsentDisplayed;

	[Token(Token = "0x4000721")]
	[FieldOffset(Offset = "0x0")]
	private static bool _sForceCheckGDPR;

	[Token(Token = "0x60007CC")]
	[Address(RVA = "0x18F1280", Offset = "0x18F1280", VA = "0x18F1280")]
	public FSM_ManageConnectionState()
	{
	}

	[Token(Token = "0x60007CD")]
	[Address(RVA = "0x18F1348", Offset = "0x18F1348", VA = "0x18F1348", Slot = "7")]
	public override Transition EvaluateTransitions()
	{
		return default;
	}

	[Token(Token = "0x60007CE")]
	[Address(RVA = "0x18F1730", Offset = "0x18F1730", VA = "0x18F1730", Slot = "4")]
	public override void OnEnter()
	{
	}

	[Token(Token = "0x60007CF")]
	[Address(RVA = "0x18F1964", Offset = "0x18F1964", VA = "0x18F1964", Slot = "6")]
	public override void OnExit()
	{
	}

	[Token(Token = "0x60007D0")]
	[Address(RVA = "0x18F1B18", Offset = "0x18F1B18", VA = "0x18F1B18")]
	private void OnSubscriptionRefreshed(string id, DateTime newEndDate)
	{
	}

	[Token(Token = "0x60007D1")]
	[Address(RVA = "0x18F1BB4", Offset = "0x18F1BB4", VA = "0x18F1BB4")]
	private void HandleLoadedStateChanged()
	{
	}

	[Token(Token = "0x60007D2")]
	[Address(RVA = "0x18F1C50", Offset = "0x18F1C50", VA = "0x18F1C50")]
	private void OnConnectivityStatusChanged(ConnectivityManager.ConnectivityStatus oldStatus, ConnectivityManager.ConnectivityStatus newStatus)
	{
	}
}
