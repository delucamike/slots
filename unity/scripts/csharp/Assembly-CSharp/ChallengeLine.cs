using System;
using System.Text;
using DDI.Utility;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000070")]
public class ChallengeLine : MonoBehaviour
{
	[Token(Token = "0x40002EA")]
	[FieldOffset(Offset = "0x18")]
	public GameObject InProgress;

	[Token(Token = "0x40002EB")]
	[FieldOffset(Offset = "0x20")]
	public GameObject Completed;

	[Token(Token = "0x40002EC")]
	[FieldOffset(Offset = "0x28")]
	public TextMeshProUGUI DescriptionText;

	[Token(Token = "0x40002ED")]
	[FieldOffset(Offset = "0x30")]
	public RectTransform ProgressBar;

	[Token(Token = "0x40002EE")]
	[FieldOffset(Offset = "0x38")]
	public Text ProgressText;

	[Token(Token = "0x40002EF")]
	[FieldOffset(Offset = "0x40")]
	public Button GoButton;

	[Token(Token = "0x40002F0")]
	[FieldOffset(Offset = "0x48")]
	public GameObject OngoingContent;

	[Token(Token = "0x40002F1")]
	[FieldOffset(Offset = "0x50")]
	public TextMeshProUGUI RewardTextLeft;

	[Token(Token = "0x40002F2")]
	[FieldOffset(Offset = "0x58")]
	public TextMeshProUGUI RewardTextRight;

	[Token(Token = "0x40002F3")]
	[FieldOffset(Offset = "0x60")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81C5FC", Offset = "0x81C5FC")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81C5FC", Offset = "0x81C5FC")]
	private Action<ChallengeLine> m_OnLoadScene;

	[Token(Token = "0x40002F4")]
	[FieldOffset(Offset = "0x68")]
	private StringBuilder _stringBuilder;

	[Token(Token = "0x40002F5")]
	[FieldOffset(Offset = "0x70")]
	private ChangeSceneTransition _changeSceneTransition;

	[Token(Token = "0x40002F6")]
	[FieldOffset(Offset = "0x78")]
	private string _challengeLocation;

	[Token(Token = "0x14000049")]
	public event Action<ChallengeLine> OnLoadScene
	{
		[Token(Token = "0x600040D")]
		[Address(RVA = "0xA67024", Offset = "0xA67024", VA = "0xA67024")]
		add
		{
		}
		[Token(Token = "0x600040E")]
		[Address(RVA = "0xA69AB8", Offset = "0xA69AB8", VA = "0xA69AB8")]
		remove
		{
		}
	}

	[Token(Token = "0x600040C")]
	[Address(RVA = "0xA69A50", Offset = "0xA69A50", VA = "0xA69A50")]
	public ChallengeLine()
	{
	}

	[Token(Token = "0x600040F")]
	[Address(RVA = "0xA6710C", Offset = "0xA6710C", VA = "0xA6710C")]
	public void UpdateDailyChallengeLines(string challengeDescription, long progress, long goal, bool hasGoButton, string rewardDescriptionLeft, string rewardDescriptionRight, bool isCompleted, string location)
	{
	}

	[Token(Token = "0x6000410")]
	[Address(RVA = "0xA69BA0", Offset = "0xA69BA0", VA = "0xA69BA0")]
	public void LoadScene()
	{
	}
}
