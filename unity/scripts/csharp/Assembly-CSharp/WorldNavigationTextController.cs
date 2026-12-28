using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20004E2")]
public class WorldNavigationTextController : MonoBehaviour
{
	[Token(Token = "0x4001DC7")]
	[FieldOffset(Offset = "0x18")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x841BE8", Offset = "0x841BE8")]
	public Text EllenWorldLevels;

	[Token(Token = "0x4001DC8")]
	private const string _kUnlockRequirementLocKey = "Label_Unlock_Requirement";

	[Token(Token = "0x4001DC9")]
	[FieldOffset(Offset = "0x20")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x841C20", Offset = "0x841C20")]
	public GameObject ComingSoon;

	[Token(Token = "0x4001DCA")]
	[FieldOffset(Offset = "0x28")]
	public GameObject LoyaltyWorldGroup;

	[Token(Token = "0x4001DCB")]
	[FieldOffset(Offset = "0x30")]
	public GameObject LoyaltyWorldProgress;

	[Token(Token = "0x4001DCC")]
	[FieldOffset(Offset = "0x38")]
	public Text LoyaltyTierLevel;

	[Token(Token = "0x4001DCD")]
	[FieldOffset(Offset = "0x40")]
	public Text VisitWorldText;

	[Token(Token = "0x4001DCE")]
	private const string _kLoyaltyTierLocalization = "Loyalty_Tier_title";

	[Token(Token = "0x6001E74")]
	[Address(RVA = "0x1767660", Offset = "0x1767660", VA = "0x1767660")]
	public WorldNavigationTextController()
	{
	}

	[Token(Token = "0x6001E75")]
	[Address(RVA = "0x1767668", Offset = "0x1767668", VA = "0x1767668")]
	private void OnEnable()
	{
	}
}
