using System;
using System.Reflection;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Utilities;

[Token(Token = "0x2000962")]
internal abstract class ReflectionDelegateFactory
{
	[Token(Token = "0x6003CC9")]
	[Address(RVA = "0xBC2B40", Offset = "0xBC2B40", VA = "0xBC2B40")]
	protected ReflectionDelegateFactory()
	{
	}

	[Token(Token = "0x6003CCA")]
	public Func<T, object> CreateGet<T>(MemberInfo memberInfo)
	{
		return null;
	}

	[Token(Token = "0x6003CCB")]
	public Action<T, object> CreateSet<T>(MemberInfo memberInfo)
	{
		return null;
	}

	[Token(Token = "0x6003CCC")]
	public abstract MethodCall<T, object> CreateMethodCall<T>(MethodBase method);

	[Token(Token = "0x6003CCD")]
	public abstract Func<T> CreateDefaultConstructor<T>(Type type);

	[Token(Token = "0x6003CCE")]
	public abstract Func<T, object> CreateGet<T>(PropertyInfo propertyInfo);

	[Token(Token = "0x6003CCF")]
	public abstract Func<T, object> CreateGet<T>(FieldInfo fieldInfo);

	[Token(Token = "0x6003CD0")]
	public abstract Action<T, object> CreateSet<T>(FieldInfo fieldInfo);

	[Token(Token = "0x6003CD1")]
	public abstract Action<T, object> CreateSet<T>(PropertyInfo propertyInfo);
}
