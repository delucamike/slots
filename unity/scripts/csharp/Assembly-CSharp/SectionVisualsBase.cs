using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000540")]
[Attribute(Name = "RequireComponent", RVA = "0x843238", Offset = "0x843238")]
public abstract class SectionVisualsBase : MonoBehaviour
{
	[Token(Token = "0x4001EBF")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Attribute(Name = "HeaderAttribute", RVA = "0x84329C", Offset = "0x84329C")]
	protected Text _titleLabel;

	[Token(Token = "0x4001EC0")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	protected MaskableGraphic _descriptionLabel;

	[Token(Token = "0x4001EC1")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	protected Image _image;

	[Token(Token = "0x4001EC4")]
	[FieldOffset(Offset = "0x40")]
	private RectTransform _sectionRect;

	[Token(Token = "0x4001EC5")]
	[FieldOffset(Offset = "0x48")]
	private Vector2 _originalSize;

	[Token(Token = "0x170002D3")]
	[field: Token(Token = "0x4001EC2")]
	[field: FieldOffset(Offset = "0x30")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x843308", Offset = "0x843308")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x843308", Offset = "0x843308")]
	public SlotPaytableUtility.PaytableSectionData SectionData
	{
		[Token(Token = "0x6001FD6")]
		[Address(RVA = "0x9690D4", Offset = "0x9690D4", VA = "0x9690D4")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x843380", Offset = "0x843380")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001FD7")]
		[Address(RVA = "0x9690DC", Offset = "0x9690DC", VA = "0x9690DC")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x843390", Offset = "0x843390")]
		private set
		{
		}
	}

	[Token(Token = "0x170002D4")]
	[field: Token(Token = "0x4001EC3")]
	[field: FieldOffset(Offset = "0x38")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x843344", Offset = "0x843344")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x843344", Offset = "0x843344")]
	public TMP_SpriteAsset TmpSpriteAsset
	{
		[Token(Token = "0x6001FD8")]
		[Address(RVA = "0x9690E4", Offset = "0x9690E4", VA = "0x9690E4")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8433A0", Offset = "0x8433A0")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001FD9")]
		[Address(RVA = "0x9690EC", Offset = "0x9690EC", VA = "0x9690EC")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8433B0", Offset = "0x8433B0")]
		private set
		{
		}
	}

	[Token(Token = "0x170002D5")]
	public RectTransform SectionRect
	{
		[Token(Token = "0x6001FDA")]
		[Address(RVA = "0x9690F4", Offset = "0x9690F4", VA = "0x9690F4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170002D6")]
	protected Vector2 OriginalSize
	{
		[Token(Token = "0x6001FDB")]
		[Address(RVA = "0x969194", Offset = "0x969194", VA = "0x969194")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6001FD5")]
	[Address(RVA = "0x96905C", Offset = "0x96905C", VA = "0x96905C")]
	protected SectionVisualsBase()
	{
	}

	[Token(Token = "0x6001FDC")]
	[Address(RVA = "0x96925C", Offset = "0x96925C", VA = "0x96925C", Slot = "4")]
	public virtual void UpdateSectionVisuals(SlotPaytableUtility.PaytableSectionData sectionData, TMP_SpriteAsset tmpSpriteAsset)
	{
	}

	[Token(Token = "0x6001FDD")]
	[Address(RVA = "0x9694E4", Offset = "0x9694E4", VA = "0x9694E4", Slot = "5")]
	public virtual void UpdateVisualsForPaytable(SlotPaytableSection paytableSection, PaytableTemplateData templateData)
	{
	}

	[Token(Token = "0x6001FDE")]
	[Address(RVA = "0x9694E8", Offset = "0x9694E8", VA = "0x9694E8", Slot = "6")]
	public virtual void HandlePoolRequest()
	{
	}
}
