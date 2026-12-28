using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Bhvr.ResourceManager;
using DDI.Utility;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

[Token(Token = "0x2000063")]
public class SlotCollection : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	[Serializable]
	[Token(Token = "0x2000064")]
	private class PuzzleTierInfo
	{
		[Token(Token = "0x4000292")]
		[FieldOffset(Offset = "0x10")]
		[ReadOnly]
		public int Tier;

		[Token(Token = "0x4000293")]
		[FieldOffset(Offset = "0x18")]
		public Image RevealImage;

		[Token(Token = "0x4000294")]
		[FieldOffset(Offset = "0x20")]
		public Image CompletedImage;

		[Token(Token = "0x4000295")]
		[FieldOffset(Offset = "0x28")]
		public CollectionsPuzzleHandler PuzzleHandler;

		[Token(Token = "0x4000296")]
		[FieldOffset(Offset = "0x30")]
		public Animator TabAnimator;

		[Token(Token = "0x60003A7")]
		[Address(RVA = "0x188C684", Offset = "0x188C684", VA = "0x188C684")]
		public PuzzleTierInfo()
		{
		}
	}

	[Token(Token = "0x2000A71")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81BAEC", Offset = "0x81BAEC")]
	private sealed class _003CInitialize_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003415")]
		[FieldOffset(Offset = "0x10")]
		internal TieredCollectionsData collectionsData;

		[Token(Token = "0x4003416")]
		[FieldOffset(Offset = "0x18")]
		internal bool isUnlockSequence;

		[Token(Token = "0x4003417")]
		[FieldOffset(Offset = "0x20")]
		internal CollectionsDatabase collectionsDatabase;

		[Token(Token = "0x4003418")]
		[FieldOffset(Offset = "0x28")]
		internal SlotCollection _0024this;

		[Token(Token = "0x4003419")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x400341A")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x400341B")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x170008F9")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004917")]
			[Address(RVA = "0x188A528", Offset = "0x188A528", VA = "0x188A528", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170008FA")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004918")]
			[Address(RVA = "0x188A530", Offset = "0x188A530", VA = "0x188A530", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004915")]
		[Address(RVA = "0x1885E0C", Offset = "0x1885E0C", VA = "0x1885E0C")]
		[DebuggerHidden]
		public _003CInitialize_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004916")]
		[Address(RVA = "0x188A370", Offset = "0x188A370", VA = "0x188A370", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004919")]
		[Address(RVA = "0x188A538", Offset = "0x188A538", VA = "0x188A538", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600491A")]
		[Address(RVA = "0x188A54C", Offset = "0x188A54C", VA = "0x188A54C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000A72")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81BB4C", Offset = "0x81BB4C")]
	private sealed class _003CLoadResources_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400341C")]
		[FieldOffset(Offset = "0x10")]
		internal CollectionsDatabase collectionsDatabase;

		[Token(Token = "0x400341D")]
		[FieldOffset(Offset = "0x18")]
		internal SoftReference _003Creference_003E__0;

		[Token(Token = "0x400341E")]
		[FieldOffset(Offset = "0x20")]
		internal List<PuzzleTierInfo>.Enumerator _0024locvar0;

		[Token(Token = "0x400341F")]
		[FieldOffset(Offset = "0x38")]
		internal PuzzleTierInfo _003CpuzzleInfo_003E__1;

		[Token(Token = "0x4003420")]
		[FieldOffset(Offset = "0x40")]
		internal SoftReference.ResourceAsyncRequest _003Crequest_003E__2;

		[Token(Token = "0x4003421")]
		[FieldOffset(Offset = "0x48")]
		internal SoftReference.ResourceAsyncRequest _003CrequestBadge_003E__0;

		[Token(Token = "0x4003422")]
		[FieldOffset(Offset = "0x50")]
		internal SlotCollection _0024this;

		[Token(Token = "0x4003423")]
		[FieldOffset(Offset = "0x58")]
		internal object _0024current;

		[Token(Token = "0x4003424")]
		[FieldOffset(Offset = "0x60")]
		internal bool _0024disposing;

		[Token(Token = "0x4003425")]
		[FieldOffset(Offset = "0x64")]
		internal int _0024PC;

		[Token(Token = "0x170008FB")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600491D")]
			[Address(RVA = "0x188AA78", Offset = "0x188AA78", VA = "0x188AA78", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170008FC")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600491E")]
			[Address(RVA = "0x188AA80", Offset = "0x188AA80", VA = "0x188AA80", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600491B")]
		[Address(RVA = "0x1886164", Offset = "0x1886164", VA = "0x1886164")]
		[DebuggerHidden]
		public _003CLoadResources_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x600491C")]
		[Address(RVA = "0x188A5B0", Offset = "0x188A5B0", VA = "0x188A5B0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600491F")]
		[Address(RVA = "0x188AA88", Offset = "0x188AA88", VA = "0x188AA88", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004920")]
		[Address(RVA = "0x188AB00", Offset = "0x188AB00", VA = "0x188AB00", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000A73")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81BBAC", Offset = "0x81BBAC")]
	private sealed class _003CUnlockPiece_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003426")]
		[FieldOffset(Offset = "0x10")]
		internal int _003Ctier_003E__0;

		[Token(Token = "0x4003427")]
		[FieldOffset(Offset = "0x18")]
		internal PuzzleTierInfo _003CcurrentPuzzle_003E__0;

		[Token(Token = "0x4003428")]
		[FieldOffset(Offset = "0x20")]
		internal int pieceIndex;

		[Token(Token = "0x4003429")]
		[FieldOffset(Offset = "0x28")]
		internal SlotCollection _0024this;

		[Token(Token = "0x400342A")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x400342B")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x400342C")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x170008FD")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004923")]
			[Address(RVA = "0x188C560", Offset = "0x188C560", VA = "0x188C560", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170008FE")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004924")]
			[Address(RVA = "0x188C568", Offset = "0x188C568", VA = "0x188C568", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004921")]
		[Address(RVA = "0x188675C", Offset = "0x188675C", VA = "0x188675C")]
		[DebuggerHidden]
		public _003CUnlockPiece_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6004922")]
		[Address(RVA = "0x188C28C", Offset = "0x188C28C", VA = "0x188C28C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004925")]
		[Address(RVA = "0x188C570", Offset = "0x188C570", VA = "0x188C570", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004926")]
		[Address(RVA = "0x188C584", Offset = "0x188C584", VA = "0x188C584", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000A74")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81BC0C", Offset = "0x81BC0C")]
	private sealed class _003CCompletePuzzle_003Ec__Iterator3 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400342D")]
		[FieldOffset(Offset = "0x10")]
		internal string _003CtriggerName_003E__1;

		[Token(Token = "0x400342E")]
		[FieldOffset(Offset = "0x18")]
		internal int _003CendStateHash_003E__1;

		[Token(Token = "0x400342F")]
		[FieldOffset(Offset = "0x20")]
		internal SlotCollection _0024this;

		[Token(Token = "0x4003430")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4003431")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4003432")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x170008FF")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004929")]
			[Address(RVA = "0x188A2E8", Offset = "0x188A2E8", VA = "0x188A2E8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000900")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600492A")]
			[Address(RVA = "0x188A2F0", Offset = "0x188A2F0", VA = "0x188A2F0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004927")]
		[Address(RVA = "0x18867D0", Offset = "0x18867D0", VA = "0x18867D0")]
		[DebuggerHidden]
		public _003CCompletePuzzle_003Ec__Iterator3()
		{
		}

		[Token(Token = "0x6004928")]
		[Address(RVA = "0x188A08C", Offset = "0x188A08C", VA = "0x188A08C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600492B")]
		[Address(RVA = "0x188A2F8", Offset = "0x188A2F8", VA = "0x188A2F8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600492C")]
		[Address(RVA = "0x188A30C", Offset = "0x188A30C", VA = "0x188A30C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000A75")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81BC6C", Offset = "0x81BC6C")]
	private sealed class _003CCheckPuzzleCompletion_003Ec__Iterator4 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003433")]
		[FieldOffset(Offset = "0x10")]
		internal bool _003CisUnlocked_003E__0;

		[Token(Token = "0x4003434")]
		[FieldOffset(Offset = "0x11")]
		internal bool _003CisValid_003E__0;

		[Token(Token = "0x4003435")]
		[FieldOffset(Offset = "0x18")]
		internal string _003CtriggerName_003E__1;

		[Token(Token = "0x4003436")]
		[FieldOffset(Offset = "0x20")]
		internal SlotCollection _0024this;

		[Token(Token = "0x4003437")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4003438")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4003439")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000901")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600492F")]
			[Address(RVA = "0x1889F88", Offset = "0x1889F88", VA = "0x1889F88", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000902")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004930")]
			[Address(RVA = "0x1889F90", Offset = "0x1889F90", VA = "0x1889F90", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600492D")]
		[Address(RVA = "0x1886AB8", Offset = "0x1886AB8", VA = "0x1886AB8")]
		[DebuggerHidden]
		public _003CCheckPuzzleCompletion_003Ec__Iterator4()
		{
		}

		[Token(Token = "0x600492E")]
		[Address(RVA = "0x1889AA4", Offset = "0x1889AA4", VA = "0x1889AA4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004931")]
		[Address(RVA = "0x1889F98", Offset = "0x1889F98", VA = "0x1889F98", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004932")]
		[Address(RVA = "0x1889FAC", Offset = "0x1889FAC", VA = "0x1889FAC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6004933")]
		[Address(RVA = "0x188A010", Offset = "0x188A010", VA = "0x188A010")]
		internal bool _003C_003Em__0()
		{
			return default;
		}
	}

	[Token(Token = "0x2000A76")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81BCCC", Offset = "0x81BCCC")]
	private sealed class _003CSetTabsAnimationToIdle_003Ec__Iterator5 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000A7D")]
		private sealed class _003CSetTabsAnimationToIdle_003Ec__AnonStoreyB
		{
			[Token(Token = "0x400345B")]
			[FieldOffset(Offset = "0x10")]
			internal PuzzleTierInfo puzzleInfo;

			[Token(Token = "0x600495A")]
			[Address(RVA = "0x188B16C", Offset = "0x188B16C", VA = "0x188B16C")]
			public _003CSetTabsAnimationToIdle_003Ec__AnonStoreyB()
			{
			}

			[Token(Token = "0x600495B")]
			[Address(RVA = "0x188B260", Offset = "0x188B260", VA = "0x188B260")]
			internal bool _003C_003Em__0()
			{
				return default;
			}
		}

		[Token(Token = "0x400343A")]
		[FieldOffset(Offset = "0x10")]
		internal List<PuzzleTierInfo>.Enumerator _0024locvar0;

		[Token(Token = "0x400343B")]
		[FieldOffset(Offset = "0x28")]
		internal SlotCollection _0024this;

		[Token(Token = "0x400343C")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x400343D")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x400343E")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x400343F")]
		[FieldOffset(Offset = "0x40")]
		private _003CSetTabsAnimationToIdle_003Ec__AnonStoreyB _0024locvar1;

		[Token(Token = "0x17000903")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004936")]
			[Address(RVA = "0x188B174", Offset = "0x188B174", VA = "0x188B174", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000904")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004937")]
			[Address(RVA = "0x188B17C", Offset = "0x188B17C", VA = "0x188B17C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004934")]
		[Address(RVA = "0x1889300", Offset = "0x1889300", VA = "0x1889300")]
		[DebuggerHidden]
		public _003CSetTabsAnimationToIdle_003Ec__Iterator5()
		{
		}

		[Token(Token = "0x6004935")]
		[Address(RVA = "0x188AE98", Offset = "0x188AE98", VA = "0x188AE98", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004938")]
		[Address(RVA = "0x188B184", Offset = "0x188B184", VA = "0x188B184", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004939")]
		[Address(RVA = "0x188B1FC", Offset = "0x188B1FC", VA = "0x188B1FC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000A77")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81BD2C", Offset = "0x81BD2C")]
	private sealed class _003CSetTabAnimationToPressed_003Ec__Iterator6 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000A7E")]
		private sealed class _003CSetTabAnimationToPressed_003Ec__AnonStoreyC
		{
			[Token(Token = "0x400345C")]
			[FieldOffset(Offset = "0x10")]
			internal Animator tabAnimator;

			[Token(Token = "0x400345D")]
			[FieldOffset(Offset = "0x18")]
			internal _003CSetTabAnimationToPressed_003Ec__Iterator6 _003C_003Ef__ref_00246;

			[Token(Token = "0x600495C")]
			[Address(RVA = "0x188AD98", Offset = "0x188AD98", VA = "0x188AD98")]
			public _003CSetTabAnimationToPressed_003Ec__AnonStoreyC()
			{
			}

			[Token(Token = "0x600495D")]
			[Address(RVA = "0x188AE28", Offset = "0x188AE28", VA = "0x188AE28")]
			internal bool _003C_003Em__0()
			{
				return default;
			}
		}

		[Token(Token = "0x4003440")]
		[FieldOffset(Offset = "0x10")]
		internal SlotCollection _0024this;

		[Token(Token = "0x4003441")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003442")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003443")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x4003444")]
		[FieldOffset(Offset = "0x28")]
		private _003CSetTabAnimationToPressed_003Ec__AnonStoreyC _0024locvar0;

		[Token(Token = "0x17000905")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600493C")]
			[Address(RVA = "0x188ADA0", Offset = "0x188ADA0", VA = "0x188ADA0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000906")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600493D")]
			[Address(RVA = "0x188ADA8", Offset = "0x188ADA8", VA = "0x188ADA8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600493A")]
		[Address(RVA = "0x1889308", Offset = "0x1889308", VA = "0x1889308")]
		[DebuggerHidden]
		public _003CSetTabAnimationToPressed_003Ec__Iterator6()
		{
		}

		[Token(Token = "0x600493B")]
		[Address(RVA = "0x188AB64", Offset = "0x188AB64", VA = "0x188AB64", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600493E")]
		[Address(RVA = "0x188ADB0", Offset = "0x188ADB0", VA = "0x188ADB0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600493F")]
		[Address(RVA = "0x188ADC4", Offset = "0x188ADC4", VA = "0x188ADC4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000A78")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81BD8C", Offset = "0x81BD8C")]
	private sealed class _003CSetTabsAnimationToNormal_003Ec__Iterator7 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000A7F")]
		private sealed class _003CSetTabsAnimationToNormal_003Ec__AnonStoreyD
		{
			[Token(Token = "0x400345E")]
			[FieldOffset(Offset = "0x10")]
			internal PuzzleTierInfo puzzleInfo;

			[Token(Token = "0x400345F")]
			[FieldOffset(Offset = "0x18")]
			internal _003CSetTabsAnimationToNormal_003Ec__Iterator7 _003C_003Ef__ref_00247;

			[Token(Token = "0x600495E")]
			[Address(RVA = "0x188B600", Offset = "0x188B600", VA = "0x188B600")]
			public _003CSetTabsAnimationToNormal_003Ec__AnonStoreyD()
			{
			}

			[Token(Token = "0x600495F")]
			[Address(RVA = "0x188B6F4", Offset = "0x188B6F4", VA = "0x188B6F4")]
			internal bool _003C_003Em__0()
			{
				return default;
			}
		}

		[Token(Token = "0x4003445")]
		[FieldOffset(Offset = "0x10")]
		internal List<PuzzleTierInfo>.Enumerator _0024locvar0;

		[Token(Token = "0x4003446")]
		[FieldOffset(Offset = "0x28")]
		internal SlotCollection _0024this;

		[Token(Token = "0x4003447")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x4003448")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x4003449")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x400344A")]
		[FieldOffset(Offset = "0x40")]
		private _003CSetTabsAnimationToNormal_003Ec__AnonStoreyD _0024locvar1;

		[Token(Token = "0x17000907")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004942")]
			[Address(RVA = "0x188B608", Offset = "0x188B608", VA = "0x188B608", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000908")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004943")]
			[Address(RVA = "0x188B610", Offset = "0x188B610", VA = "0x188B610", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004940")]
		[Address(RVA = "0x188937C", Offset = "0x188937C", VA = "0x188937C")]
		[DebuggerHidden]
		public _003CSetTabsAnimationToNormal_003Ec__Iterator7()
		{
		}

		[Token(Token = "0x6004941")]
		[Address(RVA = "0x188B2DC", Offset = "0x188B2DC", VA = "0x188B2DC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004944")]
		[Address(RVA = "0x188B618", Offset = "0x188B618", VA = "0x188B618", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004945")]
		[Address(RVA = "0x188B690", Offset = "0x188B690", VA = "0x188B690", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000A79")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81BDEC", Offset = "0x81BDEC")]
	private sealed class _003CSetTabToInProgress_003Ec__Iterator8 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000A80")]
		private sealed class _003CSetTabToInProgress_003Ec__AnonStoreyE
		{
			[Token(Token = "0x4003460")]
			[FieldOffset(Offset = "0x10")]
			internal Animator tabAnimator;

			[Token(Token = "0x6004960")]
			[Address(RVA = "0x188BDD8", Offset = "0x188BDD8", VA = "0x188BDD8")]
			public _003CSetTabToInProgress_003Ec__AnonStoreyE()
			{
			}

			[Token(Token = "0x6004961")]
			[Address(RVA = "0x188BE68", Offset = "0x188BE68", VA = "0x188BE68")]
			internal bool _003C_003Em__0()
			{
				return default;
			}
		}

		[Token(Token = "0x400344B")]
		[FieldOffset(Offset = "0x10")]
		internal Animator tabAnimator;

		[Token(Token = "0x400344C")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x400344D")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x400344E")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x400344F")]
		[FieldOffset(Offset = "0x28")]
		private _003CSetTabToInProgress_003Ec__AnonStoreyE _0024locvar0;

		[Token(Token = "0x17000909")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004948")]
			[Address(RVA = "0x188BDE0", Offset = "0x188BDE0", VA = "0x188BDE0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700090A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004949")]
			[Address(RVA = "0x188BDE8", Offset = "0x188BDE8", VA = "0x188BDE8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004946")]
		[Address(RVA = "0x1889764", Offset = "0x1889764", VA = "0x1889764")]
		[DebuggerHidden]
		public _003CSetTabToInProgress_003Ec__Iterator8()
		{
		}

		[Token(Token = "0x6004947")]
		[Address(RVA = "0x188BB24", Offset = "0x188BB24", VA = "0x188BB24", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600494A")]
		[Address(RVA = "0x188BDF0", Offset = "0x188BDF0", VA = "0x188BDF0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600494B")]
		[Address(RVA = "0x188BE04", Offset = "0x188BE04", VA = "0x188BE04", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000A7A")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81BE4C", Offset = "0x81BE4C")]
	private sealed class _003CSetTabToLocked_003Ec__Iterator9 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000A81")]
		private sealed class _003CSetTabToLocked_003Ec__AnonStoreyF
		{
			[Token(Token = "0x4003461")]
			[FieldOffset(Offset = "0x10")]
			internal Animator tabAnimator;

			[Token(Token = "0x6004962")]
			[Address(RVA = "0x188C18C", Offset = "0x188C18C", VA = "0x188C18C")]
			public _003CSetTabToLocked_003Ec__AnonStoreyF()
			{
			}

			[Token(Token = "0x6004963")]
			[Address(RVA = "0x188C21C", Offset = "0x188C21C", VA = "0x188C21C")]
			internal bool _003C_003Em__0()
			{
				return default;
			}
		}

		[Token(Token = "0x4003450")]
		[FieldOffset(Offset = "0x10")]
		internal Animator tabAnimator;

		[Token(Token = "0x4003451")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003452")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003453")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x4003454")]
		[FieldOffset(Offset = "0x28")]
		private _003CSetTabToLocked_003Ec__AnonStoreyF _0024locvar0;

		[Token(Token = "0x1700090B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600494E")]
			[Address(RVA = "0x188C194", Offset = "0x188C194", VA = "0x188C194", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700090C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600494F")]
			[Address(RVA = "0x188C19C", Offset = "0x188C19C", VA = "0x188C19C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600494C")]
		[Address(RVA = "0x188976C", Offset = "0x188976C", VA = "0x188976C")]
		[DebuggerHidden]
		public _003CSetTabToLocked_003Ec__Iterator9()
		{
		}

		[Token(Token = "0x600494D")]
		[Address(RVA = "0x188BED8", Offset = "0x188BED8", VA = "0x188BED8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004950")]
		[Address(RVA = "0x188C1A4", Offset = "0x188C1A4", VA = "0x188C1A4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004951")]
		[Address(RVA = "0x188C1B8", Offset = "0x188C1B8", VA = "0x188C1B8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000A7B")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81BEAC", Offset = "0x81BEAC")]
	private sealed class _003CSetTabToCompleted_003Ec__IteratorA : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000A82")]
		private sealed class _003CSetTabToCompleted_003Ec__AnonStorey10
		{
			[Token(Token = "0x4003462")]
			[FieldOffset(Offset = "0x10")]
			internal Animator tabAnimator;

			[Token(Token = "0x6004964")]
			[Address(RVA = "0x188BA24", Offset = "0x188BA24", VA = "0x188BA24")]
			public _003CSetTabToCompleted_003Ec__AnonStorey10()
			{
			}

			[Token(Token = "0x6004965")]
			[Address(RVA = "0x188BAB4", Offset = "0x188BAB4", VA = "0x188BAB4")]
			internal bool _003C_003Em__0()
			{
				return default;
			}
		}

		[Token(Token = "0x4003455")]
		[FieldOffset(Offset = "0x10")]
		internal Animator tabAnimator;

		[Token(Token = "0x4003456")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003457")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003458")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x4003459")]
		[FieldOffset(Offset = "0x28")]
		private _003CSetTabToCompleted_003Ec__AnonStorey10 _0024locvar0;

		[Token(Token = "0x1700090D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004954")]
			[Address(RVA = "0x188BA2C", Offset = "0x188BA2C", VA = "0x188BA2C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700090E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004955")]
			[Address(RVA = "0x188BA34", Offset = "0x188BA34", VA = "0x188BA34", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004952")]
		[Address(RVA = "0x1889774", Offset = "0x1889774", VA = "0x1889774")]
		[DebuggerHidden]
		public _003CSetTabToCompleted_003Ec__IteratorA()
		{
		}

		[Token(Token = "0x6004953")]
		[Address(RVA = "0x188B770", Offset = "0x188B770", VA = "0x188B770", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004956")]
		[Address(RVA = "0x188BA3C", Offset = "0x188BA3C", VA = "0x188BA3C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004957")]
		[Address(RVA = "0x188BA50", Offset = "0x188BA50", VA = "0x188BA50", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000258")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private List<PuzzleTierInfo> _puzzleTiers;

	[Token(Token = "0x4000259")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Image _badge;

	[Token(Token = "0x400025A")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Text _puzzleDescription;

	[Token(Token = "0x400025B")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private Text _counterPieces;

	[Token(Token = "0x400025C")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private Color _counterActiveColor;

	[Token(Token = "0x400025D")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private Color _counterDisabledColor;

	[Token(Token = "0x400025E")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private GameObject _lockBadge;

	[Token(Token = "0x400025F")]
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	private GameObject _playButton;

	[Token(Token = "0x4000260")]
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	private GameObject _continueButton;

	[Token(Token = "0x4000261")]
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	private GameObject _challengeLineObject;

	[Token(Token = "0x4000262")]
	[FieldOffset(Offset = "0x78")]
	[SerializeField]
	private GameObject _unlockedInformationsContainer;

	[Token(Token = "0x4000263")]
	[FieldOffset(Offset = "0x80")]
	[SerializeField]
	private CreditsUpdateVfxData _creditsVfxData;

	[Token(Token = "0x4000264")]
	[FieldOffset(Offset = "0xA0")]
	[HideInInspector]
	public SlotDatabase.UnlockType UnlockType;

	[Token(Token = "0x4000265")]
	[FieldOffset(Offset = "0xA8")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x81B708", Offset = "0x81B708")]
	[SerializeField]
	[ReadOnly]
	private string _levelLockedDescriptionLocalizationKey;

	[Token(Token = "0x4000266")]
	[FieldOffset(Offset = "0xB0")]
	[SerializeField]
	[ReadOnly]
	private string _ellenPointsLockedDescriptionLocalizationKey;

	[Token(Token = "0x4000267")]
	[FieldOffset(Offset = "0xB8")]
	[SerializeField]
	[ReadOnly]
	private string _loyaltyLevelLockedDescriptionLocalizationKey;

	[Token(Token = "0x4000268")]
	[FieldOffset(Offset = "0xC0")]
	[SerializeField]
	[ReadOnly]
	private string _unavailableSlotDescriptionLocalizationKey;

	[Token(Token = "0x4000269")]
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	[ReadOnly]
	private string _slotOutOfOrderDescriptionLocalizationKey;

	[Token(Token = "0x400026A")]
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	[ReadOnly]
	private string _collectionsProgressionLocalizationKey;

	[Token(Token = "0x400026B")]
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	[ReadOnly]
	private string _rewardsInfoTextInProgressLocalizationKey;

	[Token(Token = "0x400026C")]
	[FieldOffset(Offset = "0xE0")]
	[SerializeField]
	[ReadOnly]
	private string _rewardsInfoTextPuzzleCompleteLocalizationKey;

	[Token(Token = "0x400026E")]
	[FieldOffset(Offset = "0xF0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81B928", Offset = "0x81B928")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81B928", Offset = "0x81B928")]
	private Action m_OnClosePressed;

	[Token(Token = "0x400026F")]
	[FieldOffset(Offset = "0xF8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81B964", Offset = "0x81B964")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81B964", Offset = "0x81B964")]
	private Action m_OnPlaySlotPressed;

	[Token(Token = "0x4000270")]
	[FieldOffset(Offset = "0x100")]
	public UnityEvent OnTabSelected;

	[Token(Token = "0x4000271")]
	private const string _kPuzzleFullTierTriggerName = "PuzzleFullTier{0}";

	[Token(Token = "0x4000272")]
	private const string _kUnlockPuzzleTierTriggerName = "PuzzleInProgressTier{0}";

	[Token(Token = "0x4000273")]
	private const string _kCompletedPuzzleStateNameTier = "PuzzleboardTier{0}_Completed";

	[Token(Token = "0x4000274")]
	private const string _kDefaultGiftIconTriggerName = "Default";

	[Token(Token = "0x4000275")]
	private const string _kStarIconTriggerName = "Star";

	[Token(Token = "0x4000276")]
	private const string _kCreditsRewardLocKey = "Challenge_Reward_Credits_Sprite_desc";

	[Token(Token = "0x4000277")]
	private const string _kEllenPointsRewardLocKey = "Challenge_Reward_EllenPoints_Sprite_desc";

	[Token(Token = "0x4000278")]
	private const string _kBaseLayerIndexName = "Base Layer";

	[Token(Token = "0x4000279")]
	private const string _kLockedLayerIndexName = "Locked";

	[Token(Token = "0x400027A")]
	private const string _kInProgressIndexName = "In-Progress";

	[Token(Token = "0x400027B")]
	private const string _kCompleteIndexName = "Complete";

	[Token(Token = "0x400027C")]
	private const string _kPressedTabTriggerName = "Pressed";

	[Token(Token = "0x400027D")]
	private const string _kIdleTabTriggerName = "Normal";

	[Token(Token = "0x400027E")]
	private const string _kNormalTabTriggerName = "Disabled";

	[Token(Token = "0x400027F")]
	private const string _kChallengeLineShowTriggerName = "In";

	[Token(Token = "0x4000280")]
	private const string _kChallengeLineHideTriggerName = "Out";

	[Token(Token = "0x4000281")]
	[FieldOffset(Offset = "0x108")]
	private string _slotId;

	[Token(Token = "0x4000283")]
	[FieldOffset(Offset = "0x118")]
	private Animator _animator;

	[Token(Token = "0x4000284")]
	[FieldOffset(Offset = "0x120")]
	private float _slotProgression;

	[Token(Token = "0x4000285")]
	[FieldOffset(Offset = "0x128")]
	private TieredCollectionsData _collectionData;

	[Token(Token = "0x4000286")]
	[FieldOffset(Offset = "0x130")]
	private ChangeSceneTransition _sceneTransition;

	[Token(Token = "0x4000287")]
	[FieldOffset(Offset = "0x138")]
	private KeyboardMapping _keyboardMappingReference;

	[Token(Token = "0x4000288")]
	[FieldOffset(Offset = "0x140")]
	private KeyboardManager.Action _continueAction;

	[Token(Token = "0x4000289")]
	[FieldOffset(Offset = "0x148")]
	private int _currentTierDisplayed;

	[Token(Token = "0x400028A")]
	[FieldOffset(Offset = "0x150")]
	private SimpleRoutine _tabTier1Coroutine;

	[Token(Token = "0x400028B")]
	[FieldOffset(Offset = "0x158")]
	private SimpleRoutine _tabTier2Coroutine;

	[Token(Token = "0x400028C")]
	[FieldOffset(Offset = "0x160")]
	private SimpleRoutine _tabTier3Coroutine;

	[Token(Token = "0x400028D")]
	[FieldOffset(Offset = "0x168")]
	private SimpleRoutine _checkCompletionRoutine;

	[Token(Token = "0x400028E")]
	[FieldOffset(Offset = "0x170")]
	private bool _hasBeenInitialized;

	[Token(Token = "0x400028F")]
	[FieldOffset(Offset = "0x171")]
	private bool _isUnlockingPuzzlePiece;

	[Token(Token = "0x4000290")]
	[FieldOffset(Offset = "0x172")]
	private bool _isShowingContinueButton;

	[Token(Token = "0x4000291")]
	[FieldOffset(Offset = "0x173")]
	private bool _hasPressedContinueButton;

	[Token(Token = "0x17000042")]
	[field: Token(Token = "0x400026D")]
	[field: FieldOffset(Offset = "0xE8")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81B8EC", Offset = "0x81B8EC")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81B8EC", Offset = "0x81B8EC")]
	public Sprite Badge
	{
		[Token(Token = "0x6000378")]
		[Address(RVA = "0x1885640", Offset = "0x1885640", VA = "0x1885640")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81B9DC", Offset = "0x81B9DC")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000379")]
		[Address(RVA = "0x1885648", Offset = "0x1885648", VA = "0x1885648")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81B9EC", Offset = "0x81B9EC")]
		private set
		{
		}
	}

	[Token(Token = "0x17000043")]
	public string SlotId
	{
		[Token(Token = "0x600037E")]
		[Address(RVA = "0x18859F0", Offset = "0x18859F0", VA = "0x18859F0")]
		get
		{
			return null;
		}
		[Token(Token = "0x600037F")]
		[Address(RVA = "0x18859F8", Offset = "0x18859F8", VA = "0x18859F8")]
		set
		{
		}
	}

	[Token(Token = "0x17000044")]
	[field: Token(Token = "0x4000282")]
	[field: FieldOffset(Offset = "0x110")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81B9A0", Offset = "0x81B9A0")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81B9A0", Offset = "0x81B9A0")]
	public bool IsShowingLastSection
	{
		[Token(Token = "0x6000380")]
		[Address(RVA = "0x1885AC8", Offset = "0x1885AC8", VA = "0x1885AC8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81B9FC", Offset = "0x81B9FC")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000381")]
		[Address(RVA = "0x1885AD0", Offset = "0x1885AD0", VA = "0x1885AD0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81BA0C", Offset = "0x81BA0C")]
		private set
		{
		}
	}

	[Token(Token = "0x14000043")]
	public event Action OnClosePressed
	{
		[Token(Token = "0x600037A")]
		[Address(RVA = "0x1885650", Offset = "0x1885650", VA = "0x1885650")]
		add
		{
		}
		[Token(Token = "0x600037B")]
		[Address(RVA = "0x1885738", Offset = "0x1885738", VA = "0x1885738")]
		remove
		{
		}
	}

	[Token(Token = "0x14000044")]
	public event Action OnPlaySlotPressed
	{
		[Token(Token = "0x600037C")]
		[Address(RVA = "0x1885820", Offset = "0x1885820", VA = "0x1885820")]
		add
		{
		}
		[Token(Token = "0x600037D")]
		[Address(RVA = "0x1885908", Offset = "0x1885908", VA = "0x1885908")]
		remove
		{
		}
	}

	[Token(Token = "0x6000377")]
	[Address(RVA = "0x188556C", Offset = "0x188556C", VA = "0x188556C")]
	public SlotCollection()
	{
	}

	[Token(Token = "0x6000382")]
	[Address(RVA = "0x1885ADC", Offset = "0x1885ADC", VA = "0x1885ADC")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000383")]
	[Address(RVA = "0x1885C08", Offset = "0x1885C08", VA = "0x1885C08")]
	private void Start()
	{
	}

	[Token(Token = "0x6000384")]
	[Address(RVA = "0x1885CA8", Offset = "0x1885CA8", VA = "0x1885CA8")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6000385")]
	[Address(RVA = "0x1885D48", Offset = "0x1885D48", VA = "0x1885D48")]
	[DebuggerHidden]
	public IEnumerator Initialize(TieredCollectionsData collectionsData, CollectionsDatabase collectionsDatabase, bool isUnlockSequence)
	{
		return null;
	}

	[Token(Token = "0x6000386")]
	[Address(RVA = "0x1885E14", Offset = "0x1885E14", VA = "0x1885E14")]
	public void FinishInitializationOnActivation()
	{
	}

	[Token(Token = "0x6000387")]
	[Address(RVA = "0x18860D8", Offset = "0x18860D8", VA = "0x18860D8")]
	[DebuggerHidden]
	private IEnumerator LoadResources(CollectionsDatabase collectionsDatabase)
	{
		return null;
	}

	[Token(Token = "0x6000388")]
	[Address(RVA = "0x188616C", Offset = "0x188616C", VA = "0x188616C")]
	public void OnPlayPressed()
	{
	}

	[Token(Token = "0x6000389")]
	[Address(RVA = "0x18862C4", Offset = "0x18862C4", VA = "0x18862C4")]
	public void OnContinuePressed()
	{
	}

	[Token(Token = "0x600038A")]
	[Address(RVA = "0x18863C8", Offset = "0x18863C8", VA = "0x18863C8")]
	public void LockPiece(int pieceIndex)
	{
	}

	[Token(Token = "0x600038B")]
	[Address(RVA = "0x18864D0", Offset = "0x18864D0", VA = "0x18864D0")]
	public void SkipUnlockSequence()
	{
	}

	[Token(Token = "0x600038C")]
	[Address(RVA = "0x1886558", Offset = "0x1886558", VA = "0x1886558")]
	public void ShowCoinsVFX()
	{
	}

	[Token(Token = "0x600038D")]
	[Address(RVA = "0x18865EC", Offset = "0x18865EC", VA = "0x18865EC", Slot = "4")]
	public void OnPointerClick(PointerEventData eventData)
	{
	}

	[Token(Token = "0x600038E")]
	[Address(RVA = "0x18866D0", Offset = "0x18866D0", VA = "0x18866D0")]
	[DebuggerHidden]
	public IEnumerator UnlockPiece(int pieceIndex)
	{
		return null;
	}

	[Token(Token = "0x600038F")]
	[Address(RVA = "0x1886764", Offset = "0x1886764", VA = "0x1886764")]
	[DebuggerHidden]
	public IEnumerator CompletePuzzle()
	{
		return null;
	}

	[Token(Token = "0x6000390")]
	[Address(RVA = "0x18867D8", Offset = "0x18867D8", VA = "0x18867D8")]
	public void ActivateContinueButton()
	{
	}

	[Token(Token = "0x6000391")]
	[Address(RVA = "0x1886A4C", Offset = "0x1886A4C", VA = "0x1886A4C")]
	[DebuggerHidden]
	public IEnumerator CheckPuzzleCompletion()
	{
		return null;
	}

	[Token(Token = "0x6000392")]
	[Address(RVA = "0x1886AC0", Offset = "0x1886AC0", VA = "0x1886AC0")]
	private bool UpdateStatus(bool isUnlockingPuzzlePiece)
	{
		return default;
	}

	[Token(Token = "0x6000393")]
	[Address(RVA = "0x1885F60", Offset = "0x1885F60", VA = "0x1885F60")]
	public void OnTierTabClicked(int tierNumber, bool shouldForceTabSwitch = false)
	{
	}

	[Token(Token = "0x6000394")]
	[Address(RVA = "0x18892F8", Offset = "0x18892F8", VA = "0x18892F8")]
	public void OnPlayerClickedTierTab(int tierNumber)
	{
	}

	[Token(Token = "0x6000395")]
	[Address(RVA = "0x1885EF4", Offset = "0x1885EF4", VA = "0x1885EF4")]
	[DebuggerHidden]
	private IEnumerator SetTabsAnimationToIdle()
	{
		return null;
	}

	[Token(Token = "0x6000396")]
	[Address(RVA = "0x1887E90", Offset = "0x1887E90", VA = "0x1887E90")]
	[DebuggerHidden]
	private IEnumerator SetTabAnimationToPressed()
	{
		return null;
	}

	[Token(Token = "0x6000397")]
	[Address(RVA = "0x1889310", Offset = "0x1889310", VA = "0x1889310")]
	[DebuggerHidden]
	private IEnumerator SetTabsAnimationToNormal()
	{
		return null;
	}

	[Token(Token = "0x6000398")]
	[Address(RVA = "0x1889384", Offset = "0x1889384", VA = "0x1889384")]
	public void SetTabToCompleted(int tierNumber)
	{
	}

	[Token(Token = "0x6000399")]
	[Address(RVA = "0x1887680", Offset = "0x1887680", VA = "0x1887680")]
	private void UpdateTabs()
	{
	}

	[Token(Token = "0x600039A")]
	[Address(RVA = "0x18896F8", Offset = "0x18896F8", VA = "0x18896F8")]
	[DebuggerHidden]
	private IEnumerator SetTabToInProgress(Animator tabAnimator)
	{
		return null;
	}

	[Token(Token = "0x600039B")]
	[Address(RVA = "0x188968C", Offset = "0x188968C", VA = "0x188968C")]
	[DebuggerHidden]
	private IEnumerator SetTabToLocked(Animator tabAnimator)
	{
		return null;
	}

	[Token(Token = "0x600039C")]
	[Address(RVA = "0x1889620", Offset = "0x1889620", VA = "0x1889620")]
	[DebuggerHidden]
	private IEnumerator SetTabToCompleted(Animator tabAnimator)
	{
		return null;
	}

	[Token(Token = "0x600039D")]
	[Address(RVA = "0x18882E0", Offset = "0x18882E0", VA = "0x18882E0")]
	private void UpdatePuzzleDescription()
	{
	}

	[Token(Token = "0x600039E")]
	[Address(RVA = "0x18884E0", Offset = "0x18884E0", VA = "0x18884E0")]
	private void UpdateChallengeLine()
	{
	}

	[Token(Token = "0x600039F")]
	[Address(RVA = "0x18868A4", Offset = "0x18868A4", VA = "0x18868A4")]
	private void HideChallengeLine()
	{
	}

	[Token(Token = "0x60003A0")]
	[Address(RVA = "0x1887EFC", Offset = "0x1887EFC", VA = "0x1887EFC")]
	private void UpdateProgress()
	{
	}

	[Token(Token = "0x60003A1")]
	[Address(RVA = "0x1887530", Offset = "0x1887530", VA = "0x1887530")]
	private void ShowPuzzleForTier(int tierNumber)
	{
	}

	[Token(Token = "0x60003A2")]
	[Address(RVA = "0x18898C8", Offset = "0x18898C8", VA = "0x18898C8")]
	private void OnLoadScene(ChallengeLine collectionsChallenge)
	{
	}

	[Token(Token = "0x60003A3")]
	[Address(RVA = "0x1887314", Offset = "0x1887314", VA = "0x1887314")]
	private bool IsSlotAvailable()
	{
		return default;
	}

	[Token(Token = "0x60003A4")]
	[Address(RVA = "0x18870AC", Offset = "0x18870AC", VA = "0x18870AC")]
	private bool IsSlotUnlocked()
	{
		return default;
	}

	[Token(Token = "0x60003A5")]
	[Address(RVA = "0x1887220", Offset = "0x1887220", VA = "0x1887220")]
	private bool IsSlotValid()
	{
		return default;
	}

	[Token(Token = "0x60003A6")]
	[Address(RVA = "0x18899D4", Offset = "0x18899D4", VA = "0x18899D4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81BACC", Offset = "0x81BACC")]
	private void _003CAwake_003Em__0()
	{
	}
}
