using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200078C")]
[AttributeAttribute(Name = "CreateAssetMenuAttribute", RVA = "0x849C20", Offset = "0x849C20")]
public class SoftPanelInfos : ScriptableObject
{
	[Token(Token = "0x2000E08")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849D58", Offset = "0x849D58")]
	private sealed class _003CLoadReferences_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004640")]
		[FieldOffset(Offset = "0x10")]
		internal UIManager uiManager;

		[Token(Token = "0x4004641")]
		[FieldOffset(Offset = "0x18")]
		internal Context context;

		[Token(Token = "0x4004642")]
		[FieldOffset(Offset = "0x20")]
		internal SoftPanelInfos _0024this;

		[Token(Token = "0x4004643")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4004644")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4004645")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000DAB")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005A25")]
			[Address(RVA = "0xA843F4", Offset = "0xA843F4", VA = "0xA843F4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000DAC")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005A26")]
			[Address(RVA = "0xA843FC", Offset = "0xA843FC", VA = "0xA843FC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005A23")]
		[Address(RVA = "0xA83DE4", Offset = "0xA83DE4", VA = "0xA83DE4")]
		[DebuggerHidden]
		public _003CLoadReferences_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005A24")]
		[Address(RVA = "0xA84254", Offset = "0xA84254", VA = "0xA84254", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005A27")]
		[Address(RVA = "0xA84404", Offset = "0xA84404", VA = "0xA84404", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005A28")]
		[Address(RVA = "0xA84418", Offset = "0xA84418", VA = "0xA84418", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000E09")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849DB8", Offset = "0x849DB8")]
	private sealed class _003CWaitForLoadPanels_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004646")]
		[FieldOffset(Offset = "0x10")]
		internal SoftPanelInfo[] softPanelsInfos;

		[Token(Token = "0x4004647")]
		[FieldOffset(Offset = "0x18")]
		internal SoftPanelInfo[] _0024locvar0;

		[Token(Token = "0x4004648")]
		[FieldOffset(Offset = "0x20")]
		internal int _0024locvar1;

		[Token(Token = "0x4004649")]
		[FieldOffset(Offset = "0x28")]
		internal SoftPanelInfo _003CpanelInfo_003E__1;

		[Token(Token = "0x400464A")]
		[FieldOffset(Offset = "0x30")]
		internal UIManager uiManager;

		[Token(Token = "0x400464B")]
		[FieldOffset(Offset = "0x38")]
		internal Context context;

		[Token(Token = "0x400464C")]
		[FieldOffset(Offset = "0x40")]
		internal UIManager.RequestPanelAsync _003CrequestPanel_003E__2;

		[Token(Token = "0x400464D")]
		[FieldOffset(Offset = "0x48")]
		internal object _0024current;

		[Token(Token = "0x400464E")]
		[FieldOffset(Offset = "0x50")]
		internal bool _0024disposing;

		[Token(Token = "0x400464F")]
		[FieldOffset(Offset = "0x54")]
		internal int _0024PC;

		[Token(Token = "0x17000DAD")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005A2B")]
			[Address(RVA = "0xA845F0", Offset = "0xA845F0", VA = "0xA845F0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000DAE")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005A2C")]
			[Address(RVA = "0xA845F8", Offset = "0xA845F8", VA = "0xA845F8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005A29")]
		[Address(RVA = "0xA84068", Offset = "0xA84068", VA = "0xA84068")]
		[DebuggerHidden]
		public _003CWaitForLoadPanels_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6005A2A")]
		[Address(RVA = "0xA8447C", Offset = "0xA8447C", VA = "0xA8447C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005A2D")]
		[Address(RVA = "0xA84600", Offset = "0xA84600", VA = "0xA84600", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005A2E")]
		[Address(RVA = "0xA84614", Offset = "0xA84614", VA = "0xA84614", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000E0A")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849E18", Offset = "0x849E18")]
	private sealed class _003CWaitForPreparingPanels_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004650")]
		[FieldOffset(Offset = "0x10")]
		internal SoftPanelInfo[] softPanelsInfos;

		[Token(Token = "0x4004651")]
		[FieldOffset(Offset = "0x18")]
		internal SoftPanelInfo[] _0024locvar0;

		[Token(Token = "0x4004652")]
		[FieldOffset(Offset = "0x20")]
		internal int _0024locvar1;

		[Token(Token = "0x4004653")]
		[FieldOffset(Offset = "0x28")]
		internal SoftPanelInfo _003CpanelInfo_003E__1;

		[Token(Token = "0x4004654")]
		[FieldOffset(Offset = "0x30")]
		internal UIManager uiManager;

		[Token(Token = "0x4004655")]
		[FieldOffset(Offset = "0x38")]
		internal Context context;

		[Token(Token = "0x4004656")]
		[FieldOffset(Offset = "0x40")]
		internal UIManager.RequestPanelAsync _003CrequestPanel_003E__2;

		[Token(Token = "0x4004657")]
		[FieldOffset(Offset = "0x48")]
		internal object _0024current;

		[Token(Token = "0x4004658")]
		[FieldOffset(Offset = "0x50")]
		internal bool _0024disposing;

		[Token(Token = "0x4004659")]
		[FieldOffset(Offset = "0x54")]
		internal int _0024PC;

		[Token(Token = "0x17000DAF")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005A31")]
			[Address(RVA = "0xA84C04", Offset = "0xA84C04", VA = "0xA84C04", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000DB0")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005A32")]
			[Address(RVA = "0xA84C0C", Offset = "0xA84C0C", VA = "0xA84C0C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005A2F")]
		[Address(RVA = "0xA84110", Offset = "0xA84110", VA = "0xA84110")]
		[DebuggerHidden]
		public _003CWaitForPreparingPanels_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6005A30")]
		[Address(RVA = "0xA84A68", Offset = "0xA84A68", VA = "0xA84A68", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005A33")]
		[Address(RVA = "0xA84C14", Offset = "0xA84C14", VA = "0xA84C14", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005A34")]
		[Address(RVA = "0xA84C28", Offset = "0xA84C28", VA = "0xA84C28", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000E0B")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849E78", Offset = "0x849E78")]
	private sealed class _003CWaitForPreparingDialogs_003Ec__Iterator3 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400465A")]
		[FieldOffset(Offset = "0x10")]
		internal SoftDialogInfo[] dialogInfos;

		[Token(Token = "0x400465B")]
		[FieldOffset(Offset = "0x18")]
		internal SoftDialogInfo[] _0024locvar0;

		[Token(Token = "0x400465C")]
		[FieldOffset(Offset = "0x20")]
		internal int _0024locvar1;

		[Token(Token = "0x400465D")]
		[FieldOffset(Offset = "0x28")]
		internal SoftDialogInfo _003CdialogInfo_003E__1;

		[Token(Token = "0x400465E")]
		[FieldOffset(Offset = "0x30")]
		internal UIManager uiManager;

		[Token(Token = "0x400465F")]
		[FieldOffset(Offset = "0x38")]
		internal Context context;

		[Token(Token = "0x4004660")]
		[FieldOffset(Offset = "0x40")]
		internal TemplatePanelManager.RequestDialogAsync _003CrequestDialog_003E__2;

		[Token(Token = "0x4004661")]
		[FieldOffset(Offset = "0x48")]
		internal object _0024current;

		[Token(Token = "0x4004662")]
		[FieldOffset(Offset = "0x50")]
		internal bool _0024disposing;

		[Token(Token = "0x4004663")]
		[FieldOffset(Offset = "0x54")]
		internal int _0024PC;

		[Token(Token = "0x17000DB1")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005A37")]
			[Address(RVA = "0xA849E0", Offset = "0xA849E0", VA = "0xA849E0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000DB2")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005A38")]
			[Address(RVA = "0xA849E8", Offset = "0xA849E8", VA = "0xA849E8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005A35")]
		[Address(RVA = "0xA841B8", Offset = "0xA841B8", VA = "0xA841B8")]
		[DebuggerHidden]
		public _003CWaitForPreparingDialogs_003Ec__Iterator3()
		{
		}

		[Token(Token = "0x6005A36")]
		[Address(RVA = "0xA84850", Offset = "0xA84850", VA = "0xA84850", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005A39")]
		[Address(RVA = "0xA849F0", Offset = "0xA849F0", VA = "0xA849F0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005A3A")]
		[Address(RVA = "0xA84A04", Offset = "0xA84A04", VA = "0xA84A04", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000E0C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849ED8", Offset = "0x849ED8")]
	private sealed class _003CWaitForPreparingAssets_003Ec__Iterator4 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004664")]
		[FieldOffset(Offset = "0x10")]
		internal SoftReference[] assets;

		[Token(Token = "0x4004665")]
		[FieldOffset(Offset = "0x18")]
		internal SoftReference[] _0024locvar0;

		[Token(Token = "0x4004666")]
		[FieldOffset(Offset = "0x20")]
		internal int _0024locvar1;

		[Token(Token = "0x4004667")]
		[FieldOffset(Offset = "0x28")]
		internal SoftReference _003CassetRef_003E__1;

		[Token(Token = "0x4004668")]
		[FieldOffset(Offset = "0x30")]
		internal Context context;

		[Token(Token = "0x4004669")]
		[FieldOffset(Offset = "0x38")]
		internal SoftReference.ResourceAsyncRequest _003Crequest_003E__2;

		[Token(Token = "0x400466A")]
		[FieldOffset(Offset = "0x40")]
		internal object _0024current;

		[Token(Token = "0x400466B")]
		[FieldOffset(Offset = "0x48")]
		internal bool _0024disposing;

		[Token(Token = "0x400466C")]
		[FieldOffset(Offset = "0x4C")]
		internal int _0024PC;

		[Token(Token = "0x17000DB3")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005A3D")]
			[Address(RVA = "0xA847C8", Offset = "0xA847C8", VA = "0xA847C8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000DB4")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005A3E")]
			[Address(RVA = "0xA847D0", Offset = "0xA847D0", VA = "0xA847D0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005A3B")]
		[Address(RVA = "0xA8424C", Offset = "0xA8424C", VA = "0xA8424C")]
		[DebuggerHidden]
		public _003CWaitForPreparingAssets_003Ec__Iterator4()
		{
		}

		[Token(Token = "0x6005A3C")]
		[Address(RVA = "0xA84678", Offset = "0xA84678", VA = "0xA84678", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005A3F")]
		[Address(RVA = "0xA847D8", Offset = "0xA847D8", VA = "0xA847D8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005A40")]
		[Address(RVA = "0xA847EC", Offset = "0xA847EC", VA = "0xA847EC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400277F")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "ListAttribute", RVA = "0x849C80", Offset = "0x849C80")]
	[SerializeField]
	private SoftPanelInfo[] _softPanels;

	[Token(Token = "0x4002780")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "ListAttribute", RVA = "0x849CBC", Offset = "0x849CBC")]
	[SerializeField]
	private SoftDialogInfo[] _softDialogs;

	[Token(Token = "0x4002781")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private SoftReference[] _assetReferences;

	[Token(Token = "0x6002ADA")]
	[Address(RVA = "0xA83A78", Offset = "0xA83A78", VA = "0xA83A78")]
	public SoftPanelInfos()
	{
	}

	[Token(Token = "0x6002ADB")]
	[Address(RVA = "0xA83A80", Offset = "0xA83A80", VA = "0xA83A80")]
	public void GetSoftReferencesToDownload(ref List<SoftReference> referencesToDownload)
	{
	}

	[Token(Token = "0x6002ADC")]
	[Address(RVA = "0xA83D48", Offset = "0xA83D48", VA = "0xA83D48")]
	[DebuggerHidden]
	public IEnumerator LoadReferences(UIManager uiManager, Context context)
	{
		return null;
	}

	[Token(Token = "0x6002ADD")]
	[Address(RVA = "0xA83DEC", Offset = "0xA83DEC", VA = "0xA83DEC")]
	public void UnloadReference(UIManager uiManager)
	{
	}

	[Token(Token = "0x6002ADE")]
	[Address(RVA = "0xA83FC8", Offset = "0xA83FC8", VA = "0xA83FC8")]
	[DebuggerHidden]
	private IEnumerator WaitForLoadPanels(SoftPanelInfo[] softPanelsInfos, UIManager uiManager, Context context)
	{
		return null;
	}

	[Token(Token = "0x6002ADF")]
	[Address(RVA = "0xA84070", Offset = "0xA84070", VA = "0xA84070")]
	[DebuggerHidden]
	private IEnumerator WaitForPreparingPanels(SoftPanelInfo[] softPanelsInfos, UIManager uiManager, Context context)
	{
		return null;
	}

	[Token(Token = "0x6002AE0")]
	[Address(RVA = "0xA83E38", Offset = "0xA83E38", VA = "0xA83E38")]
	private void UnloadPanels(SoftPanelInfo[] softPanelsInfos, UIManager uiManager)
	{
	}

	[Token(Token = "0x6002AE1")]
	[Address(RVA = "0xA84118", Offset = "0xA84118", VA = "0xA84118")]
	[DebuggerHidden]
	private IEnumerator WaitForPreparingDialogs(SoftDialogInfo[] dialogInfos, UIManager uiManager, Context context)
	{
		return null;
	}

	[Token(Token = "0x6002AE2")]
	[Address(RVA = "0xA83EF4", Offset = "0xA83EF4", VA = "0xA83EF4")]
	private void UnloadDialogs(SoftDialogInfo[] dialogInfos, UIManager uiManager)
	{
	}

	[Token(Token = "0x6002AE3")]
	[Address(RVA = "0xA841C0", Offset = "0xA841C0", VA = "0xA841C0")]
	[DebuggerHidden]
	private IEnumerator WaitForPreparingAssets(SoftReference[] assets, Context context)
	{
		return null;
	}
}
