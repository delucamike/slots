using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000235")]
public class ArrowVFXController : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x2000236")]
	private class VFXData
	{
		[Token(Token = "0x4000C88")]
		[FieldOffset(Offset = "0x10")]
		public string VFXId;

		[Token(Token = "0x4000C89")]
		[FieldOffset(Offset = "0x18")]
		public GameObject VFXPrefab;

		[Token(Token = "0x6000DFE")]
		[Address(RVA = "0x18DA818", Offset = "0x18DA818", VA = "0x18DA818")]
		public VFXData()
		{
		}
	}

	[Token(Token = "0x2000B54")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x827E80", Offset = "0x827E80")]
	private sealed class _003CTriggerVFX_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000B55")]
		private sealed class _003CTriggerVFX_003Ec__AnonStorey1
		{
			[Token(Token = "0x4003833")]
			[FieldOffset(Offset = "0x10")]
			internal string vfxId;

			[Token(Token = "0x4003834")]
			[FieldOffset(Offset = "0x18")]
			internal _003CTriggerVFX_003Ec__Iterator0 _003C_003Ef__ref_00240;

			[Token(Token = "0x6004D21")]
			[Address(RVA = "0x18DA6FC", Offset = "0x18DA6FC", VA = "0x18DA6FC")]
			public _003CTriggerVFX_003Ec__AnonStorey1()
			{
			}

			[Token(Token = "0x6004D22")]
			[Address(RVA = "0x18DA78C", Offset = "0x18DA78C", VA = "0x18DA78C")]
			internal bool _003C_003Em__0(VFXData data)
			{
				return default;
			}
		}

		[Token(Token = "0x400382B")]
		[FieldOffset(Offset = "0x10")]
		internal string vfxId;

		[Token(Token = "0x400382C")]
		[FieldOffset(Offset = "0x18")]
		internal VFXData _003CvfxData_003E__0;

		[Token(Token = "0x400382D")]
		[FieldOffset(Offset = "0x20")]
		internal GameObject _003Cvfx_003E__0;

		[Token(Token = "0x400382E")]
		[FieldOffset(Offset = "0x28")]
		internal ArrowVFXController _0024this;

		[Token(Token = "0x400382F")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x4003830")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x4003831")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x4003832")]
		[FieldOffset(Offset = "0x40")]
		private _003CTriggerVFX_003Ec__AnonStorey1 _0024locvar0;

		[Token(Token = "0x17000A09")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004D1D")]
			[Address(RVA = "0x18DA704", Offset = "0x18DA704", VA = "0x18DA704", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A0A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004D1E")]
			[Address(RVA = "0x18DA70C", Offset = "0x18DA70C", VA = "0x18DA70C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004D1B")]
		[Address(RVA = "0x18DA2A8", Offset = "0x18DA2A8", VA = "0x18DA2A8")]
		[DebuggerHidden]
		public _003CTriggerVFX_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004D1C")]
		[Address(RVA = "0x18DA3CC", Offset = "0x18DA3CC", VA = "0x18DA3CC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004D1F")]
		[Address(RVA = "0x18DA714", Offset = "0x18DA714", VA = "0x18DA714", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004D20")]
		[Address(RVA = "0x18DA728", Offset = "0x18DA728", VA = "0x18DA728", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000C84")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private List<VFXData> _vfxDatas;

	[Token(Token = "0x4000C85")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Transform _vfxParent;

	[Token(Token = "0x4000C86")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private float _arrowVFXDelay;

	[Token(Token = "0x4000C87")]
	[FieldOffset(Offset = "0x30")]
	private GameObject _currentActiveVfx;

	[Token(Token = "0x6000DFA")]
	[Address(RVA = "0x18DA134", Offset = "0x18DA134", VA = "0x18DA134")]
	public ArrowVFXController()
	{
	}

	[Token(Token = "0x6000DFB")]
	[Address(RVA = "0x18DA144", Offset = "0x18DA144", VA = "0x18DA144")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000DFC")]
	[Address(RVA = "0x18DA21C", Offset = "0x18DA21C", VA = "0x18DA21C")]
	[DebuggerHidden]
	public IEnumerator TriggerVFX(string vfxId)
	{
		return null;
	}

	[Token(Token = "0x6000DFD")]
	[Address(RVA = "0x18DA2B0", Offset = "0x18DA2B0", VA = "0x18DA2B0")]
	public void DeactivateAllVFX()
	{
	}
}
