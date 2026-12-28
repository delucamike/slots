using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.Store;
using UnityEngine.UI;

[Token(Token = "0x2000084")]
[AttributeAttribute(Name = "AddComponentMenu", RVA = "0x817E9C", Offset = "0x817E9C")]
public class IAPDemo : MonoBehaviour, IStoreListener
{
	[Serializable]
	[Token(Token = "0x2000085")]
	public class UnityChannelPurchaseError
	{
		[Token(Token = "0x40001F1")]
		[FieldOffset(Offset = "0x10")]
		public string error;

		[Token(Token = "0x40001F2")]
		[FieldOffset(Offset = "0x18")]
		public UnityChannelPurchaseInfo purchaseInfo;

		[Token(Token = "0x6000354")]
		[Address(RVA = "0xD42988", Offset = "0xD42988", VA = "0xD42988")]
		public UnityChannelPurchaseError()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000086")]
	public class UnityChannelPurchaseInfo
	{
		[Token(Token = "0x40001F3")]
		[FieldOffset(Offset = "0x10")]
		public string productCode;

		[Token(Token = "0x40001F4")]
		[FieldOffset(Offset = "0x18")]
		public string gameOrderId;

		[Token(Token = "0x40001F5")]
		[FieldOffset(Offset = "0x20")]
		public string orderQueryToken;

		[Token(Token = "0x6000355")]
		[Address(RVA = "0xD42990", Offset = "0xD42990", VA = "0xD42990")]
		public UnityChannelPurchaseInfo()
		{
		}
	}

	[Token(Token = "0x2000087")]
	private class UnityChannelLoginHandler : ILoginListener
	{
		[Token(Token = "0x40001F6")]
		[FieldOffset(Offset = "0x10")]
		internal Action initializeSucceededAction;

		[Token(Token = "0x40001F7")]
		[FieldOffset(Offset = "0x18")]
		internal Action<string> initializeFailedAction;

		[Token(Token = "0x40001F8")]
		[FieldOffset(Offset = "0x20")]
		internal Action<UserInfo> loginSucceededAction;

		[Token(Token = "0x40001F9")]
		[FieldOffset(Offset = "0x28")]
		internal Action<string> loginFailedAction;

		[Token(Token = "0x6000356")]
		[Address(RVA = "0xD4109C", Offset = "0xD4109C", VA = "0xD4109C")]
		public UnityChannelLoginHandler()
		{
		}

		[Token(Token = "0x6000357")]
		[Address(RVA = "0xD42818", Offset = "0xD42818", VA = "0xD42818", Slot = "4")]
		public void OnInitialized()
		{
		}

		[Token(Token = "0x6000358")]
		[Address(RVA = "0xD42844", Offset = "0xD42844", VA = "0xD42844", Slot = "5")]
		public void OnInitializeFailed(string message)
		{
		}

		[Token(Token = "0x6000359")]
		[Address(RVA = "0xD428B0", Offset = "0xD428B0", VA = "0xD428B0", Slot = "6")]
		public void OnLogin(UserInfo userInfo)
		{
		}

		[Token(Token = "0x600035A")]
		[Address(RVA = "0xD4291C", Offset = "0xD4291C", VA = "0xD4291C", Slot = "7")]
		public void OnLoginFailed(string message)
		{
		}
	}

	[Token(Token = "0x40001DA")]
	[FieldOffset(Offset = "0x18")]
	private IStoreController m_Controller;

	[Token(Token = "0x40001DB")]
	[FieldOffset(Offset = "0x20")]
	private IAppleExtensions m_AppleExtensions;

	[Token(Token = "0x40001DC")]
	[FieldOffset(Offset = "0x28")]
	private IMoolahExtension m_MoolahExtensions;

	[Token(Token = "0x40001DD")]
	[FieldOffset(Offset = "0x30")]
	private ISamsungAppsExtensions m_SamsungExtensions;

	[Token(Token = "0x40001DE")]
	[FieldOffset(Offset = "0x38")]
	private IMicrosoftExtensions m_MicrosoftExtensions;

