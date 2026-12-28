using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20003E1")]
public class FeatureFromCollectionUI : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x20003E2")]
	public struct ValueTable
	{
		[Token(Token = "0x4001711")]
		[FieldOffset(Offset = "0x0")]
		[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x838048", Offset = "0x838048")]
		public int Min;

		[Token(Token = "0x4001712")]
		[FieldOffset(Offset = "0x4")]
		public int Max;
	}

	[Serializable]
	[Token(Token = "0x20003E3")]
	public struct ImageModifier
	{
		[Token(Token = "0x4001713")]
		[FieldOffset(Offset = "0x0")]
		public Image ImageToModify;

		[Token(Token = "0x4001714")]
		[FieldOffset(Offset = "0x8")]
		public Color ModifiedColor;
	}

	[Serializable]
	[Token(Token = "0x20003E4")]
	public struct EffectModifier
	{
		[Token(Token = "0x4001715")]
		[FieldOffset(Offset = "0x0")]
		public GameObject Effect;

		[Token(Token = "0x4001716")]
		[FieldOffset(Offset = "0x8")]
		public bool ActiveState;
	}

	[Token(Token = "0x4001708")]
	[FieldOffset(Offset = "0x18")]
	public FeatureCollectionHandler.Feature.Type FeatureType;

	[Token(Token = "0x4001709")]
	[FieldOffset(Offset = "0x20")]
	public string PickerTriggerName;

	[Token(Token = "0x400170A")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private ImageModifier[] _modifiersMaxedOut;

	[Token(Token = "0x400170B")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private EffectModifier[] _effectsMaxedOut;

	[Token(Token = "0x400170C")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private GameObject[] _stars;

	[Token(Token = "0x400170D")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private Text _description;

	[Token(Token = "0x400170E")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private string _descriptionLocalizationKey;

	[Token(Token = "0x400170F")]
	[FieldOffset(Offset = "0x50")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x837FFC", Offset = "0x837FFC")]
	[SerializeField]
	private ValueTable[] _valueTables;

	[Token(Token = "0x4001710")]
	[FieldOffset(Offset = "0x58")]
	private int _level;

	[Token(Token = "0x600183A")]
	[Address(RVA = "0xA0E8E8", Offset = "0xA0E8E8", VA = "0xA0E8E8")]
	public FeatureFromCollectionUI()
	{
	}

	[Token(Token = "0x600183B")]
	[Address(RVA = "0xA0E5FC", Offset = "0xA0E5FC", VA = "0xA0E5FC")]
	public void Initialize(int level)
	{
	}

	[Token(Token = "0x600183C")]
	[Address(RVA = "0xA0E6A8", Offset = "0xA0E6A8", VA = "0xA0E6A8")]
	public void MaxOut()
	{
	}

	[Token(Token = "0x600183D")]
	[Address(RVA = "0xA0E25C", Offset = "0xA0E25C", VA = "0xA0E25C")]
	public void LevelUp()
	{
	}

	[Token(Token = "0x600183E")]
	[Address(RVA = "0xA0E214", Offset = "0xA0E214", VA = "0xA0E214")]
	public GameObject GetNextStar()
	{
		return null;
	}

	[Token(Token = "0x600183F")]
	[Address(RVA = "0xA0E8F0", Offset = "0xA0E8F0", VA = "0xA0E8F0")]
	private void UpdateDescription()
	{
	}
}
