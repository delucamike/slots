using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20004DD")]
public class NavigationWorldGrpController : MonoBehaviour
{
	[Token(Token = "0x2000D9E")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x841AF0", Offset = "0x841AF0")]
	private sealed class _003CCheckDownload_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400444D")]
		[FieldOffset(Offset = "0x10")]
		internal string sceneId;

		[Token(Token = "0x400444E")]
		[FieldOffset(Offset = "0x18")]
		internal List<SoftReference> _003Creferences_003E__0;

		[Token(Token = "0x400444F")]
		[FieldOffset(Offset = "0x20")]
		internal Reference<AssetsDownloadManager.VerificationResult> _003Cresult_003E__0;

		[Token(Token = "0x4004450")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4004451")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4004452")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000D35")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005859")]
			[Address(RVA = "0xAE635C", Offset = "0xAE635C", VA = "0xAE635C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D36")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600585A")]
			[Address(RVA = "0xAE6364", Offset = "0xAE6364", VA = "0xAE6364", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005857")]
		[Address(RVA = "0xAE5EE4", Offset = "0xAE5EE4", VA = "0xAE5EE4")]
		[DebuggerHidden]
		public _003CCheckDownload_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005858")]
		[Address(RVA = "0xAE61B4", Offset = "0xAE61B4", VA = "0xAE61B4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600585B")]
		[Address(RVA = "0xAE636C", Offset = "0xAE636C", VA = "0xAE636C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600585C")]
		[Address(RVA = "0xAE6380", Offset = "0xAE6380", VA = "0xAE6380", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001DB2")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string _worldId;

	[Token(Token = "0x4001DB3")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Button _button;

	[Token(Token = "0x4001DB4")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Image _worldImage;

	[Token(Token = "0x4001DB5")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private GameObject _loadingGameObject;

	[Token(Token = "0x4001DB6")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private GameObject _offlineGameObject;

	[Token(Token = "0x4001DB7")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private Text _offlineText;

	[Token(Token = "0x4001DB8")]
	private const string _offlineDescKey = "Slot_Offline_desc";

	[Token(Token = "0x4001DB9")]
	private const string _loadingKey = "Loading_title";

	[Token(Token = "0x4001DBA")]
	[FieldOffset(Offset = "0x48")]
	private Text _textLoading;

	[Token(Token = "0x6001E63")]
	[Address(RVA = "0xAE5880", Offset = "0xAE5880", VA = "0xAE5880")]
	public NavigationWorldGrpController()
	{
	}

	[Token(Token = "0x6001E64")]
	[Address(RVA = "0xAE58F8", Offset = "0xAE58F8", VA = "0xAE58F8")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001E65")]
	[Address(RVA = "0xAE5B44", Offset = "0xAE5B44", VA = "0xAE5B44")]
	public void Initalize(ImageWorldNavigationReference.SceneData worldData, WorldNavigationPanel worldNavigationPanel)
	{
	}

	[Token(Token = "0x6001E66")]
	[Address(RVA = "0xAE5C24", Offset = "0xAE5C24", VA = "0xAE5C24")]
	public void OnButtonClick()
	{
	}

	[Token(Token = "0x6001E67")]
	[Address(RVA = "0xAE5E78", Offset = "0xAE5E78", VA = "0xAE5E78")]
	[DebuggerHidden]
	public IEnumerator CheckDownload(string sceneId)
	{
		return null;
	}

	[Token(Token = "0x6001E68")]
	[Address(RVA = "0xAE5EEC", Offset = "0xAE5EEC", VA = "0xAE5EEC")]
	public void ActiveOfflineMode()
	{
	}

	[Token(Token = "0x6001E69")]
	[Address(RVA = "0xAE6050", Offset = "0xAE6050", VA = "0xAE6050")]
	public void DeactiveOfflineMode()
	{
	}
}