	[Token(Token = "0x40001DF")]
	[FieldOffset(Offset = "0x40")]
	private IUnityChannelExtensions m_UnityChannelExtensions;

	[Token(Token = "0x40001E0")]
	[FieldOffset(Offset = "0x48")]
	private bool m_IsGooglePlayStoreSelected;

	[Token(Token = "0x40001E1")]
	[FieldOffset(Offset = "0x49")]
	private bool m_IsSamsungAppsStoreSelected;

	[Token(Token = "0x40001E2")]
	[FieldOffset(Offset = "0x4A")]
	private bool m_IsCloudMoolahStoreSelected;

	[Token(Token = "0x40001E3")]
	[FieldOffset(Offset = "0x4B")]
	private bool m_IsUnityChannelSelected;

	[Token(Token = "0x40001E4")]
	[FieldOffset(Offset = "0x50")]
	private string m_LastTransactionID;

	[Token(Token = "0x40001E5")]
	[FieldOffset(Offset = "0x58")]
	private bool m_IsLoggedIn;

	[Token(Token = "0x40001E6")]
	[FieldOffset(Offset = "0x60")]
	private UnityChannelLoginHandler unityChannelLoginHandler;

	[Token(Token = "0x40001E7")]
	[FieldOffset(Offset = "0x68")]
	private bool m_FetchReceiptPayloadOnPurchase;

	[Token(Token = "0x40001E8")]
	[FieldOffset(Offset = "0x69")]
	private bool m_PurchaseInProgress;

	[Token(Token = "0x40001E9")]
	[FieldOffset(Offset = "0x70")]
	private Dictionary<string, IAPDemoProductUI> m_ProductUIs;

	[Token(Token = "0x40001EA")]
	[FieldOffset(Offset = "0x78")]
	public GameObject productUITemplate;

	[Token(Token = "0x40001EB")]
	[FieldOffset(Offset = "0x80")]
	public RectTransform contentRect;

	[Token(Token = "0x40001EC")]
	[FieldOffset(Offset = "0x88")]
	public Button restoreButton;

	[Token(Token = "0x40001ED")]
	[FieldOffset(Offset = "0x90")]
	public Button loginButton;

	[Token(Token = "0x40001EE")]
	[FieldOffset(Offset = "0x98")]
	public Button validateButton;

	[Token(Token = "0x40001EF")]
	[FieldOffset(Offset = "0xA0")]
	public Text versionText;

	[Token(Token = "0x40001F0")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x817ED4", Offset = "0x817ED4")]
	private static Action<string> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x600033B")]
	[Address(RVA = "0xD3DB68", Offset = "0xD3DB68", VA = "0xD3DB68")]
	public IAPDemo()
	{
	}

	[Token(Token = "0x600033C")]
	[Address(RVA = "0xD3DBD8", Offset = "0xD3DBD8", VA = "0xD3DBD8", Slot = "7")]
	public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
	{
	}

	[Token(Token = "0x600033D")]
	[Address(RVA = "0xD3F068", Offset = "0xD3F068", VA = "0xD3F068", Slot = "5")]
	public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs e)
	{
		return default;
	}

	[Token(Token = "0x600033E")]
	[Address(RVA = "0xD3F578", Offset = "0xD3F578", VA = "0xD3F578", Slot = "6")]
	public void OnPurchaseFailed(Product item, PurchaseFailureReason r)
	{
	}

	[Token(Token = "0x600033F")]
	[Address(RVA = "0xD3F8B0", Offset = "0xD3F8B0", VA = "0xD3F8B0", Slot = "4")]
	public void OnInitializeFailed(InitializationFailureReason error)
	{
	}

	[Token(Token = "0x6000340")]
	[Address(RVA = "0xD3F9D8", Offset = "0xD3F9D8", VA = "0xD3F9D8")]
	public void Awake()
	{
	}

	[Token(Token = "0x6000341")]
	[Address(RVA = "0xD410A4", Offset = "0xD410A4", VA = "0xD410A4")]
	private void OnTransactionsRestored(bool success)
	{
	}

