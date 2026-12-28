using Il2CppDummyDll;

namespace UnityEngine.Purchasing;

[Token(Token = "0x2000003")]
internal class AndroidJavaStore
{
	[Token(Token = "0x4000001")]
	[FieldOffset(Offset = "0x10")]
	private AndroidJavaObject m_Store;

	[Token(Token = "0x6000005")]
	[Address(RVA = "0x1998888", Offset = "0x1998888", VA = "0x1998888")]
	protected AndroidJavaObject GetStore()
	{
		return null;
	}

	[Token(Token = "0x6000006")]
	[Address(RVA = "0x1998890", Offset = "0x1998890", VA = "0x1998890")]
	public AndroidJavaStore(AndroidJavaObject store)
	{
	}

	[Token(Token = "0x6000007")]
	[Address(RVA = "0x19988BC", Offset = "0x19988BC", VA = "0x19988BC", Slot = "4")]
	public void RetrieveProducts(string json)
	{
	}

	[Token(Token = "0x6000008")]
	[Address(RVA = "0x1998994", Offset = "0x1998994", VA = "0x1998994", Slot = "7")]
	public virtual void Purchase(string productJSON, string developerPayload)
	{
	}

	[Token(Token = "0x6000009")]
	[Address(RVA = "0x1998AB0", Offset = "0x1998AB0", VA = "0x1998AB0", Slot = "6")]
	public void FinishTransaction(string productJSON, string transactionID)
	{
	}
}
