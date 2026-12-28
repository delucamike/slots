using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Bhvr.ResourceManager;
using Hsm;
using Il2CppDummyDll;
using UnityEngine.Events;
using UnityEngine.Networking;

[Token(Token = "0x2000180")]
public class FSM_CheckForUpdateState : StateT<GameFlowManager, FSMStateData>
{
	[Token(Token = "0x2000AC8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81FCD0", Offset = "0x81FCD0")]
	private sealed class _003CCheckIfUpdateIsAvailable_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000ACD")]
		private sealed class _003CCheckIfUpdateIsAvailable_003Ec__AnonStorey5
		{
			[Token(Token = "0x400359C")]
			[FieldOffset(Offset = "0x10")]
			internal bool isDone;

			[Token(Token = "0x400359D")]
			[FieldOffset(Offset = "0x18")]
			internal _003CCheckIfUpdateIsAvailable_003Ec__Iterator0 _003C_003Ef__ref_00240;

			[Token(Token = "0x6004A96")]
			[Address(RVA = "0x18E9E4C", Offset = "0x18E9E4C", VA = "0x18E9E4C")]
			public _003CCheckIfUpdateIsAvailable_003Ec__AnonStorey5()
			{
			}

			[Token(Token = "0x6004A97")]
			[Address(RVA = "0x18E9EDC", Offset = "0x18E9EDC", VA = "0x18E9EDC")]
			internal void _003C_003Em__0()
			{
			}
		}

		[Token(Token = "0x400357C")]
		[FieldOffset(Offset = "0x10")]
		internal UpdateResourcesDatabaseRequest _003Crequest_003E__0;

		[Token(Token = "0x400357D")]
		[FieldOffset(Offset = "0x18")]
		internal FSM_CheckForUpdateState _0024this;

		[Token(Token = "0x400357E")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x400357F")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003580")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x4003581")]
		[FieldOffset(Offset = "0x30")]
		private _003CCheckIfUpdateIsAvailable_003Ec__AnonStorey5 _0024locvar0;

