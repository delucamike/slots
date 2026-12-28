using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200006E")]
public class ChallengeGroups : DesignDataHandler, ISerializationCallbackReceiver
{
	[Serializable]
	[Token(Token = "0x200006F")]
	public class ChallengeGroup
	{
		[Token(Token = "0x40002E8")]
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		private string _id;

		[Token(Token = "0x40002E9")]
		[FieldOffset(Offset = "0x18")]
		[SerializeField]
		private string[] _challengeIds;

		[Token(Token = "0x17000053")]
		public string Id
		{
			[Token(Token = "0x600040A")]
			[Address(RVA = "0xA69774", Offset = "0xA69774", VA = "0xA69774")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000054")]
		public IEnumerable<string> ChallengeIds
		{
			[Token(Token = "0x600040B")]
			[Address(RVA = "0xA6977C", Offset = "0xA6977C", VA = "0xA6977C")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000409")]
		[Address(RVA = "0xA69784", Offset = "0xA69784", VA = "0xA69784")]
		public ChallengeGroup(string id, string[] challengeIds)
		{
		}
	}

	[Token(Token = "0x40002E6")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private List<ChallengeGroup> _challengeGroups;

	[Token(Token = "0x40002E7")]
	[FieldOffset(Offset = "0x20")]
	private Dictionary<string, IEnumerable<string>> _challengeListById;

	[Token(Token = "0x6000405")]
	[Address(RVA = "0xA694C8", Offset = "0xA694C8", VA = "0xA694C8")]
	public ChallengeGroups()
	{
	}

	[Token(Token = "0x6000406")]
	[Address(RVA = "0xA69560", Offset = "0xA69560", VA = "0xA69560")]
	public IEnumerable<string> GetChallengeGroup(string id)
	{
		return null;
	}

	[Token(Token = "0x6000407")]
	[Address(RVA = "0xA695CC", Offset = "0xA695CC", VA = "0xA695CC", Slot = "4")]
	public void OnBeforeSerialize()
	{
	}

	[Token(Token = "0x6000408")]
	[Address(RVA = "0xA695D0", Offset = "0xA695D0", VA = "0xA695D0", Slot = "5")]
	public void OnAfterDeserialize()
	{
	}
}
