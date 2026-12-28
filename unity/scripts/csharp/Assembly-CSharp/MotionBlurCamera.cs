using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000517")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x842B84", Offset = "0x842B84")]
public class MotionBlurCamera : MonoBehaviour
{
	[Token(Token = "0x2000518")]
	private enum BlurMode
	{
		[Token(Token = "0x4001E5A")]
		OverTrail,
		[Token(Token = "0x4001E5B")]
		UnderTrail,
		[Token(Token = "0x4001E5C")]
		Shader
	}

	[Token(Token = "0x2000DAE")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x842C18", Offset = "0x842C18")]
	private sealed class _003CDelayedMax_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400449D")]
		[FieldOffset(Offset = "0x10")]
		internal float max;

		[Token(Token = "0x400449E")]
		[FieldOffset(Offset = "0x18")]
		internal MotionBlurCamera _0024this;

		[Token(Token = "0x400449F")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x40044A0")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40044A1")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000D51")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60058B2")]
			[Address(RVA = "0xAD0EC8", Offset = "0xAD0EC8", VA = "0xAD0EC8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D52")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60058B3")]
			[Address(RVA = "0xAD0ED0", Offset = "0xAD0ED0", VA = "0xAD0ED0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60058B0")]
		[Address(RVA = "0xAD0DD0", Offset = "0xAD0DD0", VA = "0xAD0DD0")]
		[DebuggerHidden]
		public _003CDelayedMax_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60058B1")]
		[Address(RVA = "0xAD0DD8", Offset = "0xAD0DD8", VA = "0xAD0DD8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60058B4")]
		[Address(RVA = "0xAD0ED8", Offset = "0xAD0ED8", VA = "0xAD0ED8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60058B5")]
		[Address(RVA = "0xAD0EEC", Offset = "0xAD0EEC", VA = "0xAD0EEC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001E50")]
	[FieldOffset(Offset = "0x18")]
	private Camera _camera;

	[Token(Token = "0x4001E51")]
	[FieldOffset(Offset = "0x20")]
	private CameraClearFlags _defaultClearFlag;

	[Token(Token = "0x4001E52")]
	[FieldOffset(Offset = "0x28")]
	public Material BlurMaterial;

	[Token(Token = "0x4001E53")]
	[FieldOffset(Offset = "0x30")]
	public Material CopyMaterial;

	[Token(Token = "0x4001E54")]
	[FieldOffset(Offset = "0x38")]
	public Material BlendMaterial;

	[Token(Token = "0x4001E55")]
	[FieldOffset(Offset = "0x40")]
	public Material ShaderMaterial;

	[Token(Token = "0x4001E56")]
	[FieldOffset(Offset = "0x48")]
	private RenderTexture _tempBuffer;

	[Token(Token = "0x4001E57")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private BlurMode _blurMode;

	[Token(Token = "0x4001E58")]
	[FieldOffset(Offset = "0x54")]
	[SerializeField]
	private float _maxShaderRangeDelay;

	[Token(Token = "0x6001F60")]
	[Address(RVA = "0xAD0584", Offset = "0xAD0584", VA = "0xAD0584")]
	public MotionBlurCamera()
	{
	}

	[Token(Token = "0x6001F61")]
	[Address(RVA = "0xAD059C", Offset = "0xAD059C", VA = "0xAD059C")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001F62")]
	[Address(RVA = "0xAD05F4", Offset = "0xAD05F4", VA = "0xAD05F4")]
	private void Start()
	{
	}

	[Token(Token = "0x6001F63")]
	[Address(RVA = "0xAD07F0", Offset = "0xAD07F0", VA = "0xAD07F0")]
	private void OnPostRender()
	{
	}

	[Token(Token = "0x6001F64")]
	[Address(RVA = "0xAD09B4", Offset = "0xAD09B4", VA = "0xAD09B4")]
	private void OnPreRender()
	{
	}

	[Token(Token = "0x6001F65")]
	[Address(RVA = "0xAD0AE8", Offset = "0xAD0AE8", VA = "0xAD0AE8")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6001F66")]
	[Address(RVA = "0xAD0B50", Offset = "0xAD0B50", VA = "0xAD0B50")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6001F67")]
	[Address(RVA = "0xAD0B84", Offset = "0xAD0B84", VA = "0xAD0B84")]
	public void SetShaderBlurRangeMin(float min)
	{
	}

	[Token(Token = "0x6001F68")]
	[Address(RVA = "0xAD0C44", Offset = "0xAD0C44", VA = "0xAD0C44")]
	public void SetShaderBlurRangeMax(float max)
	{
	}

	[Token(Token = "0x6001F69")]
	[Address(RVA = "0xAD0CB4", Offset = "0xAD0CB4", VA = "0xAD0CB4")]
	public void SetShaderBlurRangeMaxDelayed(float max)
	{
	}

	[Token(Token = "0x6001F6A")]
	[Address(RVA = "0xAD0D44", Offset = "0xAD0D44", VA = "0xAD0D44")]
	[DebuggerHidden]
	private IEnumerator DelayedMax(float max)
	{
		return null;
	}
}
