using System;
using System.Collections.Generic;
using System.Reflection;
using FullSerializer;
using Il2CppDummyDll;

[Token(Token = "0x2000141")]
public class CompactProcessor : fsObjectProcessor
{
	[Token(Token = "0x4000585")]
	[FieldOffset(Offset = "0x0")]
	private static Dictionary<Type, List<FieldInfo>> _cachedTypeToFieldInfo;

	[Token(Token = "0x4000586")]
	[FieldOffset(Offset = "0x8")]
	private static Dictionary<Type, List<PropertyInfo>> _cachedTypeToPropertyInfo;

	[Token(Token = "0x4000587")]
	[FieldOffset(Offset = "0x10")]
	private static Dictionary<Type, Dictionary<string, MemberInfo>> _cachedTypeToMemberInfo;

	[Token(Token = "0x4000588")]
	[FieldOffset(Offset = "0x18")]
	private static Dictionary<MemberInfo, SerializedAsAttribute> _fieldToSerializedAsAttribute;

	[Token(Token = "0x4000589")]
	[FieldOffset(Offset = "0x20")]
	private static Dictionary<MemberInfo, SerializedStringAsIdAttribute> _fieldToSerializedStringAsIdAttribute;

	[Token(Token = "0x400058A")]
	[FieldOffset(Offset = "0x28")]
	private static Dictionary<Type, object> _typeToDefaultValue;

	[Token(Token = "0x400058B")]
	[FieldOffset(Offset = "0x30")]
	private static Dictionary<Type, object> _typeToDefaultInstance;

	[Token(Token = "0x400058C")]
	[FieldOffset(Offset = "0x38")]
	private static Dictionary<Type, Dictionary<MemberInfo, object>> _memberInfoToDefaultValue;

	[Token(Token = "0x6000635")]
	[Address(RVA = "0x943F38", Offset = "0x943F38", VA = "0x943F38")]
	public CompactProcessor()
	{
	}

	[Token(Token = "0x6000636")]
	[Address(RVA = "0x943F40", Offset = "0x943F40", VA = "0x943F40", Slot = "4")]
	public override bool CanProcess(Type type)
	{
		return default;
	}

	[Token(Token = "0x6000637")]
	[Address(RVA = "0x943FDC", Offset = "0x943FDC", VA = "0x943FDC", Slot = "7")]
	public override void OnBeforeDeserialize(Type storageType, ref fsData data)
	{
	}

	[Token(Token = "0x6000638")]
	[Address(RVA = "0x944054", Offset = "0x944054", VA = "0x944054")]
	private static void UpdateDataBeforeDeserialize(Type storageType, fsData data)
	{
	}

	[Token(Token = "0x6000639")]
	[Address(RVA = "0x946178", Offset = "0x946178", VA = "0x946178")]
	private static void UncompactDictionaryBeforeDeserialize(fsData currentfsData, MemberInfo memberInfo, Type type)
	{
	}

	[Token(Token = "0x600063A")]
	[Address(RVA = "0x945F20", Offset = "0x945F20", VA = "0x945F20")]
	private static void UncompactListBeforeDeserialize(fsData currentfsData, MemberInfo memberInfo, Type type)
	{
	}

	[Token(Token = "0x600063B")]
	[Address(RVA = "0x945190", Offset = "0x945190", VA = "0x945190")]
	private static void ReplaceKeysBeforeDeserialize(Dictionary<string, fsData> objectData, Dictionary<string, MemberInfo> typeMembers)
	{
	}

	[Token(Token = "0x600063C")]
	[Address(RVA = "0x945384", Offset = "0x945384", VA = "0x945384")]
	private static void AddDefaultFieldsBeforeDeserialize(Dictionary<string, fsData> objectData, Dictionary<string, MemberInfo> typeMembers, Type storageType)
	{
	}

	[Token(Token = "0x600063D")]
	[Address(RVA = "0x946AB4", Offset = "0x946AB4", VA = "0x946AB4", Slot = "6")]
	public override void OnAfterSerialize(Type storageType, object instance, ref fsData data)
	{
	}

