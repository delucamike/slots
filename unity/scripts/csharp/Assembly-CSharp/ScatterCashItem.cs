using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20002E6")]
public class ScatterCashItem : MonoBehaviour
{
	[Token(Token = "0x400114E")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private Text _scatterPayoutLabel;

	[Token(Token = "0x400114F")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private string _payoutMsgFormat;

	[Token(Token = "0x4001150")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Animator _scatterAnimator;

	[Token(Token = "0x4001151")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private string _triggerName;

	[Token(Token = "0x4001152")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private ActivationStateNotifier _scatterAnimActivationObject;

	[Token(Token = "0x4001153")]
	[FieldOffset(Offset = "0x40")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82F6C4", Offset = "0x82F6C4")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82F6C4", Offset = "0x82F6C4")]
	private Action<ScatterCashItem> m_OnScatterCashAnimationCompleted;

	[Token(Token = "0x4001154")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82F700", Offset = "0x82F700")]
	private static Action<ScatterCashItem> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x14000091")]
	public event Action<ScatterCashItem> OnScatterCashAnimationCompleted
	{
		[Token(Token = "0x6001203")]
		[Address(RVA = "0x963B4C", Offset = "0x963B4C", VA = "0x963B4C")]
		add
		{
		}
		[Token(Token = "0x6001204")]
		[Address(RVA = "0x963FB8", Offset = "0x963FB8", VA = "0x963FB8")]
		remove
		{
		}
	}

	[Token(Token = "0x6001202")]
	[Address(RVA = "0x963EEC", Offset = "0x963EEC", VA = "0x963EEC")]
	public ScatterCashItem()
	{
	}

	[Token(Token = "0x6001205")]
	[Address(RVA = "0x963C34", Offset = "0x963C34", VA = "0x963C34")]
	public void TriggerScatterCash(long payoutValue)
	{
	}

	[Token(Token = "0x6001206")]
	[Address(RVA = "0x9640A0", Offset = "0x9640A0", VA = "0x9640A0")]
	private void OnScatterAnimDisabledHandler()
	{
	}

	[Token(Token = "0x6001207")]
	[Address(RVA = "0x964154", Offset = "0x964154", VA = "0x964154")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82F710", Offset = "0x82F710")]
	private static void _003COnScatterCashAnimationCompleted_003Em__0(ScatterCashItem P_0)
	{
	}
}
