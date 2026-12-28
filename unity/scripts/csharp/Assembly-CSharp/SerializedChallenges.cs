using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20001EF")]
public class SerializedChallenges : SerializedParent<SerializedChallenges>
{
	[Token(Token = "0x4000A7C")]
	[FieldOffset(Offset = "0x28")]
	[Attribute(Name = "SerializedAsAttribute", RVA = "0x822CC0", Offset = "0x822CC0")]
	[SerializeField]
	private List<Challenge> _challenges;

	[Token(Token = "0x4000A7D")]
	[FieldOffset(Offset = "0x30")]
	[Attribute(Name = "SerializedAsAttribute", RVA = "0x822D0C", Offset = "0x822D0C")]
	[SerializeField]
	private List<string> _activeEventChallenges;

	[Token(Token = "0x4000A7E")]
	[FieldOffset(Offset = "0x38")]
	private bool _deprecatedVersion;

	[Token(Token = "0x17000102")]
	public IEnumerable<Challenge> Challenges
	{
		[Token(Token = "0x6000AEE")]
		[Address(RVA = "0x96A344", Offset = "0x96A344", VA = "0x96A344")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000103")]
	public IEnumerable<string> ActiveEventChallenges
	{
		[Token(Token = "0x6000AF1")]
		[Address(RVA = "0x96A450", Offset = "0x96A450", VA = "0x96A450")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000AED")]
	[Address(RVA = "0x96A2A0", Offset = "0x96A2A0", VA = "0x96A2A0")]
	public SerializedChallenges()
	{
	}

	[Token(Token = "0x6000AEF")]
	[Address(RVA = "0x96A34C", Offset = "0x96A34C", VA = "0x96A34C")]
	public void AddChallenge(Challenge challenge)
	{
	}

	[Token(Token = "0x6000AF0")]
	[Address(RVA = "0x96A3D0", Offset = "0x96A3D0", VA = "0x96A3D0")]
	public bool RemoveChallenge(Challenge challenge)
	{
		return default;
	}

	[Token(Token = "0x6000AF2")]
	[Address(RVA = "0x96A458", Offset = "0x96A458", VA = "0x96A458")]
	public void AddEventChallenge(string id)
	{
	}

	[Token(Token = "0x6000AF3")]
	[Address(RVA = "0x96A4EC", Offset = "0x96A4EC", VA = "0x96A4EC")]
	public bool RemoveEventChallenge(string id)
	{
		return default;
	}

	[Token(Token = "0x6000AF4")]
	[Address(RVA = "0x96A56C", Offset = "0x96A56C", VA = "0x96A56C", Slot = "4")]
	public override int GetCurrentSchemaVersion()
	{
		return default;
	}

	[Token(Token = "0x6000AF5")]
	[Address(RVA = "0x96A574", Offset = "0x96A574", VA = "0x96A574", Slot = "9")]
	protected override void CreateDefault()
	{
	}

	[Token(Token = "0x6000AF6")]
	[Address(RVA = "0x96A820", Offset = "0x96A820", VA = "0x96A820", Slot = "7")]
	protected override void PreLoad()
	{
	}

	[Token(Token = "0x6000AF7")]
	[Address(RVA = "0x96AB3C", Offset = "0x96AB3C", VA = "0x96AB3C", Slot = "8")]
	protected override void PostLoad()
	{
	}

	[Token(Token = "0x6000AF8")]
	[Address(RVA = "0x96BDAC", Offset = "0x96BDAC", VA = "0x96BDAC", Slot = "10")]
	protected override void OnDeprecatedSchemaLoaded()
	{
	}

	[Token(Token = "0x6000AF9")]
	[Address(RVA = "0x96BB98", Offset = "0x96BB98", VA = "0x96BB98")]
	private void CreateNewTrackersForOldSave(Challenge challenge)
	{
	}

	[Token(Token = "0x6000AFA")]
	[Address(RVA = "0x96C094", Offset = "0x96C094", VA = "0x96C094")]
	public void RemoveExpiredEventChallenges()
	{
	}
}
