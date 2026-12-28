using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000069")]
public class Challenge
{
	[Token(Token = "0x40002C0")]
	[FieldOffset(Offset = "0x10")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x81C2D4", Offset = "0x81C2D4")]
	[SerializeField]
	public string _category;

	[Token(Token = "0x40002C1")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x81C320", Offset = "0x81C320")]
	[SerializeField]
	public string _challengeID;

	[Token(Token = "0x40002C2")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x81C36C", Offset = "0x81C36C")]
	[SerializeField]
	private bool _completed;

	[Token(Token = "0x40002C3")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x81C3B8", Offset = "0x81C3B8")]
	private string _specifier;

	[Token(Token = "0x40002C4")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x81C404", Offset = "0x81C404")]
	private string _location;

	[Token(Token = "0x40002C5")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x81C450", Offset = "0x81C450")]
	private bool _displayCompleteToaster;

	[Token(Token = "0x40002C6")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x81C49C", Offset = "0x81C49C")]
	private RewardsData.RewardDefinition _rewardDef;

	[Token(Token = "0x40002C7")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x81C4E8", Offset = "0x81C4E8")]
	private long _completedValue;

	[NonSerialized]
	[Token(Token = "0x40002C8")]
	[FieldOffset(Offset = "0x50")]
	private TrackerProgression _liveTracker;

	[NonSerialized]
	[Token(Token = "0x40002C9")]
	[FieldOffset(Offset = "0x58")]
	private RawChallengeData.ChallengeData _data;

	[Token(Token = "0x40002CA")]
	[FieldOffset(Offset = "0xB8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81C534", Offset = "0x81C534")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81C534", Offset = "0x81C534")]
	private Action<Challenge> m_OnComplete;

	[Token(Token = "0x40002CB")]
	[FieldOffset(Offset = "0xC0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81C570", Offset = "0x81C570")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81C570", Offset = "0x81C570")]
	private Action<Challenge> m_OnThreshold;

	[Token(Token = "0x40002CC")]
	[FieldOffset(Offset = "0xC8")]
	private float _nextThreshold;

	[Token(Token = "0x17000046")]
	public string Category
	{
		[Token(Token = "0x60003D4")]
		[Address(RVA = "0xA6520C", Offset = "0xA6520C", VA = "0xA6520C")]
		get
		{
			return null;
		}
		[Token(Token = "0x60003D5")]
		[Address(RVA = "0xA65214", Offset = "0xA65214", VA = "0xA65214")]
		set
		{
		}
	}

	[Token(Token = "0x17000047")]
	public string ChallengeID
	{
		[Token(Token = "0x60003D6")]
		[Address(RVA = "0xA65204", Offset = "0xA65204", VA = "0xA65204")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000048")]
	public bool Completed
	{
		[Token(Token = "0x60003D7")]
		[Address(RVA = "0xA652DC", Offset = "0xA652DC", VA = "0xA652DC")]
		get
		{
			return default;
		}
		[Token(Token = "0x60003D8")]
		[Address(RVA = "0xA652E4", Offset = "0xA652E4", VA = "0xA652E4")]
		set
		{
		}
	}

	[Token(Token = "0x17000049")]
	public string Specifier
	{
		[Token(Token = "0x60003DA")]
		[Address(RVA = "0xA64FF4", Offset = "0xA64FF4", VA = "0xA64FF4")]
		get
		{
			return null;
		}
		[Token(Token = "0x60003DB")]
		[Address(RVA = "0xA65084", Offset = "0xA65084", VA = "0xA65084")]
		set
		{
		}
	}

	[Token(Token = "0x1700004A")]
	public string Location
	{
		[Token(Token = "0x60003DC")]
		[Address(RVA = "0xA650FC", Offset = "0xA650FC", VA = "0xA650FC")]
		get
		{
			return null;
		}
		[Token(Token = "0x60003DD")]
		[Address(RVA = "0xA6518C", Offset = "0xA6518C", VA = "0xA6518C")]
		set
		{
		}
	}

	[Token(Token = "0x1700004B")]
	public string Title
	{
		[Token(Token = "0x60003DE")]
		[Address(RVA = "0xA655D0", Offset = "0xA655D0", VA = "0xA655D0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700004C")]
	public bool DisplayCompleteToaster
	{
		[Token(Token = "0x60003DF")]
		[Address(RVA = "0xA655D8", Offset = "0xA655D8", VA = "0xA655D8")]
		get
		{
			return default;
		}
		[Token(Token = "0x60003E0")]
		[Address(RVA = "0xA655E0", Offset = "0xA655E0", VA = "0xA655E0")]
		set
		{
		}
	}

	[Token(Token = "0x1700004D")]
	public RewardsData.RewardDefinition RewardDefinition
	{
		[Token(Token = "0x60003E1")]
		[Address(RVA = "0xA6565C", Offset = "0xA6565C", VA = "0xA6565C")]
		get
		{
			return null;
		}
		[Token(Token = "0x60003E2")]
		[Address(RVA = "0xA656B4", Offset = "0xA656B4", VA = "0xA656B4")]
		set
		{
		}
	}

	[Token(Token = "0x1700004E")]
	public TrackerManager.TrackerType ChallengeType
	{
		[Token(Token = "0x60003E3")]
		[Address(RVA = "0xA6572C", Offset = "0xA6572C", VA = "0xA6572C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700004F")]
	public long Goal
	{
		[Token(Token = "0x60003E4")]
		[Address(RVA = "0xA65734", Offset = "0xA65734", VA = "0xA65734")]
		get
		{
			return default;
		}
		[Token(Token = "0x60003E5")]
		[Address(RVA = "0xA65770", Offset = "0xA65770", VA = "0xA65770")]
		set
		{
		}
	}

	[Token(Token = "0x17000050")]
	public float Progress
	{
		[Token(Token = "0x60003E6")]
		[Address(RVA = "0xA65800", Offset = "0xA65800", VA = "0xA65800")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000051")]
	public TrackerProgression LiveTracker
	{
		[Token(Token = "0x60003E7")]
		[Address(RVA = "0xA65438", Offset = "0xA65438", VA = "0xA65438")]
		get
		{
			return null;
		}
		[Token(Token = "0x60003E8")]
		[Address(RVA = "0xA65440", Offset = "0xA65440", VA = "0xA65440")]
		set
		{
		}
	}

	[Token(Token = "0x17000052")]
	public RawChallengeData.ChallengeData Data
	{
		[Token(Token = "0x60003E9")]
		[Address(RVA = "0xA65950", Offset = "0xA65950", VA = "0xA65950")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x14000047")]
	public event Action<Challenge> OnComplete
	{
		[Token(Token = "0x60003EA")]
		[Address(RVA = "0xA65960", Offset = "0xA65960", VA = "0xA65960")]
		add
		{
		}
		[Token(Token = "0x60003EB")]
		[Address(RVA = "0xA65A48", Offset = "0xA65A48", VA = "0xA65A48")]
		remove
		{
		}
	}

	[Token(Token = "0x14000048")]
	public event Action<Challenge> OnThreshold
	{
		[Token(Token = "0x60003EC")]
		[Address(RVA = "0xA65B30", Offset = "0xA65B30", VA = "0xA65B30")]
		add
		{
		}
		[Token(Token = "0x60003ED")]
		[Address(RVA = "0xA65C18", Offset = "0xA65C18", VA = "0xA65C18")]
		remove
		{
		}
	}

	[Token(Token = "0x60003D2")]
	[Address(RVA = "0xA64BCC", Offset = "0xA64BCC", VA = "0xA64BCC")]
	public Challenge()
	{
	}

	[Token(Token = "0x60003D3")]
	[Address(RVA = "0xA64C60", Offset = "0xA64C60", VA = "0xA64C60")]
	public Challenge(ChallengeFactory.ChallengeData challengeData, string category = "")
	{
	}

	[Token(Token = "0x60003D9")]
	[Address(RVA = "0xA655C4", Offset = "0xA655C4", VA = "0xA655C4")]
	public void OverrideCompletedRaw(bool overrideValue)
	{
	}

	[Token(Token = "0x60003EE")]
	[Address(RVA = "0xA65D00", Offset = "0xA65D00", VA = "0xA65D00")]
	public void Dispose()
	{
	}

	[Token(Token = "0x60003EF")]
	[Address(RVA = "0xA65D34", Offset = "0xA65D34", VA = "0xA65D34")]
	private void OnProgress(TrackerProgression progression)
	{
	}

	[Token(Token = "0x60003F0")]
	[Address(RVA = "0xA65E34", Offset = "0xA65E34", VA = "0xA65E34")]
	private void TrackerCompleted(TrackerProgression progression)
	{
	}

	[Token(Token = "0x60003F1")]
	[Address(RVA = "0xA64F34", Offset = "0xA64F34", VA = "0xA64F34")]
	public bool RefreshData()
	{
		return default;
	}

	[Token(Token = "0x60003F2")]
	[Address(RVA = "0xA65888", Offset = "0xA65888", VA = "0xA65888")]
	private void UpdateNextThreshold()
	{
	}
}
