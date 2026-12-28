using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x200005D")]
public class CollectionsController : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x200005E")]
	public struct WorldPage
	{
		[Token(Token = "0x400023C")]
		[FieldOffset(Offset = "0x0")]
		public string WorldId;

		[Token(Token = "0x400023D")]
		[FieldOffset(Offset = "0x8")]
		public GameObject FrameDefaultState;

		[Token(Token = "0x400023E")]
		[FieldOffset(Offset = "0x10")]
		public GameObject FrameHighlightedState;
	}

	[Token(Token = "0x2000A6C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81B364", Offset = "0x81B364")]
	private sealed class _003CLockPiece_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40033F8")]
		[FieldOffset(Offset = "0x10")]
		internal int pieceIndex;

		[Token(Token = "0x40033F9")]
		[FieldOffset(Offset = "0x18")]
		internal CollectionsController _0024this;

		[Token(Token = "0x40033FA")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x40033FB")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40033FC")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x170008EF")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60048F9")]
			[Address(RVA = "0x93FFBC", Offset = "0x93FFBC", VA = "0x93FFBC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170008F0")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60048FA")]
			[Address(RVA = "0x93FFC4", Offset = "0x93FFC4", VA = "0x93FFC4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60048F7")]
		[Address(RVA = "0x93FBF8", Offset = "0x93FBF8", VA = "0x93FBF8")]
		[DebuggerHidden]
		public _003CLockPiece_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60048F8")]
		[Address(RVA = "0x93FF14", Offset = "0x93FF14", VA = "0x93FF14", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60048FB")]
		[Address(RVA = "0x93FFCC", Offset = "0x93FFCC", VA = "0x93FFCC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60048FC")]
		[Address(RVA = "0x93FFE0", Offset = "0x93FFE0", VA = "0x93FFE0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000A6D")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81B3C4", Offset = "0x81B3C4")]
	private sealed class _003CUnlockPiece_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40033FD")]
		[FieldOffset(Offset = "0x10")]
		internal int pieceIndex;

		[Token(Token = "0x40033FE")]
		[FieldOffset(Offset = "0x18")]
		internal CollectionsController _0024this;

		[Token(Token = "0x40033FF")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003400")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003401")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x170008F1")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60048FF")]
			[Address(RVA = "0x9400EC", Offset = "0x9400EC", VA = "0x9400EC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170008F2")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004900")]
			[Address(RVA = "0x9400F4", Offset = "0x9400F4", VA = "0x9400F4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60048FD")]
		[Address(RVA = "0x93FC8C", Offset = "0x93FC8C", VA = "0x93FC8C")]
		[DebuggerHidden]
		public _003CUnlockPiece_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x60048FE")]
		[Address(RVA = "0x940044", Offset = "0x940044", VA = "0x940044", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004901")]
		[Address(RVA = "0x9400FC", Offset = "0x9400FC", VA = "0x9400FC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004902")]
		[Address(RVA = "0x940110", Offset = "0x940110", VA = "0x940110", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000A6E")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81B424", Offset = "0x81B424")]
	private sealed class _003CCompletePuzzle_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003402")]
		[FieldOffset(Offset = "0x10")]
		internal CollectionsController _0024this;

		[Token(Token = "0x4003403")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003404")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003405")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x170008F3")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004905")]
			[Address(RVA = "0x93FE8C", Offset = "0x93FE8C", VA = "0x93FE8C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170008F4")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004906")]
			[Address(RVA = "0x93FE94", Offset = "0x93FE94", VA = "0x93FE94", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004903")]
		[Address(RVA = "0x93FD00", Offset = "0x93FD00", VA = "0x93FD00")]
		[DebuggerHidden]
		public _003CCompletePuzzle_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6004904")]
		[Address(RVA = "0x93FDF4", Offset = "0x93FDF4", VA = "0x93FDF4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004907")]
		[Address(RVA = "0x93FE9C", Offset = "0x93FE9C", VA = "0x93FE9C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004908")]
		[Address(RVA = "0x93FEB0", Offset = "0x93FEB0", VA = "0x93FEB0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400022E")]
	[FieldOffset(Offset = "0x18")]
	public GameObject CollectionTitle;

	[Token(Token = "0x400022F")]
	[FieldOffset(Offset = "0x20")]
	public GameObject CollectionSubitle;

	[Token(Token = "0x4000230")]
	[FieldOffset(Offset = "0x28")]
	public CollectionsWorldSelector WorldSelector;

	[Token(Token = "0x4000231")]
	[FieldOffset(Offset = "0x30")]
	public WorldPage[] WorldPages;

	[Token(Token = "0x4000232")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private HorizontalLayoutGroup _scrollViewContentLayoutGroup;

	[Token(Token = "0x4000233")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private WorldCollection _currentWorld;

	[Token(Token = "0x4000234")]
	[FieldOffset(Offset = "0x48")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81B2BC", Offset = "0x81B2BC")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81B2BC", Offset = "0x81B2BC")]
	private Action m_OnWorldSelectorOpened;

	[Token(Token = "0x4000235")]
	[FieldOffset(Offset = "0x50")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81B2F8", Offset = "0x81B2F8")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81B2F8", Offset = "0x81B2F8")]
	private Action m_OnClosePressed;

	[Token(Token = "0x4000236")]
	[FieldOffset(Offset = "0x58")]
	private int _worldIndex;

	[Token(Token = "0x4000237")]
	[FieldOffset(Offset = "0x5C")]
	private int _slotIndex;

	[Token(Token = "0x4000238")]
	[FieldOffset(Offset = "0x60")]
	private bool _isInUnlockSequence;

	[Token(Token = "0x4000239")]
	[FieldOffset(Offset = "0x68")]
	private Text _collectionSubtitle;

	[Token(Token = "0x400023A")]
	[FieldOffset(Offset = "0x70")]
	private SlotDatabase _slotDatabase;

	[Token(Token = "0x400023B")]
	[FieldOffset(Offset = "0x78")]
	private UIPanelController _uiPanelController;

	[Token(Token = "0x1700003F")]
	public int WorldIndex
	{
		[Token(Token = "0x6000348")]
		[Address(RVA = "0x93ED64", Offset = "0x93ED64", VA = "0x93ED64")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000349")]
		[Address(RVA = "0x93ED6C", Offset = "0x93ED6C", VA = "0x93ED6C")]
		set
		{
		}
	}

	[Token(Token = "0x17000040")]
	public int SlotIndex
	{
		[Token(Token = "0x600034A")]
		[Address(RVA = "0x93EFA4", Offset = "0x93EFA4", VA = "0x93EFA4")]
		get
		{
			return default;
		}
		[Token(Token = "0x600034B")]
		[Address(RVA = "0x93EFAC", Offset = "0x93EFAC", VA = "0x93EFAC")]
		set
		{
		}
	}

	[Token(Token = "0x14000041")]
	public event Action OnWorldSelectorOpened
	{
		[Token(Token = "0x6000344")]
		[Address(RVA = "0x93E9C4", Offset = "0x93E9C4", VA = "0x93E9C4")]
		add
		{
		}
		[Token(Token = "0x6000345")]
		[Address(RVA = "0x93EAAC", Offset = "0x93EAAC", VA = "0x93EAAC")]
		remove
		{
		}
	}

	[Token(Token = "0x14000042")]
	public event Action OnClosePressed
	{
		[Token(Token = "0x6000346")]
		[Address(RVA = "0x93EB94", Offset = "0x93EB94", VA = "0x93EB94")]
		add
		{
		}
		[Token(Token = "0x6000347")]
		[Address(RVA = "0x93EC7C", Offset = "0x93EC7C", VA = "0x93EC7C")]
		remove
		{
		}
	}

	[Token(Token = "0x6000343")]
	[Address(RVA = "0x93E9BC", Offset = "0x93E9BC", VA = "0x93E9BC")]
	public CollectionsController()
	{
	}

	[Token(Token = "0x600034C")]
	[Address(RVA = "0x93EFB4", Offset = "0x93EFB4", VA = "0x93EFB4")]
	private void Awake()
	{
	}

	[Token(Token = "0x600034D")]
	[Address(RVA = "0x93F120", Offset = "0x93F120", VA = "0x93F120")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x600034E")]
	[Address(RVA = "0x93F200", Offset = "0x93F200", VA = "0x93F200")]
	public void Initialize(bool isUnlockSequence)
	{
	}

	[Token(Token = "0x600034F")]
	[Address(RVA = "0x93F458", Offset = "0x93F458", VA = "0x93F458")]
	private void OnClosePress()
	{
	}

	[Token(Token = "0x6000350")]
	[Address(RVA = "0x93F4C8", Offset = "0x93F4C8", VA = "0x93F4C8")]
	public void PreviousWorld()
	{
	}

	[Token(Token = "0x6000351")]
	[Address(RVA = "0x93F4F4", Offset = "0x93F4F4", VA = "0x93F4F4")]
	public void NextWorld()
	{
	}

	[Token(Token = "0x6000352")]
	[Address(RVA = "0x93F520", Offset = "0x93F520", VA = "0x93F520")]
	public void PreviousSlot()
	{
	}

	[Token(Token = "0x6000353")]
	[Address(RVA = "0x93F530", Offset = "0x93F530", VA = "0x93F530")]
	public void NextSlot()
	{
	}

	[Token(Token = "0x6000354")]
	[Address(RVA = "0x93F540", Offset = "0x93F540", VA = "0x93F540")]
	public void JumpToWorld(int worldIndex)
	{
	}

	[Token(Token = "0x6000355")]
	[Address(RVA = "0x93F424", Offset = "0x93F424", VA = "0x93F424")]
	private void JumpToSlot(string slotId)
	{
	}

	[Token(Token = "0x6000356")]
	[Address(RVA = "0x93EDE0", Offset = "0x93EDE0", VA = "0x93EDE0")]
	public void UpdateWorld()
	{
	}

	[Token(Token = "0x6000357")]
	[Address(RVA = "0x93F924", Offset = "0x93F924", VA = "0x93F924")]
	public void ToggleWorldSelectorMenu()
	{
	}

	[Token(Token = "0x6000358")]
	[Address(RVA = "0x93FB40", Offset = "0x93FB40", VA = "0x93FB40")]
	public void SkipUnlockSequence()
	{
	}

	[Token(Token = "0x6000359")]
	[Address(RVA = "0x93FB6C", Offset = "0x93FB6C", VA = "0x93FB6C")]
	[DebuggerHidden]
	public IEnumerator LockPiece(int pieceIndex)
	{
		return null;
	}

	[Token(Token = "0x600035A")]
	[Address(RVA = "0x93FC00", Offset = "0x93FC00", VA = "0x93FC00")]
	[DebuggerHidden]
	public IEnumerator UnlockPiece(int pieceIndex)
	{
		return null;
	}

	[Token(Token = "0x600035B")]
	[Address(RVA = "0x93FC94", Offset = "0x93FC94", VA = "0x93FC94")]
	[DebuggerHidden]
	public IEnumerator CompletePuzzle()
	{
		return null;
	}

	[Token(Token = "0x600035C")]
	[Address(RVA = "0x93FD08", Offset = "0x93FD08", VA = "0x93FD08")]
	public void ActivateContinueButton()
	{
	}

	[Token(Token = "0x600035D")]
	[Address(RVA = "0x93FD34", Offset = "0x93FD34", VA = "0x93FD34")]
	public bool IsShowingLastSection()
	{
		return default;
	}

	[Token(Token = "0x600035E")]
	[Address(RVA = "0x93FD60", Offset = "0x93FD60", VA = "0x93FD60")]
	public void ShowCoinsVFX()
	{
	}

	[Token(Token = "0x600035F")]
	[Address(RVA = "0x93FD8C", Offset = "0x93FD8C", VA = "0x93FD8C")]
	public void SetTabToCompleted(int tierNumber)
	{
	}

	[Token(Token = "0x6000360")]
	[Address(RVA = "0x93FDC0", Offset = "0x93FDC0", VA = "0x93FDC0")]
	public Sprite GetBadgeFromSlotCollection(string slotId)
	{
		return null;
	}

	[Token(Token = "0x6000361")]
	[Address(RVA = "0x93FA7C", Offset = "0x93FA7C", VA = "0x93FA7C")]
	private void UpdateWorldsState()
	{
	}
}
