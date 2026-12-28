using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20002A1")]
public class NotePickerVisual : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x20002A2")]
	public class NoteSetup
	{
		[Token(Token = "0x4000F85")]
		[FieldOffset(Offset = "0x10")]
		public string Name;

		[Token(Token = "0x4000F86")]
		[FieldOffset(Offset = "0x18")]
		public Color Glow;

		[Token(Token = "0x4000F87")]
		[FieldOffset(Offset = "0x28")]
		public Color GlowOverlay;

		[Token(Token = "0x4000F88")]
		[FieldOffset(Offset = "0x38")]
		public Color Shadow;

		[Token(Token = "0x4000F89")]
		[FieldOffset(Offset = "0x48")]
		public Color Base;

		[Token(Token = "0x4000F8A")]
		[FieldOffset(Offset = "0x58")]
		public Color SecondColor;

		[Token(Token = "0x4000F8B")]
		[FieldOffset(Offset = "0x68")]
		public Color Highlight01;

		[Token(Token = "0x4000F8C")]
		[FieldOffset(Offset = "0x78")]
		public Color Highlight02;

		[Token(Token = "0x600106E")]
		[Address(RVA = "0xBCA360", Offset = "0xBCA360", VA = "0xBCA360")]
		public NoteSetup()
		{
		}
	}

	[Token(Token = "0x4000F7D")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private Image _glow;

	[Token(Token = "0x4000F7E")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Image _glowOverlay;

	[Token(Token = "0x4000F7F")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Image _shadow;

	[Token(Token = "0x4000F80")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private Image _base;

	[Token(Token = "0x4000F81")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private Image _secondColor;

	[Token(Token = "0x4000F82")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private Image _highlight01;

	[Token(Token = "0x4000F83")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private Image _highlight02;

	[Token(Token = "0x4000F84")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private NoteSetup[] _setups;

	[Token(Token = "0x600106C")]
	[Address(RVA = "0xBC9F5C", Offset = "0xBC9F5C", VA = "0xBC9F5C")]
	public NotePickerVisual()
	{
	}

	[Token(Token = "0x600106D")]
	[Address(RVA = "0xBC9F64", Offset = "0xBC9F64", VA = "0xBC9F64")]
	public void SetupRandomly()
	{
	}
}
