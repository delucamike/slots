using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000493")]
public class ReelsToMainCameraSpaceConverter : MonoBehaviour
{
	[Token(Token = "0x2000D74")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83F580", Offset = "0x83F580")]
	private sealed class _003CConvertObjectSpace_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400435E")]
		[FieldOffset(Offset = "0x10")]
		internal Camera _003CreelsCamera_003E__0;

		[Token(Token = "0x400435F")]
		[FieldOffset(Offset = "0x18")]
		internal Transform _003CdummyTransform_003E__0;

		[Token(Token = "0x4004360")]
		[FieldOffset(Offset = "0x20")]
		internal Transform _003CoriginalParent_003E__0;

		[Token(Token = "0x4004361")]
		[FieldOffset(Offset = "0x28")]
		internal Vector3 _003CminWorldPoint_003E__0;

		[Token(Token = "0x4004362")]
		[FieldOffset(Offset = "0x34")]
		internal Vector3 _003CmaxWorldPoint_003E__0;

		[Token(Token = "0x4004363")]
		[FieldOffset(Offset = "0x40")]
		internal Vector3 _003CminViewportOffset_003E__0;

		[Token(Token = "0x4004364")]
		[FieldOffset(Offset = "0x4C")]
		internal Vector3 _003CmaxViewportOffset_003E__0;

		[Token(Token = "0x4004365")]
		[FieldOffset(Offset = "0x58")]
		internal Vector2 _003CpreConversionOffset_003E__0;

		[Token(Token = "0x4004366")]
		[FieldOffset(Offset = "0x60")]
		internal RectTransform _003CrawImageRect_003E__0;

		[Token(Token = "0x4004367")]
		[FieldOffset(Offset = "0x68")]
		internal Vector2 _003CpostConversionOffset_003E__0;

		[Token(Token = "0x4004368")]
		[FieldOffset(Offset = "0x70")]
		internal Vector2 _003CsizeRatio_003E__0;

		[Token(Token = "0x4004369")]
		[FieldOffset(Offset = "0x78")]
		internal Vector3 _003ClocalScale_003E__0;

		[Token(Token = "0x400436A")]
		[FieldOffset(Offset = "0x84")]
		internal Vector3 _003ClocalPosition_003E__0;

		[Token(Token = "0x400436B")]
		[FieldOffset(Offset = "0x90")]
		internal ReelsToMainCameraSpaceConverter _0024this;

		[Token(Token = "0x400436C")]
		[FieldOffset(Offset = "0x98")]
		internal object _0024current;

		[Token(Token = "0x400436D")]
		[FieldOffset(Offset = "0xA0")]
		internal bool _0024disposing;

		[Token(Token = "0x400436E")]
		[FieldOffset(Offset = "0xA4")]
		internal int _0024PC;

		[Token(Token = "0x17000CF9")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600578A")]
			[Address(RVA = "0xA1D56C", Offset = "0xA1D56C", VA = "0xA1D56C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CFA")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600578B")]
			[Address(RVA = "0xA1D574", Offset = "0xA1D574", VA = "0xA1D574", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005788")]
		[Address(RVA = "0xA1CAD0", Offset = "0xA1CAD0", VA = "0xA1CAD0")]
		[DebuggerHidden]
		public _003CConvertObjectSpace_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005789")]
		[Address(RVA = "0xA1CD80", Offset = "0xA1CD80", VA = "0xA1CD80", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600578C")]
		[Address(RVA = "0xA1D57C", Offset = "0xA1D57C", VA = "0xA1D57C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600578D")]
		[Address(RVA = "0xA1D590", Offset = "0xA1D590", VA = "0xA1D590", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001C4B")]
	[FieldOffset(Offset = "0x18")]
	private bool _isConvertingObjectSpace;

	[Token(Token = "0x4001C4C")]
	[FieldOffset(Offset = "0x0")]
	private static Sprite sSharedSprite;

	[Token(Token = "0x4001C4D")]
	[FieldOffset(Offset = "0x19")]
	public bool CheckForViewport;

	[Token(Token = "0x4001C4E")]
	[FieldOffset(Offset = "0x8")]
	private static Stack<Image> sImageStack;

	[Token(Token = "0x4001C4F")]
	[FieldOffset(Offset = "0x20")]
	private Image _dummyImg;

	[Token(Token = "0x4001C50")]
	private const float kVerticalOffset = 1.02f;

	[Token(Token = "0x1700029E")]
	private static Sprite SharedSprite
	{
		[Token(Token = "0x6001CCD")]
		[Address(RVA = "0xA1C720", Offset = "0xA1C720", VA = "0xA1C720")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6001CCC")]
	[Address(RVA = "0xA1C710", Offset = "0xA1C710", VA = "0xA1C710")]
	public ReelsToMainCameraSpaceConverter()
	{
	}

	[Token(Token = "0x6001CCE")]
	[Address(RVA = "0xA1C87C", Offset = "0xA1C87C", VA = "0xA1C87C")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6001CCF")]
	[Address(RVA = "0xA1C960", Offset = "0xA1C960", VA = "0xA1C960")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6001CD0")]
	[Address(RVA = "0xA1C8F4", Offset = "0xA1C8F4", VA = "0xA1C8F4")]
	[DebuggerHidden]
	private IEnumerator ConvertObjectSpace()
	{
		return null;
	}

	[Token(Token = "0x6001CD1")]
	[Address(RVA = "0xA1CAD8", Offset = "0xA1CAD8", VA = "0xA1CAD8")]
	private static Image UnpoolDummyImage()
	{
		return null;
	}

	[Token(Token = "0x6001CD2")]
	[Address(RVA = "0xA1C9A8", Offset = "0xA1C9A8", VA = "0xA1C9A8")]
	private static void PoolDummyImage(Image dummyImage)
	{
	}
}
