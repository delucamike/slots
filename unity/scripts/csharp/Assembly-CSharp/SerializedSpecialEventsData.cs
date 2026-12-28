using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20001FA")]
public class SerializedSpecialEventsData : SerializedParent<SerializedSpecialEventsData>
{
	[Serializable]
	[Token(Token = "0x20001FB")]
	public class StackedSpecialEventEffect
	{
		[Token(Token = "0x4000AAE")]
		[FieldOffset(Offset = "0x10")]
		[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x823B88", Offset = "0x823B88")]
		[SerializeField]
		private string _effectId;

		[Token(Token = "0x4000AAF")]
		[FieldOffset(Offset = "0x18")]
		[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x823BD4", Offset = "0x823BD4")]
		[SerializeField]
		public DateTime _endTimeStamp;

		[Token(Token = "0x4000AB0")]
		[FieldOffset(Offset = "0x28")]
		[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x823C20", Offset = "0x823C20")]
		[SerializeField]
		public Dictionary<string, string> _customValue;

		[Token(Token = "0x17000125")]
		public string EffectId
		{
			[Token(Token = "0x6000B8B")]
			[Address(RVA = "0x9751F8", Offset = "0x9751F8", VA = "0x9751F8")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000126")]
		public DateTime EndTimeStamp
		{
			[Token(Token = "0x6000B8C")]
			[Address(RVA = "0x9751EC", Offset = "0x9751EC", VA = "0x9751EC")]
			get
			{
				return default;
			}
			[Token(Token = "0x6000B8D")]
			[Address(RVA = "0x975964", Offset = "0x975964", VA = "0x975964")]
			set
			{
			}
		}

		[Token(Token = "0x17000127")]
		public Dictionary<string, string> CustomValue
		{
			[Token(Token = "0x6000B8E")]
			[Address(RVA = "0x97560C", Offset = "0x97560C", VA = "0x97560C")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000B8F")]
			[Address(RVA = "0x975A2C", Offset = "0x975A2C", VA = "0x975A2C")]
			set
			{
			}
		}

		[Token(Token = "0x6000B8A")]
		[Address(RVA = "0x9758B0", Offset = "0x9758B0", VA = "0x9758B0")]
		public StackedSpecialEventEffect(string effectId)
		{
		}

		[Token(Token = "0x6000B90")]
		[Address(RVA = "0x975AB0", Offset = "0x975AB0", VA = "0x975AB0")]
		public bool UpdateTime(DateTime currentTime)
		{
			return default;
		}
	}

	[Token(Token = "0x4000AAB")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x823AA4", Offset = "0x823AA4")]
	[SerializeField]
	private Dictionary<string, SpecialEvent> _activeEvents;

	[Token(Token = "0x4000AAC")]
	[FieldOffset(Offset = "0x30")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x823AF0", Offset = "0x823AF0")]
	[SerializeField]
	private Dictionary<string, StackedSpecialEventEffect> _activeEffects;

	[Token(Token = "0x4000AAD")]
	[FieldOffset(Offset = "0x38")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x823B3C", Offset = "0x823B3C")]
	[SerializeField]
	private Dictionary<string, SpecialEventsData.SpecialEventDefinition> _potentialFutureEvents;

	[Token(Token = "0x17000122")]
	public IEnumerable<KeyValuePair<string, SpecialEvent>> ActiveEvents
	{
		[Token(Token = "0x6000B6F")]
		[Address(RVA = "0x973594", Offset = "0x973594", VA = "0x973594")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000123")]
	public IEnumerable<KeyValuePair<string, StackedSpecialEventEffect>> ActiveEffects
	{
		[Token(Token = "0x6000B76")]
		[Address(RVA = "0x96C654", Offset = "0x96C654", VA = "0x96C654")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000124")]
	public IEnumerable<KeyValuePair<string, SpecialEventsData.SpecialEventDefinition>> PotentialFutureEvents
	{
		[Token(Token = "0x6000B7D")]
		[Address(RVA = "0x973B9C", Offset = "0x973B9C", VA = "0x973B9C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000B6E")]
	[Address(RVA = "0x973468", Offset = "0x973468", VA = "0x973468")]
	public SerializedSpecialEventsData()
	{
	}

	[Token(Token = "0x6000B70")]
	[Address(RVA = "0x97359C", Offset = "0x97359C", VA = "0x97359C")]
	public void AddActiveEvent(string id, SpecialEvent specialEvent)
	{
	}

	[Token(Token = "0x6000B71")]
	[Address(RVA = "0x97361C", Offset = "0x97361C", VA = "0x97361C")]
	public SpecialEvent GetActiveEvent(string id)
	{
		return null;
	}

	[Token(Token = "0x6000B72")]
	[Address(RVA = "0x9736BC", Offset = "0x9736BC", VA = "0x9736BC")]
	public bool IsActiveEvent(string id)
	{
		return default;
	}

	[Token(Token = "0x6000B73")]
	[Address(RVA = "0x973728", Offset = "0x973728", VA = "0x973728")]
	public bool TryGetActiveEvent(string id, out SpecialEvent specialEvent)
	{
		return default;
	}

	[Token(Token = "0x6000B74")]
	[Address(RVA = "0x97379C", Offset = "0x97379C", VA = "0x97379C")]
	public void RemoveActiveEvent(string id)
	{
	}

	[Token(Token = "0x6000B75")]
	[Address(RVA = "0x973818", Offset = "0x973818", VA = "0x973818")]
	public void ClearActiveEvents()
	{
	}

	[Token(Token = "0x6000B77")]
	[Address(RVA = "0x9738A8", Offset = "0x9738A8", VA = "0x9738A8")]
	public void AddActiveEffect(string id, StackedSpecialEventEffect effect)
	{
	}

	[Token(Token = "0x6000B78")]
	[Address(RVA = "0x973928", Offset = "0x973928", VA = "0x973928")]
	public bool IsActiveEffect(string id)
	{
		return default;
	}

	[Token(Token = "0x6000B79")]
	[Address(RVA = "0x973994", Offset = "0x973994", VA = "0x973994")]
	public void RemoveActiveEffect(string id)
	{
	}

	[Token(Token = "0x6000B7A")]
	[Address(RVA = "0x973A10", Offset = "0x973A10", VA = "0x973A10")]
	public void ClearActiveEffects()
	{
	}

	[Token(Token = "0x6000B7B")]
	[Address(RVA = "0x973A6C", Offset = "0x973A6C", VA = "0x973A6C")]
	public StackedSpecialEventEffect GetActiveEffect(string id)
	{
		return null;
	}

	[Token(Token = "0x6000B7C")]
	[Address(RVA = "0x973B0C", Offset = "0x973B0C", VA = "0x973B0C")]
	public void ClearPotentialFutureEvents()
	{
	}

	[Token(Token = "0x6000B7E")]
	[Address(RVA = "0x973BA4", Offset = "0x973BA4", VA = "0x973BA4")]
	public void AddPotentialFutureEvent(string id, SpecialEventsData.SpecialEventDefinition potentialEvent)
	{
	}

	[Token(Token = "0x6000B7F")]
	[Address(RVA = "0x973C24", Offset = "0x973C24", VA = "0x973C24")]
	public bool IsPotentialFutureEvent(string id)
	{
		return default;
	}

	[Token(Token = "0x6000B80")]
	[Address(RVA = "0x973C90", Offset = "0x973C90", VA = "0x973C90")]
	public void RemovePotentialFutureEvent(string id)
	{
	}

	[Token(Token = "0x6000B81")]
	[Address(RVA = "0x973D0C", Offset = "0x973D0C", VA = "0x973D0C")]
	public SpecialEventsData.SpecialEventDefinition GetPotentialFutureEvent(string id)
	{
		return null;
	}

	[Token(Token = "0x6000B82")]
	[Address(RVA = "0x973DAC", Offset = "0x973DAC", VA = "0x973DAC", Slot = "4")]
	public override int GetCurrentSchemaVersion()
	{
		return default;
	}

	[Token(Token = "0x6000B83")]
	[Address(RVA = "0x973DB4", Offset = "0x973DB4", VA = "0x973DB4", Slot = "9")]
	protected override void CreateDefault()
	{
	}

	[Token(Token = "0x6000B84")]
	[Address(RVA = "0x973E50", Offset = "0x973E50", VA = "0x973E50", Slot = "7")]
	protected override void PreLoad()
	{
	}

	[Token(Token = "0x6000B85")]
	[Address(RVA = "0x974034", Offset = "0x974034", VA = "0x974034", Slot = "8")]
	protected override void PostLoad()
	{
	}

	[Token(Token = "0x6000B86")]
	[Address(RVA = "0x974B6C", Offset = "0x974B6C", VA = "0x974B6C")]
	private void RemoveExpiredEffects()
	{
	}

	[Token(Token = "0x6000B87")]
	[Address(RVA = "0x975200", Offset = "0x975200", VA = "0x975200")]
	private void InitializeSpecialEvents()
	{
	}

	[Token(Token = "0x6000B88")]
	[Address(RVA = "0x975614", Offset = "0x975614", VA = "0x975614", Slot = "10")]
	protected override void OnDeprecatedSchemaLoaded()
	{
	}

	[Token(Token = "0x6000B89")]
	[Address(RVA = "0x9740E4", Offset = "0x9740E4", VA = "0x9740E4")]
	private void RemoveDeprecatedEvents()
	{
	}
}
