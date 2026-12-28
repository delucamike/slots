using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20003F2")]
public class UserInformationBar : MonoBehaviour
{
	[Token(Token = "0x4001782")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private GameObject _levelInfo;

	[Token(Token = "0x4001783")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private GameObject _buyButton;

	[Token(Token = "0x4001784")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private GameObject _creditsText;

	[Token(Token = "0x4001785")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private UICreditsBalanceController _creditsUI;

	[Token(Token = "0x4001786")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private UIXPController _xpController;

	[Token(Token = "0x4001787")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private Text _ellenPointsInfoTitle;

	[Token(Token = "0x4001788")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private Text _ellenPointsInfoDesc;

	[Token(Token = "0x400178A")]
	[FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x838950", Offset = "0x838950")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x838950", Offset = "0x838950")]
	private static Action m_sOnShopOpened;

	[Token(Token = "0x400178B")]
	[FieldOffset(Offset = "0x10")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83898C", Offset = "0x83898C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83898C", Offset = "0x83898C")]
	private static Action m_sOnShopClosed;

	[Token(Token = "0x400178C")]
	private const string _kOpenTriggerLevelInfo = "open";

	[Token(Token = "0x400178D")]
	private const string _kEllenPointsToolTipTitle = "EllenPoints_Max_tooltip_value";

	[Token(Token = "0x400178E")]
	private const string _kEllenPointsToolTipDescription = "EllenPoints_Max_tooltip_desc";

	[Token(Token = "0x400178F")]
	[FieldOffset(Offset = "0x50")]
	private Animator _levelInfoAnimator;

	[Token(Token = "0x17000274")]
	[field: Token(Token = "0x4001789")]
	[field: FieldOffset(Offset = "0x0")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x838914", Offset = "0x838914")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x838914", Offset = "0x838914")]
	public static UserInformationBar Instance
	{
		[Token(Token = "0x600187A")]
		[Address(RVA = "0x8D74EC", Offset = "0x8D74EC", VA = "0x8D74EC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8389C8", Offset = "0x8389C8")]
		get
		{
			return null;
		}
		[Token(Token = "0x600187B")]
		[Address(RVA = "0x8EC588", Offset = "0x8EC588", VA = "0x8EC588")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8389D8", Offset = "0x8389D8")]
		private set
		{
		}
	}

	[Token(Token = "0x140000AE")]
	public static event Action sOnShopOpened
	{
		[Token(Token = "0x600187C")]
		[Address(RVA = "0x8EC5DC", Offset = "0x8EC5DC", VA = "0x8EC5DC")]
		add
		{
		}
		[Token(Token = "0x600187D")]
		[Address(RVA = "0x8EC6E0", Offset = "0x8EC6E0", VA = "0x8EC6E0")]
		remove
		{
		}
	}

	[Token(Token = "0x140000AF")]
	public static event Action sOnShopClosed
	{
		[Token(Token = "0x600187E")]
		[Address(RVA = "0x8EC7E4", Offset = "0x8EC7E4", VA = "0x8EC7E4")]
		add
		{
		}
		[Token(Token = "0x600187F")]
		[Address(RVA = "0x8EC8E8", Offset = "0x8EC8E8", VA = "0x8EC8E8")]
		remove
		{
		}
	}

	[Token(Token = "0x6001879")]
	[Address(RVA = "0x8EC580", Offset = "0x8EC580", VA = "0x8EC580")]
	public UserInformationBar()
	{
	}

	[Token(Token = "0x6001880")]
	[Address(RVA = "0x8EC9EC", Offset = "0x8EC9EC", VA = "0x8EC9EC")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001881")]
	[Address(RVA = "0x8ECA8C", Offset = "0x8ECA8C", VA = "0x8ECA8C")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6001882")]
	[Address(RVA = "0x8ECFBC", Offset = "0x8ECFBC", VA = "0x8ECFBC")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6001883")]
	[Address(RVA = "0x8ED1B4", Offset = "0x8ED1B4", VA = "0x8ED1B4")]
	public void HideBuyButtonAndShowCredits()
	{
	}

	[Token(Token = "0x6001884")]
	[Address(RVA = "0x8ED2B0", Offset = "0x8ED2B0", VA = "0x8ED2B0")]
	private void OnShopOpenedHandler()
	{
	}

	[Token(Token = "0x6001885")]
	[Address(RVA = "0x8ED3BC", Offset = "0x8ED3BC", VA = "0x8ED3BC")]
	public void OnShopOpen()
	{
	}

	[Token(Token = "0x6001886")]
	[Address(RVA = "0x8ED474", Offset = "0x8ED474", VA = "0x8ED474")]
	private void OnShopClosedHandler()
	{
	}

	[Token(Token = "0x6001887")]
	[Address(RVA = "0x8D8130", Offset = "0x8D8130", VA = "0x8D8130")]
	public void ClearCredits()
	{
	}

	[Token(Token = "0x6001888")]
	[Address(RVA = "0x8D8160", Offset = "0x8D8160", VA = "0x8D8160")]
	public void BlockCredits()
	{
	}

	[Token(Token = "0x6001889")]
	[Address(RVA = "0x8D753C", Offset = "0x8D753C", VA = "0x8D753C")]
	public void UnblockCredits()
	{
	}

	[Token(Token = "0x600188A")]
	[Address(RVA = "0x8D7564", Offset = "0x8D7564", VA = "0x8D7564")]
	public void UpdateCredits()
	{
	}

	[Token(Token = "0x600188B")]
	[Address(RVA = "0x8ED580", Offset = "0x8ED580", VA = "0x8ED580")]
	public void SynchronizeCredits()
	{
	}

	[Token(Token = "0x600188C")]
	[Address(RVA = "0x8ED5CC", Offset = "0x8ED5CC", VA = "0x8ED5CC")]
	public void SetMoveToTargetXP(MoveToTarget moveToTarget)
	{
	}

	[Token(Token = "0x600188D")]
	[Address(RVA = "0x8ED5FC", Offset = "0x8ED5FC", VA = "0x8ED5FC")]
	private void UpdateEllenPoints(long updatedBalance)
	{
	}
}
