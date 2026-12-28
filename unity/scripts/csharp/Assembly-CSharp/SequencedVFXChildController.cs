using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000495")]
public class SequencedVFXChildController : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x2000496")]
	public class VFXParameters
	{
		[Token(Token = "0x4001C55")]
		[FieldOffset(Offset = "0x10")]
		public SequencedVFXController.Mode Mode;

		[Token(Token = "0x4001C56")]
		[FieldOffset(Offset = "0x14")]
		public Color Color;

		[Token(Token = "0x6001CDE")]
		[Address(RVA = "0x969778", Offset = "0x969778", VA = "0x969778")]
		public VFXParameters()
		{
		}
	}

	[Token(Token = "0x4001C53")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "SpaceAttribute", RVA = "0x83F658", Offset = "0x83F658")]
	[SerializeField]
	private List<VFXParameters> _vfxParameters;

	[Token(Token = "0x4001C54")]
	[FieldOffset(Offset = "0x20")]
	private ParticleSystem _vfx;

	[Token(Token = "0x1700029F")]
	private ParticleSystem vfx
	{
		[Token(Token = "0x6001CDC")]
		[Address(RVA = "0x9694FC", Offset = "0x9694FC", VA = "0x9694FC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6001CDB")]
	[Address(RVA = "0x9694F4", Offset = "0x9694F4", VA = "0x9694F4")]
	public SequencedVFXChildController()
	{
	}

	[Token(Token = "0x6001CDD")]
	[Address(RVA = "0x96959C", Offset = "0x96959C", VA = "0x96959C")]
	public void ApplyMode(SequencedVFXController.Mode mode)
	{
	}
}
