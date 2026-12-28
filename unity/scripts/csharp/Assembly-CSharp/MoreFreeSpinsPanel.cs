using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x200044A")]
public class MoreFreeSpinsPanel : BaseTemplatePanel
{
	[Token(Token = "0x40019CE")]
	[FieldOffset(Offset = "0xC8")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x83BAF8", Offset = "0x83BAF8")]
	[SerializeField]
	private Text[] _spinAmountLabels;

	[Token(Token = "0x40019CF")]
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	private float _displayDuration;

	[Token(Token = "0x40019D0")]
	[FieldOffset(Offset = "0xD8")]
	[ReadOnly]
	[SerializeField]
	private string _retriggerAnimParam;

	[Token(Token = "0x40019D2")]
	[FieldOffset(Offset = "0xE1")]
	private bool _isRetrigger;

	[Token(Token = "0x40019D3")]
	private const string _kHideMethodName = "Hide";

	[Token(Token = "0x40019D4")]
	private const string _kRetriggerAmountFormat = "+{0}";

	[Token(Token = "0x1700027D")]
	[field: Token(Token = "0x40019D1")]
	[field: FieldOffset(Offset = "0xE0")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x83BB8C", Offset = "0x83BB8C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83BB8C", Offset = "0x83BB8C")]
	public bool IsActive
	{
		[Token(Token = "0x6001AB3")]
		[Address(RVA = "0xAD0230", Offset = "0xAD0230", VA = "0xAD0230")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x83BBC8", Offset = "0x83BBC8")]
		get
		{
			return default;
		}
		[Token(Token = "0x6001AB4")]
		[Address(RVA = "0xAD0238", Offset = "0xAD0238", VA = "0xAD0238")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x83BBD8", Offset = "0x83BBD8")]
		private set
		{
		}
	}

	[Token(Token = "0x6001AB2")]
	[Address(RVA = "0xAD01D0", Offset = "0xAD01D0", VA = "0xAD01D0")]
	public MoreFreeSpinsPanel()
	{
	}

	[Token(Token = "0x6001AB5")]
	[Address(RVA = "0xAD0244", Offset = "0xAD0244", VA = "0xAD0244")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6001AB6")]
	[Address(RVA = "0xAD02E8", Offset = "0xAD02E8", VA = "0xAD02E8")]
	public void ShowRetriggerPanel(int retriggerAmount)
	{
	}

	[Token(Token = "0x6001AB7")]
	[Address(RVA = "0xAD04D0", Offset = "0xAD04D0", VA = "0xAD04D0")]
	public void ShowRespinPanel()
	{
	}

	[Token(Token = "0x6001AB8")]
	[Address(RVA = "0xAD041C", Offset = "0xAD041C", VA = "0xAD041C")]
	private void Show()
	{
	}

	[Token(Token = "0x6001AB9")]
	[Address(RVA = "0xAD04D8", Offset = "0xAD04D8", VA = "0xAD04D8")]
	public void Hide()
	{
	}
}
