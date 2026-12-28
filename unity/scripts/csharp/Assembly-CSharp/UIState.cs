using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20007A5")]
public interface UIState
{
	[Token(Token = "0x1700047E")]
	UIStateGroup Group
	{
		[Token(Token = "0x6002BB4")]
		get;
	}

	[Token(Token = "0x1700047F")]
	string Name
	{
		[Token(Token = "0x6002BB5")]
		get;
	}

	[Token(Token = "0x17000480")]
	IEnumerable<GameObject> Objects
	{
		[Token(Token = "0x6002BB6")]
		get;
	}

	[Token(Token = "0x6002BB7")]
	void Activate();
}
