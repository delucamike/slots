using System;
using System.Reflection;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Utilities;

[Token(Token = "0x200095B")]
internal class LateBoundReflectionDelegateFactory : ReflectionDelegateFactory
{
	[Token(Token = "0x4002E99")]
	[FieldOffset(Offset = "0x0")]
	private static readonly LateBoundReflectionDelegateFactory _instance;

	[Token(Token = "0x170007A6")]
	internal static ReflectionDelegateFactory Instance
	{
		[Token(Token = "0x6003C93")]
		[Address(RVA = "0xBBBF38", Offset = "0xBBBF38", VA = "0xBBBF38")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6003C92")]
	[Address(RVA = "0xBC2B38", Offset = "0xBC2B38", VA = "0xBC2B38")]
	public LateBoundReflectionDelegateFactory()
	{
	}

	[Token(Token = "0x6003C94")]
	public override MethodCall<T, object> CreateMethodCall<T>(MethodBase method)
	{
		return null;
	}

	[Token(Token = "0x6003C95")]
	public override Func<T> CreateDefaultConstructor<T>(Type type)
	{
		return null;
	}

	[Token(Token = "0x6003C96")]
	public override Func<T, object> CreateGet<T>(PropertyInfo propertyInfo)
	{
		return null;
	}

	[Token(Token = "0x6003C97")]
	public override Func<T, object> CreateGet<T>(FieldInfo fieldInfo)
	{
		return null;
	}

	[Token(Token = "0x6003C98")]
	public override Action<T, object> CreateSet<T>(FieldInfo fieldInfo)
	{
		return null;
	}

	[Token(Token = "0x6003C99")]
	public override Action<T, object> CreateSet<T>(PropertyInfo propertyInfo)
	{
		return null;
	}
}
