using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000798")]
public abstract class BasePanel : MonoBehaviour
{
	[Token(Token = "0x2000E18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84A770", Offset = "0x84A770")]
	private sealed class _003COnInAnimationStart_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40046B1")]
		[FieldOffset(Offset = "0x10")]
		internal object _0024current;

		[Token(Token = "0x40046B2")]
		[FieldOffset(Offset = "0x18")]
		internal bool _0024disposing;

		[Token(Token = "0x40046B3")]
		[FieldOffset(Offset = "0x1C")]
		internal int _0024PC;

		[Token(Token = "0x17000DC7")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005A7F")]
			[Address(RVA = "0x1911EA0", Offset = "0x1911EA0", VA = "0x1911EA0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000DC8")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005A80")]
			[Address(RVA = "0x1911EA8", Offset = "0x1911EA8", VA = "0x1911EA8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005A7D")]
		[Address(RVA = "0x1911A4C", Offset = "0x1911A4C", VA = "0x1911A4C")]
		[DebuggerHidden]
		public _003COnInAnimationStart_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005A7E")]
		[Address(RVA = "0x1911E90", Offset = "0x1911E90", VA = "0x1911E90", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005A81")]
		[Address(RVA = "0x1911EB0", Offset = "0x1911EB0", VA = "0x1911EB0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005A82")]
		[Address(RVA = "0x1911EB4", Offset = "0x1911EB4", VA = "0x1911EB4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000E19")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84A7D0", Offset = "0x84A7D0")]
	private sealed class _003COnExitAnimationStart_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40046B4")]
		[FieldOffset(Offset = "0x10")]
		internal object _0024current;

		[Token(Token = "0x40046B5")]
		[FieldOffset(Offset = "0x18")]
		internal bool _0024disposing;

		[Token(Token = "0x40046B6")]
		[FieldOffset(Offset = "0x1C")]
		internal int _0024PC;

		[Token(Token = "0x17000DC9")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005A85")]
			[Address(RVA = "0x1911E18", Offset = "0x1911E18", VA = "0x1911E18", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000DCA")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005A86")]
			[Address(RVA = "0x1911E20", Offset = "0x1911E20", VA = "0x1911E20", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005A83")]
		[Address(RVA = "0x1911AB0", Offset = "0x1911AB0", VA = "0x1911AB0")]
		[DebuggerHidden]
		public _003COnExitAnimationStart_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6005A84")]
		[Address(RVA = "0x1911E08", Offset = "0x1911E08", VA = "0x1911E08", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005A87")]
		[Address(RVA = "0x1911E28", Offset = "0x1911E28", VA = "0x1911E28", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005A88")]
		[Address(RVA = "0x1911E2C", Offset = "0x1911E2C", VA = "0x1911E2C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40027C5")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "LayerAttribute", RVA = "0x84A6C0", Offset = "0x84A6C0")]
	public string Layer;

	[Token(Token = "0x40027C6")]
	[FieldOffset(Offset = "0x20")]
	public int order;

	[Token(Token = "0x40027C7")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	protected Button _continueButton;

	[Token(Token = "0x40027C8")]
	[FieldOffset(Offset = "0x30")]
	public bool IsFocusable;

	[Token(Token = "0x40027C9")]
	[FieldOffset(Offset = "0x31")]
	public bool UseVFXBackground;

	[Token(Token = "0x40027CA")]
	[FieldOffset(Offset = "0x32")]
	public bool NeverDisable;

	[Token(Token = "0x40027CB")]
	[FieldOffset(Offset = "0x33")]
	public bool IgnoresHideAll;

	[Token(Token = "0x40027CC")]
	[FieldOffset(Offset = "0x34")]
	public bool CanLockButtons;

	[Token(Token = "0x40027CD")]
	[FieldOffset(Offset = "0x38")]
	public Animator UIAnimator;

	[Token(Token = "0x40027CE")]
	[FieldOffset(Offset = "0x40")]
	public string InAnimation;

	[Token(Token = "0x40027CF")]
	[FieldOffset(Offset = "0x48")]
	public string OutAnimation;

	[Token(Token = "0x40027D0")]
	[FieldOffset(Offset = "0x50")]
	public float InAnimationDelay;

	[Token(Token = "0x40027D1")]
	[FieldOffset(Offset = "0x54")]
	public float OutAnimationDuration;

	[Token(Token = "0x40027D2")]
	[FieldOffset(Offset = "0x58")]
	[HideInInspector]
	public bool IsTransitionActive;

	[NonSerialized]
	[Token(Token = "0x40027D3")]
	[FieldOffset(Offset = "0x5C")]
	public int NumberOfTimeDisabled;

	[NonSerialized]
	[Token(Token = "0x40027D4")]
	[FieldOffset(Offset = "0x60")]
	public int NumberOfTimeDisabledWithException;

	[Token(Token = "0x40027D5")]
	[FieldOffset(Offset = "0x68")]
	public List<string> BlockExceptions;

	[Token(Token = "0x40027D6")]
	[FieldOffset(Offset = "0x70")]
	[HideInInspector]
	public List<Selectable> BlockableElements;

	[Token(Token = "0x40027D7")]
	[FieldOffset(Offset = "0x78")]
	[HideInInspector]
	public List<GraphicRaycaster> BlockableElementsOnAnim;

	[Token(Token = "0x40027D8")]
	[FieldOffset(Offset = "0x80")]
	protected UIStateController _controller;

	[Token(Token = "0x40027D9")]
	[FieldOffset(Offset = "0x88")]
	[SerializeField]
	private KeyboardMapping _keyboardOwner;

	[Token(Token = "0x40027DA")]
	[FieldOffset(Offset = "0x90")]
	[SerializeField]
	private bool _shouldIgnoreKeyboardMapping;

	[Token(Token = "0x40027DB")]
	[FieldOffset(Offset = "0x98")]
	private KeyboardManager.Action _backAction;

	[Token(Token = "0x40027DC")]
	[FieldOffset(Offset = "0xA0")]
	private KeyboardManager.Action _continueAction;

	[Token(Token = "0x6002B51")]
	[Address(RVA = "0x19110D4", Offset = "0x19110D4", VA = "0x19110D4")]
	protected BasePanel()
	{
	}

	[Token(Token = "0x6002B52")]
	[Address(RVA = "0x19111B0", Offset = "0x19111B0", VA = "0x19111B0")]
	public KeyboardMapping GetOrCreateKeyboardMapping()
	{
		return null;
	}

	[Token(Token = "0x6002B53")]
	[Address(RVA = "0x1911338", Offset = "0x1911338", VA = "0x1911338")]
	public bool HasKeyboardMapping()
	{
		return default;
	}

	[Token(Token = "0x6002B54")]
	[Address(RVA = "0x19113AC", Offset = "0x19113AC", VA = "0x19113AC", Slot = "4")]
	protected virtual void Awake()
	{
	}

	[Token(Token = "0x6002B55")]
	[Address(RVA = "0x191143C", Offset = "0x191143C", VA = "0x191143C", Slot = "5")]
	protected virtual void OnDestroy()
	{
	}

	[Token(Token = "0x6002B56")]
	[Address(RVA = "0x1911514", Offset = "0x1911514", VA = "0x1911514")]
	private void RegisterBackKeyboardCallback()
	{
	}

	[Token(Token = "0x6002B57")]
	[Address(RVA = "0x1911564", Offset = "0x1911564", VA = "0x1911564", Slot = "6")]
	protected virtual KeyboardManager.Action GetBackKeyboardAction()
	{
		return null;
	}

	[Token(Token = "0x6002B58")]
	[Address(RVA = "0x191160C", Offset = "0x191160C", VA = "0x191160C")]
	private void RegisterSpaceKeyboardCallback()
	{
	}

	[Token(Token = "0x6002B59")]
	[Address(RVA = "0x191165C", Offset = "0x191165C", VA = "0x191165C", Slot = "7")]
	protected virtual KeyboardManager.Action GetSpaceKeyboardAction()
	{
		return null;
	}

	[Token(Token = "0x6002B5A")]
	[Address(RVA = "0x1911704", Offset = "0x1911704", VA = "0x1911704", Slot = "8")]
	protected virtual void Start()
	{
	}

	[Token(Token = "0x6002B5B")]
	[Address(RVA = "0x1911740", Offset = "0x1911740", VA = "0x1911740")]
	public void Activate()
	{
	}

	[Token(Token = "0x6002B5C")]
	[Address(RVA = "0x191174C", Offset = "0x191174C", VA = "0x191174C")]
	public void Deactivate()
	{
	}

	[Token(Token = "0x6002B5D")]
	[Address(RVA = "0x1911758", Offset = "0x1911758", VA = "0x1911758", Slot = "9")]
	protected virtual void RegisterKeyboardMapping()
	{
	}

	[Token(Token = "0x6002B5E")]
	[Address(RVA = "0x1911890", Offset = "0x1911890", VA = "0x1911890", Slot = "10")]
	protected virtual void OnActivate()
	{
	}

	[Token(Token = "0x6002B5F")]
	[Address(RVA = "0x191189C", Offset = "0x191189C", VA = "0x191189C", Slot = "11")]
	protected virtual void OnDeactivate()
	{
	}

	[Token(Token = "0x6002B60")]
	[Address(RVA = "0x19119C0", Offset = "0x19119C0", VA = "0x19119C0", Slot = "12")]
	public virtual void OnFocusGained()
	{
	}

	[Token(Token = "0x6002B61")]
	[Address(RVA = "0x19119C4", Offset = "0x19119C4", VA = "0x19119C4", Slot = "13")]
	public virtual void OnFocusLost()
	{
	}

	[Token(Token = "0x6002B62")]
	[Address(RVA = "0x19119C8", Offset = "0x19119C8", VA = "0x19119C8", Slot = "14")]
	public virtual bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x6002B63")]
	[Address(RVA = "0x19119EC", Offset = "0x19119EC", VA = "0x19119EC", Slot = "15")]
	public virtual void OnCloseClicked()
	{
	}

	[Token(Token = "0x6002B64")]
	[Address(RVA = "0x19119F0", Offset = "0x19119F0", VA = "0x19119F0", Slot = "16")]
	[DebuggerHidden]
	public virtual IEnumerator OnInAnimationStart()
	{
		return null;
	}

	[Token(Token = "0x6002B65")]
	[Address(RVA = "0x1911A54", Offset = "0x1911A54", VA = "0x1911A54", Slot = "17")]
	[DebuggerHidden]
	public virtual IEnumerator OnExitAnimationStart()
	{
		return null;
	}

	[Token(Token = "0x6002B66")]
	[Address(RVA = "0x1911AB8", Offset = "0x1911AB8", VA = "0x1911AB8", Slot = "18")]
	public virtual bool ShowEvenIfAssetNotPresent()
	{
		return default;
	}

	[Token(Token = "0x6002B67")]
	[Address(RVA = "0x1911AC0", Offset = "0x1911AC0", VA = "0x1911AC0", Slot = "19")]
	public virtual List<SoftReference> GetAllSoftReferences()
	{
		return null;
	}

	[Token(Token = "0x6002B68")]
	[Address(RVA = "0x1911AC8", Offset = "0x1911AC8", VA = "0x1911AC8")]
	public bool AreAllAssetDownloaded()
	{
		return default;
	}

	[Token(Token = "0x6002B69")]
	[Address(RVA = "0x1911BC8", Offset = "0x1911BC8", VA = "0x1911BC8")]
	public void DownloadAllAsset(Action onCompleted)
	{
	}

	[Token(Token = "0x6002B6A")]
	[Address(RVA = "0x1911D0C", Offset = "0x1911D0C", VA = "0x1911D0C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84A750", Offset = "0x84A750")]
	private void _003CGetBackKeyboardAction_003Em__0()
	{
	}

	[Token(Token = "0x6002B6B")]
	[Address(RVA = "0x1911D18", Offset = "0x1911D18", VA = "0x1911D18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84A760", Offset = "0x84A760")]
	private void _003CGetSpaceKeyboardAction_003Em__1()
	{
	}
}
[Token(Token = "0x2000799")]
public class BasePanel<T> : BasePanel where T : BasePanel, new()
{
	[Token(Token = "0x17000472")]
	public static T Instance
	{
		[Token(Token = "0x6002B6D")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6002B6C")]
	public BasePanel()
	{
	}

	[Token(Token = "0x6002B6E")]
	public static void Show()
	{
	}

	[Token(Token = "0x6002B6F")]
	public static void Hide()
	{
	}

	[Token(Token = "0x6002B70")]
	public static void Refresh()
	{
	}

	[Token(Token = "0x6002B71")]
	public void ChangeLayer(string layer)
	{
	}

	[Token(Token = "0x6002B72")]
	public void SetLayer()
	{
	}

	[Token(Token = "0x6002B73")]
	public void SetOrdering(int order)
	{
	}

	[Token(Token = "0x6002B74")]
	public static void Toggle()
	{
	}
}
