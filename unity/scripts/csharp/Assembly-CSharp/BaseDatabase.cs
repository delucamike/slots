using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200008B")]
public class BaseDatabase : ScriptableObject
{
	[Token(Token = "0x6000481")]
	[Address(RVA = "0x1910558", Offset = "0x1910558", VA = "0x1910558")]
	public BaseDatabase()
	{
	}
}
[Token(Token = "0x200008C")]
public class BaseDatabase<T> : BaseDatabase where T : BaseDatabase, new()
{
	[Token(Token = "0x6000482")]
	public BaseDatabase()
	{
	}

	[Token(Token = "0x6000483")]
	protected virtual void OnEnable()
	{
	}

	[Token(Token = "0x6000484")]
	protected virtual void OnDisable()
	{
	}
}
