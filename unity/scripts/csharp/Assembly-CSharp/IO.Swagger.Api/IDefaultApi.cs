using IO.Swagger.Model;
using Il2CppDummyDll;

namespace IO.Swagger.Api;

[Token(Token = "0x20007E9")]
public interface IDefaultApi
{
	[Token(Token = "0x6002CE9")]
	GetProductResponse GetProduct(string productId);

	[Token(Token = "0x6002CEA")]
	GetProductsResponse GetProducts(string promoCode, string userId);
}
