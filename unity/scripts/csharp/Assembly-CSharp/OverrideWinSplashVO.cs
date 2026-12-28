using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200040B")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x839710", Offset = "0x839710")]
public class OverrideWinSplashVO : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x200040C")]
	public class ThresholdOverride
	{
		[Token(Token = "0x4001813")]
		[FieldOffset(Offset = "0x10")]
		public string OriginalVO;

		[Token(Token = "0x4001814")]
		[FieldOffset(Offset = "0x18")]
		public string ReplacementVO;

		[Token(Token = "0x6001909")]
		[Address(RVA = "0x1864434", Offset = "0x1864434", VA = "0x1864434")]
		public ThresholdOverride()
		{
		}
	}

	[Token(Token = "0x400180F")]
	[FieldOffset(Offset = "0x18")]
	public string WonCreditsVO;

	[Token(Token = "0x4001810")]
	[FieldOffset(Offset = "0x20")]
	public string WonNothingVO;

	[Token(Token = "0x4001811")]
	[FieldOffset(Offset = "0x28")]
	public List<ThresholdOverride> ThresholdOverrides;

	[Token(Token = "0x4001812")]
	[FieldOffset(Offset = "0x30")]
	private WinsSplashController _winSplashController;

	[Token(Token = "0x6001905")]
	[Address(RVA = "0x1863FFC", Offset = "0x1863FFC", VA = "0x1863FFC")]
	public OverrideWinSplashVO()
	{
	}

	[Token(Token = "0x6001906")]
	[Address(RVA = "0x1864064", Offset = "0x1864064", VA = "0x1864064")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001907")]
	[Address(RVA = "0x1864114", Offset = "0x1864114", VA = "0x1864114")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6001908")]
	[Address(RVA = "0x18641F8", Offset = "0x18641F8", VA = "0x18641F8")]
	private void OverrideVO(WinsPanel winsPanel)
	{
	}
}
