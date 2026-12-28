using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x200045F")]
public class SlotHUDPanel : BaseAnimatedPanel<SlotHUDPanel>, IUIAnimationStartListener, IUIAnimationEndListener
{
	[Token(Token = "0x2000D44")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83CF98", Offset = "0x83CF98")]
	private sealed class _003CTriggerApparitionAnim_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004240")]
		[FieldOffset(Offset = "0x10")]
		internal SlotHUDPanel _0024this;

		[Token(Token = "0x4004241")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4004242")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4004243")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000CA3")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005671")]
			[Address(RVA = "0x1895E68", Offset = "0x1895E68", VA = "0x1895E68", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CA4")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005672")]
			[Address(RVA = "0x1895E70", Offset = "0x1895E70", VA = "0x1895E70", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600566F")]
		[Address(RVA = "0x18932EC", Offset = "0x18932EC", VA = "0x18932EC")]
		[DebuggerHidden]
		public _003CTriggerApparitionAnim_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005670")]
		[Address(RVA = "0x1895CD4", Offset = "0x1895CD4", VA = "0x1895CD4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005673")]
		[Address(RVA = "0x1895E78", Offset = "0x1895E78", VA = "0x1895E78", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005674")]
		[Address(RVA = "0x1895E8C", Offset = "0x1895E8C", VA = "0x1895E8C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D45")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83CFF8", Offset = "0x83CFF8")]
	private sealed class _003CTriggerApparitionAnimWithFreebiePopup_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004244")]
		[FieldOffset(Offset = "0x10")]
		internal string _003CsceneName_003E__0;

		[Token(Token = "0x4004245")]
		[FieldOffset(Offset = "0x18")]
		internal SerializedUserData _003CserializedUserData_003E__0;

		[Token(Token = "0x4004246")]
		[FieldOffset(Offset = "0x20")]
		internal string _003CticketId_003E__0;

		[Token(Token = "0x4004247")]
		[FieldOffset(Offset = "0x28")]
		internal int _003CnumberOfSpinsRemaining_003E__0;

		[Token(Token = "0x4004248")]
		[FieldOffset(Offset = "0x30")]
		internal SlotHUDPanel _0024this;

		[Token(Token = "0x4004249")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x400424A")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x400424B")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x17000CA5")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005677")]
			[Address(RVA = "0x18967E8", Offset = "0x18967E8", VA = "0x18967E8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CA6")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005678")]
			[Address(RVA = "0x18967F0", Offset = "0x18967F0", VA = "0x18967F0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005675")]
		[Address(RVA = "0x1893360", Offset = "0x1893360", VA = "0x1893360")]
		[DebuggerHidden]
		public _003CTriggerApparitionAnimWithFreebiePopup_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6005676")]
		[Address(RVA = "0x1896468", Offset = "0x1896468", VA = "0x1896468", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005679")]
		[Address(RVA = "0x18967F8", Offset = "0x18967F8", VA = "0x18967F8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600567A")]
		[Address(RVA = "0x189680C", Offset = "0x189680C", VA = "0x189680C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D46")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83D058", Offset = "0x83D058")]
	private sealed class _003CTriggerApparitionAnimWithFreebieFrozenBet_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400424C")]
		[FieldOffset(Offset = "0x10")]
		internal string _003CsceneName_003E__0;

		[Token(Token = "0x400424D")]
		[FieldOffset(Offset = "0x18")]
		internal SerializedUserData _003CserializedUserData_003E__0;

		[Token(Token = "0x400424E")]
		[FieldOffset(Offset = "0x20")]
		internal string _003CticketId_003E__0;

		[Token(Token = "0x400424F")]
		[FieldOffset(Offset = "0x28")]
		internal int _003CnumberOfSpinsRemaining_003E__0;

		[Token(Token = "0x4004250")]
		[FieldOffset(Offset = "0x30")]
		internal SlotHUDPanel _0024this;

		[Token(Token = "0x4004251")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x4004252")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x4004253")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x17000CA7")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600567D")]
			[Address(RVA = "0x18963E0", Offset = "0x18963E0", VA = "0x18963E0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CA8")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600567E")]
			[Address(RVA = "0x18963E8", Offset = "0x18963E8", VA = "0x18963E8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600567B")]
		[Address(RVA = "0x18933D4", Offset = "0x18933D4", VA = "0x18933D4")]
		[DebuggerHidden]
		public _003CTriggerApparitionAnimWithFreebieFrozenBet_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x600567C")]
		[Address(RVA = "0x1895EF0", Offset = "0x1895EF0", VA = "0x1895EF0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600567F")]
		[Address(RVA = "0x18963F0", Offset = "0x18963F0", VA = "0x18963F0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005680")]
		[Address(RVA = "0x1896404", Offset = "0x1896404", VA = "0x1896404", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D47")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83D0B8", Offset = "0x83D0B8")]
	private sealed class _003COnAnimationEventStart_003Ec__Iterator3 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004254")]
		[FieldOffset(Offset = "0x10")]
		internal string name;

		[Token(Token = "0x4004255")]
		[FieldOffset(Offset = "0x18")]
		internal SlotHUDPanel _0024this;

		[Token(Token = "0x4004256")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4004257")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4004258")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000CA9")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005683")]
			[Address(RVA = "0x18955E4", Offset = "0x18955E4", VA = "0x18955E4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CAA")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005684")]
			[Address(RVA = "0x18955EC", Offset = "0x18955EC", VA = "0x18955EC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005681")]
		[Address(RVA = "0x1893468", Offset = "0x1893468", VA = "0x1893468")]
		[DebuggerHidden]
		public _003COnAnimationEventStart_003Ec__Iterator3()
		{
		}

		[Token(Token = "0x6005682")]
		[Address(RVA = "0x1895344", Offset = "0x1895344", VA = "0x1895344", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005685")]
		[Address(RVA = "0x18955F4", Offset = "0x18955F4", VA = "0x18955F4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005686")]
		[Address(RVA = "0x1895608", Offset = "0x1895608", VA = "0x1895608", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D48")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83D118", Offset = "0x83D118")]
	private sealed class _003COnAnimationEventEnd_003Ec__Iterator4 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004259")]
		[FieldOffset(Offset = "0x10")]
		internal string name;

		[Token(Token = "0x400425A")]
		[FieldOffset(Offset = "0x18")]
		internal SlotHUDPanel _0024this;

		[Token(Token = "0x400425B")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x400425C")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x400425D")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000CAB")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005689")]
			[Address(RVA = "0x18952BC", Offset = "0x18952BC", VA = "0x18952BC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CAC")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600568A")]
			[Address(RVA = "0x18952C4", Offset = "0x18952C4", VA = "0x18952C4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005687")]
		[Address(RVA = "0x18934FC", Offset = "0x18934FC", VA = "0x18934FC")]
		[DebuggerHidden]
		public _003COnAnimationEventEnd_003Ec__Iterator4()
		{
		}

		[Token(Token = "0x6005688")]
		[Address(RVA = "0x189509C", Offset = "0x189509C", VA = "0x189509C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600568B")]
		[Address(RVA = "0x18952CC", Offset = "0x18952CC", VA = "0x18952CC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600568C")]
		[Address(RVA = "0x18952E0", Offset = "0x18952E0", VA = "0x18952E0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D49")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83D178", Offset = "0x83D178")]
	private sealed class _003CShowComplimentarySpinIntroPopup_003Ec__Iterator5 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400425E")]
		[FieldOffset(Offset = "0x10")]
		internal string _003CcurrentSlotId_003E__0;

		[Token(Token = "0x400425F")]
		[FieldOffset(Offset = "0x18")]
		internal string freebieId;

		[Token(Token = "0x4004260")]
		[FieldOffset(Offset = "0x20")]
		internal int _003Cindex_003E__0;

		[Token(Token = "0x4004261")]
		[FieldOffset(Offset = "0x28")]
		internal long _003CbetAmount_003E__0;

		[Token(Token = "0x4004262")]
		[FieldOffset(Offset = "0x30")]
		internal int spinsRemaining;

		[Token(Token = "0x4004263")]
		[FieldOffset(Offset = "0x38")]
		internal SlotHUDPanel _0024this;

		[Token(Token = "0x4004264")]
		[FieldOffset(Offset = "0x40")]
		internal object _0024current;

		[Token(Token = "0x4004265")]
		[FieldOffset(Offset = "0x48")]
		internal bool _0024disposing;

		[Token(Token = "0x4004266")]
		[FieldOffset(Offset = "0x4C")]
		internal int _0024PC;

		[Token(Token = "0x17000CAD")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600568F")]
			[Address(RVA = "0x1895C4C", Offset = "0x1895C4C", VA = "0x1895C4C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CAE")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005690")]
			[Address(RVA = "0x1895C54", Offset = "0x1895C54", VA = "0x1895C54", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600568D")]
		[Address(RVA = "0x1893B9C", Offset = "0x1893B9C", VA = "0x1893B9C")]
		[DebuggerHidden]
		public _003CShowComplimentarySpinIntroPopup_003Ec__Iterator5()
		{
		}

		[Token(Token = "0x600568E")]
		[Address(RVA = "0x189566C", Offset = "0x189566C", VA = "0x189566C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005691")]
		[Address(RVA = "0x1895C5C", Offset = "0x1895C5C", VA = "0x1895C5C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005692")]
		[Address(RVA = "0x1895C70", Offset = "0x1895C70", VA = "0x1895C70", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D4A")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83D1D8", Offset = "0x83D1D8")]
	private sealed class _003CInstantiateComplimentarySpinFreeBetPrefabWithPreviousBetLevel_003Ec__Iterator6 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004267")]
		[FieldOffset(Offset = "0x10")]
		internal int spinsRemaining;

		[Token(Token = "0x4004268")]
		[FieldOffset(Offset = "0x18")]
		internal SlotHUDPanel _0024this;

		[Token(Token = "0x4004269")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x400426A")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x400426B")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000CAF")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005695")]
			[Address(RVA = "0x1894ADC", Offset = "0x1894ADC", VA = "0x1894ADC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CB0")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005696")]
			[Address(RVA = "0x1894AE4", Offset = "0x1894AE4", VA = "0x1894AE4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005693")]
		[Address(RVA = "0x1893CD0", Offset = "0x1893CD0", VA = "0x1893CD0")]
		[DebuggerHidden]
		public _003CInstantiateComplimentarySpinFreeBetPrefabWithPreviousBetLevel_003Ec__Iterator6()
		{
		}

		[Token(Token = "0x6005694")]
		[Address(RVA = "0x18949C8", Offset = "0x18949C8", VA = "0x18949C8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005697")]
		[Address(RVA = "0x1894AEC", Offset = "0x1894AEC", VA = "0x1894AEC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005698")]
		[Address(RVA = "0x1894B00", Offset = "0x1894B00", VA = "0x1894B00", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D4B")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83D238", Offset = "0x83D238")]
	private sealed class _003CInstantiateComplimentarySpinFreeBetPrefabWithBetLevel_003Ec__Iterator7 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400426C")]
		[FieldOffset(Offset = "0x10")]
		internal BetsController _003CbetsController_003E__0;

		[Token(Token = "0x400426D")]
		[FieldOffset(Offset = "0x18")]
		internal int betLevelIndex;

		[Token(Token = "0x400426E")]
		[FieldOffset(Offset = "0x1C")]
		internal int spinsRemaining;

		[Token(Token = "0x400426F")]
		[FieldOffset(Offset = "0x20")]
		internal SlotHUDPanel _0024this;

		[Token(Token = "0x4004270")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4004271")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4004272")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000CB1")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600569B")]
			[Address(RVA = "0x1894940", Offset = "0x1894940", VA = "0x1894940", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CB2")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600569C")]
			[Address(RVA = "0x1894948", Offset = "0x1894948", VA = "0x1894948", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005699")]
		[Address(RVA = "0x1893D70", Offset = "0x1893D70", VA = "0x1893D70")]
		[DebuggerHidden]
		public _003CInstantiateComplimentarySpinFreeBetPrefabWithBetLevel_003Ec__Iterator7()
		{
		}

		[Token(Token = "0x600569A")]
		[Address(RVA = "0x18944C8", Offset = "0x18944C8", VA = "0x18944C8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600569D")]
		[Address(RVA = "0x1894950", Offset = "0x1894950", VA = "0x1894950", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600569E")]
		[Address(RVA = "0x1894964", Offset = "0x1894964", VA = "0x1894964", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D4C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83D298", Offset = "0x83D298")]
	private sealed class _003CLoadComplimentarySpinFreeBetPrefabAsync_003Ec__Iterator8 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004273")]
		[FieldOffset(Offset = "0x10")]
		internal SoftReference.ResourceAsyncRequest _003CfreeBetRequest_003E__0;

		[Token(Token = "0x4004274")]
		[FieldOffset(Offset = "0x18")]
		internal SlotHUDPanel _0024this;

		[Token(Token = "0x4004275")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4004276")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4004277")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000CB3")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60056A1")]
			[Address(RVA = "0x1894CCC", Offset = "0x1894CCC", VA = "0x1894CCC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CB4")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60056A2")]
			[Address(RVA = "0x1894CD4", Offset = "0x1894CD4", VA = "0x1894CD4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600569F")]
		[Address(RVA = "0x1893FF8", Offset = "0x1893FF8", VA = "0x1893FF8")]
		[DebuggerHidden]
		public _003CLoadComplimentarySpinFreeBetPrefabAsync_003Ec__Iterator8()
		{
		}

		[Token(Token = "0x60056A0")]
		[Address(RVA = "0x1894B64", Offset = "0x1894B64", VA = "0x1894B64", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60056A3")]
		[Address(RVA = "0x1894CDC", Offset = "0x1894CDC", VA = "0x1894CDC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60056A4")]
		[Address(RVA = "0x1894CF0", Offset = "0x1894CF0", VA = "0x1894CF0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D4D")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83D2F8", Offset = "0x83D2F8")]
	private sealed class _003CLoadComplimentarySpinFreeBetPrefabAsync_003Ec__Iterator9 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004278")]
		[FieldOffset(Offset = "0x10")]
		internal SoftReference.ResourceAsyncRequest _003Crequest_003E__0;

		[Token(Token = "0x4004279")]
		[FieldOffset(Offset = "0x18")]
		internal int spinsRemaining;

		[Token(Token = "0x400427A")]
		[FieldOffset(Offset = "0x20")]
		internal SlotHUDPanel _0024this;

		[Token(Token = "0x400427B")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x400427C")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x400427D")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000CB5")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60056A7")]
			[Address(RVA = "0x1895014", Offset = "0x1895014", VA = "0x1895014", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CB6")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60056A8")]
			[Address(RVA = "0x189501C", Offset = "0x189501C", VA = "0x189501C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60056A5")]
		[Address(RVA = "0x189408C", Offset = "0x189408C", VA = "0x189408C")]
		[DebuggerHidden]
		public _003CLoadComplimentarySpinFreeBetPrefabAsync_003Ec__Iterator9()
		{
		}

		[Token(Token = "0x60056A6")]
		[Address(RVA = "0x1894D54", Offset = "0x1894D54", VA = "0x1894D54", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60056A9")]
		[Address(RVA = "0x1895024", Offset = "0x1895024", VA = "0x1895024", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60056AA")]
		[Address(RVA = "0x1895038", Offset = "0x1895038", VA = "0x1895038", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D4E")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83D358", Offset = "0x83D358")]
	private sealed class _003CWaitAndShowComplimentarySpinIntroPopup_003Ec__IteratorA : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400427E")]
		[FieldOffset(Offset = "0x10")]
		internal string freebieId;

		[Token(Token = "0x400427F")]
		[FieldOffset(Offset = "0x18")]
		internal int spinsRemaining;

		[Token(Token = "0x4004280")]
		[FieldOffset(Offset = "0x20")]
		internal SlotHUDPanel _0024this;

		[Token(Token = "0x4004281")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4004282")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4004283")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x4004284")]
		[FieldOffset(Offset = "0x0")]
		private static Func<bool> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x17000CB7")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60056AD")]
			[Address(RVA = "0x18969F4", Offset = "0x18969F4", VA = "0x18969F4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CB8")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60056AE")]
			[Address(RVA = "0x18969FC", Offset = "0x18969FC", VA = "0x18969FC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60056AB")]
		[Address(RVA = "0x1894400", Offset = "0x1894400", VA = "0x1894400")]
		[DebuggerHidden]
		public _003CWaitAndShowComplimentarySpinIntroPopup_003Ec__IteratorA()
		{
		}

		[Token(Token = "0x60056AC")]
		[Address(RVA = "0x1896870", Offset = "0x1896870", VA = "0x1896870", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60056AF")]
		[Address(RVA = "0x1896A04", Offset = "0x1896A04", VA = "0x1896A04", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60056B0")]
		[Address(RVA = "0x1896A18", Offset = "0x1896A18", VA = "0x1896A18", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x60056B1")]
		[Address(RVA = "0x1896A7C", Offset = "0x1896A7C", VA = "0x1896A7C")]
		private static bool _003C_003Em__0()
		{
			return default;
		}
	}

	[Token(Token = "0x4001A90")]
	[FieldOffset(Offset = "0xF0")]
	[AttributeAttribute(Name = "SpaceAttribute", RVA = "0x83CC54", Offset = "0x83CC54")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x83CC54", Offset = "0x83CC54")]
	[SerializeField]
	private List<string> _appearanceEventNames;

	[Token(Token = "0x4001A91")]
	[FieldOffset(Offset = "0xF8")]
	[SerializeField]
	private List<string> _disappearanceEventNames;

	[Token(Token = "0x4001A92")]
	[FieldOffset(Offset = "0x100")]
	[SerializeField]
	private PrefabSpawner _spinBtnSpawner;

	[Token(Token = "0x4001A93")]
	[FieldOffset(Offset = "0x108")]
	[SerializeField]
	private MilestoneEventSkinnableElement _spinBtnSkinnableElement;

	[Token(Token = "0x4001A94")]
	[FieldOffset(Offset = "0x110")]
	[SerializeField]
	private BetWindow _betWnd;

	[Token(Token = "0x4001A95")]
	[FieldOffset(Offset = "0x118")]
	[SerializeField]
	private WinWindow _winWnd;

	[Token(Token = "0x4001A96")]
	[FieldOffset(Offset = "0x120")]
	[SerializeField]
	private Text _subWinText;

	[Token(Token = "0x4001A97")]
	[FieldOffset(Offset = "0x128")]
	[SerializeField]
	private GameObject _winLabel;

	[Token(Token = "0x4001A98")]
	[FieldOffset(Offset = "0x130")]
	[SerializeField]
	private GameObject _spinHelp;

	[Token(Token = "0x4001A99")]
	[FieldOffset(Offset = "0x138")]
	[SerializeField]
	private GameObject _betHelp;

	[Token(Token = "0x4001A9A")]
	[FieldOffset(Offset = "0x140")]
	[SerializeField]
	private MoveToTarget _xpMoveToTarget;

	[Token(Token = "0x4001A9B")]
	[FieldOffset(Offset = "0x148")]
	[SerializeField]
	private PrefabSpawner _quickAccessMenuSpawner;

	[Token(Token = "0x4001A9C")]
	[FieldOffset(Offset = "0x150")]
	[AttributeAttribute(Name = "SoftReferenceAttribute", RVA = "0x83CD64", Offset = "0x83CD64")]
	public SoftReference ComplimentarySpinFreeBetPrefab;

	[Token(Token = "0x4001A9D")]
	[FieldOffset(Offset = "0x158")]
	[SerializeField]
	private Transform _complimentarySpinFreeBetParent;

	[Token(Token = "0x4001A9E")]
	[FieldOffset(Offset = "0x160")]
	public Action OnComplimentarySpinWidgetShown;

	[Token(Token = "0x4001A9F")]
	[FieldOffset(Offset = "0x168")]
	public Action OnComplimentarySpinWidgetRemoved;

	[Token(Token = "0x4001AA0")]
	private const string _kHiddenAnimatorState = "SlotHud_Hidden";

	[Token(Token = "0x4001AA1")]
	private const string _kIdleAnimatorState = "SlotHud_Idle";

	[Token(Token = "0x4001AA2")]
	private const string _kHiddenTriggerName = "Hidden";

	[Token(Token = "0x4001AA3")]
	private const string _kDirectIdleTriggerName = "DirectIdle";

	[Token(Token = "0x4001AA4")]
	private const string _kShowTipTriggerName = "in";

	[Token(Token = "0x4001AA5")]
	private const string _kHideTipTriggerName = "out";

	[Token(Token = "0x4001AA6")]
	[FieldOffset(Offset = "0x170")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83CDD8", Offset = "0x83CDD8")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83CDD8", Offset = "0x83CDD8")]
	private Action<SpinButton> m_OnSpinButtonChanged;

	[Token(Token = "0x4001AA7")]
	[FieldOffset(Offset = "0x178")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83CE14", Offset = "0x83CE14")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83CE14", Offset = "0x83CE14")]
	private Action m_OnSlotHUDPanelBecameVisible;

	[Token(Token = "0x4001AA8")]
	[FieldOffset(Offset = "0x180")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83CE50", Offset = "0x83CE50")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83CE50", Offset = "0x83CE50")]
	private Action m_OnSlotHUDPanelDisappeared;

	[Token(Token = "0x4001AA9")]
	[FieldOffset(Offset = "0x188")]
	private int _hiddenStateHash;

	[Token(Token = "0x4001AAA")]
	[FieldOffset(Offset = "0x18C")]
	private int _idleStateHash;

	[Token(Token = "0x4001AAB")]
	[FieldOffset(Offset = "0x190")]
	private SpinButton _spinButton;

	[Token(Token = "0x4001AAC")]
	[FieldOffset(Offset = "0x198")]
	private PressAndHold _holdForSpinButton;

	[Token(Token = "0x4001AAD")]
	[FieldOffset(Offset = "0x1A0")]
	private QuickAccessExpandableMenu _quickAccessMenu;

	[Token(Token = "0x4001AAE")]
	[FieldOffset(Offset = "0x1A8")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x4001AAF")]
	[FieldOffset(Offset = "0x1B0")]
	private ComplimentarySpinPopupPanel _freebieSpinPopupPanel;

	[Token(Token = "0x4001AB0")]
	[FieldOffset(Offset = "0x1B8")]
	private GameObject _complimentarySpinFreeBetPrefab;

	[Token(Token = "0x4001AB2")]
	[FieldOffset(Offset = "0x1C8")]
	private SimpleRoutine _loadComplimentaryFreeBetPrefabRoutine;

	[Token(Token = "0x4001AB3")]
	[FieldOffset(Offset = "0x1D0")]
	private int _betLevelIndex;

	[Token(Token = "0x17000283")]
	public SpinButton SpinButton
	{
		[Token(Token = "0x6001B66")]
		[Address(RVA = "0x1891DA0", Offset = "0x1891DA0", VA = "0x1891DA0")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001B67")]
		[Address(RVA = "0x1891DA8", Offset = "0x1891DA8", VA = "0x1891DA8")]
		set
		{
		}
	}

	[Token(Token = "0x17000284")]
	public PressAndHold HoldForSpinButton
	{
		[Token(Token = "0x6001B68")]
		[Address(RVA = "0x1891DB0", Offset = "0x1891DB0", VA = "0x1891DB0")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001B69")]
		[Address(RVA = "0x1891DB8", Offset = "0x1891DB8", VA = "0x1891DB8")]
		set
		{
		}
	}

	[Token(Token = "0x17000285")]
	public BetWindow BetWindowPanel
	{
		[Token(Token = "0x6001B6A")]
		[Address(RVA = "0x1891DC0", Offset = "0x1891DC0", VA = "0x1891DC0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000286")]
	public WinWindow WinWindowPanel
	{
		[Token(Token = "0x6001B6B")]
		[Address(RVA = "0x1891DC8", Offset = "0x1891DC8", VA = "0x1891DC8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000287")]
	public Text SubWinText
	{
		[Token(Token = "0x6001B6C")]
		[Address(RVA = "0x1891DD0", Offset = "0x1891DD0", VA = "0x1891DD0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000288")]
	public GameObject WinLabel
	{
		[Token(Token = "0x6001B6D")]
		[Address(RVA = "0x1891DD8", Offset = "0x1891DD8", VA = "0x1891DD8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000289")]
	[field: Token(Token = "0x4001AB1")]
	[field: FieldOffset(Offset = "0x1C0")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83CE8C", Offset = "0x83CE8C")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83CE8C", Offset = "0x83CE8C")]
	public GameObject InstantiatedFreeBetPrefab
	{
		[Token(Token = "0x6001B74")]
		[Address(RVA = "0x1892368", Offset = "0x1892368", VA = "0x1892368")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83CEC8", Offset = "0x83CEC8")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001B75")]
		[Address(RVA = "0x1892370", Offset = "0x1892370", VA = "0x1892370")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83CED8", Offset = "0x83CED8")]
		private set
		{
		}
	}

	[Token(Token = "0x140000C2")]
	public event Action<SpinButton> OnSpinButtonChanged
	{
		[Token(Token = "0x6001B6E")]
		[Address(RVA = "0x1891DE0", Offset = "0x1891DE0", VA = "0x1891DE0")]
		add
		{
		}
		[Token(Token = "0x6001B6F")]
		[Address(RVA = "0x1891ECC", Offset = "0x1891ECC", VA = "0x1891ECC")]
		remove
		{
		}
	}

	[Token(Token = "0x140000C3")]
	public event Action OnSlotHUDPanelBecameVisible
	{
		[Token(Token = "0x6001B70")]
		[Address(RVA = "0x1891FB8", Offset = "0x1891FB8", VA = "0x1891FB8")]
		add
		{
		}
		[Token(Token = "0x6001B71")]
		[Address(RVA = "0x18920A4", Offset = "0x18920A4", VA = "0x18920A4")]
		remove
		{
		}
	}

	[Token(Token = "0x140000C4")]
	public event Action OnSlotHUDPanelDisappeared
	{
		[Token(Token = "0x6001B72")]
		[Address(RVA = "0x1892190", Offset = "0x1892190", VA = "0x1892190")]
		add
		{
		}
		[Token(Token = "0x6001B73")]
		[Address(RVA = "0x189227C", Offset = "0x189227C", VA = "0x189227C")]
		remove
		{
		}
	}

	[Token(Token = "0x6001B65")]
	[Address(RVA = "0x1891D50", Offset = "0x1891D50", VA = "0x1891D50")]
	public SlotHUDPanel()
	{
	}

	[Token(Token = "0x6001B76")]
	[Address(RVA = "0x1892378", Offset = "0x1892378", VA = "0x1892378", Slot = "14")]
	public override bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x6001B77")]
	[Address(RVA = "0x18924F0", Offset = "0x18924F0", VA = "0x18924F0", Slot = "4")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6001B78")]
	[Address(RVA = "0x1892590", Offset = "0x1892590", VA = "0x1892590", Slot = "8")]
	protected override void Start()
	{
	}

	[Token(Token = "0x6001B79")]
	[Address(RVA = "0x1892AE4", Offset = "0x1892AE4", VA = "0x1892AE4", Slot = "5")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x6001B7A")]
	[Address(RVA = "0x1892CF4", Offset = "0x1892CF4", VA = "0x1892CF4", Slot = "10")]
	protected override void OnActivate()
	{
	}

	[Token(Token = "0x6001B7B")]
	[Address(RVA = "0x1892FB8", Offset = "0x1892FB8", VA = "0x1892FB8", Slot = "11")]
	protected override void OnDeactivate()
	{
	}

	[Token(Token = "0x6001B7C")]
	[Address(RVA = "0x18931E0", Offset = "0x18931E0", VA = "0x18931E0")]
	private void OnSpinStart(string slotId)
	{
	}

	[Token(Token = "0x6001B7D")]
	[Address(RVA = "0x1893280", Offset = "0x1893280", VA = "0x1893280")]
	[DebuggerHidden]
	private IEnumerator TriggerApparitionAnim()
	{
		return null;
	}

	[Token(Token = "0x6001B7E")]
	[Address(RVA = "0x18932F4", Offset = "0x18932F4", VA = "0x18932F4")]
	[DebuggerHidden]
	public IEnumerator TriggerApparitionAnimWithFreebiePopup()
	{
		return null;
	}

	[Token(Token = "0x6001B7F")]
	[Address(RVA = "0x1893368", Offset = "0x1893368", VA = "0x1893368")]
	[DebuggerHidden]
	private IEnumerator TriggerApparitionAnimWithFreebieFrozenBet()
	{
		return null;
	}

	[Token(Token = "0x6001B80")]
	[Address(RVA = "0x18933DC", Offset = "0x18933DC", VA = "0x18933DC", Slot = "20")]
	[DebuggerHidden]
	public IEnumerator OnAnimationEventStart(string name)
	{
		return null;
	}

	[Token(Token = "0x6001B81")]
	[Address(RVA = "0x1893470", Offset = "0x1893470", VA = "0x1893470", Slot = "21")]
	[DebuggerHidden]
	public IEnumerator OnAnimationEventEnd(string name)
	{
		return null;
	}

	[Token(Token = "0x6001B82")]
	[Address(RVA = "0x1893504", Offset = "0x1893504", VA = "0x1893504")]
	public void ShowBetHelp()
	{
	}

	[Token(Token = "0x6001B83")]
	[Address(RVA = "0x18935C0", Offset = "0x18935C0", VA = "0x18935C0")]
	public void HideBetHelp()
	{
	}

	[Token(Token = "0x6001B84")]
	[Address(RVA = "0x1893660", Offset = "0x1893660", VA = "0x1893660")]
	public void ShowSpinHelp()
	{
	}

	[Token(Token = "0x6001B85")]
	[Address(RVA = "0x189371C", Offset = "0x189371C", VA = "0x189371C")]
	public void HideSpinHelp()
	{
	}

	[Token(Token = "0x6001B86")]
	[Address(RVA = "0x18937BC", Offset = "0x18937BC", VA = "0x18937BC")]
	private void OnShopOpenedHandler()
	{
	}

	[Token(Token = "0x6001B87")]
	[Address(RVA = "0x18938EC", Offset = "0x18938EC", VA = "0x18938EC")]
	private void OnShopClosedHandler()
	{
	}

	[Token(Token = "0x6001B88")]
	[Address(RVA = "0x1893A34", Offset = "0x1893A34", VA = "0x1893A34")]
	public void ShowOptionsPanel()
	{
	}

	[Token(Token = "0x6001B89")]
	[Address(RVA = "0x1893AFC", Offset = "0x1893AFC", VA = "0x1893AFC")]
	[DebuggerHidden]
	public IEnumerator ShowComplimentarySpinIntroPopup(string freebieId, int spinsRemaining)
	{
		return null;
	}

	[Token(Token = "0x6001B8A")]
	[Address(RVA = "0x1893BA4", Offset = "0x1893BA4", VA = "0x1893BA4")]
	public bool IsFreeBetUIActive()
	{
		return default;
	}

	[Token(Token = "0x6001B8B")]
	[Address(RVA = "0x1893C44", Offset = "0x1893C44", VA = "0x1893C44")]
	[DebuggerHidden]
	public IEnumerator InstantiateComplimentarySpinFreeBetPrefabWithPreviousBetLevel(int spinsRemaining)
	{
		return null;
	}

	[Token(Token = "0x6001B8C")]
	[Address(RVA = "0x1893CD8", Offset = "0x1893CD8", VA = "0x1893CD8")]
	[DebuggerHidden]
	public IEnumerator InstantiateComplimentarySpinFreeBetPrefabWithBetLevel(int betLevelIndex, int spinsRemaining)
	{
		return null;
	}

	[Token(Token = "0x6001B8D")]
	[Address(RVA = "0x1893D78", Offset = "0x1893D78", VA = "0x1893D78")]
	public void RemoveComplimentarySpinFreeBetDisplay()
	{
	}

	[Token(Token = "0x6001B8E")]
	[Address(RVA = "0x1892F4C", Offset = "0x1892F4C", VA = "0x1892F4C")]
	[DebuggerHidden]
	private IEnumerator LoadComplimentarySpinFreeBetPrefabAsync()
	{
		return null;
	}

	[Token(Token = "0x6001B8F")]
	[Address(RVA = "0x1894000", Offset = "0x1894000", VA = "0x1894000")]
	[DebuggerHidden]
	private IEnumerator LoadComplimentarySpinFreeBetPrefabAsync(int spinsRemaining)
	{
		return null;
	}

	[Token(Token = "0x6001B90")]
	[Address(RVA = "0x1894094", Offset = "0x1894094", VA = "0x1894094")]
	public void UpdateFreebies(string freebiePackId)
	{
	}

	[Token(Token = "0x6001B91")]
	[Address(RVA = "0x1894360", Offset = "0x1894360", VA = "0x1894360")]
	[DebuggerHidden]
	private IEnumerator WaitAndShowComplimentarySpinIntroPopup(string freebieId, int spinsRemaining)
	{
		return null;
	}

	[Token(Token = "0x6001B92")]
	[Address(RVA = "0x1894408", Offset = "0x1894408", VA = "0x1894408")]
	private void OnSlotLoaded(SlotMachine slotMachine)
	{
	}

	[Token(Token = "0x6001B93")]
	[Address(RVA = "0x1892804", Offset = "0x1892804", VA = "0x1892804")]
	private void OnSpinButtonChange(GameObject newSpinButton)
	{
	}

	[Token(Token = "0x6001B94")]
	[Address(RVA = "0x1894410", Offset = "0x1894410", VA = "0x1894410")]
	public void RemoveKeyboardMapping()
	{
	}
}
