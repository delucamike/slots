using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;
using _DDI.Animation;

[Token(Token = "0x20004C9")]
public abstract class UICurrencyBalanceController : MonoBehaviour
{
	[Token(Token = "0x4001D36")]
	[FieldOffset(Offset = "0x18")]
	public Text TextComponent;

	[Token(Token = "0x4001D37")]
	[FieldOffset(Offset = "0x20")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x840FC4", Offset = "0x840FC4")]
	[SerializeField]
	private bool _shouldAnimateTextWithIncrease;

	[Token(Token = "0x4001D38")]
	[FieldOffset(Offset = "0x21")]
	[SerializeField]
	private bool _shouldAnimateTextWithDecrease;

	[Token(Token = "0x4001D39")]
	[FieldOffset(Offset = "0x28")]
	private UICounter _incrementCounter;

	[Token(Token = "0x4001D3A")]
	[FieldOffset(Offset = "0x30")]
	private long _lastBalance;

	[Token(Token = "0x4001D3B")]
	[FieldOffset(Offset = "0x38")]
	private long _displayedBalance;

	[Token(Token = "0x4001D3C")]
	[FieldOffset(Offset = "0x40")]
	private bool _blockUpdate;

	[Token(Token = "0x4001D3D")]
	[FieldOffset(Offset = "0x41")]
	private bool _initiated;

	[Token(Token = "0x6001DDD")]
	[Address(RVA = "0x8DA0CC", Offset = "0x8DA0CC", VA = "0x8DA0CC")]
	protected UICurrencyBalanceController()
	{
	}

	[Token(Token = "0x6001DDE")]
	protected abstract long GetBalance();

	[Token(Token = "0x6001DDF")]
	protected abstract void BindUserState();

	[Token(Token = "0x6001DE0")]
	protected abstract void UnbindUserState();

	[Token(Token = "0x6001DE1")]
	[Address(RVA = "0x8DA400", Offset = "0x8DA400", VA = "0x8DA400", Slot = "7")]
	protected virtual void Awake()
	{
	}

	[Token(Token = "0x6001DE2")]
	[Address(RVA = "0x8DA4B0", Offset = "0x8DA4B0", VA = "0x8DA4B0", Slot = "8")]
	protected virtual void OnEnable()
	{
	}

	[Token(Token = "0x6001DE3")]
	[Address(RVA = "0x8DA534", Offset = "0x8DA534", VA = "0x8DA534")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6001DE4")]
	[Address(RVA = "0x8DA468", Offset = "0x8DA468", VA = "0x8DA468")]
	private void SetInitialBalance()
	{
	}

	[Token(Token = "0x6001DE5")]
	[Address(RVA = "0x8DA7B8", Offset = "0x8DA7B8", VA = "0x8DA7B8")]
	protected void SetBalance(long balance)
	{
	}

	[Token(Token = "0x6001DE6")]
	[Address(RVA = "0x8DA508", Offset = "0x8DA508", VA = "0x8DA508")]
	public void Synchronize(long balance, bool useAnimation = true)
	{
	}

	[Token(Token = "0x6001DE7")]
	[Address(RVA = "0x8DA808", Offset = "0x8DA808", VA = "0x8DA808")]
	public void ForceClear()
	{
	}

	[Token(Token = "0x6001DE8")]
	[Address(RVA = "0x8DA814", Offset = "0x8DA814", VA = "0x8DA814", Slot = "9")]
	protected virtual bool ShouldDisplayTextAnimation(long balance)
	{
		return default;
	}

	[Token(Token = "0x6001DE9")]
	[Address(RVA = "0x8DA5E0", Offset = "0x8DA5E0", VA = "0x8DA5E0")]
	private void SetBalance(long balance, bool withAnimation)
	{
	}

	[Token(Token = "0x6001DEA")]
	[Address(RVA = "0x8DA8C4", Offset = "0x8DA8C4", VA = "0x8DA8C4")]
	public void BlockUpdate()
	{
	}

	[Token(Token = "0x6001DEB")]
	[Address(RVA = "0x8DA8D0", Offset = "0x8DA8D0", VA = "0x8DA8D0")]
	public void UnblockUpdate()
	{
	}

	[Token(Token = "0x6001DEC")]
	[Address(RVA = "0x8DA8D8", Offset = "0x8DA8D8", VA = "0x8DA8D8")]
	public void UpdateBalance()
	{
	}
}
