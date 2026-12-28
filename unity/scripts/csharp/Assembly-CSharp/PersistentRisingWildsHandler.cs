using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Il2CppDummyDll;

[Token(Token = "0x2000340")]
public class PersistentRisingWildsHandler : RisingWildsHandler
{
	[Token(Token = "0x2000C97")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8340D0", Offset = "0x8340D0")]
	private sealed class _003CSpawnSavedWildsRoutine_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003ED3")]
		[FieldOffset(Offset = "0x10")]
		internal List<CellReplacementData.CellCoordinates> _003Cwilds_003E__0;

		[Token(Token = "0x4003ED4")]
		[FieldOffset(Offset = "0x18")]
		internal List<CellReplacementData.CellCoordinates>.Enumerator _0024locvar0;

		[Token(Token = "0x4003ED5")]
		[FieldOffset(Offset = "0x30")]
		internal PersistentRisingWildsHandler _0024this;

		[Token(Token = "0x4003ED6")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x4003ED7")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x4003ED8")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x17000BB7")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005320")]
			[Address(RVA = "0x1871B58", Offset = "0x1871B58", VA = "0x1871B58", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BB8")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005321")]
			[Address(RVA = "0x1871B60", Offset = "0x1871B60", VA = "0x1871B60", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600531E")]
		[Address(RVA = "0x1871824", Offset = "0x1871824", VA = "0x1871824")]
		[DebuggerHidden]
		public _003CSpawnSavedWildsRoutine_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600531F")]
		[Address(RVA = "0x18718D4", Offset = "0x18718D4", VA = "0x18718D4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005322")]
		[Address(RVA = "0x1871B68", Offset = "0x1871B68", VA = "0x1871B68", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005323")]
		[Address(RVA = "0x1871B7C", Offset = "0x1871B7C", VA = "0x1871B7C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400138F")]
	[FieldOffset(Offset = "0xA0")]
	private string _currentSlotId;

	[Token(Token = "0x4001390")]
	[FieldOffset(Offset = "0xA8")]
	private string _currentRisingWildsSaveId;

	[Token(Token = "0x4001391")]
	[FieldOffset(Offset = "0xB0")]
	private SimpleRoutine _spawnWildsRoutine;

	[Token(Token = "0x4001392")]
	[FieldOffset(Offset = "0xB8")]
	private BetsController _betsController;

	[Token(Token = "0x4001393")]
	[FieldOffset(Offset = "0xC0")]
	private SerializedRisingWildPositions _wildsSave;

	[Token(Token = "0x6001482")]
	[Address(RVA = "0x18711B8", Offset = "0x18711B8", VA = "0x18711B8")]
	public PersistentRisingWildsHandler()
	{
	}

	[Token(Token = "0x6001483")]
	[Address(RVA = "0x1871220", Offset = "0x1871220", VA = "0x1871220", Slot = "11")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6001484")]
	[Address(RVA = "0x1871290", Offset = "0x1871290", VA = "0x1871290", Slot = "12")]
	protected override void Start()
	{
	}

	[Token(Token = "0x6001485")]
	[Address(RVA = "0x187146C", Offset = "0x187146C", VA = "0x187146C", Slot = "13")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x6001486")]
	[Address(RVA = "0x187149C", Offset = "0x187149C", VA = "0x187149C")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6001487")]
	[Address(RVA = "0x18714F0", Offset = "0x18714F0", VA = "0x18714F0", Slot = "16")]
	protected override void OnSectionEntered()
	{
	}

	[Token(Token = "0x6001488")]
	[Address(RVA = "0x18716C4", Offset = "0x18716C4", VA = "0x18716C4", Slot = "17")]
	protected override void OnSectionExited()
	{
	}

	[Token(Token = "0x6001489")]
	[Address(RVA = "0x18717B4", Offset = "0x18717B4", VA = "0x18717B4")]
	private void OnBetChanged(long bet, BetDataPositioning positioning)
	{
	}

	[Token(Token = "0x600148A")]
	[Address(RVA = "0x18715E8", Offset = "0x18715E8", VA = "0x18715E8")]
	private void ResetAndSpawnSavedWilds()
	{
	}

	[Token(Token = "0x600148B")]
	[Address(RVA = "0x18717B8", Offset = "0x18717B8", VA = "0x18717B8")]
	[DebuggerHidden]
	private IEnumerator SpawnSavedWildsRoutine()
	{
		return null;
	}

	[Token(Token = "0x600148C")]
	[Address(RVA = "0x187182C", Offset = "0x187182C", VA = "0x187182C", Slot = "14")]
	protected override List<CellReplacementData.CellCoordinates> GetSavedWilds()
	{
		return null;
	}

	[Token(Token = "0x600148D")]
	[Address(RVA = "0x187187C", Offset = "0x187187C", VA = "0x187187C", Slot = "15")]
	protected override void OnSaveWildsPositions(List<CellReplacementData.CellCoordinates> wildsPositions)
	{
	}
}
