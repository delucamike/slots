using Il2CppDummyDll;

namespace DeltaDNA;

[Token(Token = "0x200082C")]
public class Transaction<T> : GameEvent<T> where T : Transaction<T>
{
	[Token(Token = "0x600303A")]
	public Transaction(string name, string type, Product productsReceived, Product productsSpent)
	{
	}

	[Token(Token = "0x600303B")]
	public T SetTransactionId(string transactionId)
	{
		return null;
	}

	[Token(Token = "0x600303C")]
	public T SetReceipt(string receipt)
	{
		return null;
	}

	[Token(Token = "0x600303D")]
	public T SetReceiptSignature(string receiptSignature)
	{
		return null;
	}

	[Token(Token = "0x600303E")]
	public T SetServer(string server)
	{
		return null;
	}

	[Token(Token = "0x600303F")]
	public T SetTransactorId(string transactorId)
	{
		return null;
	}

	[Token(Token = "0x6003040")]
	public T SetProductId(string productId)
	{
		return null;
	}
}
[Token(Token = "0x200082D")]
public class Transaction : Transaction<Transaction>
{
	[Token(Token = "0x6003041")]
	[Address(RVA = "0x91CB30", Offset = "0x91CB30", VA = "0x91CB30")]
	public Transaction(string name, string type, Product productsReceived, Product productsSpent)
	{
	}
}
