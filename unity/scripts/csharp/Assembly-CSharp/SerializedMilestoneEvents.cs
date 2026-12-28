using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20001F7")]
public class SerializedMilestoneEvents : SerializedParent<SerializedMilestoneEvents>
{
	[Token(Token = "0x4000AA4")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x823848", Offset = "0x823848")]
	[AttributeAttribute(Name = "FormerlySerializedAsAttribute", RVA = "0x823848", Offset = "0x823848")]
	[SerializeField]
	private string _milestoneId;

	[Token(Token = "0x4000AA5")]
	[FieldOffset(Offset = "0x30")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x8238B8", Offset = "0x8238B8")]
	[AttributeAttribute(Name = "FormerlySerializedAsAttribute", RVA = "0x8238B8", Offset = "0x8238B8")]
	[SerializeField]
	private Dictionary<string, MilestoneGroup> _groups;

	[Token(Token = "0x4000AA6")]
	[FieldOffset(Offset = "0x38")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x823928", Offset = "0x823928")]
	[SerializeField]
	private DateTime _startTime;

	[Token(Token = "0x4000AA7")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x823974", Offset = "0x823974")]
	private List<Challenge> _milestoneChallenges;

	[Token(Token = "0x4000AA8")]
	[FieldOffset(Offset = "0x50")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x8239C0", Offset = "0x8239C0")]
	[SerializeField]
	private string _activeCycle;

	[Token(Token = "0x1700011D")]
	public string MilestoneId
	{
		[Token(Token = "0x6000B57")]
		[Address(RVA = "0x971FA4", Offset = "0x971FA4", VA = "0x971FA4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000B58")]
		[Address(RVA = "0x971FAC", Offset = "0x971FAC", VA = "0x971FAC")]
		set
		{
		}
	}

	[Token(Token = "0x1700011E")]
	public IEnumerable<KeyValuePair<string, MilestoneGroup>> Groups
	{
		[Token(Token = "0x6000B59")]
		[Address(RVA = "0x972044", Offset = "0x972044", VA = "0x972044")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700011F")]
	public DateTime StartTime
	{
		[Token(Token = "0x6000B5D")]
		[Address(RVA = "0x972248", Offset = "0x972248", VA = "0x972248")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000B5E")]
		[Address(RVA = "0x972254", Offset = "0x972254", VA = "0x972254")]
		set
		{
		}
	}

	[Token(Token = "0x17000120")]
	public string ActiveCycle
	{
		[Token(Token = "0x6000B5F")]
		[Address(RVA = "0x9722FC", Offset = "0x9722FC", VA = "0x9722FC")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000B60")]
		[Address(RVA = "0x972304", Offset = "0x972304", VA = "0x972304")]
		set
		{
		}
	}

	[Token(Token = "0x6000B56")]
	[Address(RVA = "0x971EA0", Offset = "0x971EA0", VA = "0x971EA0")]
	public SerializedMilestoneEvents()
	{
	}

	[Token(Token = "0x6000B5A")]
	[Address(RVA = "0x97204C", Offset = "0x97204C", VA = "0x97204C")]
	public void AddGroup(string id, int groupLength)
	{
	}

	[Token(Token = "0x6000B5B")]
	[Address(RVA = "0x972118", Offset = "0x972118", VA = "0x972118")]
	public MilestoneGroup GetMilestoneGroup(string id)
	{
		return null;
	}

	[Token(Token = "0x6000B5C")]
	[Address(RVA = "0x9721B8", Offset = "0x9721B8", VA = "0x9721B8")]
	public void ClearMilestoneGroups()
	{
	}

	[Token(Token = "0x6000B61")]
	[Address(RVA = "0x97239C", Offset = "0x97239C", VA = "0x97239C", Slot = "4")]
	public override int GetCurrentSchemaVersion()
	{
		return default;
	}

	[Token(Token = "0x6000B62")]
	[Address(RVA = "0x9723A4", Offset = "0x9723A4", VA = "0x9723A4", Slot = "9")]
	protected override void CreateDefault()
	{
	}

	[Token(Token = "0x6000B63")]
	[Address(RVA = "0x972464", Offset = "0x972464", VA = "0x972464", Slot = "10")]
	protected override void OnDeprecatedSchemaLoaded()
	{
	}

	[Token(Token = "0x6000B64")]
	[Address(RVA = "0x9725E4", Offset = "0x9725E4", VA = "0x9725E4", Slot = "8")]
	protected override void PostLoad()
	{
	}

	[Token(Token = "0x6000B65")]
	[Address(RVA = "0x9726BC", Offset = "0x9726BC", VA = "0x9726BC")]
	public bool FlushMilestone()
	{
		return default;
	}
}
