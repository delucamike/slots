using System;
using Il2CppDummyDll;

[Token(Token = "0x2000419")]
public class DailyChallengesPanel : BaseTemplatePanel, IPlayerFeedbackPanel
{
	[Token(Token = "0x4001872")]
	[FieldOffset(Offset = "0xC8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x839F00", Offset = "0x839F00")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x839F00", Offset = "0x839F00")]
	private Action m_OnClosed;

	[Token(Token = "0x140000B3")]
	public event Action OnClosed
	{
		[Token(Token = "0x600195F")]
		[Address(RVA = "0x95689C", Offset = "0x95689C", VA = "0x95689C")]
		add
		{
		}
		[Token(Token = "0x6001960")]
		[Address(RVA = "0x956984", Offset = "0x956984", VA = "0x956984")]
		remove
		{
		}
	}

	[Token(Token = "0x600195E")]
	[Address(RVA = "0x956894", Offset = "0x956894", VA = "0x956894")]
	public DailyChallengesPanel()
	{
	}

	[Token(Token = "0x6001961")]
	[Address(RVA = "0x956A6C", Offset = "0x956A6C", VA = "0x956A6C", Slot = "14")]
	public override bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x6001962")]
	[Address(RVA = "0x956A84", Offset = "0x956A84", VA = "0x956A84", Slot = "10")]
	protected override void OnActivate()
	{
	}

	[Token(Token = "0x6001963")]
	[Address(RVA = "0x954C0C", Offset = "0x954C0C", VA = "0x954C0C")]
	public void OnClosePressed()
	{
	}

	[Token(Token = "0x6001964")]
	[Address(RVA = "0x956A8C", Offset = "0x956A8C", VA = "0x956A8C", Slot = "20")]
	public void Populate(PlayerFeedbackManager.PlayerFeedbackDefinition populationInfo)
	{
	}
}
