using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x2000584")]
public class ChangeSceneEvent : BaseAnalyticEvent
{
	[Token(Token = "0x4002002")]
	[FieldOffset(Offset = "0x10")]
	public NavigationSources NavigationSource;

	[Token(Token = "0x4002003")]
	[FieldOffset(Offset = "0x18")]
	public string PreviousScene;

	[Token(Token = "0x4002004")]
	[FieldOffset(Offset = "0x20")]
	public string NextScene;

	[Token(Token = "0x600208F")]
	[Address(RVA = "0x18CAF24", Offset = "0x18CAF24", VA = "0x18CAF24")]
	public ChangeSceneEvent()
	{
	}
}
