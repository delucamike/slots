using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002F7")]
public class SkyboxFreeSpinIntroQualityLevelDensitySetter : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x20002F8")]
	public class QualityRangeDensity
	{
		[Token(Token = "0x4001179")]
		[FieldOffset(Offset = "0x10")]
		public int MinLevel;

		[Token(Token = "0x400117A")]
		[FieldOffset(Offset = "0x14")]
		public int MaxLevel;

		[Token(Token = "0x400117B")]
		[FieldOffset(Offset = "0x18")]
		[AttributeAttribute(Name = "RangeAttribute", RVA = "0x82F97C", Offset = "0x82F97C")]
		public float Density;

		[Token(Token = "0x600124B")]
		[Address(RVA = "0x1882CBC", Offset = "0x1882CBC", VA = "0x1882CBC")]
		public QualityRangeDensity()
		{
		}
	}

	[Token(Token = "0x4001177")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private List<SkyboxFreeSpinIntroReplacementHandler> _componentsToManage;

	[Token(Token = "0x4001178")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private List<QualityRangeDensity> _densitySetups;

	[Token(Token = "0x6001247")]
	[Address(RVA = "0x1882844", Offset = "0x1882844", VA = "0x1882844")]
	public SkyboxFreeSpinIntroQualityLevelDensitySetter()
	{
	}

	[Token(Token = "0x6001248")]
	[Address(RVA = "0x188284C", Offset = "0x188284C", VA = "0x188284C")]
	private void Start()
	{
	}

	[Token(Token = "0x6001249")]
	[Address(RVA = "0x1882B4C", Offset = "0x1882B4C", VA = "0x1882B4C")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x600124A")]
	[Address(RVA = "0x1882974", Offset = "0x1882974", VA = "0x1882974")]
	private void SetForQualityLevel(int qualityLevel)
	{
	}
}