		[Token(Token = "0x1700094B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004A76")]
			[Address(RVA = "0x18E9E54", Offset = "0x18E9E54", VA = "0x18E9E54", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700094C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004A77")]
			[Address(RVA = "0x18E9E5C", Offset = "0x18E9E5C", VA = "0x18E9E5C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004A74")]
		[Address(RVA = "0x18E8E08", Offset = "0x18E8E08", VA = "0x18E8E08")]
		[DebuggerHidden]
		public _003CCheckIfUpdateIsAvailable_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004A75")]
		[Address(RVA = "0x18E9C64", Offset = "0x18E9C64", VA = "0x18E9C64", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004A78")]
		[Address(RVA = "0x18E9E64", Offset = "0x18E9E64", VA = "0x18E9E64", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004A79")]
		[Address(RVA = "0x18E9E78", Offset = "0x18E9E78", VA = "0x18E9E78", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000AC9")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81FD30", Offset = "0x81FD30")]
	private sealed class _003CCheckForUpdates_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003582")]
		[FieldOffset(Offset = "0x10")]
		internal bool _003CmustCheckUpdates_003E__0;

		[Token(Token = "0x4003583")]
		[FieldOffset(Offset = "0x18")]
		internal UpdateResourcesDatabaseRequest _003Crequest_003E__1;

		[Token(Token = "0x4003584")]
		[FieldOffset(Offset = "0x20")]
		internal UpdateResourcesDatabaseRequest.StatusCode _0024locvar0;

		[Token(Token = "0x4003585")]
		[FieldOffset(Offset = "0x28")]
		internal MessageBoxPanel _003CerrorPanel_003E__2;

		[Token(Token = "0x4003586")]
		[FieldOffset(Offset = "0x30")]
		internal FSM_CheckForUpdateState _0024this;

		[Token(Token = "0x4003587")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x4003588")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x4003589")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x400358A")]
		[FieldOffset(Offset = "0x0")]
		private static UnityAction _003C_003Ef__am_0024cache0;

		[Token(Token = "0x1700094D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004A7C")]
			[Address(RVA = "0x18E9B34", Offset = "0x18E9B34", VA = "0x18E9B34", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700094E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004A7D")]
			[Address(RVA = "0x18E9B3C", Offset = "0x18E9B3C", VA = "0x18E9B3C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004A7A")]
		[Address(RVA = "0x18E8FA0", Offset = "0x18E8FA0", VA = "0x18E8FA0")]
		[DebuggerHidden]
		public _003CCheckForUpdates_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004A7B")]
		[Address(RVA = "0x18E9578", Offset = "0x18E9578", VA = "0x18E9578", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004A7E")]
		[Address(RVA = "0x18E9B44", Offset = "0x18E9B44", VA = "0x18E9B44", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004A7F")]
		[Address(RVA = "0x18E9B58", Offset = "0x18E9B58", VA = "0x18E9B58", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6004A80")]
		[Address(RVA = "0x18E9BBC", Offset = "0x18E9BBC", VA = "0x18E9BBC")]
		private static void _003C_003Em__0()
		{
		}
	}

	[Token(Token = "0x2000ACA")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81FD90", Offset = "0x81FD90")]
	private sealed class _003CSoftRebootRoutine_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400358B")]
		[FieldOffset(Offset = "0x10")]
		internal object _0024current;

		[Token(Token = "0x400358C")]
		[FieldOffset(Offset = "0x18")]
		internal bool _0024disposing;

		[Token(Token = "0x400358D")]
		[FieldOffset(Offset = "0x1C")]
		internal int _0024PC;

		[Token(Token = "0x400358E")]
		[FieldOffset(Offset = "0x0")]
		private static Func<bool> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x400358F")]
		[FieldOffset(Offset = "0x8")]
		private static Func<bool> _003C_003Ef__am_0024cache1;

		[Token(Token = "0x1700094F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004A83")]
			[Address(RVA = "0x18EA830", Offset = "0x18EA830", VA = "0x18EA830", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000950")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004A84")]
			[Address(RVA = "0x18EA838", Offset = "0x18EA838", VA = "0x18EA838", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004A81")]
		[Address(RVA = "0x18E8FA8", Offset = "0x18E8FA8", VA = "0x18E8FA8")]
		[DebuggerHidden]
		public _003CSoftRebootRoutine_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6004A82")]
		[Address(RVA = "0x18EA170", Offset = "0x18EA170", VA = "0x18EA170", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004A85")]
		[Address(RVA = "0x18EA840", Offset = "0x18EA840", VA = "0x18EA840", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004A86")]
		[Address(RVA = "0x18EA854", Offset = "0x18EA854", VA = "0x18EA854", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6004A87")]
		[Address(RVA = "0x18EA8B8", Offset = "0x18EA8B8", VA = "0x18EA8B8")]
		private static bool _003C_003Em__0()
		{
			return default;
		}

		[Token(Token = "0x6004A88")]
		[Address(RVA = "0x18EA99C", Offset = "0x18EA99C", VA = "0x18EA99C")]
		private static bool _003C_003Em__1()
		{
			return default;
		}
	}

	[Token(Token = "0x2000ACB")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81FDF0", Offset = "0x81FDF0")]
	private sealed class _003CCheckForExpiredApp_003Ec__Iterator3 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000ACE")]
		private sealed class _003CCheckForExpiredApp_003Ec__AnonStorey6
		{
			[Token(Token = "0x400359E")]
			[FieldOffset(Offset = "0x10")]
			internal bool appExipred;

			[Token(Token = "0x400359F")]
			[FieldOffset(Offset = "0x18")]
			internal _003CCheckForExpiredApp_003Ec__Iterator3 _003C_003Ef__ref_00243;

			[Token(Token = "0x6004A98")]
			[Address(RVA = "0x18E91DC", Offset = "0x18E91DC", VA = "0x18E91DC")]
			public _003CCheckForExpiredApp_003Ec__AnonStorey6()
			{
			}

			[Token(Token = "0x6004A99")]
			[Address(RVA = "0x18E926C", Offset = "0x18E926C", VA = "0x18E926C")]
			internal void _003C_003Em__0(UnityWebRequest req)
			{
			}
		}

		[Token(Token = "0x4003590")]
		[FieldOffset(Offset = "0x10")]
		internal bool _003CmustCheckUpdates_003E__0;

		[Token(Token = "0x4003591")]
		[FieldOffset(Offset = "0x18")]
		internal FSM_CheckForUpdateState _0024this;

		[Token(Token = "0x4003592")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003593")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003594")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x4003595")]
		[FieldOffset(Offset = "0x30")]
		private _003CCheckForExpiredApp_003Ec__AnonStorey6 _0024locvar0;

		[Token(Token = "0x17000951")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004A8B")]
			[Address(RVA = "0x18E91E4", Offset = "0x18E91E4", VA = "0x18E91E4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000952")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004A8C")]
			[Address(RVA = "0x18E91EC", Offset = "0x18E91EC", VA = "0x18E91EC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004A89")]
		[Address(RVA = "0x18E8FB0", Offset = "0x18E8FB0", VA = "0x18E8FB0")]
		[DebuggerHidden]
		public _003CCheckForExpiredApp_003Ec__Iterator3()
		{
		}

		[Token(Token = "0x6004A8A")]
		[Address(RVA = "0x18E904C", Offset = "0x18E904C", VA = "0x18E904C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004A8D")]
		[Address(RVA = "0x18E91F4", Offset = "0x18E91F4", VA = "0x18E91F4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004A8E")]
		[Address(RVA = "0x18E9208", Offset = "0x18E9208", VA = "0x18E9208", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000ACC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81FE50", Offset = "0x81FE50")]
	private sealed class _003CGetRequest_003Ec__Iterator4 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003596")]
		[FieldOffset(Offset = "0x10")]
		internal UnityWebRequest _003Crequest_003E__1;

		[Token(Token = "0x4003597")]
		[FieldOffset(Offset = "0x18")]
		internal string endpoint;

		[Token(Token = "0x4003598")]
		[FieldOffset(Offset = "0x20")]
		internal Action<UnityWebRequest> callback;

		[Token(Token = "0x4003599")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x400359A")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x400359B")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000953")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004A91")]
			[Address(RVA = "0x18EA0D8", Offset = "0x18EA0D8", VA = "0x18EA0D8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000954")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004A92")]
			[Address(RVA = "0x18EA0E0", Offset = "0x18EA0E0", VA = "0x18EA0E0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004A8F")]
		[Address(RVA = "0x18E9044", Offset = "0x18E9044", VA = "0x18E9044")]
		[DebuggerHidden]
		public _003CGetRequest_003Ec__Iterator4()
		{
		}

		[Token(Token = "0x6004A90")]
		[Address(RVA = "0x18E9EE8", Offset = "0x18E9EE8", VA = "0x18E9EE8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004A93")]
		[Address(RVA = "0x18EA0E8", Offset = "0x18EA0E8", VA = "0x18EA0E8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004A94")]
		[Address(RVA = "0x18EA10C", Offset = "0x18EA10C", VA = "0x18EA10C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6004A95")]
		[Address(RVA = "0x18EA020", Offset = "0x18EA020", VA = "0x18EA020")]
		private void _003C_003E__Finally0()
		{
		}
	}

	[Token(Token = "0x4000705")]
	private const string _kLoadingSceneName = "LoadingScene";

	[Token(Token = "0x4000706")]
	private const string _kExpiredAppSceneName = "ExpiredAppScene";

	[Token(Token = "0x4000707")]
	private const string _kExpiredAppCheckFileURL = "https://play.doubledownfortknox.com/ellen.json";

	[Token(Token = "0x4000708")]
	[FieldOffset(Offset = "0x38")]
	private Transition _pendingTransition;

	[Token(Token = "0x4000709")]
	[FieldOffset(Offset = "0x50")]
	private SimpleRoutine _cdnUpdateRoutine;

	[Token(Token = "0x400070A")]
	[FieldOffset(Offset = "0x0")]
	private static SimpleRoutine _checkForUpdatesRoutine;

	[Token(Token = "0x400070B")]
	[FieldOffset(Offset = "0x8")]
	private static SimpleRoutine _forceRebootRoutine;

	[Token(Token = "0x400070C")]
	[FieldOffset(Offset = "0x10")]
	private static SimpleRoutine _checkForExpiredAppRoutine;

	[Token(Token = "0x400070D")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81FC70", Offset = "0x81FC70")]
	private static Func<bool> _003C_003Ef__mg_0024cache0;

	[Token(Token = "0x6000791")]
	[Address(RVA = "0x18E8148", Offset = "0x18E8148", VA = "0x18E8148")]
	public FSM_CheckForUpdateState()
	{
	}

	[Token(Token = "0x6000792")]
	[Address(RVA = "0x18E81C4", Offset = "0x18E81C4", VA = "0x18E81C4", Slot = "4")]
	public override void OnEnter()
	{
	}

	[Token(Token = "0x6000793")]
	[Address(RVA = "0x18E8578", Offset = "0x18E8578", VA = "0x18E8578", Slot = "6")]
	public override void OnExit()
	{
	}

	[Token(Token = "0x6000794")]
	[Address(RVA = "0x18E8778", Offset = "0x18E8778", VA = "0x18E8778", Slot = "7")]
	public override Transition EvaluateTransitions()
	{
		return default;
	}

	[Token(Token = "0x6000795")]
	[Address(RVA = "0x18E878C", Offset = "0x18E878C", VA = "0x18E878C", Slot = "8")]
	public override void PerformStateActions(float aDeltaTime)
	{
	}

	[Token(Token = "0x6000796")]
	[Address(RVA = "0x18E8794", Offset = "0x18E8794", VA = "0x18E8794")]
	private void OnApplicationPause(bool pause)
	{
	}

	[Token(Token = "0x6000797")]
	[Address(RVA = "0x18E8C38", Offset = "0x18E8C38", VA = "0x18E8C38")]
	private void OnApplicationFocus(bool focus)
	{
	}

	[Token(Token = "0x6000798")]
	[Address(RVA = "0x18E8BCC", Offset = "0x18E8BCC", VA = "0x18E8BCC")]
	[DebuggerHidden]
	private IEnumerator CheckIfUpdateIsAvailable()
	{
		return null;
	}

	[Token(Token = "0x6000799")]
	[Address(RVA = "0x18E8E10", Offset = "0x18E8E10", VA = "0x18E8E10")]
	public void ForceTransitionToForceCDNUpdateState()
	{
	}

	[Token(Token = "0x600079A")]
	[Address(RVA = "0x18E8EA4", Offset = "0x18E8EA4", VA = "0x18E8EA4")]
	public void ForceSoftReboot()
	{
	}

	[Token(Token = "0x600079B")]
	[Address(RVA = "0x18E84A0", Offset = "0x18E84A0", VA = "0x18E84A0")]
	[DebuggerHidden]
	private IEnumerator CheckForUpdates()
	{
		return null;
	}

	[Token(Token = "0x600079C")]
	[Address(RVA = "0x18E8F44", Offset = "0x18E8F44", VA = "0x18E8F44")]
	[DebuggerHidden]
	private IEnumerator SoftRebootRoutine()
	{
		return null;
	}

	[Token(Token = "0x600079D")]
	[Address(RVA = "0x18E8968", Offset = "0x18E8968", VA = "0x18E8968")]
	private bool ExpiredAppCheck()
	{
		return default;
	}

	[Token(Token = "0x600079E")]
	[Address(RVA = "0x18E850C", Offset = "0x18E850C", VA = "0x18E850C")]
	[DebuggerHidden]
	private IEnumerator CheckForExpiredApp()
	{
		return null;
	}

	[Token(Token = "0x600079F")]
	[Address(RVA = "0x18E8FB8", Offset = "0x18E8FB8", VA = "0x18E8FB8")]
	[DebuggerHidden]
	private IEnumerator GetRequest(string endpoint, Action<UnityWebRequest> callback)
	{
		return null;
	}
}
