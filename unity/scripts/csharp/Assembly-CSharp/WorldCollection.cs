using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000065")]
public class WorldCollection : MonoBehaviour
{
	[Token(Token = "0x2000A83")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81C064", Offset = "0x81C064")]
	private sealed class _003CLoadSlotCollections_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003463")]
		[FieldOffset(Offset = "0x10")]
		internal SlotDatabase _003CslotDatabase_003E__0;

		[Token(Token = "0x4003464")]
		[FieldOffset(Offset = "0x18")]
		internal TieredCollectionsData _003CcollectionsData_003E__0;

		[Token(Token = "0x4003465")]
		[FieldOffset(Offset = "0x20")]
		internal SlotDatabase.WorldData _003CworldData_003E__0;

		[Token(Token = "0x4003466")]
		[FieldOffset(Offset = "0x28")]
		internal string _003CcurrentSlotId_003E__0;

		[Token(Token = "0x4003467")]
		[FieldOffset(Offset = "0x30")]
		internal Dictionary<string, SlotDatabase.SlotData>.Enumerator _0024locvar0;

		[Token(Token = "0x4003468")]
		[FieldOffset(Offset = "0x50")]
		internal KeyValuePair<string, SlotDatabase.SlotData> _003CslotData_003E__1;

		[Token(Token = "0x4003469")]
		[FieldOffset(Offset = "0x60")]
		internal bool isUnlockSequence;

		[Token(Token = "0x400346A")]
		[FieldOffset(Offset = "0x68")]
		internal GameObject _003Cslot_003E__2;

		[Token(Token = "0x400346B")]
		[FieldOffset(Offset = "0x70")]
		internal SlotCollection _003CslotCollection_003E__2;

		[Token(Token = "0x400346C")]
		[FieldOffset(Offset = "0x78")]
		internal string _003CslotId_003E__2;

		[Token(Token = "0x400346D")]
		[FieldOffset(Offset = "0x80")]
		internal List<SlotDatabase.UnlockCondition> _003CunlockConditions_003E__2;

		[Token(Token = "0x400346E")]
		[FieldOffset(Offset = "0x88")]
		internal List<SlotCollection>.Enumerator _0024locvar1;

		[Token(Token = "0x400346F")]
		[FieldOffset(Offset = "0xA0")]
		internal SlotCollection _003Cslot_003E__3;

		[Token(Token = "0x4003470")]
		[FieldOffset(Offset = "0xA8")]
		internal WorldCollection _0024this;

		[Token(Token = "0x4003471")]
		[FieldOffset(Offset = "0xB0")]
		internal object _0024current;

		[Token(Token = "0x4003472")]
		[FieldOffset(Offset = "0xB8")]
		internal bool _0024disposing;

		[Token(Token = "0x4003473")]
		[FieldOffset(Offset = "0xBC")]
		internal int _0024PC;

		[Token(Token = "0x4003474")]
		[FieldOffset(Offset = "0x0")]
		private static Predicate<SlotDatabase.UnlockCondition> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x4003475")]
		[FieldOffset(Offset = "0x8")]
		private static Predicate<SlotDatabase.UnlockCondition> _003C_003Ef__am_0024cache1;

		[Token(Token = "0x4003476")]
		[FieldOffset(Offset = "0x10")]
		private static Predicate<SlotDatabase.UnlockCondition> _003C_003Ef__am_0024cache2;

		[Token(Token = "0x1700090F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004968")]
			[Address(RVA = "0x1764408", Offset = "0x1764408", VA = "0x1764408", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000910")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004969")]
			[Address(RVA = "0x1764410", Offset = "0x1764410", VA = "0x1764410", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004966")]
		[Address(RVA = "0x1763908", Offset = "0x1763908", VA = "0x1763908")]
		[DebuggerHidden]
		public _003CLoadSlotCollections_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004967")]
		[Address(RVA = "0x1763910", Offset = "0x1763910", VA = "0x1763910", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600496A")]
		[Address(RVA = "0x1764418", Offset = "0x1764418", VA = "0x1764418", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600496B")]
		[Address(RVA = "0x17644C8", Offset = "0x17644C8", VA = "0x17644C8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x600496C")]
		[Address(RVA = "0x176452C", Offset = "0x176452C", VA = "0x176452C")]
		private static bool _003C_003Em__0(SlotDatabase.UnlockCondition u)
		{
			return default;
		}

		[Token(Token = "0x600496D")]
		[Address(RVA = "0x1764538", Offset = "0x1764538", VA = "0x1764538")]
		private static bool _003C_003Em__1(SlotDatabase.UnlockCondition u)
		{
			return default;
		}

		[Token(Token = "0x600496E")]
		[Address(RVA = "0x1764544", Offset = "0x1764544", VA = "0x1764544")]
		private static bool _003C_003Em__2(SlotDatabase.UnlockCondition u)
		{
			return default;
		}
	}

	[Token(Token = "0x2000A84")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81C0C4", Offset = "0x81C0C4")]
	private sealed class _003CLockPiece_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003477")]
		[FieldOffset(Offset = "0x10")]
		internal SlotCollection _003CslotCollection_003E__0;

		[Token(Token = "0x4003478")]
		[FieldOffset(Offset = "0x18")]
		internal int pieceIndex;

		[Token(Token = "0x4003479")]
		[FieldOffset(Offset = "0x20")]
		internal WorldCollection _0024this;

		[Token(Token = "0x400347A")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x400347B")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x400347C")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000911")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004971")]
			[Address(RVA = "0x17646DC", Offset = "0x17646DC", VA = "0x17646DC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000912")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004972")]
			[Address(RVA = "0x17646E4", Offset = "0x17646E4", VA = "0x17646E4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600496F")]
		[Address(RVA = "0x1764550", Offset = "0x1764550", VA = "0x1764550")]
		[DebuggerHidden]
		public _003CLockPiece_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004970")]
		[Address(RVA = "0x1764558", Offset = "0x1764558", VA = "0x1764558", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004973")]
		[Address(RVA = "0x17646EC", Offset = "0x17646EC", VA = "0x17646EC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004974")]
		[Address(RVA = "0x1764700", Offset = "0x1764700", VA = "0x1764700", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6004975")]
		[Address(RVA = "0x1764764", Offset = "0x1764764", VA = "0x1764764")]
		internal bool _003C_003Em__0(SlotCollection s)
		{
			return default;
		}
	}

	[Token(Token = "0x2000A85")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81C124", Offset = "0x81C124")]
	private sealed class _003CUnlockPiece_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400347D")]
		[FieldOffset(Offset = "0x10")]
		internal SlotCollection _003CslotCollection_003E__0;

		[Token(Token = "0x400347E")]
		[FieldOffset(Offset = "0x18")]
		internal int pieceIndex;

		[Token(Token = "0x400347F")]
		[FieldOffset(Offset = "0x20")]
		internal WorldCollection _0024this;

		[Token(Token = "0x4003480")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4003481")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4003482")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000913")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004978")]
			[Address(RVA = "0x1764CC4", Offset = "0x1764CC4", VA = "0x1764CC4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000914")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004979")]
			[Address(RVA = "0x1764CCC", Offset = "0x1764CCC", VA = "0x1764CCC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004976")]
		[Address(RVA = "0x1764B04", Offset = "0x1764B04", VA = "0x1764B04")]
		[DebuggerHidden]
		public _003CUnlockPiece_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6004977")]
		[Address(RVA = "0x1764B0C", Offset = "0x1764B0C", VA = "0x1764B0C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600497A")]
		[Address(RVA = "0x1764CD4", Offset = "0x1764CD4", VA = "0x1764CD4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600497B")]
		[Address(RVA = "0x1764CE8", Offset = "0x1764CE8", VA = "0x1764CE8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x600497C")]
		[Address(RVA = "0x1764D4C", Offset = "0x1764D4C", VA = "0x1764D4C")]
		internal bool _003C_003Em__0(SlotCollection s)
		{
			return default;
		}
	}

	[Token(Token = "0x2000A86")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81C184", Offset = "0x81C184")]
	private sealed class _003CCompletePuzzle_003Ec__Iterator3 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003483")]
		[FieldOffset(Offset = "0x10")]
		internal SlotCollection _003CslotCollection_003E__0;

		[Token(Token = "0x4003484")]
		[FieldOffset(Offset = "0x18")]
		internal WorldCollection _0024this;

		[Token(Token = "0x4003485")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003486")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003487")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000915")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600497F")]
			[Address(RVA = "0x1763694", Offset = "0x1763694", VA = "0x1763694", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000916")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004980")]
			[Address(RVA = "0x176369C", Offset = "0x176369C", VA = "0x176369C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600497D")]
		[Address(RVA = "0x1763520", Offset = "0x1763520", VA = "0x1763520")]
		[DebuggerHidden]
		public _003CCompletePuzzle_003Ec__Iterator3()
		{
		}

		[Token(Token = "0x600497E")]
		[Address(RVA = "0x1763528", Offset = "0x1763528", VA = "0x1763528", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004981")]
		[Address(RVA = "0x17636A4", Offset = "0x17636A4", VA = "0x17636A4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004982")]
		[Address(RVA = "0x17636B8", Offset = "0x17636B8", VA = "0x17636B8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6004983")]
		[Address(RVA = "0x176371C", Offset = "0x176371C", VA = "0x176371C")]
		internal bool _003C_003Em__0(SlotCollection s)
		{
			return default;
		}
	}

	[Token(Token = "0x2000A89")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81C204", Offset = "0x81C204")]
	private sealed class _003CMoveScrollViewOnSlot_003Ec__Iterator4 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400348A")]
		[FieldOffset(Offset = "0x10")]
		internal Vector2 _003Cpos_003E__0;

		[Token(Token = "0x400348B")]
		[FieldOffset(Offset = "0x18")]
		internal int slotIdx;

		[Token(Token = "0x400348C")]
		[FieldOffset(Offset = "0x20")]
		internal WorldCollection _0024this;

		[Token(Token = "0x400348D")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x400348E")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x400348F")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000917")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600498A")]
			[Address(RVA = "0x1764A7C", Offset = "0x1764A7C", VA = "0x1764A7C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000918")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600498B")]
			[Address(RVA = "0x1764A84", Offset = "0x1764A84", VA = "0x1764A84", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004988")]
		[Address(RVA = "0x1764808", Offset = "0x1764808", VA = "0x1764808")]
		[DebuggerHidden]
		public _003CMoveScrollViewOnSlot_003Ec__Iterator4()
		{
		}

		[Token(Token = "0x6004989")]
		[Address(RVA = "0x1764810", Offset = "0x1764810", VA = "0x1764810", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600498C")]
		[Address(RVA = "0x1764A8C", Offset = "0x1764A8C", VA = "0x1764A8C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600498D")]
		[Address(RVA = "0x1764AA0", Offset = "0x1764AA0", VA = "0x1764AA0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000297")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private GameObject _slotCollectionPrefab;

	[Token(Token = "0x4000298")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private ScrollRect _scrollRect;

	[Token(Token = "0x4000299")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private CollectionsScrollViewNavigationArrow _scrollNav;

	[Token(Token = "0x400029A")]
	[FieldOffset(Offset = "0x30")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81BF4C", Offset = "0x81BF4C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81BF4C", Offset = "0x81BF4C")]
	private Action m_OnPlaySlotPressed;

	[Token(Token = "0x400029B")]
	[FieldOffset(Offset = "0x38")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81BF88", Offset = "0x81BF88")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81BF88", Offset = "0x81BF88")]
	private Action m_OnCloseSlotPressed;

	[Token(Token = "0x400029C")]
	[FieldOffset(Offset = "0x40")]
	private bool _slotsLoaded;

	[Token(Token = "0x400029D")]
	[FieldOffset(Offset = "0x41")]
	private bool _skipUnlockSequence;

	[Token(Token = "0x400029E")]
	[FieldOffset(Offset = "0x42")]
	private bool _isLoadingCollection;

	[Token(Token = "0x400029F")]
	[FieldOffset(Offset = "0x44")]
	private int _originalChildrenCount;

	[Token(Token = "0x40002A0")]
	[FieldOffset(Offset = "0x48")]
	private string _currentSlotId;

	[Token(Token = "0x40002A1")]
	[FieldOffset(Offset = "0x50")]
	private string _worldId;

	[Token(Token = "0x40002A2")]
	[FieldOffset(Offset = "0x58")]
	private List<SlotCollection> _slotsCollection;

	[Token(Token = "0x40002A3")]
	[FieldOffset(Offset = "0x60")]
	private HorizontalLayoutGroup _layoutGroup;

	[Token(Token = "0x40002A4")]
	[FieldOffset(Offset = "0x68")]
	private SimpleRoutine _loadSlotsRoutine;

	[Token(Token = "0x14000045")]
	public event Action OnPlaySlotPressed
	{
		[Token(Token = "0x60003A9")]
		[Address(RVA = "0x9F0ACC", Offset = "0x9F0ACC", VA = "0x9F0ACC")]
		add
		{
		}
		[Token(Token = "0x60003AA")]
		[Address(RVA = "0x9F0BB4", Offset = "0x9F0BB4", VA = "0x9F0BB4")]
		remove
		{
		}
	}

	[Token(Token = "0x14000046")]
	public event Action OnCloseSlotPressed
	{
		[Token(Token = "0x60003AB")]
		[Address(RVA = "0x9F0C9C", Offset = "0x9F0C9C", VA = "0x9F0C9C")]
		add
		{
		}
		[Token(Token = "0x60003AC")]
		[Address(RVA = "0x9F0D84", Offset = "0x9F0D84", VA = "0x9F0D84")]
		remove
		{
		}
	}

	[Token(Token = "0x60003A8")]
	[Address(RVA = "0x9F0AC4", Offset = "0x9F0AC4", VA = "0x9F0AC4")]
	public WorldCollection()
	{
	}

	[Token(Token = "0x60003AD")]
	[Address(RVA = "0x9F0E6C", Offset = "0x9F0E6C", VA = "0x9F0E6C")]
	private void Awake()
	{
	}

	[Token(Token = "0x60003AE")]
	[Address(RVA = "0x9F0F20", Offset = "0x9F0F20", VA = "0x9F0F20")]
	public void Initialize(string worldId, bool isUnlockSequence)
	{
	}

	[Token(Token = "0x60003AF")]
	[Address(RVA = "0x9F108C", Offset = "0x9F108C", VA = "0x9F108C")]
	public void JumpToSlot(string slotId)
	{
	}

	[Token(Token = "0x60003B0")]
	[Address(RVA = "0x9F0FF8", Offset = "0x9F0FF8", VA = "0x9F0FF8")]
	[DebuggerHidden]
	private IEnumerator LoadSlotCollections(bool isUnlockSequence)
	{
		return null;
	}

	[Token(Token = "0x60003B1")]
	[Address(RVA = "0x9F1094", Offset = "0x9F1094", VA = "0x9F1094")]
	public void UnloadSlotCollections()
	{
	}

	[Token(Token = "0x60003B2")]
	[Address(RVA = "0x9F129C", Offset = "0x9F129C", VA = "0x9F129C")]
	[DebuggerHidden]
	public IEnumerator LockPiece(int pieceIndex)
	{
		return null;
	}

	[Token(Token = "0x60003B3")]
	[Address(RVA = "0x9F1328", Offset = "0x9F1328", VA = "0x9F1328")]
	public void SkipUnlockSequence()
	{
	}

	[Token(Token = "0x60003B4")]
	[Address(RVA = "0x9F144C", Offset = "0x9F144C", VA = "0x9F144C")]
	[DebuggerHidden]
	public IEnumerator UnlockPiece(int pieceIndex)
	{
		return null;
	}

	[Token(Token = "0x60003B5")]
	[Address(RVA = "0x9F14D8", Offset = "0x9F14D8", VA = "0x9F14D8")]
	[DebuggerHidden]
	public IEnumerator CompletePuzzle()
	{
		return null;
	}

	[Token(Token = "0x60003B6")]
	[Address(RVA = "0x9F1544", Offset = "0x9F1544", VA = "0x9F1544")]
	public void ActivateContinueButton()
	{
	}

	[Token(Token = "0x60003B7")]
	[Address(RVA = "0x9F164C", Offset = "0x9F164C", VA = "0x9F164C")]
	public bool IsShowingLastSection()
	{
		return default;
	}

	[Token(Token = "0x60003B8")]
	[Address(RVA = "0x9F1758", Offset = "0x9F1758", VA = "0x9F1758")]
	public void ShowCoinsVFX()
	{
	}

	[Token(Token = "0x60003B9")]
	[Address(RVA = "0x9F1860", Offset = "0x9F1860", VA = "0x9F1860")]
	public void SetTabToCompleted(int tierNumber)
	{
	}

	[Token(Token = "0x60003BA")]
	[Address(RVA = "0x9F197C", Offset = "0x9F197C", VA = "0x9F197C")]
	public Sprite GetBadgeFromSlotCollection(string slotId)
	{
		return null;
	}

	[Token(Token = "0x60003BB")]
	[Address(RVA = "0x9F1AB4", Offset = "0x9F1AB4", VA = "0x9F1AB4")]
	private int GetSlotIndex(string slotId)
	{
		return default;
	}

	[Token(Token = "0x60003BC")]
	[Address(RVA = "0x9F1B8C", Offset = "0x9F1B8C", VA = "0x9F1B8C")]
	private void OnPlaySlotPress()
	{
	}

	[Token(Token = "0x60003BD")]
	[Address(RVA = "0x9F1BFC", Offset = "0x9F1BFC", VA = "0x9F1BFC")]
	private void OnCloseSlotPress()
	{
	}

	[Token(Token = "0x60003BE")]
	[Address(RVA = "0x9F1C6C", Offset = "0x9F1C6C", VA = "0x9F1C6C")]
	[DebuggerHidden]
	private IEnumerator MoveScrollViewOnSlot(int slotIdx)
	{
		return null;
	}

	[Token(Token = "0x60003BF")]
	[Address(RVA = "0x9F1CF8", Offset = "0x9F1CF8", VA = "0x9F1CF8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81C014", Offset = "0x81C014")]
	private bool _003CSkipUnlockSequence_003Em__0(SlotCollection s)
	{
		return default;
	}

	[Token(Token = "0x60003C0")]
	[Address(RVA = "0x9F1D94", Offset = "0x9F1D94", VA = "0x9F1D94")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81C024", Offset = "0x81C024")]
	private bool _003CActivateContinueButton_003Em__1(SlotCollection s)
	{
		return default;
	}

	[Token(Token = "0x60003C1")]
	[Address(RVA = "0x9F1E30", Offset = "0x9F1E30", VA = "0x9F1E30")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81C034", Offset = "0x81C034")]
	private bool _003CIsShowingLastSection_003Em__2(SlotCollection s)
	{
		return default;
	}

	[Token(Token = "0x60003C2")]
	[Address(RVA = "0x9F1ECC", Offset = "0x9F1ECC", VA = "0x9F1ECC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81C044", Offset = "0x81C044")]
	private bool _003CShowCoinsVFX_003Em__3(SlotCollection s)
	{
		return default;
	}

	[Token(Token = "0x60003C3")]
	[Address(RVA = "0x9F1F68", Offset = "0x9F1F68", VA = "0x9F1F68")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81C054", Offset = "0x81C054")]
	private bool _003CSetTabToCompleted_003Em__4(SlotCollection s)
	{
		return default;
	}
}
