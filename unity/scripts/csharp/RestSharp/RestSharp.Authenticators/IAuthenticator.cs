using Il2CppDummyDll;

namespace RestSharp.Authenticators;

[Token(Token = "0x200002D")]
public interface IAuthenticator
{
	[Token(Token = "0x60001AB")]
	void Authenticate(IRestClient client, IRestRequest request);
}
