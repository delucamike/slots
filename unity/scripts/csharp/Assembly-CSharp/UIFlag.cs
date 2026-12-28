using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20007A2")]
public interface UIFlag
{
	[Token(Token = "0x17000474")]
	string Name
	{
		[Token(Token = "0x6002B96")]
		get;
	}

	[Token(Token = "0x17000475")]
	IEnumerable<GameObject> Objects
	{
		[Token(Token = "0x6002B97")]
		get;
	}

	[Token(Token = "0x17000476")]
	bool Active
	{
		[Token(Token = "0x6002B98")]
		get;
	}

	[Token(Token = "0x6002B99")]
	void Activate(bool activate);
}
