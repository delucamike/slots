using System;
using System.Runtime.InteropServices;
using FullSerializer;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20003AA")]
public class TrackerProgression
{
	[Token(Token = "0x20003AB")]
	public enum ProgressionAction
	{
		[Token(Token = "0x4001608")]
		Add,
		[Token(Token = "0x4001609")]
		Set,
		[Token(Token = "0x400160A")]
		SetMax
	}

	[Token(Token = "0x40015FD")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	[fsIgnore]
	public bool InUse;

	[Token(Token = "0x40015FE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	private Action<TrackerProgression> _onCompleted;

	[Token(Token = "0x40015FF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x836B0C", Offset = "0x836B0C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x836B0C", Offset = "0x836B0C")]
	private Action<TrackerProgression> m_OnProgress;

	[Token(Token = "0x4001600")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x836B48", Offset = "0x836B48")]
	[SerializeField]
	private long _valueProgress;

	[Token(Token = "0x4001601")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x836B94", Offset = "0x836B94")]
	[SerializeField]
	private long _valueGoal;

	[Token(Token = "0x4001602")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x836BE0", Offset = "0x836BE0")]
	[SerializeField]
	private long _countProgress;

	[Token(Token = "0x4001603")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x836C2C", Offset = "0x836C2C")]
	[SerializeField]
	private long _countGoal;

	[Token(Token = "0x4001604")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x836C78", Offset = "0x836C78")]
	[SerializeField]
	private string _location;

	[Token(Token = "0x4001605")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x836CC4", Offset = "0x836CC4")]
	[SerializeField]
	private bool _trackValue;

	[Token(Token = "0x4001606")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x51")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x836D10", Offset = "0x836D10")]
	[SerializeField]
	private bool _worldBasedLocation;

	[Token(Token = "0x17000267")]
	public bool IsCompleted
	{
		[Token(Token = "0x6001755")]
		[Address(RVA = "0x8D3534", Offset = "0x8D3534", VA = "0x8D3534")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000268")]
	public long Progress
	{
		[Token(Token = "0x6001756")]
		[Address(RVA = "0x8D3570", Offset = "0x8D3570", VA = "0x8D3570")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000269")]
	public long Goal
	{
		[Token(Token = "0x6001757")]
		[Address(RVA = "0x8D358C", Offset = "0x8D358C", VA = "0x8D358C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700026A")]
	public Action<TrackerProgression> OnCompleteAction
	{
		[Token(Token = "0x6001758")]
		[Address(RVA = "0x8D14F0", Offset = "0x8D14F0", VA = "0x8D14F0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700026B")]
	public string Location
	{
		[Token(Token = "0x6001759")]
		[Address(RVA = "0x8D35A8", Offset = "0x8D35A8", VA = "0x8D35A8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x140000A8")]
	public event Action<TrackerProgression> OnProgress
	{
		[Token(Token = "0x6001751")]
		[Address(RVA = "0x8D3314", Offset = "0x8D3314", VA = "0x8D3314")]
		add
		{
		}
		[Token(Token = "0x6001752")]
		[Address(RVA = "0x8D33FC", Offset = "0x8D33FC", VA = "0x8D33FC")]
		remove
		{
		}
	}

	[Token(Token = "0x6001750")]
	[Address(RVA = "0x8D1EB8", Offset = "0x8D1EB8", VA = "0x8D1EB8")]
	public TrackerProgression(Action<TrackerProgression> onCompleted, long valueGoal, [Optional] string location, long countGoal = 1L, bool trackValue = true)
	{
	}

	[Token(Token = "0x6001753")]
	[Address(RVA = "0x8D34E4", Offset = "0x8D34E4", VA = "0x8D34E4")]
	public void Dispose()
	{
	}

	[Token(Token = "0x6001754")]
	[Address(RVA = "0x8D34F0", Offset = "0x8D34F0", VA = "0x8D34F0")]
	public bool RefreshData(long valueGoal, long countGoal = 1L)
	{
		return default;
	}

	[Token(Token = "0x600175A")]
	[Address(RVA = "0x8D1460", Offset = "0x8D1460", VA = "0x8D1460")]
	public bool DoProgressionAction(ProgressionAction action, long progressAmount)
	{
		return default;
	}

	[Token(Token = "0x600175B")]
	[Address(RVA = "0x8D360C", Offset = "0x8D360C", VA = "0x8D360C")]
	private bool CheckCompletion()
	{
		return default;
	}

	[Token(Token = "0x600175C")]
	[Address(RVA = "0x8D35D0", Offset = "0x8D35D0", VA = "0x8D35D0")]
	public bool SetProgress(long newProgress)
	{
		return default;
	}

	[Token(Token = "0x600175D")]
	[Address(RVA = "0x8D35D8", Offset = "0x8D35D8", VA = "0x8D35D8")]
	public bool SetProgressMax(long newProgress)
	{
		return default;
	}

	[Token(Token = "0x600175E")]
	[Address(RVA = "0x8D35B0", Offset = "0x8D35B0", VA = "0x8D35B0")]
	public bool AddProgress(long progress)
	{
		return default;
	}

	[Token(Token = "0x600175F")]
	[Address(RVA = "0x8D1310", Offset = "0x8D1310", VA = "0x8D1310")]
	public bool IsMatchingLocation(string location)
	{
		return default;
	}

	[Token(Token = "0x6001760")]
	[Address(RVA = "0x8D1DE4", Offset = "0x8D1DE4", VA = "0x8D1DE4")]
	public void SetAction(Action<TrackerProgression> newAction)
	{
	}
}
