using System.Reflection;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Serialization;

[Token(Token = "0x2000947")]
public class ReflectionValueProvider : IValueProvider
{
	[Token(Token = "0x4002E72")]
	[FieldOffset(Offset = "0x10")]
	private readonly MemberInfo _memberInfo;

	[Token(Token = "0x6003BD1")]
	[Address(RVA = "0xBBC7B4", Offset = "0xBBC7B4", VA = "0xBBC7B4")]
	public ReflectionValueProvider(MemberInfo memberInfo)
	{
	}

	[Token(Token = "0x6003BD2")]
	[Address(RVA = "0xBBC824", Offset = "0xBBC824", VA = "0xBBC824", Slot = "4")]
	public void SetValue(object target, object value)
	{
	}

	[Token(Token = "0x6003BD3")]
	[Address(RVA = "0xBBCDE4", Offset = "0xBBCDE4", VA = "0xBBCDE4", Slot = "5")]
	public object GetValue(object target)
	{
		return null;
	}
}
