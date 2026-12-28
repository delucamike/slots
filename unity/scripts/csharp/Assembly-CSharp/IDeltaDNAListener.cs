using System;
using DeltaDNA;
using Il2CppDummyDll;

[Token(Token = "0x20001AE")]
public interface IDeltaDNAListener
{
	[Token(Token = "0x6000958")]
	void OnEngagementRequestSucceeded(Engagement response);

	[Token(Token = "0x6000959")]
	void OnEngagementRequestFailed(Exception e);
}
