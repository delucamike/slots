using System;
using System.Reflection;
using Bhvr;
using Il2CppDummyDll;

[Token(Token = "0x20005AC")]
public class DebugSectionMilestoneEvents : DebugSection
{
	[Token(Token = "0x4002129")]
	[FieldOffset(Offset = "0x20")]
	[DebugString]
	public string CurrentMilestoneId;

	[Token(Token = "0x400212A")]
	[FieldOffset(Offset = "0x28")]
	[DebugAction]
	public Action RequestMilestoneEvent;

	[Token(Token = "0x400212B")]
	[FieldOffset(Offset = "0x30")]
	[DebugAction]
	public Action CompleteCurrentChallenge;

	[Token(Token = "0x400212C")]
	[FieldOffset(Offset = "0x38")]
	[DebugAction]
	public Action SetProgressChallenge25Percent;

	[Token(Token = "0x400212D")]
	[FieldOffset(Offset = "0x40")]
	[DebugAction]
	public Action SetProgressChallenge50Percent;

	[Token(Token = "0x400212E")]
	[FieldOffset(Offset = "0x48")]
	[DebugAction]
	public Action SetProgressChallenge75Percent;

	[Token(Token = "0x400212F")]
	[FieldOffset(Offset = "0x50")]
	[DebugAction]
	public Action ResetCurrentChallenge;

	[Token(Token = "0x4002130")]
	[FieldOffset(Offset = "0x58")]
	[AttributeAttribute(Name = "DebugIntAttribute", RVA = "0x843ED0", Offset = "0x843ED0")]
	public int AddDays;

	[Token(Token = "0x4002131")]
	[FieldOffset(Offset = "0x5C")]
	[AttributeAttribute(Name = "DebugIntAttribute", RVA = "0x843EE8", Offset = "0x843EE8")]
	public int AddHours;

	[Token(Token = "0x4002132")]
	[FieldOffset(Offset = "0x60")]
	[AttributeAttribute(Name = "DebugIntAttribute", RVA = "0x843F00", Offset = "0x843F00")]
	public int AddMinutes;

	[Token(Token = "0x4002133")]
	[FieldOffset(Offset = "0x64")]
	[AttributeAttribute(Name = "DebugIntAttribute", RVA = "0x843F18", Offset = "0x843F18")]
	public int SubtractDays;

	[Token(Token = "0x4002134")]
	[FieldOffset(Offset = "0x68")]
	[AttributeAttribute(Name = "DebugIntAttribute", RVA = "0x843F30", Offset = "0x843F30")]
	public int SubtractHours;

	[Token(Token = "0x4002135")]
	[FieldOffset(Offset = "0x6C")]
	[AttributeAttribute(Name = "DebugIntAttribute", RVA = "0x843F48", Offset = "0x843F48")]
	public int SubtractMinutes;

	[Token(Token = "0x4002136")]
	[FieldOffset(Offset = "0x70")]
	[DebugAction]
	public Action UpdateTime;

	[Token(Token = "0x4002137")]
	[FieldOffset(Offset = "0x78")]
	[DebugString]
	public string CheatedTime;

	[Token(Token = "0x4002138")]
	[FieldOffset(Offset = "0x80")]
	[DebugAction]
	public Action ResetTime;

	[Token(Token = "0x4002139")]
	[FieldOffset(Offset = "0x88")]
	[DebugAction]
	public Action ResetCurrentCycle;

	[Token(Token = "0x400213A")]
	[FieldOffset(Offset = "0x90")]
	[DebugAction]
	public Action ResetCurrentGroup;

	[Token(Token = "0x400213B")]
	private const string kCheatedTime = "cheated time debug menu";

	[Token(Token = "0x400213C")]
	[FieldOffset(Offset = "0x98")]
	private float _elapsedTime;

	[Token(Token = "0x400213D")]
	[FieldOffset(Offset = "0x9C")]
	private float _delayBetweenUpdate;

	[Token(Token = "0x60020F0")]
	[Address(RVA = "0x95BFEC", Offset = "0x95BFEC", VA = "0x95BFEC")]
	public DebugSectionMilestoneEvents()
	{
	}

	[Token(Token = "0x60020F1")]
	[Address(RVA = "0x95BFFC", Offset = "0x95BFFC", VA = "0x95BFFC", Slot = "5")]
	public override void OnValueChanged(FieldInfo fieldInfo)
	{
	}
}
