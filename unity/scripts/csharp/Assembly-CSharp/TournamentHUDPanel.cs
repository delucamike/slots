using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000474")]
public class TournamentHUDPanel : BasePanel<TournamentHUDPanel>
{
	[Token(Token = "0x2000475")]
	public enum TournamentHUDPanelState
	{
		[Token(Token = "0x4001B4D")]
		None,
		[Token(Token = "0x4001B4E")]
		EndOfCycleCooldown,
		[Token(Token = "0x4001B4F")]
		PlayerHasNotWonYet,
		[Token(Token = "0x4001B50")]
		ActiveLeaderboardParticipation
	}

	[Token(Token = "0x2000476")]
	public enum TournamentHUDDisplayState
	{
		[Token(Token = "0x4001B52")]
		None,
		[Token(Token = "0x4001B53")]
		ShowingEndOfCycleCooldown,
		[Token(Token = "0x4001B54")]
		ShowingPlayerNeedsToSpinMessage,
		[Token(Token = "0x4001B55")]
		ShowingActiveLeaderboardData,
		[Token(Token = "0x4001B56")]
		ShowingIncreaseBetMessage,
		[Token(Token = "0x4001B57")]
		ShowingConnectionIssues
	}

	[Token(Token = "0x2000D57")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83DF30", Offset = "0x83DF30")]
	private sealed class _003CToggleTopThreeCurrentPlayerPositions_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40042A3")]
		[FieldOffset(Offset = "0x10")]
		internal List<TournamentPlayerIconHandler>.Enumerator _0024locvar0;

		[Token(Token = "0x40042A4")]
		[FieldOffset(Offset = "0x28")]
		internal List<TournamentPlayerIconHandler>.Enumerator _0024locvar1;

		[Token(Token = "0x40042A5")]
		[FieldOffset(Offset = "0x40")]
		internal TournamentHUDPanel _0024this;

		[Token(Token = "0x40042A6")]
		[FieldOffset(Offset = "0x48")]
		internal object _0024current;

		[Token(Token = "0x40042A7")]
		[FieldOffset(Offset = "0x50")]
		internal bool _0024disposing;

		[Token(Token = "0x40042A8")]
		[FieldOffset(Offset = "0x54")]
		internal int _0024PC;

		[Token(Token = "0x17000CC7")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60056E2")]
			[Address(RVA = "0xAF9E38", Offset = "0xAF9E38", VA = "0xAF9E38", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CC8")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60056E3")]
			[Address(RVA = "0xAF9E40", Offset = "0xAF9E40", VA = "0xAF9E40", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60056E0")]
		[Address(RVA = "0xAF4AF8", Offset = "0xAF4AF8", VA = "0xAF4AF8")]
		[DebuggerHidden]
		public _003CToggleTopThreeCurrentPlayerPositions_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60056E1")]
		[Address(RVA = "0xAF9464", Offset = "0xAF9464", VA = "0xAF9464", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60056E4")]
		[Address(RVA = "0xAF9E48", Offset = "0xAF9E48", VA = "0xAF9E48", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60056E5")]
		[Address(RVA = "0xAF9E5C", Offset = "0xAF9E5C", VA = "0xAF9E5C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x60056E6")]
		[Address(RVA = "0xAF9EC0", Offset = "0xAF9EC0", VA = "0xAF9EC0")]
		internal bool _003C_003Em__0()
		{
			return default;
		}

		[Token(Token = "0x60056E7")]
		[Address(RVA = "0xAF9F7C", Offset = "0xAF9F7C", VA = "0xAF9F7C")]
		internal bool _003C_003Em__1()
		{
			return default;
		}
	}

	[Token(Token = "0x2000D58")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83DF90", Offset = "0x83DF90")]
	private sealed class _003CWaitForResetAndShowPanel_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40042A9")]
		[FieldOffset(Offset = "0x10")]
		internal string _003CcurrentValidLeaderboardId_003E__0;

		[Token(Token = "0x40042AA")]
		[FieldOffset(Offset = "0x18")]
		internal bool hasReceivedKrakenSuccessFromPostingScore;

		[Token(Token = "0x40042AB")]
		[FieldOffset(Offset = "0x20")]
		internal TournamentHUDPanel _0024this;

		[Token(Token = "0x40042AC")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x40042AD")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x40042AE")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000CC9")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60056EA")]
			[Address(RVA = "0xAFB2C0", Offset = "0xAFB2C0", VA = "0xAFB2C0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CCA")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60056EB")]
			[Address(RVA = "0xAFB2C8", Offset = "0xAFB2C8", VA = "0xAFB2C8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60056E8")]
		[Address(RVA = "0xAF6908", Offset = "0xAF6908", VA = "0xAF6908")]
		[DebuggerHidden]
		public _003CWaitForResetAndShowPanel_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x60056E9")]
		[Address(RVA = "0xAFAFB8", Offset = "0xAFAFB8", VA = "0xAFAFB8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60056EC")]
		[Address(RVA = "0xAFB2D0", Offset = "0xAFB2D0", VA = "0xAFB2D0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60056ED")]
		[Address(RVA = "0xAFB2E4", Offset = "0xAFB2E4", VA = "0xAFB2E4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D59")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83DFF0", Offset = "0x83DFF0")]
	private sealed class _003CExpandOrCollapseHUD_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40042AF")]
		[FieldOffset(Offset = "0x10")]
		internal string _003CtriggerName_003E__1;

		[Token(Token = "0x40042B0")]
		[FieldOffset(Offset = "0x18")]
		internal string _003CresetTriggerName_003E__1;

		[Token(Token = "0x40042B1")]
		[FieldOffset(Offset = "0x20")]
		internal TournamentHUDPanel _0024this;

		[Token(Token = "0x40042B2")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x40042B3")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x40042B4")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000CCB")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60056F0")]
			[Address(RVA = "0xAF8508", Offset = "0xAF8508", VA = "0xAF8508", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CCC")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60056F1")]
			[Address(RVA = "0xAF8510", Offset = "0xAF8510", VA = "0xAF8510", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60056EE")]
		[Address(RVA = "0xAF7174", Offset = "0xAF7174", VA = "0xAF7174")]
		[DebuggerHidden]
		public _003CExpandOrCollapseHUD_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x60056EF")]
		[Address(RVA = "0xAF8078", Offset = "0xAF8078", VA = "0xAF8078", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60056F2")]
		[Address(RVA = "0xAF8518", Offset = "0xAF8518", VA = "0xAF8518", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60056F3")]
		[Address(RVA = "0xAF852C", Offset = "0xAF852C", VA = "0xAF852C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x60056F4")]
		[Address(RVA = "0xAF8590", Offset = "0xAF8590", VA = "0xAF8590")]
		internal bool _003C_003Em__0()
		{
			return default;
		}

		[Token(Token = "0x60056F5")]
		[Address(RVA = "0xAF8638", Offset = "0xAF8638", VA = "0xAF8638")]
		internal bool _003C_003Em__1()
		{
			return default;
		}

		[Token(Token = "0x60056F6")]
		[Address(RVA = "0xAF8660", Offset = "0xAF8660", VA = "0xAF8660")]
		internal bool _003C_003Em__2()
		{
			return default;
		}
	}

	[Token(Token = "0x2000D5A")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83E050", Offset = "0x83E050")]
	private sealed class _003CShowActiveAnimation_003Ec__Iterator3 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40042B5")]
		[FieldOffset(Offset = "0x10")]
		internal TournamentHUDDisplayState displayState;

		[Token(Token = "0x40042B6")]
		[FieldOffset(Offset = "0x18")]
		internal TournamentHUDPanel _0024this;

		[Token(Token = "0x40042B7")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x40042B8")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40042B9")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000CCD")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60056F9")]
			[Address(RVA = "0xAF8A4C", Offset = "0xAF8A4C", VA = "0xAF8A4C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CCE")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60056FA")]
			[Address(RVA = "0xAF8A54", Offset = "0xAF8A54", VA = "0xAF8A54", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60056F7")]
		[Address(RVA = "0xAF7364", Offset = "0xAF7364", VA = "0xAF7364")]
		[DebuggerHidden]
		public _003CShowActiveAnimation_003Ec__Iterator3()
		{
		}

		[Token(Token = "0x60056F8")]
		[Address(RVA = "0xAF8708", Offset = "0xAF8708", VA = "0xAF8708", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60056FB")]
		[Address(RVA = "0xAF8A5C", Offset = "0xAF8A5C", VA = "0xAF8A5C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60056FC")]
		[Address(RVA = "0xAF8A70", Offset = "0xAF8A70", VA = "0xAF8A70", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x60056FD")]
		[Address(RVA = "0xAF8AD4", Offset = "0xAF8AD4", VA = "0xAF8AD4")]
		internal bool _003C_003Em__0()
		{
			return default;
		}
	}

	[Token(Token = "0x2000D5B")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83E0B0", Offset = "0x83E0B0")]
	private sealed class _003CShowNotActiveAnimation_003Ec__Iterator4 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40042BA")]
		[FieldOffset(Offset = "0x10")]
		internal TournamentHUDDisplayState displayState;

		[Token(Token = "0x40042BB")]
		[FieldOffset(Offset = "0x18")]
		internal TournamentHUDPanel _0024this;

		[Token(Token = "0x40042BC")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x40042BD")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40042BE")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000CCF")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005700")]
			[Address(RVA = "0xAF8EC0", Offset = "0xAF8EC0", VA = "0xAF8EC0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CD0")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005701")]
			[Address(RVA = "0xAF8EC8", Offset = "0xAF8EC8", VA = "0xAF8EC8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60056FE")]
		[Address(RVA = "0xAF736C", Offset = "0xAF736C", VA = "0xAF736C")]
		[DebuggerHidden]
		public _003CShowNotActiveAnimation_003Ec__Iterator4()
		{
		}

		[Token(Token = "0x60056FF")]
		[Address(RVA = "0xAF8B7C", Offset = "0xAF8B7C", VA = "0xAF8B7C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005702")]
		[Address(RVA = "0xAF8ED0", Offset = "0xAF8ED0", VA = "0xAF8ED0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005703")]
		[Address(RVA = "0xAF8EE4", Offset = "0xAF8EE4", VA = "0xAF8EE4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6005704")]
		[Address(RVA = "0xAF8F48", Offset = "0xAF8F48", VA = "0xAF8F48")]
		internal bool _003C_003Em__0()
		{
			return default;
		}
	}

	[Token(Token = "0x2000D5C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83E110", Offset = "0x83E110")]
	private sealed class _003CShowNoWiFiAnimation_003Ec__Iterator5 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40042BF")]
		[FieldOffset(Offset = "0x10")]
		internal TournamentHUDDisplayState displayState;

		[Token(Token = "0x40042C0")]
		[FieldOffset(Offset = "0x18")]
		internal TournamentHUDPanel _0024this;

		[Token(Token = "0x40042C1")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x40042C2")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40042C3")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000CD1")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005707")]
			[Address(RVA = "0xAF9334", Offset = "0xAF9334", VA = "0xAF9334", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CD2")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005708")]
			[Address(RVA = "0xAF933C", Offset = "0xAF933C", VA = "0xAF933C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005705")]
		[Address(RVA = "0xAF7374", Offset = "0xAF7374", VA = "0xAF7374")]
		[DebuggerHidden]
		public _003CShowNoWiFiAnimation_003Ec__Iterator5()
		{
		}

		[Token(Token = "0x6005706")]
		[Address(RVA = "0xAF8FF0", Offset = "0xAF8FF0", VA = "0xAF8FF0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005709")]
		[Address(RVA = "0xAF9344", Offset = "0xAF9344", VA = "0xAF9344", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600570A")]
		[Address(RVA = "0xAF9358", Offset = "0xAF9358", VA = "0xAF9358", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x600570B")]
		[Address(RVA = "0xAF93BC", Offset = "0xAF93BC", VA = "0xAF93BC")]
		internal bool _003C_003Em__0()
		{
			return default;
		}
	}

	[Token(Token = "0x2000D5D")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83E170", Offset = "0x83E170")]
	private sealed class _003CUpdatePlayerIconsWithAnimations_003Ec__Iterator6 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40042C4")]
		[FieldOffset(Offset = "0x10")]
		internal TournamentsBackendService.PostScoreToLeaderboardResponseObject response;

		[Token(Token = "0x40042C5")]
		[FieldOffset(Offset = "0x18")]
		internal bool? _003CisUserPositionGoingUp_003E__0;

		[Token(Token = "0x40042C6")]
		[FieldOffset(Offset = "0x20")]
		internal TournamentsBackendService.PlayerScoreObject _003CcurrentPlayerData_003E__0;

		[Token(Token = "0x40042C7")]
		[FieldOffset(Offset = "0x28")]
		internal TournamentPlayerIconHandler _003CpreviousTopIcon_003E__1;

		[Token(Token = "0x40042C8")]
		[FieldOffset(Offset = "0x30")]
		internal TournamentPlayerIconHandler _003CpreviousPlayerAroundIcon_003E__2;

		[Token(Token = "0x40042C9")]
		[FieldOffset(Offset = "0x38")]
		internal TournamentHUDPanel _0024this;

		[Token(Token = "0x40042CA")]
		[FieldOffset(Offset = "0x40")]
		internal object _0024current;

		[Token(Token = "0x40042CB")]
		[FieldOffset(Offset = "0x48")]
		internal bool _0024disposing;

		[Token(Token = "0x40042CC")]
		[FieldOffset(Offset = "0x4C")]
		internal int _0024PC;

		[Token(Token = "0x40042CD")]
		[FieldOffset(Offset = "0x0")]
		private static Predicate<TournamentsBackendService.PlayerScoreObject> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x17000CD3")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600570E")]
			[Address(RVA = "0xAFAC94", Offset = "0xAFAC94", VA = "0xAFAC94", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CD4")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600570F")]
			[Address(RVA = "0xAFAC9C", Offset = "0xAFAC9C", VA = "0xAFAC9C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600570C")]
		[Address(RVA = "0xAF7498", Offset = "0xAF7498", VA = "0xAF7498")]
		[DebuggerHidden]
		public _003CUpdatePlayerIconsWithAnimations_003Ec__Iterator6()
		{
		}

		[Token(Token = "0x600570D")]
		[Address(RVA = "0xAFA038", Offset = "0xAFA038", VA = "0xAFA038", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005710")]
		[Address(RVA = "0xAFACA4", Offset = "0xAFACA4", VA = "0xAFACA4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005711")]
		[Address(RVA = "0xAFACB8", Offset = "0xAFACB8", VA = "0xAFACB8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6005712")]
		[Address(RVA = "0xAFAD1C", Offset = "0xAFAD1C", VA = "0xAFAD1C")]
		private static bool _003C_003Em__0(TournamentsBackendService.PlayerScoreObject player)
		{
			return default;
		}
	}

	[Token(Token = "0x2000D5E")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83E1D0", Offset = "0x83E1D0")]
	private sealed class _003CDelayRulePopupInteraction_003Ec__Iterator7 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40042CE")]
		[FieldOffset(Offset = "0x10")]
		internal TournamentHUDPanel _0024this;

		[Token(Token = "0x40042CF")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x40042D0")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x40042D1")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000CD5")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005715")]
			[Address(RVA = "0xAF7FF0", Offset = "0xAF7FF0", VA = "0xAF7FF0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CD6")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005716")]
			[Address(RVA = "0xAF7FF8", Offset = "0xAF7FF8", VA = "0xAF7FF8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005713")]
		[Address(RVA = "0xAF7990", Offset = "0xAF7990", VA = "0xAF7990")]
		[DebuggerHidden]
		public _003CDelayRulePopupInteraction_003Ec__Iterator7()
		{
		}

		[Token(Token = "0x6005714")]
		[Address(RVA = "0xAF7F0C", Offset = "0xAF7F0C", VA = "0xAF7F0C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005717")]
		[Address(RVA = "0xAF8000", Offset = "0xAF8000", VA = "0xAF8000", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005718")]
		[Address(RVA = "0xAF8014", Offset = "0xAF8014", VA = "0xAF8014", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D5F")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83E230", Offset = "0x83E230")]
	private sealed class _003CWaitAndUpdateLeaderboardId_003Ec__Iterator8 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40042D2")]
		[FieldOffset(Offset = "0x10")]
		internal TournamentHUDPanel _0024this;

		[Token(Token = "0x40042D3")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x40042D4")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x40042D5")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000CD7")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600571B")]
			[Address(RVA = "0xAFAF30", Offset = "0xAFAF30", VA = "0xAFAF30", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CD8")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600571C")]
			[Address(RVA = "0xAFAF38", Offset = "0xAFAF38", VA = "0xAFAF38", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005719")]
		[Address(RVA = "0xAF7E18", Offset = "0xAF7E18", VA = "0xAF7E18")]
		[DebuggerHidden]
		public _003CWaitAndUpdateLeaderboardId_003Ec__Iterator8()
		{
		}

		[Token(Token = "0x600571A")]
		[Address(RVA = "0xAFADE4", Offset = "0xAFADE4", VA = "0xAFADE4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600571D")]
		[Address(RVA = "0xAFAF40", Offset = "0xAFAF40", VA = "0xAFAF40", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600571E")]
		[Address(RVA = "0xAFAF54", Offset = "0xAFAF54", VA = "0xAFAF54", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001AF6")]
	[FieldOffset(Offset = "0xC8")]
	public Action<long> OnPrizePoolChanged;

	[Token(Token = "0x4001AF7")]
	[FieldOffset(Offset = "0xD0")]
	private SimpleRoutine _tournamentHUDDisplayCoroutine;

	[Token(Token = "0x4001AF8")]
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	private GameObject _playerIconPrefab;

	[Token(Token = "0x4001AF9")]
	[FieldOffset(Offset = "0xE0")]
	[SerializeField]
	private GameObject _smallPlayerIconPrefab;

	[Token(Token = "0x4001AFA")]
	[FieldOffset(Offset = "0xE8")]
	[SerializeField]
	private Button _rulesButton;

	[Token(Token = "0x4001AFB")]
	[FieldOffset(Offset = "0xF0")]
	[SerializeField]
	private Text _winnersPotAmount;

	[Token(Token = "0x4001AFC")]
	[FieldOffset(Offset = "0xF8")]
	[SerializeField]
	private Color _originalPrizePoolColor;

	[Token(Token = "0x4001AFD")]
	[FieldOffset(Offset = "0x108")]
	[SerializeField]
	private Text _currentTournamentTimer;

	[Token(Token = "0x4001AFE")]
	[FieldOffset(Offset = "0x110")]
	[SerializeField]
	private Color _originalTimerColor;

	[Token(Token = "0x4001AFF")]
	[FieldOffset(Offset = "0x120")]
	[SerializeField]
	private Color _timerEndingSoonColor;

	[Token(Token = "0x4001B00")]
	[FieldOffset(Offset = "0x130")]
	[SerializeField]
	private string _timerEndingSoonFirstWarningAudioName;

	[Token(Token = "0x4001B01")]
	[FieldOffset(Offset = "0x138")]
	[SerializeField]
	private int _timerEndingSoonFirstWarningSecondsBeforeEnd;

	[Token(Token = "0x4001B02")]
	[FieldOffset(Offset = "0x140")]
	[SerializeField]
	private string _timerEndingSoonSecondWarningAudioName;

	[Token(Token = "0x4001B03")]
	[FieldOffset(Offset = "0x148")]
	[SerializeField]
	private int _timerEndingSoonSecondWarningSecondsBeforeEnd;

	[Token(Token = "0x4001B04")]
	[FieldOffset(Offset = "0x150")]
	[SerializeField]
	private string _timerEndingSoonThirdWarningAudioName;

	[Token(Token = "0x4001B05")]
	[FieldOffset(Offset = "0x158")]
	[SerializeField]
	private int _timerEndingSoonFlashingDuration;

	[Token(Token = "0x4001B06")]
	[FieldOffset(Offset = "0x160")]
	[SerializeField]
	private string _timerHasEndedAudioName;

	[Token(Token = "0x4001B07")]
	[FieldOffset(Offset = "0x168")]
	[SerializeField]
	private Text _numberOfPlayersInTournament;

	[Token(Token = "0x4001B08")]
	[FieldOffset(Offset = "0x170")]
	[SerializeField]
	private Text _informationalText;

	[Token(Token = "0x4001B09")]
	[FieldOffset(Offset = "0x178")]
	[SerializeField]
	private Text _smallInformationalText;

	[Token(Token = "0x4001B0A")]
	[FieldOffset(Offset = "0x180")]
	[SerializeField]
	private Text _connectionIssueText;

	[Token(Token = "0x4001B0B")]
	[FieldOffset(Offset = "0x188")]
	[SerializeField]
	private Text _smallConnectionIssueText;

	[Token(Token = "0x4001B0C")]
	[FieldOffset(Offset = "0x190")]
	[SerializeField]
	private GameObject _activeTournamentDataParentObject;

	[Token(Token = "0x4001B0D")]
	[FieldOffset(Offset = "0x198")]
	[SerializeField]
	private GameObject _informationalTextParentObject;

	[Token(Token = "0x4001B0E")]
	[FieldOffset(Offset = "0x1A0")]
	[SerializeField]
	private Transform _topPlayersUIParent;

	[Token(Token = "0x4001B0F")]
	[FieldOffset(Offset = "0x1A8")]
	[SerializeField]
	private Transform _playersAroundUIParent;

	[Token(Token = "0x4001B10")]
	[FieldOffset(Offset = "0x1B0")]
	[SerializeField]
	private GameObject _topPlayersTitle;

	[Token(Token = "0x4001B11")]
	[FieldOffset(Offset = "0x1B8")]
	[SerializeField]
	private GameObject _playersAroundTitle;

	[Token(Token = "0x4001B12")]
	[FieldOffset(Offset = "0x1C0")]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x83DC24", Offset = "0x83DC24")]
	[SerializeField]
	private List<string> _animatorLayersNotSaved;

	[Token(Token = "0x4001B13")]
	[FieldOffset(Offset = "0x1C8")]
	private List<TournamentsBackendService.PlayerScoreObject> _topPlayersScoreObjects;

	[Token(Token = "0x4001B14")]
	[FieldOffset(Offset = "0x1D0")]
	private List<TournamentsBackendService.PlayerScoreObject> _playersAroundUserScoreObjects;

	[Token(Token = "0x4001B15")]
	[FieldOffset(Offset = "0x1D8")]
	private List<TournamentPlayerIconHandler> _topPlayersUI;

	[Token(Token = "0x4001B16")]
	[FieldOffset(Offset = "0x1E0")]
	private List<TournamentPlayerIconHandler> _playersAboveUserUI;

	[Token(Token = "0x4001B17")]
	[FieldOffset(Offset = "0x1E8")]
	private BetsController _betsController;

	[Token(Token = "0x4001B18")]
	[FieldOffset(Offset = "0x1F0")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x4001B19")]
	[FieldOffset(Offset = "0x1F8")]
	private TournamentsManager _tournamentsManager;

	[Token(Token = "0x4001B1A")]
	[FieldOffset(Offset = "0x200")]
	private TournamentsBackendService _tournamentBackendService;

	[Token(Token = "0x4001B1D")]
	[FieldOffset(Offset = "0x210")]
	private long _currentScore;

	[Token(Token = "0x4001B1E")]
	[FieldOffset(Offset = "0x218")]
	private long _currentPrizePool;

	[Token(Token = "0x4001B1F")]
	[FieldOffset(Offset = "0x220")]
	private int _currentPosition;

	[Token(Token = "0x4001B20")]
	[FieldOffset(Offset = "0x224")]
	private int _previousPosition;

	[Token(Token = "0x4001B21")]
	[FieldOffset(Offset = "0x228")]
	private int _currentPlayersAroundUserIndex;

	[Token(Token = "0x4001B22")]
	[FieldOffset(Offset = "0x22C")]
	private int _previousPlayersAroundUserIndex;

	[Token(Token = "0x4001B23")]
	[FieldOffset(Offset = "0x230")]
	private int _previousTopPlayersUserIndex;

	[Token(Token = "0x4001B24")]
	[FieldOffset(Offset = "0x234")]
	private int _delayInSecondsBeforeUpdatingPrizePoolAndScores;

	[Token(Token = "0x4001B25")]
	private const string _kNumberOfPlayersLocKey = "Tournament_NbPlayers_title";

	[Token(Token = "0x4001B26")]
	private const string _kEndOfCycleDescriptionLocKey = "Tournament_End_desc";

	[Token(Token = "0x4001B27")]
	private const string _kEndOfCycleDescriptionSmall = "Tournament_End_Short_desc";

	[Token(Token = "0x4001B28")]
	private const string _kEndOfCycleFinishedPosition = "Tournament_EndPosition_desc";

	[Token(Token = "0x4001B29")]
	private const string _kStartGameInCooldownLocKey = "Tournament_Cooldown_desc";

	[Token(Token = "0x4001B2A")]
	private const string _kSimplePrizePoolAmount = "Tournament_PrizePool_Straight_value";

	[Token(Token = "0x4001B2B")]
	private const string _kTournamentInstructions = "Tournament_Instructions_desc";

	[Token(Token = "0x4001B2C")]
	private const string _kIncreaseBetLocKey = "Tournament_IncreaseBet_desc";

	[Token(Token = "0x4001B2D")]
	private const string _kNoConnectionDescriptionLocKey = "Popup_Error_NoConnection_desc";

	[Token(Token = "0x4001B2E")]
	private const string _kNoConnectionDescriptionSmall = "Popup_Error_CantReach_Short_desc";

	[Token(Token = "0x4001B2F")]
	private const string _kPrizePoolNotAvailableLocKey = "Tournament_PrizePool_Empty_value";

	[Token(Token = "0x4001B30")]
	private const int _kNumberOfTimesTimerFlashesPerSecond = 2;

	[Token(Token = "0x4001B31")]
	private const int _kInitialNumberOfPlayerScoreObjects = 3;

	[Token(Token = "0x4001B32")]
	private const string _kCollapseAnimationTriggerName = "Compact";

	[Token(Token = "0x4001B33")]
	private const string _kExpandAnimationTriggerName = "Open";

	[Token(Token = "0x4001B34")]
	private const string _kActiveAnimationTriggerName = "Active";

	[Token(Token = "0x4001B35")]
	private const string _kSmallIdleAnimationStateName = "Compact";

	[Token(Token = "0x4001B36")]
	private const string _kBaseLayerIndexName = "Base Layer";

	[Token(Token = "0x4001B37")]
	private const string _kNoWifiLayerIndexName = "NoWifi";

	[Token(Token = "0x4001B38")]
	private const string _kActiveLayerIndexName = "Active";

	[Token(Token = "0x4001B39")]
	private const string _kNotActiveLayerIndexName = "NotActive";

	[Token(Token = "0x4001B3A")]
	private const string _kStopSoundsAudioEventName = "Stop_Tournament_Timer_End_Safety";

	[Token(Token = "0x4001B3B")]
	[FieldOffset(Offset = "0x238")]
	private DateTime _currentCycleEnd;

	[Token(Token = "0x4001B3C")]
	[FieldOffset(Offset = "0x248")]
	private TimeSpan _cachedTimerDuration;

	[Token(Token = "0x4001B3D")]
	[FieldOffset(Offset = "0x250")]
	private bool _hasTimerExpired;

	[Token(Token = "0x4001B3E")]
	[FieldOffset(Offset = "0x254")]
	private float _elapsedTime;

	[Token(Token = "0x4001B3F")]
	[FieldOffset(Offset = "0x258")]
	private float _delayBetweenTimerUpdates;

	[Token(Token = "0x4001B40")]
	[FieldOffset(Offset = "0x25C")]
	private float _elapsedTimeUpdatePrizePoolScores;

	[Token(Token = "0x4001B41")]
	[FieldOffset(Offset = "0x260")]
	private bool _hasPlayedFirstWarningSound;

	[Token(Token = "0x4001B42")]
	[FieldOffset(Offset = "0x261")]
	private bool _hasPlayedSecondWarningSound;

	[Token(Token = "0x4001B43")]
	[FieldOffset(Offset = "0x262")]
	private bool _hasPlayedThirdWarningSound;

	[Token(Token = "0x4001B44")]
	[FieldOffset(Offset = "0x268")]
	private string _originalPrizePoolText;

	[Token(Token = "0x4001B47")]
	[FieldOffset(Offset = "0x279")]
	private bool _hasBeenInitialized;

	[Token(Token = "0x4001B48")]
	[FieldOffset(Offset = "0x27A")]
	private bool _shouldUpdatePrizePoolPeriodically;

	[Token(Token = "0x4001B49")]
	[FieldOffset(Offset = "0x27B")]
	private bool _shouldClearPlayerIconData;

	[Token(Token = "0x4001B4A")]
	[FieldOffset(Offset = "0x27C")]
	private bool _isShowingPreviousLeaderboardData;

	[Token(Token = "0x4001B4B")]
	[FieldOffset(Offset = "0x280")]
	private SimpleRoutine _rulesPanelInteractableRoutine;

	[Token(Token = "0x1700028A")]
	public long CurrentPrizePool
	{
		[Token(Token = "0x6001BE3")]
		[Address(RVA = "0xAF295C", Offset = "0xAF295C", VA = "0xAF295C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700028B")]
	public int CurrentPlayerPosition
	{
		[Token(Token = "0x6001BE4")]
		[Address(RVA = "0xAF2964", Offset = "0xAF2964", VA = "0xAF2964")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700028C")]
	[field: Token(Token = "0x4001AF0")]
	[field: FieldOffset(Offset = "0xA8")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83D91C", Offset = "0x83D91C")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83D91C", Offset = "0x83D91C")]
	public int CurrentNumberOfPlayers
	{
		[Token(Token = "0x6001BE5")]
		[Address(RVA = "0xAF296C", Offset = "0xAF296C", VA = "0xAF296C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83DD60", Offset = "0x83DD60")]
		get
		{
			return default;
		}
		[Token(Token = "0x6001BE6")]
		[Address(RVA = "0xAF2974", Offset = "0xAF2974", VA = "0xAF2974")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83DD70", Offset = "0x83DD70")]
		private set
		{
		}
	}

	[Token(Token = "0x1700028D")]
	[field: Token(Token = "0x4001AF1")]
	[field: FieldOffset(Offset = "0xAC")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83D958", Offset = "0x83D958")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83D958", Offset = "0x83D958")]
	public bool HasCompletedCurrentLeaderboard
	{
		[Token(Token = "0x6001BE7")]
		[Address(RVA = "0xAF297C", Offset = "0xAF297C", VA = "0xAF297C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83DD80", Offset = "0x83DD80")]
		get
		{
			return default;
		}
		[Token(Token = "0x6001BE8")]
		[Address(RVA = "0xAF2984", Offset = "0xAF2984", VA = "0xAF2984")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83DD90", Offset = "0x83DD90")]
		set
		{
		}
	}

	[Token(Token = "0x1700028E")]
	public long CurrentScore
	{
		[Token(Token = "0x6001BE9")]
		[Address(RVA = "0xAF2990", Offset = "0xAF2990", VA = "0xAF2990")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700028F")]
	[field: Token(Token = "0x4001AF2")]
	[field: FieldOffset(Offset = "0xB0")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83D994", Offset = "0x83D994")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83D994", Offset = "0x83D994")]
	public long EndingScore
	{
		[Token(Token = "0x6001BEA")]
		[Address(RVA = "0xAF2998", Offset = "0xAF2998", VA = "0xAF2998")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83DDA0", Offset = "0x83DDA0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6001BEB")]
		[Address(RVA = "0xAF29A0", Offset = "0xAF29A0", VA = "0xAF29A0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83DDB0", Offset = "0x83DDB0")]
		set
		{
		}
	}

	[Token(Token = "0x17000290")]
	[field: Token(Token = "0x4001AF3")]
	[field: FieldOffset(Offset = "0xB8")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83D9D0", Offset = "0x83D9D0")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83D9D0", Offset = "0x83D9D0")]
	public TournamentHUDPanelState CurrentState
	{
		[Token(Token = "0x6001BEC")]
		[Address(RVA = "0xAF29A8", Offset = "0xAF29A8", VA = "0xAF29A8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83DDC0", Offset = "0x83DDC0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6001BED")]
		[Address(RVA = "0xAF29B0", Offset = "0xAF29B0", VA = "0xAF29B0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83DDD0", Offset = "0x83DDD0")]
		set
		{
		}
	}

	[Token(Token = "0x17000291")]
	[field: Token(Token = "0x4001AF4")]
	[field: FieldOffset(Offset = "0xBC")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83DA0C", Offset = "0x83DA0C")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83DA0C", Offset = "0x83DA0C")]
	public TournamentHUDDisplayState CurrentDisplayState
	{
		[Token(Token = "0x6001BEE")]
		[Address(RVA = "0xAF29B8", Offset = "0xAF29B8", VA = "0xAF29B8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83DDE0", Offset = "0x83DDE0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6001BEF")]
		[Address(RVA = "0xAF29C0", Offset = "0xAF29C0", VA = "0xAF29C0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83DDF0", Offset = "0x83DDF0")]
		set
		{
		}
	}

	[Token(Token = "0x17000292")]
	[field: Token(Token = "0x4001AF5")]
	[field: FieldOffset(Offset = "0xC0")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83DA48", Offset = "0x83DA48")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83DA48", Offset = "0x83DA48")]
	public bool IsVisible
	{
		[Token(Token = "0x6001BF0")]
		[Address(RVA = "0xAF29C8", Offset = "0xAF29C8", VA = "0xAF29C8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83DE00", Offset = "0x83DE00")]
		get
		{
			return default;
		}
		[Token(Token = "0x6001BF1")]
		[Address(RVA = "0xAF29D0", Offset = "0xAF29D0", VA = "0xAF29D0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83DE10", Offset = "0x83DE10")]
		private set
		{
		}
	}

	[Token(Token = "0x17000293")]
	private bool _isShowingTopThree
	{
		[Token(Token = "0x6001BF2")]
		[Address(RVA = "0xAF29DC", Offset = "0xAF29DC", VA = "0xAF29DC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000294")]
	private TournamentsManager tournamentsManager
	{
		[Token(Token = "0x6001BF3")]
		[Address(RVA = "0xAF2A20", Offset = "0xAF2A20", VA = "0xAF2A20")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000295")]
	private TournamentsBackendService tournamentBackendService
	{
		[Token(Token = "0x6001BF4")]
		[Address(RVA = "0xAF2AE0", Offset = "0xAF2AE0", VA = "0xAF2AE0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000296")]
	[field: Token(Token = "0x4001B1B")]
	[field: FieldOffset(Offset = "0x208")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83DC70", Offset = "0x83DC70")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83DC70", Offset = "0x83DC70")]
	public bool HasNotMetBetLevelRequirements
	{
		[Token(Token = "0x6001BF5")]
		[Address(RVA = "0xAF2BA0", Offset = "0xAF2BA0", VA = "0xAF2BA0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83DE20", Offset = "0x83DE20")]
		get
		{
			return default;
		}
		[Token(Token = "0x6001BF6")]
		[Address(RVA = "0xAF2BA8", Offset = "0xAF2BA8", VA = "0xAF2BA8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83DE30", Offset = "0x83DE30")]
		private set
		{
		}
	}

	[Token(Token = "0x17000297")]
	[field: Token(Token = "0x4001B1C")]
	[field: FieldOffset(Offset = "0x209")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83DCAC", Offset = "0x83DCAC")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83DCAC", Offset = "0x83DCAC")]
	public bool HasConnectionIssues
	{
		[Token(Token = "0x6001BF7")]
		[Address(RVA = "0xAF2BB4", Offset = "0xAF2BB4", VA = "0xAF2BB4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83DE40", Offset = "0x83DE40")]
		get
		{
			return default;
		}
		[Token(Token = "0x6001BF8")]
		[Address(RVA = "0xAF2BBC", Offset = "0xAF2BBC", VA = "0xAF2BBC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83DE50", Offset = "0x83DE50")]
		private set
		{
		}
	}

	[Token(Token = "0x17000298")]
	[field: Token(Token = "0x4001B45")]
	[field: FieldOffset(Offset = "0x270")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83DCE8", Offset = "0x83DCE8")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83DCE8", Offset = "0x83DCE8")]
	public Animator TournamentHUDAnimator
	{
		[Token(Token = "0x6001BF9")]
		[Address(RVA = "0xAF2BC8", Offset = "0xAF2BC8", VA = "0xAF2BC8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83DE60", Offset = "0x83DE60")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001BFA")]
		[Address(RVA = "0xAF2BD0", Offset = "0xAF2BD0", VA = "0xAF2BD0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83DE70", Offset = "0x83DE70")]
		private set
		{
		}
	}

	[Token(Token = "0x17000299")]
	[field: Token(Token = "0x4001B46")]
	[field: FieldOffset(Offset = "0x278")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83DD24", Offset = "0x83DD24")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83DD24", Offset = "0x83DD24")]
	public bool IsHUDCollapsed
	{
		[Token(Token = "0x6001BFB")]
		[Address(RVA = "0xAF2BD8", Offset = "0xAF2BD8", VA = "0xAF2BD8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83DE80", Offset = "0x83DE80")]
		get
		{
			return default;
		}
		[Token(Token = "0x6001BFC")]
		[Address(RVA = "0xAF2BE0", Offset = "0xAF2BE0", VA = "0xAF2BE0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83DE90", Offset = "0x83DE90")]
		private set
		{
		}
	}

	[Token(Token = "0x6001BE2")]
	[Address(RVA = "0xAF27F8", Offset = "0xAF27F8", VA = "0xAF27F8")]
	public TournamentHUDPanel()
	{
	}

	[Token(Token = "0x6001BFD")]
	[Address(RVA = "0xAF2BEC", Offset = "0xAF2BEC", VA = "0xAF2BEC", Slot = "9")]
	protected override void RegisterKeyboardMapping()
	{
	}

	[Token(Token = "0x6001BFE")]
	[Address(RVA = "0xAF2BF0", Offset = "0xAF2BF0", VA = "0xAF2BF0", Slot = "4")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6001BFF")]
	[Address(RVA = "0xAF2C18", Offset = "0xAF2C18", VA = "0xAF2C18", Slot = "8")]
	protected override void Start()
	{
	}

	[Token(Token = "0x6001C00")]
	[Address(RVA = "0xAF3260", Offset = "0xAF3260", VA = "0xAF3260", Slot = "10")]
	protected override void OnActivate()
	{
	}

	[Token(Token = "0x6001C01")]
	[Address(RVA = "0xAF39B8", Offset = "0xAF39B8", VA = "0xAF39B8", Slot = "11")]
	protected override void OnDeactivate()
	{
	}

	[Token(Token = "0x6001C02")]
	[Address(RVA = "0xAF3E40", Offset = "0xAF3E40", VA = "0xAF3E40")]
	private void OnApplicationPause(bool pause)
	{
	}

	[Token(Token = "0x6001C03")]
	[Address(RVA = "0xAF3F54", Offset = "0xAF3F54", VA = "0xAF3F54", Slot = "5")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x6001C04")]
	[Address(RVA = "0xAF2F60", Offset = "0xAF2F60", VA = "0xAF2F60")]
	private void CheckAndInitializeUI()
	{
	}

	[Token(Token = "0x6001C05")]
	[Address(RVA = "0xAF4174", Offset = "0xAF4174", VA = "0xAF4174")]
	private void Update()
	{
	}

	[Token(Token = "0x6001C06")]
	[Address(RVA = "0xAF4964", Offset = "0xAF4964", VA = "0xAF4964")]
	public void OnRulesButtonClicked()
	{
	}

	[Token(Token = "0x6001C07")]
	[Address(RVA = "0xAF4A0C", Offset = "0xAF4A0C", VA = "0xAF4A0C")]
	public void OnTopOrCurrentPlayerToggleClicked()
	{
	}

	[Token(Token = "0x6001C08")]
	[Address(RVA = "0xAF4A8C", Offset = "0xAF4A8C", VA = "0xAF4A8C")]
	[DebuggerHidden]
	private IEnumerator ToggleTopThreeCurrentPlayerPositions()
	{
		return null;
	}

	[Token(Token = "0x6001C09")]
	[Address(RVA = "0xAF4B00", Offset = "0xAF4B00", VA = "0xAF4B00")]
	public void OnToggleCloseOpenButtonClicked()
	{
	}

	[Token(Token = "0x6001C0A")]
	[Address(RVA = "0xAF36A4", Offset = "0xAF36A4", VA = "0xAF36A4")]
	public void CheckCollapsedState()
	{
	}

	[Token(Token = "0x6001C0B")]
	[Address(RVA = "0xAF4C58", Offset = "0xAF4C58", VA = "0xAF4C58")]
	public void ShowTournamentInstructions()
	{
	}

	[Token(Token = "0x6001C0C")]
	[Address(RVA = "0xAF5880", Offset = "0xAF5880", VA = "0xAF5880")]
	public void ShowTournamentData()
	{
	}

	[Token(Token = "0x6001C0D")]
	[Address(RVA = "0xAF5D88", Offset = "0xAF5D88", VA = "0xAF5D88")]
	public void ShowEndOfCycleAndCooldownData()
	{
	}

	[Token(Token = "0x6001C0E")]
	[Address(RVA = "0xAF60C0", Offset = "0xAF60C0", VA = "0xAF60C0")]
	public void ShowPlayerPositionDuringCooldown(int position)
	{
	}

	[Token(Token = "0x6001C0F")]
	[Address(RVA = "0xAF647C", Offset = "0xAF647C", VA = "0xAF647C")]
	public void ShowBetLevelIsTooLow()
	{
	}

	[Token(Token = "0x6001C10")]
	[Address(RVA = "0xAF6634", Offset = "0xAF6634", VA = "0xAF6634")]
	public void ShowBetLevelRequirementHasBeenMet()
	{
	}

	[Token(Token = "0x6001C11")]
	[Address(RVA = "0xAF54BC", Offset = "0xAF54BC", VA = "0xAF54BC")]
	public void ShowConnectionIssuesMessage()
	{
	}

	[Token(Token = "0x6001C12")]
	[Address(RVA = "0xAF6324", Offset = "0xAF6324", VA = "0xAF6324")]
	public void RemoveConnectionIssuesMessage(bool hasReceivedKrakenSuccessFromPostingScore = false)
	{
	}

	[Token(Token = "0x6001C13")]
	[Address(RVA = "0xAF6874", Offset = "0xAF6874", VA = "0xAF6874")]
	[DebuggerHidden]
	private IEnumerator WaitForResetAndShowPanel(bool hasReceivedKrakenSuccessFromPostingScore)
	{
		return null;
	}

	[Token(Token = "0x6001C14")]
	[Address(RVA = "0xAF4F68", Offset = "0xAF4F68", VA = "0xAF4F68")]
	private void ClearPlayerIconData()
	{
	}

	[Token(Token = "0x6001C15")]
	[Address(RVA = "0xAF6BB4", Offset = "0xAF6BB4", VA = "0xAF6BB4")]
	private void CollapsePlayerIcons()
	{
	}

	[Token(Token = "0x6001C16")]
	[Address(RVA = "0xAF6E94", Offset = "0xAF6E94", VA = "0xAF6E94")]
	private void ExpandPlayerIcons()
	{
	}

	[Token(Token = "0x6001C17")]
	[Address(RVA = "0xAF4B80", Offset = "0xAF4B80", VA = "0xAF4B80")]
	[DebuggerHidden]
	private IEnumerator ExpandOrCollapseHUD()
	{
		return null;
	}

	[Token(Token = "0x6001C18")]
	[Address(RVA = "0xAF717C", Offset = "0xAF717C", VA = "0xAF717C")]
	private bool CheckAllIconsHaveFinishedTheirAnims()
	{
		return default;
	}

	[Token(Token = "0x6001C19")]
	[Address(RVA = "0xAF5CFC", Offset = "0xAF5CFC", VA = "0xAF5CFC")]
	[DebuggerHidden]
	private IEnumerator ShowActiveAnimation(TournamentHUDDisplayState displayState)
	{
		return null;
	}

	[Token(Token = "0x6001C1A")]
	[Address(RVA = "0xAF5280", Offset = "0xAF5280", VA = "0xAF5280")]
	[DebuggerHidden]
	private IEnumerator ShowNotActiveAnimation(TournamentHUDDisplayState displayState)
	{
		return null;
	}

	[Token(Token = "0x6001C1B")]
	[Address(RVA = "0xAF67E8", Offset = "0xAF67E8", VA = "0xAF67E8")]
	[DebuggerHidden]
	private IEnumerator ShowNoWiFiAnimation(TournamentHUDDisplayState displayState)
	{
		return null;
	}

	[Token(Token = "0x6001C1C")]
	[Address(RVA = "0xAF737C", Offset = "0xAF737C", VA = "0xAF737C")]
	private void UpdatePlayers(TournamentsBackendService.PostScoreToLeaderboardResponseObject response)
	{
	}

	[Token(Token = "0x6001C1D")]
	[Address(RVA = "0xAF740C", Offset = "0xAF740C", VA = "0xAF740C")]
	[DebuggerHidden]
	private IEnumerator UpdatePlayerIconsWithAnimations(TournamentsBackendService.PostScoreToLeaderboardResponseObject response)
	{
		return null;
	}

	[Token(Token = "0x6001C1E")]
	[Address(RVA = "0xAF74A0", Offset = "0xAF74A0", VA = "0xAF74A0")]
	private void UpdateUIWithKrakenResponse(TournamentsBackendService.PostScoreToLeaderboardResponseObject response)
	{
	}

	[Token(Token = "0x6001C1F")]
	[Address(RVA = "0xAF76D8", Offset = "0xAF76D8", VA = "0xAF76D8")]
	private void ShowTournamentDataIfApplicable()
	{
	}

	[Token(Token = "0x6001C20")]
	[Address(RVA = "0xAF7840", Offset = "0xAF7840", VA = "0xAF7840")]
	private void OnBetChanged(long betAmount, BetDataPositioning position)
	{
	}

	[Token(Token = "0x6001C21")]
	[Address(RVA = "0xAF7844", Offset = "0xAF7844", VA = "0xAF7844")]
	private void OnBetAvailable(BetDataPositioning position)
	{
	}

	[Token(Token = "0x6001C22")]
	[Address(RVA = "0xAF7848", Offset = "0xAF7848", VA = "0xAF7848")]
	private void OnSpinStartedDisableRulesButton()
	{
	}

	[Token(Token = "0x6001C23")]
	[Address(RVA = "0xAF788C", Offset = "0xAF788C", VA = "0xAF788C")]
	private void OnSpinEndedEnableRulesButton()
	{
	}

	[Token(Token = "0x6001C24")]
	[Address(RVA = "0xAF7924", Offset = "0xAF7924", VA = "0xAF7924")]
	[DebuggerHidden]
	private IEnumerator DelayRulePopupInteraction()
	{
		return null;
	}

	[Token(Token = "0x6001C25")]
	[Address(RVA = "0xAF530C", Offset = "0xAF530C", VA = "0xAF530C")]
	private void CheckBetRequirementAndShowBetMessage()
	{
	}

	[Token(Token = "0x6001C26")]
	[Address(RVA = "0xAF7830", Offset = "0xAF7830", VA = "0xAF7830")]
	public void ResetLeaderboardTimer(DateTime timerEndTime)
	{
	}

	[Token(Token = "0x6001C27")]
	[Address(RVA = "0xAF7AE0", Offset = "0xAF7AE0", VA = "0xAF7AE0")]
	private void OnScoreAndAmountSpentSent(long totalCredits, long amountSpent)
	{
	}

	[Token(Token = "0x6001C28")]
	[Address(RVA = "0xAF41F8", Offset = "0xAF41F8", VA = "0xAF41F8")]
	private void UpdateTournamentTimer()
	{
	}

	[Token(Token = "0x6001C29")]
	[Address(RVA = "0xAF7DAC", Offset = "0xAF7DAC", VA = "0xAF7DAC")]
	[DebuggerHidden]
	private IEnumerator WaitAndUpdateLeaderboardId()
	{
		return null;
	}

	[Token(Token = "0x6001C2A")]
	[Address(RVA = "0xAF4714", Offset = "0xAF4714", VA = "0xAF4714")]
	private void UpdateTournamentDataPeriodically()
	{
	}

	[Token(Token = "0x6001C2B")]
	[Address(RVA = "0xAF7F04", Offset = "0xAF7F04", VA = "0xAF7F04")]
	public void UpdateDelayBetweenRequests()
	{
	}
}
