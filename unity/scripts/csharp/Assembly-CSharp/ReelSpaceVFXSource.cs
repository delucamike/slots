using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000490")]
public class ReelSpaceVFXSource : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x2000491")]
	public class AnimatedParticleData
	{
		[Token(Token = "0x4001C38")]
		[FieldOffset(Offset = "0x10")]
		public string TargetID;

		[Token(Token = "0x4001C39")]
		[FieldOffset(Offset = "0x18")]
		public GameObject VFXPrefab;

		[Token(Token = "0x4001C3A")]
		[FieldOffset(Offset = "0x20")]
		public Transform VFXPlaceholder;

		[Token(Token = "0x4001C3B")]
		[FieldOffset(Offset = "0x28")]
		public float TransitionDuration;

		[Token(Token = "0x4001C3C")]
		[FieldOffset(Offset = "0x2C")]
		public float DestructionDelay;

		[Token(Token = "0x4001C3D")]
		[FieldOffset(Offset = "0x30")]
		public bool UseUICameraAsReference;

		[Token(Token = "0x4001C3E")]
		[FieldOffset(Offset = "0x31")]
		[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x83F384", Offset = "0x83F384")]
		public bool SetRowOffsetTrigger;

		[Token(Token = "0x4001C3F")]
		[FieldOffset(Offset = "0x38")]
		public string RowOffsetTriggerName;

		[Token(Token = "0x4001C40")]
		[FieldOffset(Offset = "0x40")]
		[HideInInspector]
		public int RowOffsetID;

		[Token(Token = "0x6001CC0")]
		[Address(RVA = "0xA1B674", Offset = "0xA1B674", VA = "0xA1B674")]
		public AnimatedParticleData()
		{
		}
	}

	[Token(Token = "0x4001C36")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private AnimatedParticleData[] _animatedParticlesData;

	[Token(Token = "0x4001C37")]
	[FieldOffset(Offset = "0x20")]
	private ReelSpaceVFXTarget[] _cachedTargets;

	[Token(Token = "0x6001CBD")]
	[Address(RVA = "0xA1B180", Offset = "0xA1B180", VA = "0xA1B180")]
	public ReelSpaceVFXSource()
	{
	}

	[Token(Token = "0x6001CBE")]
	[Address(RVA = "0xA1B188", Offset = "0xA1B188", VA = "0xA1B188")]
	public void TriggerVFXAnimation()
	{
	}

	[Token(Token = "0x6001CBF")]
	[Address(RVA = "0xA1B530", Offset = "0xA1B530", VA = "0xA1B530")]
	public float GetLongestEffectDelay()
	{
		return default;
	}
}
