using Il2CppDummyDll;

[Token(Token = "0x2000408")]
public class MilestoneEventSkinnableElement : SkinnableElement
{
	[Token(Token = "0x4001807")]
	[FieldOffset(Offset = "0x48")]
	private bool _isInSpecialChallenge;

	[Token(Token = "0x4001808")]
	[FieldOffset(Offset = "0x50")]
	private string _currentSkin;

	[Token(Token = "0x60018F8")]
	[Address(RVA = "0x18B0CE4", Offset = "0x18B0CE4", VA = "0x18B0CE4")]
	public MilestoneEventSkinnableElement()
	{
	}

	[Token(Token = "0x60018F9")]
	[Address(RVA = "0x18B0CEC", Offset = "0x18B0CEC", VA = "0x18B0CEC", Slot = "9")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x60018FA")]
	[Address(RVA = "0x18B0FE8", Offset = "0x18B0FE8", VA = "0x18B0FE8", Slot = "4")]
	protected override void Start()
	{
	}

	[Token(Token = "0x60018FB")]
	[Address(RVA = "0x18B1190", Offset = "0x18B1190", VA = "0x18B1190", Slot = "5")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x60018FC")]
	[Address(RVA = "0x18B0D68", Offset = "0x18B0D68", VA = "0x18B0D68")]
	private void OnChallengeStateUpdated(string challengeId)
	{
	}

	[Token(Token = "0x60018FD")]
	[Address(RVA = "0x18B157C", Offset = "0x18B157C", VA = "0x18B157C")]
	private void UpdateSkin()
	{
	}

	[Token(Token = "0x60018FE")]
	[Address(RVA = "0x18B1354", Offset = "0x18B1354", VA = "0x18B1354")]
	private void VerifyChallenge(Challenge challenge, string location)
	{
	}
}
