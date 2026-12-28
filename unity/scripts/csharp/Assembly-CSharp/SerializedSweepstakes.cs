using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20001FC")]
public class SerializedSweepstakes : SerializedParent<SerializedSweepstakes>
{
	[Token(Token = "0x4000AB1")]
	[FieldOffset(Offset = "0x28")]
	[Attribute(Name = "SerializedAsAttribute", RVA = "0x823C7C", Offset = "0x823C7C")]
	[SerializeField]
	private string _currentEventId;

	[Token(Token = "0x4000AB2")]
	[FieldOffset(Offset = "0x30")]
	[Attribute(Name = "SerializedAsAttribute", RVA = "0x823CC8", Offset = "0x823CC8")]
	[SerializeField]
	private WatchAndWinManager.Status _status;

	[Token(Token = "0x17000128")]
	public string CurrentEventId
	{
		[Token(Token = "0x6000B92")]
		[Address(RVA = "0x976A18", Offset = "0x976A18", VA = "0x976A18")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000B93")]
		[Address(RVA = "0x976A20", Offset = "0x976A20", VA = "0x976A20")]
		set
		{
		}
	}

	[Token(Token = "0x17000129")]
	public WatchAndWinManager.Status Status
	{
		[Token(Token = "0x6000B94")]
		[Address(RVA = "0x976A30", Offset = "0x976A30", VA = "0x976A30")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000B95")]
		[Address(RVA = "0x976A38", Offset = "0x976A38", VA = "0x976A38")]
		set
		{
		}
	}

	[Token(Token = "0x6000B91")]
	[Address(RVA = "0x9769C8", Offset = "0x9769C8", VA = "0x9769C8")]
	public SerializedSweepstakes()
	{
	}

	[Token(Token = "0x6000B96")]
	[Address(RVA = "0x976A48", Offset = "0x976A48", VA = "0x976A48")]
	public void Clear()
	{
	}

	[Token(Token = "0x6000B97")]
	[Address(RVA = "0x976AC4", Offset = "0x976AC4", VA = "0x976AC4", Slot = "9")]
	protected override void CreateDefault()
	{
	}
}
