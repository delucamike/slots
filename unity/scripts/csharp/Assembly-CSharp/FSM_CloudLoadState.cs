using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Hsm;
using Il2CppDummyDll;

[Token(Token = "0x2000181")]
public class FSM_CloudLoadState : StateT<GameFlowManager, FSMStateData>
{
	[Token(Token = "0x2000ACF")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81FED0", Offset = "0x81FED0")]
	private sealed class _003CLoadGameRoutine_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000AD2")]
		private sealed class _003CLoadGameRoutine_003Ec__AnonStorey2
		{
			[Token(Token = "0x40035AD")]
			[FieldOffset(Offset = "0x10")]
			internal bool hasDiskSave;

			[Token(Token = "0x40035AE")]
			[FieldOffset(Offset = "0x18")]
			internal _003CLoadGameRoutine_003Ec__Iterator0 _003C_003Ef__ref_00240;

			[Token(Token = "0x6004AA8")]
			[Address(RVA = "0x18EB70C", Offset = "0x18EB70C", VA = "0x18EB70C")]
			public _003CLoadGameRoutine_003Ec__AnonStorey2()
			{
			}

			[Token(Token = "0x6004AA9")]
			[Address(RVA = "0x18EB79C", Offset = "0x18EB79C", VA = "0x18EB79C")]
			internal void _003C_003Em__0(bool loginSuccess, RequestErrorCode loginErrorCode)
			{
			}
		}

		[Token(Token = "0x40035A0")]
		[FieldOffset(Offset = "0x10")]
		internal string _003CcurrentSavedUserID_003E__0;

		[Token(Token = "0x40035A1")]
		[FieldOffset(Offset = "0x18")]
		internal FSM_CloudLoadState _0024this;

		[Token(Token = "0x40035A2")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x40035A3")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40035A4")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x40035A5")]
		[FieldOffset(Offset = "0x30")]
		private _003CLoadGameRoutine_003Ec__AnonStorey2 _0024locvar0;

		[Token(Token = "0x17000955")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004A9C")]
			[Address(RVA = "0x18EB714", Offset = "0x18EB714", VA = "0x18EB714", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000956")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004A9D")]
			[Address(RVA = "0x18EB71C", Offset = "0x18EB71C", VA = "0x18EB71C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004A9A")]
		[Address(RVA = "0x18EAC38", Offset = "0x18EAC38", VA = "0x18EAC38")]
		[DebuggerHidden]
		public _003CLoadGameRoutine_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004A9B")]
		[Address(RVA = "0x18EB260", Offset = "0x18EB260", VA = "0x18EB260", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004A9E")]
		[Address(RVA = "0x18EB724", Offset = "0x18EB724", VA = "0x18EB724", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004A9F")]
		[Address(RVA = "0x18EB738", Offset = "0x18EB738", VA = "0x18EB738", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000AD0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81FF30", Offset = "0x81FF30")]
	private sealed class _003CValidateKeychain_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000AD3")]
		private sealed class _003CValidateKeychain_003Ec__AnonStorey3
		{
			[Token(Token = "0x40035AF")]
			[FieldOffset(Offset = "0x10")]
			internal bool done;

			[Token(Token = "0x40035B0")]
			[FieldOffset(Offset = "0x11")]
			internal bool validateSuccess;

			[Token(Token = "0x40035B1")]
			[FieldOffset(Offset = "0x18")]
			internal _003CValidateKeychain_003Ec__Iterator1 _003C_003Ef__ref_00241;

			[Token(Token = "0x6004AAA")]
			[Address(RVA = "0x18EBAD8", Offset = "0x18EBAD8", VA = "0x18EBAD8")]
			public _003CValidateKeychain_003Ec__AnonStorey3()
			{
			}

			[Token(Token = "0x6004AAB")]
			[Address(RVA = "0x18EBB68", Offset = "0x18EBB68", VA = "0x18EBB68")]
			internal void _003C_003Em__0(bool success)
			{
			}
		}

		[Token(Token = "0x40035A6")]
		[FieldOffset(Offset = "0x10")]
		internal KeyChainData _003Cdata_003E__0;

		[Token(Token = "0x40035A7")]
		[FieldOffset(Offset = "0x18")]
		internal FSM_CloudLoadState _0024this;

		[Token(Token = "0x40035A8")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x40035A9")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40035AA")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x40035AB")]
		[FieldOffset(Offset = "0x30")]
		private _003CValidateKeychain_003Ec__AnonStorey3 _0024locvar0;

		[Token(Token = "0x17000957")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004AA2")]
			[Address(RVA = "0x18EBAE0", Offset = "0x18EBAE0", VA = "0x18EBAE0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000958")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004AA3")]
			[Address(RVA = "0x18EBAE8", Offset = "0x18EBAE8", VA = "0x18EBAE8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004AA0")]
		[Address(RVA = "0x18EACAC", Offset = "0x18EACAC", VA = "0x18EACAC")]
		[DebuggerHidden]
		public _003CValidateKeychain_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004AA1")]
		[Address(RVA = "0x18EB91C", Offset = "0x18EB91C", VA = "0x18EB91C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004AA4")]
		[Address(RVA = "0x18EBAF0", Offset = "0x18EBAF0", VA = "0x18EBAF0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004AA5")]
		[Address(RVA = "0x18EBB04", Offset = "0x18EBB04", VA = "0x18EBB04", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400070E")]
	[FieldOffset(Offset = "0x38")]
	private bool _isNewInstall;

	[Token(Token = "0x60007A0")]
	[Address(RVA = "0x18EAA14", Offset = "0x18EAA14", VA = "0x18EAA14")]
	public FSM_CloudLoadState()
	{
	}

	[Token(Token = "0x60007A1")]
	[Address(RVA = "0x18EAA64", Offset = "0x18EAA64", VA = "0x18EAA64", Slot = "4")]
	public override void OnEnter()
	{
	}

	[Token(Token = "0x60007A2")]
	[Address(RVA = "0x18EABCC", Offset = "0x18EABCC", VA = "0x18EABCC")]
	[DebuggerHidden]
	private IEnumerator LoadGameRoutine()
	{
		return null;
	}

	[Token(Token = "0x60007A3")]
	[Address(RVA = "0x18EAC40", Offset = "0x18EAC40", VA = "0x18EAC40")]
	[DebuggerHidden]
	private IEnumerator ValidateKeychain()
	{
		return null;
	}

	[Token(Token = "0x60007A4")]
	[Address(RVA = "0x18EACB4", Offset = "0x18EACB4", VA = "0x18EACB4")]
	private void DoValidateKeychain(Action<bool> onComplete)
	{
	}

	[Token(Token = "0x60007A5")]
	[Address(RVA = "0x18EAD90", Offset = "0x18EAD90", VA = "0x18EAD90")]
	private void OnLoginComplete(bool loadSuccess, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60007A6")]
	[Address(RVA = "0x18EB0C0", Offset = "0x18EB0C0", VA = "0x18EB0C0")]
	private void OnCloudLoadComplete(bool loadSuccess, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60007A7")]
	[Address(RVA = "0x18EAD9C", Offset = "0x18EAD9C", VA = "0x18EAD9C")]
	private void OnLoadComplete(bool loadSuccess, RequestErrorCode errorCode, bool isLogin)
	{
	}

	[Token(Token = "0x60007A8")]
	[Address(RVA = "0x18EB0CC", Offset = "0x18EB0CC", VA = "0x18EB0CC", Slot = "7")]
	public override Transition EvaluateTransitions()
	{
		return default;
	}

	[Token(Token = "0x60007A9")]
	[Address(RVA = "0x18EB1AC", Offset = "0x18EB1AC", VA = "0x18EB1AC", Slot = "8")]
	public override void PerformStateActions(float aDeltaTime)
	{
	}
}
