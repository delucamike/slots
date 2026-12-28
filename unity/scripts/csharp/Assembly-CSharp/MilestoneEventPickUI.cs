using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x200035C")]
public class MilestoneEventPickUI : MonoBehaviour
{
	[Token(Token = "0x400149D")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private Text _rewardGiven;

	[Token(Token = "0x400149E")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Text _rewardReveal;

	[Token(Token = "0x400149F")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private string _showRewardTriggerName;

	[Token(Token = "0x40014A0")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private string _revealRewardTriggerName;

	[Token(Token = "0x40014A2")]
	[FieldOffset(Offset = "0x40")]
	private Animator _animator;

	[Token(Token = "0x1700023B")]
	[field: Token(Token = "0x40014A1")]
	[field: FieldOffset(Offset = "0x38")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x83571C", Offset = "0x83571C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83571C", Offset = "0x83571C")]
	public bool Picked
	{
		[Token(Token = "0x6001572")]
		[Address(RVA = "0x18B0AF4", Offset = "0x18B0AF4", VA = "0x18B0AF4")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x835758", Offset = "0x835758")]
		get
		{
			return default;
		}
		[Token(Token = "0x6001573")]
		[Address(RVA = "0x18B0AFC", Offset = "0x18B0AFC", VA = "0x18B0AFC")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x835768", Offset = "0x835768")]
		private set
		{
		}
	}

	[Token(Token = "0x6001571")]
	[Address(RVA = "0x18B0A8C", Offset = "0x18B0A8C", VA = "0x18B0A8C")]
	public MilestoneEventPickUI()
	{
	}

	[Token(Token = "0x6001574")]
	[Address(RVA = "0x18B0B08", Offset = "0x18B0B08", VA = "0x18B0B08")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001575")]
	[Address(RVA = "0x18B0B64", Offset = "0x18B0B64", VA = "0x18B0B64")]
	public void ShowReward(long rewardCredits)
	{
	}

	[Token(Token = "0x6001576")]
	[Address(RVA = "0x18B0C28", Offset = "0x18B0C28", VA = "0x18B0C28")]
	public void RevealReward(long rewardCredits)
	{
	}
}
