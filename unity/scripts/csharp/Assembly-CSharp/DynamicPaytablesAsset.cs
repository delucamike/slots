using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000132")]
[AttributeAttribute(Name = "CreateAssetMenuAttribute", RVA = "0x81E1F8", Offset = "0x81E1F8")]
public class DynamicPaytablesAsset : ScriptableObject
{
	[Serializable]
	[Token(Token = "0x2000133")]
	private class TypedPaytable
	{
		[Token(Token = "0x4000542")]
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		private DynamicRTPInfos.Type _conditionType;

		[Token(Token = "0x4000543")]
		[FieldOffset(Offset = "0x18")]
		[SerializeField]
		private PaytableAsset _paytable;

		[Token(Token = "0x1700009F")]
		public DynamicRTPInfos.Type ConditionType
		{
			[Token(Token = "0x60005F9")]
			[Address(RVA = "0x932820", Offset = "0x932820", VA = "0x932820")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x170000A0")]
		public PaytableAsset Paytable
		{
			[Token(Token = "0x60005FA")]
			[Address(RVA = "0x932A68", Offset = "0x932A68", VA = "0x932A68")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60005F8")]
		[Address(RVA = "0x932AFC", Offset = "0x932AFC", VA = "0x932AFC")]
		public TypedPaytable()
		{
		}
	}

	[Token(Token = "0x400053F")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private TypedPaytable[] _paytables;

	[NonSerialized]
	[Token(Token = "0x4000540")]
	[FieldOffset(Offset = "0x20")]
	private TypedPaytable[] _sortedPaytables;

	[NonSerialized]
	[Token(Token = "0x4000541")]
	[FieldOffset(Offset = "0x28")]
	private int _maxPaytableType;

	[Token(Token = "0x1700009D")]
	public int PaytablesCount
	{
		[Token(Token = "0x60005F4")]
		[Address(RVA = "0x932764", Offset = "0x932764", VA = "0x932764")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700009E")]
	public int MaxPaytableType
	{
		[Token(Token = "0x60005F5")]
		[Address(RVA = "0x93278C", Offset = "0x93278C", VA = "0x93278C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x60005F3")]
	[Address(RVA = "0x93275C", Offset = "0x93275C", VA = "0x93275C")]
	public DynamicPaytablesAsset()
	{
	}

	[Token(Token = "0x60005F6")]
	[Address(RVA = "0x932828", Offset = "0x932828", VA = "0x932828")]
	public PaytableAsset GetTypedPaytable(DynamicRTPInfos.Type type)
	{
		return null;
	}

	[Token(Token = "0x60005F7")]
	[Address(RVA = "0x932A70", Offset = "0x932A70", VA = "0x932A70")]
	public PaytableAsset GetTypedPaytable(int index)
	{
		return null;
	}
}
