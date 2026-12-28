using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Il2CppDummyDll;

[Token(Token = "0x2000073")]
public class DailyChallengesManager : ManagerSingleton<DailyChallengesManager>
{
	[Token(Token = "0x2000A8C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81C840", Offset = "0x81C840")]
	private sealed class _003CWaitAndRegister_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003492")]
		[FieldOffset(Offset = "0x10")]
		internal DailyChallengesManager _0024this;

		[Token(Token = "0x4003493")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003494")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003495")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000919")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004994")]
			[Address(RVA = "0x95680C", Offset = "0x95680C", VA = "0x95680C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700091A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004995")]
			[Address(RVA = "0x956814", Offset = "0x956814", VA = "0x956814", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004992")]
		[Address(RVA = "0x955840", Offset = "0x955840", VA = "0x955840")]
		[DebuggerHidden]
		public _003CWaitAndRegister_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004993")]
		[Address(RVA = "0x9566AC", Offset = "0x9566AC", VA = "0x9566AC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004996")]
		[Address(RVA = "0x95681C", Offset = "0x95681C", VA = "0x95681C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004997")]
		[Address(RVA = "0x956830", Offset = "0x956830", VA = "0x956830", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000303")]
	public const string kDailyChallengeCategory = "daily";

	[Token(Token = "0x4000304")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81C75C", Offset = "0x81C75C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81C75C", Offset = "0x81C75C")]
	private Action<Challenge> m_OnDailyChallengeComplete;

	[Token(Token = "0x4000305")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81C798", Offset = "0x81C798")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81C798", Offset = "0x81C798")]
	private Action m_OnDailyChallengesCreated;

	[Token(Token = "0x17000056")]
	[field: Token(Token = "0x4000306")]
	[field: FieldOffset(Offset = "0x28")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81C7D4", Offset = "0x81C7D4")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81C7D4", Offset = "0x81C7D4")]
	public bool IsLoaded
	{
		[Token(Token = "0x6000433")]
		[Address(RVA = "0x955638", Offset = "0x955638", VA = "0x955638")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81C810", Offset = "0x81C810")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000434")]
		[Address(RVA = "0x955640", Offset = "0x955640", VA = "0x955640")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81C820", Offset = "0x81C820")]
		private set
		{
		}
	}

	[Token(Token = "0x1400004C")]
	public event Action<Challenge> OnDailyChallengeComplete
	{
		[Token(Token = "0x600042F")]
		[Address(RVA = "0x949110", Offset = "0x949110", VA = "0x949110")]
		add
		{
		}
		[Token(Token = "0x6000430")]
		[Address(RVA = "0x949304", Offset = "0x949304", VA = "0x949304")]
		remove
		{
		}
	}

	[Token(Token = "0x1400004D")]
	public event Action OnDailyChallengesCreated
	{
		[Token(Token = "0x6000431")]
		[Address(RVA = "0x95470C", Offset = "0x95470C", VA = "0x95470C")]
		add
		{
		}
		[Token(Token = "0x6000432")]
		[Address(RVA = "0x9548C4", Offset = "0x9548C4", VA = "0x9548C4")]
		remove
		{
		}
	}

	[Token(Token = "0x600042E")]
	[Address(RVA = "0x9555C8", Offset = "0x9555C8", VA = "0x9555C8")]
	public DailyChallengesManager()
	{
	}

	[Token(Token = "0x6000435")]
	[Address(RVA = "0x954570", Offset = "0x954570", VA = "0x954570")]
	public List<Challenge> GetDailyChallenges()
	{
		return null;
	}

	[Token(Token = "0x6000436")]
	[Address(RVA = "0x95564C", Offset = "0x95564C", VA = "0x95564C", Slot = "5")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6000437")]
	[Address(RVA = "0x955724", Offset = "0x955724", VA = "0x955724", Slot = "7")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x6000438")]
	[Address(RVA = "0x9556B8", Offset = "0x9556B8", VA = "0x9556B8")]
	[DebuggerHidden]
	private IEnumerator WaitAndRegister()
	{
		return null;
	}

	[Token(Token = "0x6000439")]
	[Address(RVA = "0x955848", Offset = "0x955848", VA = "0x955848")]
	private void OnLoaded()
	{
	}

	[Token(Token = "0x600043A")]
	[Address(RVA = "0x956378", Offset = "0x956378", VA = "0x956378")]
	private void Update()
	{
	}

	[Token(Token = "0x600043B")]
	[Address(RVA = "0x9564B8", Offset = "0x9564B8", VA = "0x9564B8")]
	private void CheckForActivation(int level)
	{
	}

	[Token(Token = "0x600043C")]
	[Address(RVA = "0x955A30", Offset = "0x955A30", VA = "0x955A30")]
	private void CreateDailyChallenges()
	{
	}

	[Token(Token = "0x600043D")]
	[Address(RVA = "0x955DE0", Offset = "0x955DE0", VA = "0x955DE0")]
	private void UpdateDailyChallenges()
	{
	}

	[Token(Token = "0x600043E")]
	[Address(RVA = "0x9565D4", Offset = "0x9565D4", VA = "0x9565D4")]
	private void OnDailyChallengeCompleted(Challenge challenge)
	{
	}
}
