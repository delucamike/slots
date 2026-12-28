using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x200041B")]
public class DownloadContentPanel : BaseTemplatePanel
{
	[Token(Token = "0x4001874")]
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	private Slider _progress;

	[Token(Token = "0x6001967")]
	[Address(RVA = "0x92FFD8", Offset = "0x92FFD8", VA = "0x92FFD8")]
	public DownloadContentPanel()
	{
	}

	[Token(Token = "0x6001968")]
	[Address(RVA = "0x92FFE0", Offset = "0x92FFE0", VA = "0x92FFE0", Slot = "10")]
	protected override void OnActivate()
	{
	}

	[Token(Token = "0x6001969")]
	[Address(RVA = "0x930024", Offset = "0x930024", VA = "0x930024")]
	public void SetProgress(float progress)
	{
	}
}
