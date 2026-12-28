using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20003FE")]
[Attribute(Name = "RequireComponent", RVA = "0x838C50", Offset = "0x838C50")]
public class LocalizePlatformSpecificComponent : MonoBehaviour
{
	[Token(Token = "0x40017B6")]
	[FieldOffset(Offset = "0x18")]
	public string IOSLocalizationKey;

	[Token(Token = "0x40017B7")]
	[FieldOffset(Offset = "0x20")]
	public string AndroidLocalizationKey;

	[Token(Token = "0x40017B8")]
	[FieldOffset(Offset = "0x28")]
	public string AmazonLocalizationKey;

	[Token(Token = "0x40017B9")]
	[FieldOffset(Offset = "0x30")]
	public string FacebookLocalizationKey;

	[Token(Token = "0x40017BA")]
	[FieldOffset(Offset = "0x38")]
	private LocalizeComponent _locComp;

	[Token(Token = "0x60018BF")]
	[Address(RVA = "0x192FB18", Offset = "0x192FB18", VA = "0x192FB18")]
	public LocalizePlatformSpecificComponent()
	{
	}

	[Token(Token = "0x60018C0")]
	[Address(RVA = "0x192FB20", Offset = "0x192FB20", VA = "0x192FB20")]
	private void Awake()
	{
	}

	[Token(Token = "0x60018C1")]
	[Address(RVA = "0x192FB94", Offset = "0x192FB94", VA = "0x192FB94")]
	private void Start()
	{
	}
}
