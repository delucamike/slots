using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20005F0")]
[DisallowMultipleComponent]
public class LightweightParticleSystem : MonoBehaviour
{
	[Token(Token = "0x2000DCC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x845390", Offset = "0x845390")]
	private sealed class _003CDelayPlay_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400450B")]
		[FieldOffset(Offset = "0x10")]
		internal LightweightParticleSystem _0024this;

		[Token(Token = "0x400450C")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x400450D")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x400450E")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000D6D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005927")]
			[Address(RVA = "0x9107CC", Offset = "0x9107CC", VA = "0x9107CC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D6E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005928")]
			[Address(RVA = "0x9107D4", Offset = "0x9107D4", VA = "0x9107D4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005925")]
		[Address(RVA = "0x910610", Offset = "0x910610", VA = "0x910610")]
		[DebuggerHidden]
		public _003CDelayPlay_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005926")]
		[Address(RVA = "0x9106E8", Offset = "0x9106E8", VA = "0x9106E8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005929")]
		[Address(RVA = "0x9107DC", Offset = "0x9107DC", VA = "0x9107DC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600592A")]
		[Address(RVA = "0x9107F0", Offset = "0x9107F0", VA = "0x9107F0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000DCD")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8453F0", Offset = "0x8453F0")]
	private sealed class _003CDestroyParticleSystemRoutine_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400450F")]
		[FieldOffset(Offset = "0x10")]
		internal LightweightParticleSystem _0024this;

		[Token(Token = "0x4004510")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4004511")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4004512")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000D6F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600592D")]
			[Address(RVA = "0x9109BC", Offset = "0x9109BC", VA = "0x9109BC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D70")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600592E")]
			[Address(RVA = "0x9109C4", Offset = "0x9109C4", VA = "0x9109C4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600592B")]
		[Address(RVA = "0x9106E0", Offset = "0x9106E0", VA = "0x9106E0")]
		[DebuggerHidden]
		public _003CDestroyParticleSystemRoutine_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x600592C")]
		[Address(RVA = "0x910854", Offset = "0x910854", VA = "0x910854", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600592F")]
		[Address(RVA = "0x9109CC", Offset = "0x9109CC", VA = "0x9109CC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005930")]
		[Address(RVA = "0x9109E0", Offset = "0x9109E0", VA = "0x9109E0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4002233")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x845324", Offset = "0x845324")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x845324", Offset = "0x845324")]
	private Action<ParticleSystem> m_EnabledParticleSystem;

	[Token(Token = "0x4002234")]
	[FieldOffset(Offset = "0x20")]
	[HideInInspector]
	public ParticleSystemData Data;

	[Token(Token = "0x4002235")]
	[FieldOffset(Offset = "0x28")]
	private ParticleSystem _particleSystem;

	[Token(Token = "0x17000304")]
	public ParticleSystem ParticleSystem
	{
		[Token(Token = "0x600224C")]
		[Address(RVA = "0x910350", Offset = "0x910350", VA = "0x910350")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x140000DF")]
	public event Action<ParticleSystem> EnabledParticleSystem
	{
		[Token(Token = "0x600224A")]
		[Address(RVA = "0x910180", Offset = "0x910180", VA = "0x910180")]
		add
		{
		}
		[Token(Token = "0x600224B")]
		[Address(RVA = "0x910268", Offset = "0x910268", VA = "0x910268")]
		remove
		{
		}
	}

	[Token(Token = "0x6002249")]
	[Address(RVA = "0x910178", Offset = "0x910178", VA = "0x910178")]
	public LightweightParticleSystem()
	{
	}

	[Token(Token = "0x600224D")]
	[Address(RVA = "0x910358", Offset = "0x910358", VA = "0x910358")]
	public Coroutine DestroyParticles()
	{
		return null;
	}

	[Token(Token = "0x600224E")]
	[Address(RVA = "0x9103F0", Offset = "0x9103F0", VA = "0x9103F0")]
	protected void OnEnable()
	{
	}

	[Token(Token = "0x600224F")]
	[Address(RVA = "0x9105A4", Offset = "0x9105A4", VA = "0x9105A4")]
	[DebuggerHidden]
	private IEnumerator DelayPlay()
	{
		return null;
	}

	[Token(Token = "0x6002250")]
	[Address(RVA = "0x910618", Offset = "0x910618", VA = "0x910618")]
	private void Play()
	{
	}

	[Token(Token = "0x6002251")]
	[Address(RVA = "0x910384", Offset = "0x910384", VA = "0x910384")]
	[DebuggerHidden]
	private IEnumerator DestroyParticleSystemRoutine()
	{
		return null;
	}
}
