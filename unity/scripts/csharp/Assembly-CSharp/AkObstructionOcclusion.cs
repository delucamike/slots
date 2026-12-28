using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000A0F")]
public abstract class AkObstructionOcclusion : MonoBehaviour
{
	[Token(Token = "0x2000A10")]
	protected class ObstructionOcclusionValue
	{
		[Token(Token = "0x4003301")]
		[FieldOffset(Offset = "0x10")]
		public float currentValue;

		[Token(Token = "0x4003302")]
		[FieldOffset(Offset = "0x14")]
		public float targetValue;

		[Token(Token = "0x60047A9")]
		[Address(RVA = "0xB37488", Offset = "0xB37488", VA = "0xB37488")]
		public ObstructionOcclusionValue()
		{
		}

		[Token(Token = "0x60047AA")]
		[Address(RVA = "0xB37C3C", Offset = "0xB37C3C", VA = "0xB37C3C")]
		public bool Update(float fadeRate)
		{
			return default;
		}
	}

	[Token(Token = "0x40032F9")]
	[FieldOffset(Offset = "0x18")]
	private readonly List<AkAudioListener> listenersToRemove;

	[Token(Token = "0x40032FA")]
	[FieldOffset(Offset = "0x20")]
	private readonly Dictionary<AkAudioListener, ObstructionOcclusionValue> ObstructionOcclusionValues;

	[Token(Token = "0x40032FB")]
	[FieldOffset(Offset = "0x28")]
	protected float fadeRate;

	[Token(Token = "0x40032FC")]
	[FieldOffset(Offset = "0x2C")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x85B07C", Offset = "0x85B07C")]
	public float fadeTime;

	[Token(Token = "0x40032FD")]
	[FieldOffset(Offset = "0x30")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x85B0B4", Offset = "0x85B0B4")]
	public LayerMask LayerMask;

	[Token(Token = "0x40032FE")]
	[FieldOffset(Offset = "0x34")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x85B0EC", Offset = "0x85B0EC")]
	public float maxDistance;

	[Token(Token = "0x40032FF")]
	[FieldOffset(Offset = "0x38")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x85B124", Offset = "0x85B124")]
	public float refreshInterval;

	[Token(Token = "0x4003300")]
	[FieldOffset(Offset = "0x3C")]
	private float refreshTime;

	[Token(Token = "0x60047A1")]
	[Address(RVA = "0xB3709C", Offset = "0xB3709C", VA = "0xB3709C")]
	protected AkObstructionOcclusion()
	{
	}

	[Token(Token = "0x60047A2")]
	[Address(RVA = "0xB3715C", Offset = "0xB3715C", VA = "0xB3715C")]
	protected void InitIntervalsAndFadeRates()
	{
	}

	[Token(Token = "0x60047A3")]
	[Address(RVA = "0xB371A0", Offset = "0xB371A0", VA = "0xB371A0")]
	protected void UpdateObstructionOcclusionValues(List<AkAudioListener> listenerList)
	{
	}

	[Token(Token = "0x60047A4")]
	[Address(RVA = "0xB37490", Offset = "0xB37490", VA = "0xB37490")]
	protected void UpdateObstructionOcclusionValues(AkAudioListener listener)
	{
	}

	[Token(Token = "0x60047A5")]
	[Address(RVA = "0xB37754", Offset = "0xB37754", VA = "0xB37754")]
	private void CastRays()
	{
	}

	[Token(Token = "0x60047A6")]
	protected abstract void UpdateObstructionOcclusionValuesForListeners();

	[Token(Token = "0x60047A7")]
	protected abstract void SetObstructionOcclusion(KeyValuePair<AkAudioListener, ObstructionOcclusionValue> ObsOccPair);

	[Token(Token = "0x60047A8")]
	[Address(RVA = "0xB37AC8", Offset = "0xB37AC8", VA = "0xB37AC8")]
	private void Update()
	{
	}
}
