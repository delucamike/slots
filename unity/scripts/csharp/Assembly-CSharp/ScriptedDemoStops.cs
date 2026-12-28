using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000240")]
public class ScriptedDemoStops : ScriptableObject
{
	[Token(Token = "0x2000241")]
	public enum StopType
	{
		[Token(Token = "0x4000CC3")]
		PhysicalStops,
		[Token(Token = "0x4000CC4")]
		VirtualStops
	}

	[Token(Token = "0x4000CBF")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private StopType _stopType;

	[Token(Token = "0x4000CC0")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private int[] _stops;

	[Token(Token = "0x4000CC1")]
	[FieldOffset(Offset = "0x28")]
	private int _currentStopIdx;

	[Token(Token = "0x6000E3B")]
	[Address(RVA = "0x968718", Offset = "0x968718", VA = "0x968718")]
	public ScriptedDemoStops()
	{
	}

	[Token(Token = "0x6000E3C")]
	[Address(RVA = "0x9683DC", Offset = "0x9683DC", VA = "0x9683DC")]
	public void ResetStops()
	{
	}

	[Token(Token = "0x6000E3D")]
	[Address(RVA = "0x9685F4", Offset = "0x9685F4", VA = "0x9685F4")]
	public int GetNextStop(Strip reelStrip)
	{
		return default;
	}
}
