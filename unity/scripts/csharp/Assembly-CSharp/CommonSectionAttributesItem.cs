using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000538")]
public class CommonSectionAttributesItem : MonoBehaviour
{
	[Token(Token = "0x4001E9D")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	protected Text _title;

	[Token(Token = "0x4001E9E")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	protected MaskableGraphic _description;

	[Token(Token = "0x4001E9F")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	protected Image _image;

	[Token(Token = "0x4001EA0")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	protected float _distToMoveToLeft;

	[Token(Token = "0x4001EA1")]
	[FieldOffset(Offset = "0x34")]
	[SerializeField]
	protected float _distToMoveToRight;

	[Token(Token = "0x4001EA2")]
	[FieldOffset(Offset = "0x38")]
	private GameObject _secondaryLine;

	[Token(Token = "0x170002CF")]
	public Image SectionImage
	{
		[Token(Token = "0x6001FBB")]
		[Address(RVA = "0x94364C", Offset = "0x94364C", VA = "0x94364C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6001FBA")]
	[Address(RVA = "0x943644", Offset = "0x943644", VA = "0x943644")]
	public CommonSectionAttributesItem()
	{
	}

	[Token(Token = "0x6001FBC")]
	[Address(RVA = "0x943654", Offset = "0x943654", VA = "0x943654")]
	public void SetData(SlotPaytableUtility.PaytableSectionData.CommonSectionAttributes data, TMP_SpriteAsset tmpSpriteAsset)
	{
	}

	[Token(Token = "0x6001FBD")]
	[Address(RVA = "0x9438B4", Offset = "0x9438B4", VA = "0x9438B4")]
	public void SetUnlocalizedData(SlotPaytableUtility.PaytableSectionData.CommonSectionAttributes data, TMP_SpriteAsset tmpSpriteAsset)
	{
	}

	[Token(Token = "0x6001FBE")]
	[Address(RVA = "0x943A20", Offset = "0x943A20", VA = "0x943A20")]
	public void SetText(MaskableGraphic description, string descriptionValue, TMP_SpriteAsset spriteAsset)
	{
	}
}
