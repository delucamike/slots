using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x2000284")]
public abstract class BaseOutcome
{
	[Token(Token = "0x4000E56")]
	[FieldOffset(Offset = "0x18")]
	public long Multiplier;

	[Token(Token = "0x4000E57")]
	[FieldOffset(Offset = "0x20")]
	private long _awardedCredits;

	[Token(Token = "0x4000E58")]
	[FieldOffset(Offset = "0x28")]
	private BaseOutcome _parentOutcome;

	[Token(Token = "0x4000E5A")]
	[FieldOffset(Offset = "0x38")]
	private List<BaseOutcome> _innerOutcomes;

	[Token(Token = "0x170001B3")]
	[field: Token(Token = "0x4000E55")]
	[field: FieldOffset(Offset = "0x10")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x82AECC", Offset = "0x82AECC")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82AECC", Offset = "0x82AECC")]
	public long CreditAmount
	{
		[Token(Token = "0x6000FBC")]
		[Address(RVA = "0x19107E4", Offset = "0x19107E4", VA = "0x19107E4")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x82AF44", Offset = "0x82AF44")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000FBD")]
		[Address(RVA = "0x19107EC", Offset = "0x19107EC", VA = "0x19107EC")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x82AF54", Offset = "0x82AF54")]
		set
		{
		}
	}

	[Token(Token = "0x170001B4")]
	[field: Token(Token = "0x4000E59")]
	[field: FieldOffset(Offset = "0x30")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x82AF08", Offset = "0x82AF08")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82AF08", Offset = "0x82AF08")]
	public BaseOutcome ParentOutcome
	{
		[Token(Token = "0x6000FBE")]
		[Address(RVA = "0x19107F4", Offset = "0x19107F4", VA = "0x19107F4")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x82AF64", Offset = "0x82AF64")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000FBF")]
		[Address(RVA = "0x19107FC", Offset = "0x19107FC", VA = "0x19107FC")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x82AF74", Offset = "0x82AF74")]
		private set
		{
		}
	}

	[Token(Token = "0x170001B5")]
	public long TotalUnawardedCredits
	{
		[Token(Token = "0x6000FC4")]
		[Address(RVA = "0x19109FC", Offset = "0x19109FC", VA = "0x19109FC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170001B6")]
	public long TotalCredits
	{
		[Token(Token = "0x6000FC5")]
		[Address(RVA = "0x1910A08", Offset = "0x1910A08", VA = "0x1910A08")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170001B7")]
	public long TotalUnmultipliedAmount
	{
		[Token(Token = "0x6000FC6")]
		[Address(RVA = "0x1910A44", Offset = "0x1910A44", VA = "0x1910A44")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6000FBB")]
	[Address(RVA = "0x191076C", Offset = "0x191076C", VA = "0x191076C")]
	protected BaseOutcome()
	{
	}

	[Token(Token = "0x6000FC0")]
	public T AddInnerOutcome<T>() where T : BaseOutcome, new()
	{
		return null;
	}

	[Token(Token = "0x6000FC1")]
	[Address(RVA = "0x1910804", Offset = "0x1910804", VA = "0x1910804")]
	public bool Contains(BaseOutcome outcome)
	{
		return default;
	}

	[Token(Token = "0x6000FC2")]
	[Address(RVA = "0x1910940", Offset = "0x1910940", VA = "0x1910940")]
	public List<BaseOutcome> GetInnerOutcomes()
	{
		return null;
	}

	[Token(Token = "0x6000FC3")]
	[Address(RVA = "0x1910948", Offset = "0x1910948", VA = "0x1910948")]
	public long Award()
	{
		return default;
	}

	[Token(Token = "0x6000FC7")]
	[Address(RVA = "0x1910954", Offset = "0x1910954", VA = "0x1910954")]
	private long GetCredits(bool award, bool includeAwarded)
	{
		return default;
	}

	[Token(Token = "0x6000FC8")]
	[Address(RVA = "0x1910A70", Offset = "0x1910A70", VA = "0x1910A70")]
	private long GetInnerCreditAmountTotal(bool award = false, bool includeAwarded = true)
	{
		return default;
	}

	[Token(Token = "0x6000FC9")]
	[Address(RVA = "0x1910BA8", Offset = "0x1910BA8", VA = "0x1910BA8", Slot = "4")]
	protected virtual long GetModifiedAmount(long creditAmount, long innerTotalAmount)
	{
		return default;
	}

	[Token(Token = "0x6000FCA")]
	[Address(RVA = "0x1910BB8", Offset = "0x1910BB8", VA = "0x1910BB8", Slot = "3")]
	public override string ToString()
	{
		return null;
	}

	[Token(Token = "0x6000FCB")]
	[Address(RVA = "0x1910C28", Offset = "0x1910C28", VA = "0x1910C28")]
	private string AllOutcomesToString(string prefix = "")
	{
		return null;
	}

	[Token(Token = "0x6000FCC")]
	[Address(RVA = "0x1911034", Offset = "0x1911034", VA = "0x1911034", Slot = "5")]
	protected virtual string OutcomeToString()
	{
		return null;
	}

	[Token(Token = "0x6000FCD")]
	public void GetTypedOutComes<T>(List<T> outcomes) where T : BaseOutcome
	{
	}
}
