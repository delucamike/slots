using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20004B9")]
public class SymbolsTurnWildController : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x20004BA")]
	public class WildSymbolData
	{
		[Token(Token = "0x4001CF4")]
		[FieldOffset(Offset = "0x10")]
		public string WildSymbolID;

		[Token(Token = "0x4001CF5")]
		[FieldOffset(Offset = "0x18")]
		public string WildFlagName;

		[Token(Token = "0x6001D98")]
		[Address(RVA = "0xA5179C", Offset = "0xA5179C", VA = "0xA5179C")]
		public WildSymbolData()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20004BB")]
	public class WildSymbolSlot
	{
		[Token(Token = "0x4001CF6")]
		[FieldOffset(Offset = "0x10")]
		public string SymbolID;

		[Token(Token = "0x4001CF7")]
		[FieldOffset(Offset = "0x18")]
		public WildSymbolData SymbolTriggers;

		[Token(Token = "0x4001CF8")]
		[FieldOffset(Offset = "0x20")]
		public GameObject ActivationVFX;

		[Token(Token = "0x4001CF9")]
		[FieldOffset(Offset = "0x28")]
		public Transform SymbolAnchor;

		[Token(Token = "0x4001CFA")]
		[FieldOffset(Offset = "0x30")]
		public GameObject[] Diamonds;

		[Token(Token = "0x4001CFB")]
		[FieldOffset(Offset = "0x38")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8409BC", Offset = "0x8409BC")]
		[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8409BC", Offset = "0x8409BC")]
		private Action<WildSymbolSlot> m_OnWillBecomeWildForNextTrigger;

		[Token(Token = "0x4001CFC")]
		[FieldOffset(Offset = "0x40")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8409F8", Offset = "0x8409F8")]
		[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8409F8", Offset = "0x8409F8")]
		private Action m_OnAllDiamondsActivated;

		[Token(Token = "0x4001CFE")]
		[FieldOffset(Offset = "0x50")]
		private string _currentSymbolID;

		[Token(Token = "0x4001CFF")]
		[FieldOffset(Offset = "0x58")]
		private GameObject _currentSymbolGO;

		[Token(Token = "0x4001D00")]
		[FieldOffset(Offset = "0x60")]
		private bool _isAutoPlay;

		[Token(Token = "0x4001D01")]
		[FieldOffset(Offset = "0x0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x840A70", Offset = "0x840A70")]
		private static Action<WildSymbolSlot> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x4001D02")]
		[FieldOffset(Offset = "0x8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x840A80", Offset = "0x840A80")]
		private static Action _003C_003Ef__am_0024cache1;

		[Token(Token = "0x170002A8")]
		[field: Token(Token = "0x4001CFD")]
		[field: FieldOffset(Offset = "0x48")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x840A34", Offset = "0x840A34")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x840A34", Offset = "0x840A34")]
		public int CurrentDiamondIndex
		{
			[Token(Token = "0x6001D9E")]
			[Address(RVA = "0xA5178C", Offset = "0xA5178C", VA = "0xA5178C")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x840A90", Offset = "0x840A90")]
			get
			{
				return default;
			}
			[Token(Token = "0x6001D9F")]
			[Address(RVA = "0xA5194C", Offset = "0xA5194C", VA = "0xA5194C")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x840AA0", Offset = "0x840AA0")]
			private set
			{
			}
		}

		[Token(Token = "0x170002A9")]
		private bool WillBecomeWildForNextTrigger
		{
			[Token(Token = "0x6001DA0")]
			[Address(RVA = "0xA51954", Offset = "0xA51954", VA = "0xA51954")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x170002AA")]
		private bool HasAllDiamondsActivated
		{
			[Token(Token = "0x6001DA1")]
			[Address(RVA = "0xA5198C", Offset = "0xA5198C", VA = "0xA5198C")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x140000CC")]
		public event Action<WildSymbolSlot> OnWillBecomeWildForNextTrigger
		{
			[Token(Token = "0x6001D9A")]
			[Address(RVA = "0xA50CA0", Offset = "0xA50CA0", VA = "0xA50CA0")]
			add
			{
			}
			[Token(Token = "0x6001D9B")]
			[Address(RVA = "0xA5123C", Offset = "0xA5123C", VA = "0xA5123C")]
			remove
			{
			}
		}

		[Token(Token = "0x140000CD")]
		public event Action OnAllDiamondsActivated
		{
			[Token(Token = "0x6001D9C")]
			[Address(RVA = "0xA50D88", Offset = "0xA50D88", VA = "0xA50D88")]
			add
			{
			}
			[Token(Token = "0x6001D9D")]
			[Address(RVA = "0xA51324", Offset = "0xA51324", VA = "0xA51324")]
			remove
			{
			}
		}

		[Token(Token = "0x6001D99")]
		[Address(RVA = "0xA51804", Offset = "0xA51804", VA = "0xA51804")]
		public WildSymbolSlot()
		{
		}

		[Token(Token = "0x6001DA2")]
		[Address(RVA = "0xA50B7C", Offset = "0xA50B7C", VA = "0xA50B7C")]
		public void Reset(string sortingLayerName, int sortingOrderIncrement, bool isAutoPlay, ReelsController reelsController)
		{
		}

		[Token(Token = "0x6001DA3")]
		[Address(RVA = "0xA519C0", Offset = "0xA519C0", VA = "0xA519C0")]
		private void LoadSymbol(string symbolID, string sortingLayerName, int sortingOrderIncrement, ReelsController reelsController)
		{
		}

		[Token(Token = "0x6001DA4")]
		[Address(RVA = "0xA51D18", Offset = "0xA51D18", VA = "0xA51D18")]
		public void TriggerWildSymbol(bool shouldTrigger)
		{
		}

		[Token(Token = "0x6001DA5")]
		[Address(RVA = "0xA51534", Offset = "0xA51534", VA = "0xA51534")]
		public void ActivateNextDiamond()
		{
		}

		[Token(Token = "0x6001DA6")]
		[Address(RVA = "0xA51E54", Offset = "0xA51E54", VA = "0xA51E54")]
		private void ShowDiamond(int diamondIndex, bool shouldShow)
		{
		}

		[Token(Token = "0x6001DA7")]
		[Address(RVA = "0xA51F94", Offset = "0xA51F94", VA = "0xA51F94")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x840AB0", Offset = "0x840AB0")]
		private static void _003COnWillBecomeWildForNextTrigger_003Em__0(WildSymbolSlot P_0)
		{
		}

		[Token(Token = "0x6001DA8")]
		[Address(RVA = "0xA51F98", Offset = "0xA51F98", VA = "0xA51F98")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x840AC0", Offset = "0x840AC0")]
		private static void _003COnAllDiamondsActivated_003Em__1()
		{
		}
	}

	[Token(Token = "0x4001CEC")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8408E4", Offset = "0x8408E4")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8408E4", Offset = "0x8408E4")]
	private Action<WildSymbolSlot> m_OnSymbolWillBecomeWildForNextTrigger;

	[Token(Token = "0x4001CED")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private ReelSpaceVFXTarget _dummyTarget;

	[Token(Token = "0x4001CEE")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private WildSymbolSlot[] _wildSymbolSlots;

	[Token(Token = "0x4001CEF")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x840940", Offset = "0x840940")]
	private string _sortingLayerName;

	[Token(Token = "0x4001CF0")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private int _sortingOrderIncrement;

	[Token(Token = "0x4001CF1")]
	[FieldOffset(Offset = "0x3C")]
	private bool _isAutoPlay;

	[Token(Token = "0x4001CF2")]
	[FieldOffset(Offset = "0x40")]
	private int _currentWildSymbolSlot;

	[Token(Token = "0x4001CF3")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84099C", Offset = "0x84099C")]
	private static Action<WildSymbolSlot> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x170002A7")]
	public bool HasActivatedAllSymbols
	{
		[Token(Token = "0x6001D8E")]
		[Address(RVA = "0xA508EC", Offset = "0xA508EC", VA = "0xA508EC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x140000CB")]
	public event Action<WildSymbolSlot> OnSymbolWillBecomeWildForNextTrigger
	{
		[Token(Token = "0x6001D8C")]
		[Address(RVA = "0xA5071C", Offset = "0xA5071C", VA = "0xA5071C")]
		add
		{
		}
		[Token(Token = "0x6001D8D")]
		[Address(RVA = "0xA50804", Offset = "0xA50804", VA = "0xA50804")]
		remove
		{
		}
	}

	[Token(Token = "0x6001D8B")]
	[Address(RVA = "0xA50658", Offset = "0xA50658", VA = "0xA50658")]
	public SymbolsTurnWildController()
	{
	}

	[Token(Token = "0x6001D8F")]
	[Address(RVA = "0xA50920", Offset = "0xA50920", VA = "0xA50920")]
	public void InitializeController(SpinController spinController)
	{
	}

	[Token(Token = "0x6001D90")]
	[Address(RVA = "0xA5105C", Offset = "0xA5105C", VA = "0xA5105C")]
	public void ReleaseController()
	{
	}

	[Token(Token = "0x6001D91")]
	[Address(RVA = "0xA5140C", Offset = "0xA5140C", VA = "0xA5140C")]
	public void ActivateNextDiamond()
	{
	}

	[Token(Token = "0x6001D92")]
	[Address(RVA = "0xA514CC", Offset = "0xA514CC", VA = "0xA514CC")]
	private void ActivateDiamondAndUpdateTarget()
	{
	}

	[Token(Token = "0x6001D93")]
	[Address(RVA = "0xA51694", Offset = "0xA51694", VA = "0xA51694")]
	private void OnWillBecomeWildForNextTriggerHandler(WildSymbolSlot slot)
	{
	}

	[Token(Token = "0x6001D94")]
	[Address(RVA = "0xA5172C", Offset = "0xA5172C", VA = "0xA5172C")]
	private void OnAllDiamondsActivatedHandler()
	{
	}

	[Token(Token = "0x6001D95")]
	[Address(RVA = "0xA50E70", Offset = "0xA50E70", VA = "0xA50E70")]
	private void UpdateDummyTarget()
	{
	}

	[Token(Token = "0x6001D96")]
	[Address(RVA = "0xA51794", Offset = "0xA51794", VA = "0xA51794")]
	private void OnVFXAnimationCompletedHandler()
	{
	}

	[Token(Token = "0x6001D97")]
	[Address(RVA = "0xA51798", Offset = "0xA51798", VA = "0xA51798")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8409AC", Offset = "0x8409AC")]
	private static void _003COnSymbolWillBecomeWildForNextTrigger_003Em__0(WildSymbolSlot P_0)
	{
	}
}
