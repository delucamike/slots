using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20004A0")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x83FBF0", Offset = "0x83FBF0")]
public class SkinnableElementSpriteSetter : SkinnableElementBase<SkinnableElementSpriteSetter.SkinSpriteSetter>
{
	[Serializable]
	[Token(Token = "0x20004A1")]
	public class SkinSpriteSetter
	{
		[Token(Token = "0x4001C7A")]
		[FieldOffset(Offset = "0x10")]
		public string Skin;

		[Token(Token = "0x4001C7B")]
		[FieldOffset(Offset = "0x18")]
		[AttributeAttribute(Name = "SoftReferenceAttribute", RVA = "0x83FC64", Offset = "0x83FC64")]
		public SoftReference Sprite;

		[Token(Token = "0x4001C7C")]
		[FieldOffset(Offset = "0x20")]
		public Color Color;

		[Token(Token = "0x6001D09")]
		[Address(RVA = "0x1882460", Offset = "0x1882460", VA = "0x1882460")]
		public SkinSpriteSetter()
		{
		}
	}

	[Token(Token = "0x2000D7B")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83FCC8", Offset = "0x83FCC8")]
	private sealed class _003CTryLoadSkin_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004394")]
		[FieldOffset(Offset = "0x10")]
		internal SkinSpriteSetter skin;

		[Token(Token = "0x4004395")]
		[FieldOffset(Offset = "0x18")]
		internal SoftReference.ResourceAsyncRequest _003Crequest_003E__0;

		[Token(Token = "0x4004396")]
		[FieldOffset(Offset = "0x20")]
		internal Sprite _003Csprite_003E__0;

		[Token(Token = "0x4004397")]
		[FieldOffset(Offset = "0x28")]
		internal SkinnableElementSpriteSetter _0024this;

		[Token(Token = "0x4004398")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x4004399")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x400439A")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x17000D03")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60057AC")]
			[Address(RVA = "0x18823D8", Offset = "0x18823D8", VA = "0x18823D8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D04")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60057AD")]
			[Address(RVA = "0x18823E0", Offset = "0x18823E0", VA = "0x18823E0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60057AA")]
		[Address(RVA = "0x1881FF4", Offset = "0x1881FF4", VA = "0x1881FF4")]
		[DebuggerHidden]
		public _003CTryLoadSkin_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60057AB")]
		[Address(RVA = "0x188215C", Offset = "0x188215C", VA = "0x188215C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60057AE")]
		[Address(RVA = "0x18823E8", Offset = "0x18823E8", VA = "0x18823E8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60057AF")]
		[Address(RVA = "0x18823FC", Offset = "0x18823FC", VA = "0x18823FC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001C79")]
	[FieldOffset(Offset = "0x30")]
	private Image _image;

	[Token(Token = "0x6001D05")]
	[Address(RVA = "0x1881EB0", Offset = "0x1881EB0", VA = "0x1881EB0")]
	public SkinnableElementSpriteSetter()
	{
	}

	[Token(Token = "0x6001D06")]
	[Address(RVA = "0x1881F00", Offset = "0x1881F00", VA = "0x1881F00", Slot = "4")]
	protected override void Start()
	{
	}

	[Token(Token = "0x6001D07")]
	[Address(RVA = "0x1881F68", Offset = "0x1881F68", VA = "0x1881F68", Slot = "8")]
	[DebuggerHidden]
	protected override IEnumerator TryLoadSkin(SkinSpriteSetter skin)
	{
		return null;
	}

	[Token(Token = "0x6001D08")]
	[Address(RVA = "0x1881FFC", Offset = "0x1881FFC", VA = "0x1881FFC", Slot = "7")]
	protected override SkinSpriteSetter GetSkinByName(string skinName)
	{
		return null;
	}
}
