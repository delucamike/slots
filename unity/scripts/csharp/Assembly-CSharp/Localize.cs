using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000167")]
public class Localize : MonoBehaviour, ILocalize
{
	[Token(Token = "0x2000168")]
	public enum LocalizationType
	{
		[Token(Token = "0x4000657")]
		Default,
		[Token(Token = "0x4000658")]
		InitialLoading
	}

	[Token(Token = "0x2000169")]
	public enum CaseOverride
	{
		[Token(Token = "0x400065A")]
		None,
		[Token(Token = "0x400065B")]
		Force_Upper,
		[Token(Token = "0x400065C")]
		Force_Lower
	}

	[Token(Token = "0x400064D")]
	[FieldOffset(Offset = "0x18")]
	public bool ShouldLocalizeText;

	[Token(Token = "0x400064E")]
	[FieldOffset(Offset = "0x20")]
	[Attribute(Name = "VisibilityAttribute", RVA = "0x81F0D0", Offset = "0x81F0D0")]
	public string Key;

	[Token(Token = "0x400064F")]
	[FieldOffset(Offset = "0x28")]
	[Attribute(Name = "VisibilityAttribute", RVA = "0x81F110", Offset = "0x81F110")]
	public Text Widget;

	[Token(Token = "0x4000650")]
	[FieldOffset(Offset = "0x30")]
	[Attribute(Name = "VisibilityAttribute", RVA = "0x81F150", Offset = "0x81F150")]
	public LocalizationType localizationType;

	[Token(Token = "0x4000651")]
	[FieldOffset(Offset = "0x34")]
	public bool ShouldOverrideFont;

	[Token(Token = "0x4000652")]
	[FieldOffset(Offset = "0x38")]
	public object[] RuntimeParams;

	[Token(Token = "0x4000653")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private CaseOverride _caseOverride;

	[Token(Token = "0x4000654")]
	[FieldOffset(Offset = "0x48")]
	private Font _originalFont;

	[Token(Token = "0x4000655")]
	[FieldOffset(Offset = "0x50")]
	private int _originalFontSize;

	[Token(Token = "0x170000C1")]
	public IBaseLocalizationManager CurrentLocalizationManager
	{
		[Token(Token = "0x60006F9")]
		[Address(RVA = "0x192EC70", Offset = "0x192EC70", VA = "0x192EC70")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60006F8")]
	[Address(RVA = "0x192EBF8", Offset = "0x192EBF8", VA = "0x192EBF8")]
	public Localize()
	{
	}

	[Token(Token = "0x60006FA")]
	[Address(RVA = "0x192ED18", Offset = "0x192ED18", VA = "0x192ED18", Slot = "5")]
	protected virtual void Awake()
	{
	}

	[Token(Token = "0x60006FB")]
	[Address(RVA = "0x192EE2C", Offset = "0x192EE2C", VA = "0x192EE2C")]
	private void Start()
	{
	}

	[Token(Token = "0x60006FC")]
	[Address(RVA = "0x192EEFC", Offset = "0x192EEFC", VA = "0x192EEFC")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x60006FD")]
	[Address(RVA = "0x192F050", Offset = "0x192F050", VA = "0x192F050", Slot = "6")]
	public virtual void LocalizeText()
	{
	}
}
