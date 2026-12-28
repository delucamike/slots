using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000105")]
public class SymbolsTrackerData : ISerializationCallbackReceiver
{
	[Serializable]
	[Token(Token = "0x2000106")]
	public class SymbolTrackerInfo
	{
		[Token(Token = "0x40004E8")]
		[FieldOffset(Offset = "0x10")]
		public int SpriteIndex;

		[Token(Token = "0x40004E9")]
		[FieldOffset(Offset = "0x18")]
		public string AssetName;

		[Token(Token = "0x40004EA")]
		[FieldOffset(Offset = "0x20")]
		public int GroupID;

		[Token(Token = "0x40004EB")]
		[FieldOffset(Offset = "0x24")]
		public int Value;

		[Token(Token = "0x40004EC")]
		[FieldOffset(Offset = "0x28")]
		public string ID;

		[Token(Token = "0x6000595")]
		[Address(RVA = "0xA50604", Offset = "0xA50604", VA = "0xA50604")]
		public SymbolTrackerInfo(string id)
		{
		}

		[Token(Token = "0x6000596")]
		[Address(RVA = "0xA4FF1C", Offset = "0xA4FF1C", VA = "0xA4FF1C")]
		public SymbolTrackerInfo(SymbolTrackerInfo source)
		{
		}
	}

	[Token(Token = "0x40004E2")]
	public const int kGroupNumber = 20;

	[Token(Token = "0x40004E3")]
	[FieldOffset(Offset = "0x10")]
	private int _lastGroupIndex;

	[Token(Token = "0x40004E4")]
	[FieldOffset(Offset = "0x18")]
	public string SpriteAssetName;

	[Token(Token = "0x40004E5")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private List<SymbolTrackerInfo> _symbolTrackerInfoList;

	[Token(Token = "0x17000095")]
	public List<SymbolTrackerInfo> SymbolMappingList
	{
		[Token(Token = "0x600058B")]
		[Address(RVA = "0xA4FF14", Offset = "0xA4FF14", VA = "0xA4FF14")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000096")]
	[field: Token(Token = "0x40004E6")]
	[field: FieldOffset(Offset = "0x28")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81DD14", Offset = "0x81DD14")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81DD14", Offset = "0x81DD14")]
	public Dictionary<string, int> SymbolIdMap
	{
		[Token(Token = "0x600058C")]
		[Address(RVA = "0xA50330", Offset = "0xA50330", VA = "0xA50330")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81DD8C", Offset = "0x81DD8C")]
		get
		{
			return null;
		}
		[Token(Token = "0x600058D")]
		[Address(RVA = "0xA4FC5C", Offset = "0xA4FC5C", VA = "0xA4FC5C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81DD9C", Offset = "0x81DD9C")]
		private set
		{
		}
	}

	[Token(Token = "0x17000097")]
	[field: Token(Token = "0x40004E7")]
	[field: FieldOffset(Offset = "0x30")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81DD50", Offset = "0x81DD50")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81DD50", Offset = "0x81DD50")]
	public List<List<int>> SymbolGroupMap
	{
		[Token(Token = "0x600058E")]
		[Address(RVA = "0xA4FC6C", Offset = "0xA4FC6C", VA = "0xA4FC6C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81DDAC", Offset = "0x81DDAC")]
		get
		{
			return null;
		}
		[Token(Token = "0x600058F")]
		[Address(RVA = "0xA4FC64", Offset = "0xA4FC64", VA = "0xA4FC64")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81DDBC", Offset = "0x81DDBC")]
		private set
		{
		}
	}

	[Token(Token = "0x6000589")]
	[Address(RVA = "0xA4FAF0", Offset = "0xA4FAF0", VA = "0xA4FAF0")]
	public SymbolsTrackerData()
	{
	}

	[Token(Token = "0x600058A")]
	[Address(RVA = "0xA4FC74", Offset = "0xA4FC74", VA = "0xA4FC74")]
	public SymbolsTrackerData(SymbolsTrackerData source)
	{
	}

	[Token(Token = "0x6000590")]
	[Address(RVA = "0xA50338", Offset = "0xA50338", VA = "0xA50338")]
	public SymbolTrackerInfo GetSymbolInfo(string id)
	{
		return null;
	}

	[Token(Token = "0x6000591")]
	[Address(RVA = "0xA503FC", Offset = "0xA503FC", VA = "0xA503FC")]
	public SymbolTrackerInfo GetFirstSingleSymbolInGroup(int groupId)
	{
		return null;
	}

	[Token(Token = "0x6000592")]
	[Address(RVA = "0xA50638", Offset = "0xA50638", VA = "0xA50638")]
	public int GetRandomGroup()
	{
		return default;
	}

	[Token(Token = "0x6000593")]
	[Address(RVA = "0xA4FFA0", Offset = "0xA4FFA0", VA = "0xA4FFA0", Slot = "5")]
	public void OnAfterDeserialize()
	{
	}

	[Token(Token = "0x6000594")]
	[Address(RVA = "0xA50654", Offset = "0xA50654", VA = "0xA50654", Slot = "4")]
	public void OnBeforeSerialize()
	{
	}
}
