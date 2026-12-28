using Il2CppDummyDll;
using UnityEngine.UI;

[Token(Token = "0x200041C")]
public class EncorePerformancePanel : BaseTemplatePanel
{
	[Token(Token = "0x4001875")]
	[FieldOffset(Offset = "0xC8")]
	public Text MulitplierTextAsset;

	[Token(Token = "0x4001876")]
	[FieldOffset(Offset = "0xD0")]
	public Text TotalAmountWonTextAsset;

	[Token(Token = "0x17000276")]
	[field: Token(Token = "0x4001877")]
	[field: FieldOffset(Offset = "0xD8")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x839F4C", Offset = "0x839F4C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x839F4C", Offset = "0x839F4C")]
	public bool HasIdleAnimationStarted
	{
		[Token(Token = "0x600196B")]
		[Address(RVA = "0x92FF48", Offset = "0x92FF48", VA = "0x92FF48")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x839F88", Offset = "0x839F88")]
		get
		{
			return default;
		}
		[Token(Token = "0x600196C")]
		[Address(RVA = "0x93930C", Offset = "0x93930C", VA = "0x93930C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x839F98", Offset = "0x839F98")]
		private set
		{
		}
	}

	[Token(Token = "0x600196A")]
	[Address(RVA = "0x939304", Offset = "0x939304", VA = "0x939304")]
	public EncorePerformancePanel()
	{
	}

	[Token(Token = "0x600196D")]
	[Address(RVA = "0x939318", Offset = "0x939318", VA = "0x939318", Slot = "10")]
	protected override void OnActivate()
	{
	}

	[Token(Token = "0x600196E")]
	[Address(RVA = "0x939324", Offset = "0x939324", VA = "0x939324")]
	public void OnIdleAnimationStarted()
	{
	}
}
