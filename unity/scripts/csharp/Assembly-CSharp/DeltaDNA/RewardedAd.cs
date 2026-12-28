using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;

namespace DeltaDNA;

[Token(Token = "0x20007F8")]
public class RewardedAd : Ad
{
	[Token(Token = "0x2000E2C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84C6E8", Offset = "0x84C6E8")]
	private sealed class _003CNotifyOnLoadedDelayable_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004709")]
		[FieldOffset(Offset = "0x10")]
		internal float waitFor;

		[Token(Token = "0x400470A")]
		[FieldOffset(Offset = "0x18")]
		internal RewardedAd _0024this;

		[Token(Token = "0x400470B")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x400470C")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x400470D")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000DDD")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005AE1")]
			[Address(RVA = "0xC98E64", Offset = "0xC98E64", VA = "0xC98E64", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000DDE")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005AE2")]
			[Address(RVA = "0xC98E6C", Offset = "0xC98E6C", VA = "0xC98E6C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005ADF")]
		[Address(RVA = "0xC987D8", Offset = "0xC987D8", VA = "0xC987D8")]
		[DebuggerHidden]
		public _003CNotifyOnLoadedDelayable_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005AE0")]
		[Address(RVA = "0xC98CC4", Offset = "0xC98CC4", VA = "0xC98CC4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005AE3")]
		[Address(RVA = "0xC98E74", Offset = "0xC98E74", VA = "0xC98E74", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005AE4")]
		[Address(RVA = "0xC98E88", Offset = "0xC98E88", VA = "0xC98E88", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4002897")]
	[FieldOffset(Offset = "0x18")]
	private bool waitingToLoad;

	[Token(Token = "0x4002898")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84C5AC", Offset = "0x84C5AC")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84C5AC", Offset = "0x84C5AC")]
	private Action<RewardedAd> m_OnRewardedAdLoaded;

	[Token(Token = "0x4002899")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84C5E8", Offset = "0x84C5E8")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84C5E8", Offset = "0x84C5E8")]
	private Action<RewardedAd> m_OnRewardedAdExpired;

	[Token(Token = "0x400289A")]
	[FieldOffset(Offset = "0x30")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84C624", Offset = "0x84C624")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84C624", Offset = "0x84C624")]
	private Action<RewardedAd> m_OnRewardedAdOpened;

	[Token(Token = "0x400289B")]
	[FieldOffset(Offset = "0x38")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84C660", Offset = "0x84C660")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84C660", Offset = "0x84C660")]
	private Action<RewardedAd, string> m_OnRewardedAdFailedToOpen;

	[Token(Token = "0x400289C")]
	[FieldOffset(Offset = "0x40")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84C69C", Offset = "0x84C69C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84C69C", Offset = "0x84C69C")]
	private Action<RewardedAd, bool> m_OnRewardedAdClosed;

	[Token(Token = "0x170004C1")]
	public string RewardType
	{
		[Token(Token = "0x6002D9A")]
		[Address(RVA = "0xC98408", Offset = "0xC98408", VA = "0xC98408")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170004C2")]
	public long RewardAmount
	{
		[Token(Token = "0x6002D9B")]
		[Address(RVA = "0xC984A0", Offset = "0xC984A0", VA = "0xC984A0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x140000F9")]
	public event Action<RewardedAd> OnRewardedAdLoaded
	{
		[Token(Token = "0x6002D8B")]
		[Address(RVA = "0xC96DC8", Offset = "0xC96DC8", VA = "0xC96DC8")]
		add
		{
		}
		[Token(Token = "0x6002D8C")]
		[Address(RVA = "0xC96EB0", Offset = "0xC96EB0", VA = "0xC96EB0")]
		remove
		{
		}
	}

	[Token(Token = "0x140000FA")]
	public event Action<RewardedAd> OnRewardedAdExpired
	{
		[Token(Token = "0x6002D8D")]
		[Address(RVA = "0xC96F98", Offset = "0xC96F98", VA = "0xC96F98")]
		add
		{
		}
		[Token(Token = "0x6002D8E")]
		[Address(RVA = "0xC97080", Offset = "0xC97080", VA = "0xC97080")]
		remove
		{
		}
	}

	[Token(Token = "0x140000FB")]
	public event Action<RewardedAd> OnRewardedAdOpened
	{
		[Token(Token = "0x6002D8F")]
		[Address(RVA = "0xC97168", Offset = "0xC97168", VA = "0xC97168")]
		add
		{
		}
		[Token(Token = "0x6002D90")]
		[Address(RVA = "0xC97250", Offset = "0xC97250", VA = "0xC97250")]
		remove
		{
		}
	}

	[Token(Token = "0x140000FC")]
	public event Action<RewardedAd, string> OnRewardedAdFailedToOpen
	{
		[Token(Token = "0x6002D91")]
		[Address(RVA = "0xC97338", Offset = "0xC97338", VA = "0xC97338")]
		add
		{
		}
		[Token(Token = "0x6002D92")]
		[Address(RVA = "0xC97420", Offset = "0xC97420", VA = "0xC97420")]
		remove
		{
		}
	}

	[Token(Token = "0x140000FD")]
	public event Action<RewardedAd, bool> OnRewardedAdClosed
	{
		[Token(Token = "0x6002D93")]
		[Address(RVA = "0xC97508", Offset = "0xC97508", VA = "0xC97508")]
		add
		{
		}
		[Token(Token = "0x6002D94")]
		[Address(RVA = "0xC975F0", Offset = "0xC975F0", VA = "0xC975F0")]
		remove
		{
		}
	}

	[Token(Token = "0x6002D8A")]
	[Address(RVA = "0xC9684C", Offset = "0xC9684C", VA = "0xC9684C")]
	private RewardedAd(Engagement engagement)
	{
	}

	[Token(Token = "0x6002D95")]
	[Address(RVA = "0xC976D8", Offset = "0xC976D8", VA = "0xC976D8")]
	public static RewardedAd Create()
	{
		return null;
	}

	[Token(Token = "0x6002D96")]
	[Address(RVA = "0xC97858", Offset = "0xC97858", VA = "0xC97858")]
	public static RewardedAd Create(Engagement engagement)
	{
		return null;
	}

	[Token(Token = "0x6002D97")]
	[Address(RVA = "0xC83A10", Offset = "0xC83A10", VA = "0xC83A10")]
	internal static RewardedAd CreateUnchecked(Engagement engagement)
	{
		return null;
	}

	[Token(Token = "0x6002D98")]
	[Address(RVA = "0xC97900", Offset = "0xC97900", VA = "0xC97900", Slot = "4")]
	public override bool IsReady()
	{
		return default;
	}

	[Token(Token = "0x6002D99")]
	[Address(RVA = "0xC97ADC", Offset = "0xC97ADC", VA = "0xC97ADC", Slot = "5")]
	public override void Show()
	{
	}

	[Token(Token = "0x6002D9C")]
	[Address(RVA = "0xC98510", Offset = "0xC98510", VA = "0xC98510")]
	private void NotifyOnLoaded()
	{
	}

	[Token(Token = "0x6002D9D")]
	[Address(RVA = "0xC9874C", Offset = "0xC9874C", VA = "0xC9874C")]
	[DebuggerHidden]
	private IEnumerator NotifyOnLoadedDelayable(float waitFor)
	{
		return null;
	}

	[Token(Token = "0x6002D9E")]
	[Address(RVA = "0xC987E0", Offset = "0xC987E0", VA = "0xC987E0")]
	private void NotifyOnOpened(string decisionPoint)
	{
	}

	[Token(Token = "0x6002D9F")]
	[Address(RVA = "0xC98898", Offset = "0xC98898", VA = "0xC98898")]
	private void OnRewaredAdOpenedHandler()
	{
	}

	[Token(Token = "0x6002DA0")]
	[Address(RVA = "0xC989F4", Offset = "0xC989F4", VA = "0xC989F4")]
	private void OnRewardedAdFailedToOpenHandler(string reason)
	{
	}

	[Token(Token = "0x6002DA1")]
	[Address(RVA = "0xC98BB8", Offset = "0xC98BB8", VA = "0xC98BB8")]
	private void OnRewardedAdClosedHandler(bool reward)
	{
	}
}
