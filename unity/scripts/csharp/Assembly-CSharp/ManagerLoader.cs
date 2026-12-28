using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20007AC")]
public class ManagerLoader : ScriptableObject
{
	[Token(Token = "0x20007AD")]
	private class ManagerLoaderObject : MonoBehaviour
	{
		[Token(Token = "0x2000E23")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84AF6C", Offset = "0x84AF6C")]
		private sealed class _003CLoadManagersRoutine_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
		{
			[Token(Token = "0x40046DF")]
			[FieldOffset(Offset = "0x10")]
			internal ManagerLoader _003Coptions_003E__0;

			[Token(Token = "0x40046E0")]
			[FieldOffset(Offset = "0x18")]
			internal SoftReference.ResourceAsyncRequest _003Crequest_003E__0;

			[Token(Token = "0x40046E1")]
			[FieldOffset(Offset = "0x20")]
			internal GameObject _003CmanagerPrefab_003E__0;

			[Token(Token = "0x40046E2")]
			[FieldOffset(Offset = "0x28")]
			internal GameObject _003CnewObject_003E__0;

			[Token(Token = "0x40046E3")]
			[FieldOffset(Offset = "0x30")]
			internal ManagerLoaderObject _0024this;

			[Token(Token = "0x40046E4")]
			[FieldOffset(Offset = "0x38")]
			internal object _0024current;

			[Token(Token = "0x40046E5")]
			[FieldOffset(Offset = "0x40")]
			internal bool _0024disposing;

			[Token(Token = "0x40046E6")]
			[FieldOffset(Offset = "0x44")]
			internal int _0024PC;

			[Token(Token = "0x17000DD7")]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
			{
				[Token(Token = "0x6005ABF")]
				[Address(RVA = "0x19455D0", Offset = "0x19455D0", VA = "0x19455D0", Slot = "8")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x17000DD8")]
			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[Token(Token = "0x6005AC0")]
				[Address(RVA = "0x19455D8", Offset = "0x19455D8", VA = "0x19455D8", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x6005ABD")]
			[Address(RVA = "0x194509C", Offset = "0x194509C", VA = "0x194509C")]
			[DebuggerHidden]
			public _003CLoadManagersRoutine_003Ec__Iterator0()
			{
			}

			[Token(Token = "0x6005ABE")]
			[Address(RVA = "0x1945138", Offset = "0x1945138", VA = "0x1945138", Slot = "5")]
			public bool MoveNext()
			{
				return default;
			}

			[Token(Token = "0x6005AC1")]
			[Address(RVA = "0x19455E0", Offset = "0x19455E0", VA = "0x19455E0", Slot = "7")]
			[DebuggerHidden]
			public void Dispose()
			{
			}

			[Token(Token = "0x6005AC2")]
			[Address(RVA = "0x19455F4", Offset = "0x19455F4", VA = "0x19455F4", Slot = "6")]
			[DebuggerHidden]
			public void Reset()
			{
			}
		}

		[Token(Token = "0x2000E24")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84AFCC", Offset = "0x84AFCC")]
		private sealed class _003CWaitForAndroidPermission_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
		{
			[Token(Token = "0x2000E25")]
			private sealed class _003CWaitForAndroidPermission_003Ec__AnonStorey3
			{
				[Token(Token = "0x40046F0")]
				[FieldOffset(Offset = "0x10")]
				internal string permission;

				[Token(Token = "0x40046F1")]
				[FieldOffset(Offset = "0x18")]
				internal _003CWaitForAndroidPermission_003Ec__Iterator1 _003C_003Ef__ref_00241;

				[Token(Token = "0x6005AC9")]
				[Address(RVA = "0x1945C94", Offset = "0x1945C94", VA = "0x1945C94")]
				public _003CWaitForAndroidPermission_003Ec__AnonStorey3()
				{
				}
			}

			[Token(Token = "0x2000E26")]
			private sealed class _003CWaitForAndroidPermission_003Ec__AnonStorey2
			{
				[Token(Token = "0x40046F2")]
				[FieldOffset(Offset = "0x10")]
				internal bool isDone;

				[Token(Token = "0x40046F3")]
				[FieldOffset(Offset = "0x11")]
				internal bool nextPause;

				[Token(Token = "0x40046F4")]
				[FieldOffset(Offset = "0x12")]
				internal bool hasPermission;

				[Token(Token = "0x40046F5")]
				[FieldOffset(Offset = "0x18")]
				internal _003CWaitForAndroidPermission_003Ec__Iterator1 _003C_003Ef__ref_00241;

				[Token(Token = "0x40046F6")]
				[FieldOffset(Offset = "0x20")]
				internal _003CWaitForAndroidPermission_003Ec__AnonStorey3 _003C_003Ef__ref_00243;

				[Token(Token = "0x6005ACA")]
				[Address(RVA = "0x1945C9C", Offset = "0x1945C9C", VA = "0x1945C9C")]
				public _003CWaitForAndroidPermission_003Ec__AnonStorey2()
				{
				}

				[Token(Token = "0x6005ACB")]
				[Address(RVA = "0x1945D2C", Offset = "0x1945D2C", VA = "0x1945D2C")]
				internal void _003C_003Em__0()
				{
				}

				[Token(Token = "0x6005ACC")]
				[Address(RVA = "0x1945D38", Offset = "0x1945D38", VA = "0x1945D38")]
				internal void _003C_003Em__1()
				{
				}

				[Token(Token = "0x6005ACD")]
				[Address(RVA = "0x1945D44", Offset = "0x1945D44", VA = "0x1945D44")]
				internal void _003C_003Em__2(bool pause)
				{
				}

				[Token(Token = "0x6005ACE")]
				[Address(RVA = "0x1945D68", Offset = "0x1945D68", VA = "0x1945D68")]
				internal void _003C_003Em__3(Dictionary<string, int> grantedPermissions)
				{
				}

				[Token(Token = "0x6005ACF")]
				[Address(RVA = "0x1945F04", Offset = "0x1945F04", VA = "0x1945F04")]
				internal void _003C_003Em__4()
				{
				}

				[Token(Token = "0x6005AD0")]
				[Address(RVA = "0x1945F10", Offset = "0x1945F10", VA = "0x1945F10")]
				internal void _003C_003Em__5()
				{
				}
			}

			[Token(Token = "0x40046E7")]
			[FieldOffset(Offset = "0x10")]
			internal string permission;

			[Token(Token = "0x40046E8")]
			[FieldOffset(Offset = "0x18")]
			internal string _003CpermissionName_003E__0;

			[Token(Token = "0x40046E9")]
			[FieldOffset(Offset = "0x20")]
			internal Action<bool> _003ConPauseContinue_003E__1;

			[Token(Token = "0x40046EA")]
			[FieldOffset(Offset = "0x28")]
			internal ManagerLoaderObject _0024this;

			[Token(Token = "0x40046EB")]
			[FieldOffset(Offset = "0x30")]
			internal object _0024current;

			[Token(Token = "0x40046EC")]
			[FieldOffset(Offset = "0x38")]
			internal bool _0024disposing;

			[Token(Token = "0x40046ED")]
			[FieldOffset(Offset = "0x3C")]
			internal int _0024PC;

			[Token(Token = "0x40046EE")]
			[FieldOffset(Offset = "0x40")]
			private _003CWaitForAndroidPermission_003Ec__AnonStorey3 _0024locvar0;

			[Token(Token = "0x40046EF")]
			[FieldOffset(Offset = "0x48")]
			private _003CWaitForAndroidPermission_003Ec__AnonStorey2 _0024locvar1;

			[Token(Token = "0x17000DD9")]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
			{
				[Token(Token = "0x6005AC5")]
				[Address(RVA = "0x1945CA4", Offset = "0x1945CA4", VA = "0x1945CA4", Slot = "8")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x17000DDA")]
			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[Token(Token = "0x6005AC6")]
				[Address(RVA = "0x1945CAC", Offset = "0x1945CAC", VA = "0x1945CAC", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x6005AC3")]
			[Address(RVA = "0x1945130", Offset = "0x1945130", VA = "0x1945130")]
			[DebuggerHidden]
			public _003CWaitForAndroidPermission_003Ec__Iterator1()
			{
			}

			[Token(Token = "0x6005AC4")]
			[Address(RVA = "0x1945658", Offset = "0x1945658", VA = "0x1945658", Slot = "5")]
			public bool MoveNext()
			{
				return default;
			}

			[Token(Token = "0x6005AC7")]
			[Address(RVA = "0x1945CB4", Offset = "0x1945CB4", VA = "0x1945CB4", Slot = "7")]
			[DebuggerHidden]
			public void Dispose()
			{
			}

			[Token(Token = "0x6005AC8")]
			[Address(RVA = "0x1945CC8", Offset = "0x1945CC8", VA = "0x1945CC8", Slot = "6")]
			[DebuggerHidden]
			public void Reset()
			{
			}
		}

		[Token(Token = "0x4002811")]
		[FieldOffset(Offset = "0x18")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84AF10", Offset = "0x84AF10")]
		[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84AF10", Offset = "0x84AF10")]
		private Action<bool> m__onPauseEvent;

		[Token(Token = "0x140000F5")]
		private event Action<bool> _onPauseEvent
		{
			[Token(Token = "0x6002BD7")]
			[Address(RVA = "0x1944E44", Offset = "0x1944E44", VA = "0x1944E44")]
			add
			{
			}
			[Token(Token = "0x6002BD8")]
			[Address(RVA = "0x1944F2C", Offset = "0x1944F2C", VA = "0x1944F2C")]
			remove
			{
			}
		}

		[Token(Token = "0x6002BD6")]
		[Address(RVA = "0x1944E3C", Offset = "0x1944E3C", VA = "0x1944E3C")]
		public ManagerLoaderObject()
		{
		}

		[Token(Token = "0x6002BD9")]
		[Address(RVA = "0x1945014", Offset = "0x1945014", VA = "0x1945014")]
		private void OnApplicationPause(bool pause)
		{
		}

		[Token(Token = "0x6002BDA")]
		[Address(RVA = "0x1944DD0", Offset = "0x1944DD0", VA = "0x1944DD0")]
		[DebuggerHidden]
		public IEnumerator LoadManagersRoutine()
		{
			return null;
		}

		[Token(Token = "0x6002BDB")]
		[Address(RVA = "0x19450A4", Offset = "0x19450A4", VA = "0x19450A4")]
		[DebuggerHidden]
		private IEnumerator WaitForAndroidPermission(string permission)
		{
			return null;
		}
	}

	[Token(Token = "0x400280A")]
	private const string _kPopupTitle = "Permission required";

	[Token(Token = "0x400280B")]
	private const string _kPopupText = "To play Ellen’s Road to Riches Slots, you must first grant the app certain permissions. Press OK to see the permissions required.";

	[Token(Token = "0x400280C")]
	private const string _kPopupOk = "Ok";

	[Token(Token = "0x400280D")]
	private const string _kPopupSettings = "Go to Settings";

	[Token(Token = "0x400280E")]
	[FieldOffset(Offset = "0x18")]
	public bool DoInstantiateManagersManager;

	[Token(Token = "0x400280F")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "SoftReferenceAttribute", RVA = "0x84AE98", Offset = "0x84AE98")]
	public SoftReference ManagersManagerPrefab;

	[Token(Token = "0x4002810")]
	private const string AssetFilename = "ManagerLoader";

	[Token(Token = "0x6002BD4")]
	[Address(RVA = "0x1944CA8", Offset = "0x1944CA8", VA = "0x1944CA8")]
	public ManagerLoader()
	{
	}

	[Token(Token = "0x6002BD5")]
	[Address(RVA = "0x1944CB8", Offset = "0x1944CB8", VA = "0x1944CB8")]
	[AttributeAttribute(Name = "RuntimeInitializeOnLoadMethodAttribute", RVA = "0x84AEFC", Offset = "0x84AEFC")]
	public static void LoadManagersManager()
	{
	}
}