	[Token(Token = "0x6000342")]
	[Address(RVA = "0xD41114", Offset = "0xD41114", VA = "0xD41114")]
	private void OnDeferred(Product item)
	{
	}

	[Token(Token = "0x6000343")]
	[Address(RVA = "0xD3E5C0", Offset = "0xD3E5C0", VA = "0xD3E5C0")]
	private void InitUI(IEnumerable<Product> items)
	{
	}

	[Token(Token = "0x6000344")]
	[Address(RVA = "0xD41440", Offset = "0xD41440", VA = "0xD41440")]
	public void PurchaseButtonClick(string productID)
	{
	}

	[Token(Token = "0x6000345")]
	[Address(RVA = "0xD41778", Offset = "0xD41778", VA = "0xD41778")]
	public void RestoreButtonClick()
	{
	}

	[Token(Token = "0x6000346")]
	[Address(RVA = "0xD41A98", Offset = "0xD41A98", VA = "0xD41A98")]
	public void LoginButtonClick()
	{
	}

	[Token(Token = "0x6000347")]
	[Address(RVA = "0xD41BEC", Offset = "0xD41BEC", VA = "0xD41BEC")]
	public void ValidateButtonClick()
	{
	}

	[Token(Token = "0x6000348")]
	[Address(RVA = "0xD412B8", Offset = "0xD412B8", VA = "0xD412B8")]
	private void ClearProductUIs()
	{
	}

	[Token(Token = "0x6000349")]
	[Address(RVA = "0xD3E878", Offset = "0xD3E878", VA = "0xD3E878")]
	private void AddProductUIs(Product[] products)
	{
	}

	[Token(Token = "0x600034A")]
	[Address(RVA = "0xD3F410", Offset = "0xD3F410", VA = "0xD3F410")]
	private void UpdateProductUI(Product p)
	{
	}

	[Token(Token = "0x600034B")]
	[Address(RVA = "0xD41FBC", Offset = "0xD41FBC", VA = "0xD41FBC")]
	private void UpdateProductPendingUI(Product p, int secondsRemaining)
	{
	}

	[Token(Token = "0x600034C")]
	[Address(RVA = "0xD411F8", Offset = "0xD411F8", VA = "0xD411F8")]
	private bool NeedRestoreButton()
	{
		return default;
	}

	[Token(Token = "0x600034D")]
	[Address(RVA = "0xD412A8", Offset = "0xD412A8", VA = "0xD412A8")]
	private bool NeedLoginButton()
	{
		return default;
	}

	[Token(Token = "0x600034E")]
	[Address(RVA = "0xD412B0", Offset = "0xD412B0", VA = "0xD412B0")]
	private bool NeedValidateButton()
	{
		return default;
	}

	[Token(Token = "0x600034F")]
	[Address(RVA = "0xD3EC48", Offset = "0xD3EC48", VA = "0xD3EC48")]
	private void LogProductDefinitions()
	{
	}

	[Token(Token = "0x6000350")]
	[Address(RVA = "0xD421AC", Offset = "0xD421AC", VA = "0xD421AC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x817EE4", Offset = "0x817EE4")]
	private static void _003CAwake_003Em__0(string message)
	{
	}

	[Token(Token = "0x6000351")]
	[Address(RVA = "0xD4225C", Offset = "0xD4225C", VA = "0xD4225C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x817EF4", Offset = "0x817EF4")]
	private void _003CRestoreButtonClick_003Em__1(RestoreTransactionIDState restoreTransactionIDState)
	{
	}

	[Token(Token = "0x6000352")]
	[Address(RVA = "0xD4236C", Offset = "0xD4236C", VA = "0xD4236C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x817F04", Offset = "0x817F04")]
	private void _003CLoginButtonClick_003Em__2(UserInfo userInfo)
	{
	}

	[Token(Token = "0x6000353")]
	[Address(RVA = "0xD42528", Offset = "0xD42528", VA = "0xD42528")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x817F14", Offset = "0x817F14")]
	private void _003CLoginButtonClick_003Em__3(string message)
	{
	}
}
