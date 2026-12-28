using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using Uniject;

namespace UnityEngine.Purchasing.Extension;

[Token(Token = "0x2000071")]
[HideInInspector]
[AttributeAttribute(Name = "AddComponentMenu", RVA = "0x8113A4", Offset = "0x8113A4")]
internal class UnityUtil : MonoBehaviour, IUtil
{
	[Token(Token = "0x2000072")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x811400", Offset = "0x811400")]
	private sealed class _003CDelayedCoroutine_003Ed__29 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x400015A")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x400015B")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x400015C")]
		[FieldOffset(Offset = "0x20")]
		public IEnumerator coroutine;

		[Token(Token = "0x400015D")]
		[FieldOffset(Offset = "0x28")]
		public int delay;

		[Token(Token = "0x400015E")]
		[FieldOffset(Offset = "0x30")]
		public UnityUtil _003C_003E4__this;

		[Token(Token = "0x1700002E")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x60001B3")]
			[Address(RVA = "0x199D4AC", Offset = "0x199D4AC", VA = "0x199D4AC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700002F")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60001B5")]
			[Address(RVA = "0x199D518", Offset = "0x199D518", VA = "0x199D518", Slot = "5")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60001B0")]
		[Address(RVA = "0x199CD6C", Offset = "0x199CD6C", VA = "0x199CD6C")]
		[DebuggerHidden]
		public _003CDelayedCoroutine_003Ed__29(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x60001B1")]
		[Address(RVA = "0x199D3DC", Offset = "0x199D3DC", VA = "0x199D3DC", Slot = "8")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x60001B2")]
		[Address(RVA = "0x199D3E0", Offset = "0x199D3E0", VA = "0x199D3E0", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60001B4")]
		[Address(RVA = "0x199D4B4", Offset = "0x199D4B4", VA = "0x199D4B4", Slot = "7")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x4000156")]
	[FieldOffset(Offset = "0x0")]
	private static List<Action> s_Callbacks;

	[Token(Token = "0x4000157")]
	[FieldOffset(Offset = "0x8")]
	private static bool s_CallbacksPending;

	[Token(Token = "0x4000158")]
	[FieldOffset(Offset = "0x10")]
	private static List<RuntimePlatform> s_PcControlledPlatforms;

	[Token(Token = "0x4000159")]
	[FieldOffset(Offset = "0x18")]
	private List<Action<bool>> pauseListeners;

	[Token(Token = "0x17000026")]
	public DateTime currentTime
	{
		[Token(Token = "0x6000199")]
		[Address(RVA = "0x199C7A8", Offset = "0x199C7A8", VA = "0x199C7A8", Slot = "9")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000027")]
	public string persistentDataPath
	{
		[Token(Token = "0x600019A")]
		[Address(RVA = "0x199C80C", Offset = "0x199C80C", VA = "0x199C80C", Slot = "10")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000028")]
	public RuntimePlatform platform
	{
		[Token(Token = "0x600019B")]
		[Address(RVA = "0x199C818", Offset = "0x199C818", VA = "0x199C818", Slot = "11")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000029")]
	public bool isEditor
	{
		[Token(Token = "0x600019C")]
		[Address(RVA = "0x199C824", Offset = "0x199C824", VA = "0x199C824", Slot = "12")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700002A")]
	public string deviceModel
	{
		[Token(Token = "0x600019D")]
		[Address(RVA = "0x199C830", Offset = "0x199C830", VA = "0x199C830", Slot = "13")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700002B")]
	public string deviceName
	{
		[Token(Token = "0x600019E")]
		[Address(RVA = "0x199C83C", Offset = "0x199C83C", VA = "0x199C83C", Slot = "14")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700002C")]
	public DeviceType deviceType
	{
		[Token(Token = "0x600019F")]
		[Address(RVA = "0x199C848", Offset = "0x199C848", VA = "0x199C848", Slot = "15")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700002D")]
	public string operatingSystem
	{
		[Token(Token = "0x60001A0")]
		[Address(RVA = "0x199C854", Offset = "0x199C854", VA = "0x199C854", Slot = "16")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000198")]
	public T[] GetAnyComponentsOfType<T>() where T : class
	{
		return null;
	}

	[Token(Token = "0x60001A1")]
	[Address(RVA = "0x199C860", Offset = "0x199C860", VA = "0x199C860", Slot = "4")]
	private object Uniject_002EIUtil_002EInitiateCoroutine(IEnumerator start)
	{
		return null;
	}

	[Token(Token = "0x60001A2")]
	[Address(RVA = "0x199C868", Offset = "0x199C868", VA = "0x199C868", Slot = "5")]
	private void Uniject_002EIUtil_002EInitiateCoroutine(IEnumerator start, int delay)
	{
	}

	[Token(Token = "0x60001A3")]
	[Address(RVA = "0x199C910", Offset = "0x199C910", VA = "0x199C910", Slot = "6")]
	public void RunOnMainThread(Action runnable)
	{
	}

	[Token(Token = "0x60001A4")]
	[Address(RVA = "0x199CA40", Offset = "0x199CA40", VA = "0x199CA40", Slot = "17")]
	public object GetWaitForSeconds(int seconds)
	{
		return null;
	}

	[Token(Token = "0x60001A5")]
	[Address(RVA = "0x199CAA4", Offset = "0x199CAA4", VA = "0x199CAA4")]
	private void Start()
	{
	}

	[Token(Token = "0x60001A6")]
	public static T FindInstanceOfType<T>() where T : MonoBehaviour
	{
		return null;
	}

	[Token(Token = "0x60001A7")]
	public static T LoadResourceInstanceOfType<T>() where T : MonoBehaviour
	{
		return null;
	}

	[Token(Token = "0x60001A8")]
	[Address(RVA = "0x199CB24", Offset = "0x199CB24", VA = "0x199CB24")]
	public static bool PcPlatform()
	{
		return default;
	}

	[Token(Token = "0x60001A9")]
	[Address(RVA = "0x199CBB8", Offset = "0x199CBB8", VA = "0x199CBB8")]
	public static void DebugLog(string message, params object[] args)
	{
	}

	[Token(Token = "0x60001AA")]
	[Address(RVA = "0x199C86C", Offset = "0x199C86C", VA = "0x199C86C")]
	private IEnumerator DelayedCoroutine(IEnumerator coroutine, int delay)
	{
		return null;
	}

	[Token(Token = "0x60001AB")]
	[Address(RVA = "0x199CD98", Offset = "0x199CD98", VA = "0x199CD98")]
	private void Update()
	{
	}

	[Token(Token = "0x60001AC")]
	[Address(RVA = "0x199D044", Offset = "0x199D044", VA = "0x199D044", Slot = "7")]
	public void AddPauseListener(Action<bool> runnable)
	{
	}

	[Token(Token = "0x60001AD")]
	[Address(RVA = "0x199D0B0", Offset = "0x199D0B0", VA = "0x199D0B0")]
	public void OnApplicationPause(bool paused)
	{
	}

	[Token(Token = "0x60001AE")]
	[Address(RVA = "0x199D1D8", Offset = "0x199D1D8", VA = "0x199D1D8")]
	public UnityUtil()
	{
	}
}
