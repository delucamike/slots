using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x20007A6")]
public interface UIStateGroup
{
	[Token(Token = "0x17000481")]
	string Name
	{
		[Token(Token = "0x6002BB8")]
		get;
	}

	[Token(Token = "0x17000482")]
	IEnumerable<UIState> States
	{
		[Token(Token = "0x6002BB9")]
		get;
	}

	[Token(Token = "0x17000483")]
	UIState ActiveState
	{
		[Token(Token = "0x6002BBA")]
		get;
	}

	[Token(Token = "0x6002BBB")]
	UIState GetState(string name);
}