	[Token(Token = "0x600063E")]
	[Address(RVA = "0x946B2C", Offset = "0x946B2C", VA = "0x946B2C")]
	private static void UpdateDataAfterSerialize(Type storageType, fsData data)
	{
	}

	[Token(Token = "0x600063F")]
	[Address(RVA = "0x94830C", Offset = "0x94830C", VA = "0x94830C")]
	private static void CompactDictionaryAfterSerialize(fsData currentfsData, MemberInfo memberInfo)
	{
	}

	[Token(Token = "0x6000640")]
	[Address(RVA = "0x9480E0", Offset = "0x9480E0", VA = "0x9480E0")]
	private static void CompactListAfterSerialize(fsData currentfsData, MemberInfo memberInfo)
	{
	}

	[Token(Token = "0x6000641")]
	[Address(RVA = "0x94857C", Offset = "0x94857C", VA = "0x94857C")]
	public static List<FieldInfo> GetAllFields(Type t)
	{
		return null;
	}

	[Token(Token = "0x6000642")]
	[Address(RVA = "0x9489B4", Offset = "0x9489B4", VA = "0x9489B4")]
	public static List<PropertyInfo> GetAllProperties(Type t)
	{
		return null;
	}

	[Token(Token = "0x6000643")]
	[Address(RVA = "0x944E68", Offset = "0x944E68", VA = "0x944E68")]
	public static Dictionary<string, MemberInfo> GetAllMemberInfo(Type t)
	{
		return null;
	}

	[Token(Token = "0x6000644")]
	[Address(RVA = "0x946450", Offset = "0x946450", VA = "0x946450")]
	public static SerializedAsAttribute GetSerializedAsAttribute(MemberInfo memberInfo)
	{
		return null;
	}

	[Token(Token = "0x6000645")]
	[Address(RVA = "0x945C64", Offset = "0x945C64", VA = "0x945C64")]
	public static SerializedStringAsIdAttribute GetSerializedStringAsIdAttribute(MemberInfo memberInfo)
	{
		return null;
	}

	[Token(Token = "0x6000646")]
	[Address(RVA = "0x945E20", Offset = "0x945E20", VA = "0x945E20")]
	public static string GetStringValueFromIntAttribute(fsData data, SerializedStringAsIdAttribute stringAsIdAttribute)
	{
		return null;
	}

	[Token(Token = "0x6000647")]
	[Address(RVA = "0x944E08", Offset = "0x944E08", VA = "0x944E08")]
	public static Type GetDictionaryValueType(Type type)
	{
		return null;
	}

	[Token(Token = "0x6000648")]
	[Address(RVA = "0x944D60", Offset = "0x944D60", VA = "0x944D60")]
	public static Type GetListElementType(Type type)
	{
		return null;
	}

	[Token(Token = "0x6000649")]
	[Address(RVA = "0x945B98", Offset = "0x945B98", VA = "0x945B98")]
	public static Type GetMemberType(MemberInfo info)
	{
		return null;
	}

	[Token(Token = "0x600064A")]
	[Address(RVA = "0x94660C", Offset = "0x94660C", VA = "0x94660C")]
	public static object GetDefaultValue(MemberInfo info, Type parentType)
	{
		return null;
	}

	[Token(Token = "0x600064B")]
	[Address(RVA = "0x944C98", Offset = "0x944C98", VA = "0x944C98")]
	public static bool IsGenericDictionary(Type storageType)
	{
		return default;
	}

	[Token(Token = "0x600064C")]
	[Address(RVA = "0x947F38", Offset = "0x947F38", VA = "0x947F38")]
	public static int GetIntValueFromStringAsIdAttribute(SerializedStringAsIdAttribute stringAsIdAttribute, string value)
	{
		return default;
	}

	[Token(Token = "0x600064D")]
	[Address(RVA = "0x947CC4", Offset = "0x947CC4", VA = "0x947CC4")]
	public static bool IsFsDataEquals(fsData value, object defaultValue)
	{
		return default;
	}
}
