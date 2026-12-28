using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002E7")]
public class SerializedFeatureCollection : SerializedParent<SerializedFeatureCollection>
{
	[Serializable]
	[Token(Token = "0x20002E8")]
	public class Feature
	{
		[Token(Token = "0x4001156")]
		[FieldOffset(Offset = "0x10")]
		public FeatureCollectionHandler.Feature.Type Type;

		[Token(Token = "0x4001157")]
		[FieldOffset(Offset = "0x14")]
		public int Level;

		[Token(Token = "0x6001210")]
		[Address(RVA = "0x96CCB4", Offset = "0x96CCB4", VA = "0x96CCB4")]
		public Feature(FeatureCollectionHandler.Feature.Type type)
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20002E9")]
	public class FeatureCollectionSave
	{
		[Token(Token = "0x4001158")]
		[FieldOffset(Offset = "0x10")]
		public string SlotId;

		[Token(Token = "0x4001159")]
		[FieldOffset(Offset = "0x18")]
		public List<Feature> Features;

		[Token(Token = "0x6001211")]
		[Address(RVA = "0x96CE2C", Offset = "0x96CE2C", VA = "0x96CE2C")]
		public FeatureCollectionSave(string slotId)
		{
		}
	}

	[Token(Token = "0x4001155")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x82F720", Offset = "0x82F720")]
	private List<FeatureCollectionSave> _featuresCollectionSaves;

	[Token(Token = "0x6001208")]
	[Address(RVA = "0x96C9EC", Offset = "0x96C9EC", VA = "0x96C9EC")]
	public SerializedFeatureCollection()
	{
	}

	[Token(Token = "0x6001209")]
	[Address(RVA = "0x96CA64", Offset = "0x96CA64", VA = "0x96CA64", Slot = "9")]
	protected override void CreateDefault()
	{
	}

	[Token(Token = "0x600120A")]
	[Address(RVA = "0x96CAC0", Offset = "0x96CAC0", VA = "0x96CAC0")]
	public Feature AddFeature(string slotId, FeatureCollectionHandler.Feature.Type featureType)
	{
		return null;
	}

	[Token(Token = "0x600120B")]
	[Address(RVA = "0x96CCE0", Offset = "0x96CCE0", VA = "0x96CCE0")]
	public void UpdateFeature(string slotId, FeatureCollectionHandler.Feature.Type featureType, int level)
	{
	}

	[Token(Token = "0x600120C")]
	[Address(RVA = "0x96CB84", Offset = "0x96CB84", VA = "0x96CB84")]
	public FeatureCollectionSave GetSave(string slotId)
	{
		return null;
	}

	[Token(Token = "0x600120D")]
	[Address(RVA = "0x96CEE0", Offset = "0x96CEE0", VA = "0x96CEE0")]
	public int GetLevelForFeature(string slotId, FeatureCollectionHandler.Feature.Type featureType)
	{
		return default;
	}

	[Token(Token = "0x600120E")]
	[Address(RVA = "0x96CF04", Offset = "0x96CF04", VA = "0x96CF04")]
	public int GetTotalLevelingPoints(string slotId)
	{
		return default;
	}

	[Token(Token = "0x600120F")]
	[Address(RVA = "0x96CD3C", Offset = "0x96CD3C", VA = "0x96CD3C")]
	private Feature GetFeature(string slotId, FeatureCollectionHandler.Feature.Type featureType)
	{
		return null;
	}
}
