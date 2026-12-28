using System;
using System.Collections.Generic;
using FullSerializer.Internal;
using Il2CppDummyDll;

namespace FullSerializer;

[Token(Token = "0x2000038")]
public class fsSerializer
{
	[Token(Token = "0x2000039")]
	internal class fsLazyCycleDefinitionWriter
	{
		[Token(Token = "0x400005F")]
		[FieldOffset(Offset = "0x10")]
		private Dictionary<int, fsData> _pendingDefinitions;

		[Token(Token = "0x4000060")]
		[FieldOffset(Offset = "0x18")]
		private HashSet<int> _references;

		[Token(Token = "0x6000150")]
		[Address(RVA = "0xD297EC", Offset = "0xD297EC", VA = "0xD297EC")]
		public fsLazyCycleDefinitionWriter()
		{
		}

		[Token(Token = "0x6000151")]
		[Address(RVA = "0xD2C090", Offset = "0xD2C090", VA = "0xD2C090")]
		public void WriteDefinition(int id, fsData data)
		{
		}

		[Token(Token = "0x6000152")]
		[Address(RVA = "0xD2BD34", Offset = "0xD2BD34", VA = "0xD2BD34")]
		public void WriteReference(int id, Dictionary<string, fsData> dict)
		{
		}

		[Token(Token = "0x6000153")]
		[Address(RVA = "0xD2C31C", Offset = "0xD2C31C", VA = "0xD2C31C")]
		public void Clear()
		{
		}
	}

	[Token(Token = "0x400004E")]
	[FieldOffset(Offset = "0x0")]
	private static HashSet<string> _reservedKeywords;

	[Token(Token = "0x400004F")]
	[FieldOffset(Offset = "0x8")]
	private static readonly string Key_ObjectReference;

	[Token(Token = "0x4000050")]
	[FieldOffset(Offset = "0x10")]
	private static readonly string Key_ObjectDefinition;

	[Token(Token = "0x4000051")]
	[FieldOffset(Offset = "0x18")]
	private static readonly string Key_InstanceType;

	[Token(Token = "0x4000052")]
	[FieldOffset(Offset = "0x20")]
	private static readonly string Key_Version;

	[Token(Token = "0x4000053")]
	[FieldOffset(Offset = "0x28")]
	private static readonly string Key_Content;

	[Token(Token = "0x4000054")]
	[FieldOffset(Offset = "0x10")]
	private Dictionary<Type, fsBaseConverter> _cachedConverterTypeInstances;

	[Token(Token = "0x4000055")]
	[FieldOffset(Offset = "0x18")]
	private Dictionary<Type, fsBaseConverter> _cachedConverters;

	[Token(Token = "0x4000056")]
	[FieldOffset(Offset = "0x20")]
	private Dictionary<Type, List<fsObjectProcessor>> _cachedProcessors;

	[Token(Token = "0x4000057")]
	[FieldOffset(Offset = "0x28")]
	private readonly List<fsConverter> _availableConverters;

	[Token(Token = "0x4000058")]
	[FieldOffset(Offset = "0x30")]
	private readonly Dictionary<Type, fsDirectConverter> _availableDirectConverters;

	[Token(Token = "0x4000059")]
	[FieldOffset(Offset = "0x38")]
	private readonly List<fsObjectProcessor> _processors;

	[Token(Token = "0x400005A")]
	[FieldOffset(Offset = "0x40")]
	private readonly fsCyclicReferenceManager _references;

	[Token(Token = "0x400005B")]
	[FieldOffset(Offset = "0x48")]
	private readonly fsLazyCycleDefinitionWriter _lazyReferenceWriter;

	[Token(Token = "0x400005C")]
	[FieldOffset(Offset = "0x50")]
	private readonly Dictionary<Type, Type> _abstractTypeRemap;

	[Token(Token = "0x400005D")]
	[FieldOffset(Offset = "0x58")]
	public fsContext Context;

	[Token(Token = "0x400005E")]
	[FieldOffset(Offset = "0x60")]
	public fsConfig Config;

	[Token(Token = "0x600012A")]
	[Address(RVA = "0xD28D04", Offset = "0xD28D04", VA = "0xD28D04")]
	static fsSerializer()
	{
	}

	[Token(Token = "0x600012B")]
	[Address(RVA = "0xD28F70", Offset = "0xD28F70", VA = "0xD28F70")]
	public fsSerializer()
	{
	}

	[Token(Token = "0x600012C")]
	[Address(RVA = "0xD29C64", Offset = "0xD29C64", VA = "0xD29C64")]
	public static bool IsReservedKeyword(string key)
	{
		return default;
	}

	[Token(Token = "0x600012D")]
	[Address(RVA = "0xD29CEC", Offset = "0xD29CEC", VA = "0xD29CEC")]
	private static bool IsObjectReference(fsData data)
	{
		return default;
	}

	[Token(Token = "0x600012E")]
	[Address(RVA = "0xD29DB0", Offset = "0xD29DB0", VA = "0xD29DB0")]
	private static bool IsObjectDefinition(fsData data)
	{
		return default;
	}

	[Token(Token = "0x600012F")]
	[Address(RVA = "0xD29E74", Offset = "0xD29E74", VA = "0xD29E74")]
	private static bool IsVersioned(fsData data)
	{
		return default;
	}

	[Token(Token = "0x6000130")]
	[Address(RVA = "0xD29F38", Offset = "0xD29F38", VA = "0xD29F38")]
	private static bool IsTypeSpecified(fsData data)
	{
		return default;
	}

	[Token(Token = "0x6000131")]
	[Address(RVA = "0xD29FFC", Offset = "0xD29FFC", VA = "0xD29FFC")]
	private static bool IsWrappedData(fsData data)
	{
		return default;
	}

	[Token(Token = "0x6000132")]
	[Address(RVA = "0xD2A0C0", Offset = "0xD2A0C0", VA = "0xD2A0C0")]
	public static void StripDeserializationMetadata(ref fsData data)
	{
	}

	[Token(Token = "0x6000133")]
	[Address(RVA = "0xD2A2F0", Offset = "0xD2A2F0", VA = "0xD2A2F0")]
	private static void ConvertLegacyData(ref fsData data)
	{
	}

	[Token(Token = "0x6000134")]
	[Address(RVA = "0xD2A7E4", Offset = "0xD2A7E4", VA = "0xD2A7E4")]
	private static void Invoke_OnBeforeSerialize(List<fsObjectProcessor> processors, Type storageType, object instance)
	{
	}

	[Token(Token = "0x6000135")]
	[Address(RVA = "0xD2A8BC", Offset = "0xD2A8BC", VA = "0xD2A8BC")]
	private static void Invoke_OnAfterSerialize(List<fsObjectProcessor> processors, Type storageType, object instance, ref fsData data)
	{
	}

	[Token(Token = "0x6000136")]
	[Address(RVA = "0xD2A994", Offset = "0xD2A994", VA = "0xD2A994")]
	private static void Invoke_OnBeforeDeserialize(List<fsObjectProcessor> processors, Type storageType, ref fsData data)
	{
	}

	[Token(Token = "0x6000137")]
	[Address(RVA = "0xD2AA6C", Offset = "0xD2AA6C", VA = "0xD2AA6C")]
	private static void Invoke_OnBeforeDeserializeAfterInstanceCreation(List<fsObjectProcessor> processors, Type storageType, object instance, ref fsData data)
	{
	}

	[Token(Token = "0x6000138")]
	[Address(RVA = "0xD2AB4C", Offset = "0xD2AB4C", VA = "0xD2AB4C")]
	private static void Invoke_OnAfterDeserialize(List<fsObjectProcessor> processors, Type storageType, object instance)
	{
	}

	[Token(Token = "0x6000139")]
	[Address(RVA = "0xD2A6DC", Offset = "0xD2A6DC", VA = "0xD2A6DC")]
	private static void EnsureDictionary(fsData data)
	{
	}

	[Token(Token = "0x600013A")]
	[Address(RVA = "0xD2AC14", Offset = "0xD2AC14", VA = "0xD2AC14")]
	private void RemapAbstractStorageTypeToDefaultType(ref Type storageType)
	{
	}

	[Token(Token = "0x600013B")]
	[Address(RVA = "0xD2ADA0", Offset = "0xD2ADA0", VA = "0xD2ADA0")]
	public void AddProcessor(fsObjectProcessor processor)
	{
	}

	[Token(Token = "0x600013C")]
	public void RemoveProcessor<TProcessor>()
	{
	}

	[Token(Token = "0x600013D")]
	[Address(RVA = "0xD298F4", Offset = "0xD298F4", VA = "0xD298F4")]
	public void SetDefaultStorageType(Type abstractType, Type defaultStorageType)
	{
	}

	[Token(Token = "0x600013E")]
	[Address(RVA = "0xD2AE38", Offset = "0xD2AE38", VA = "0xD2AE38")]
	private List<fsObjectProcessor> GetProcessors(Type type)
	{
		return null;
	}

	[Token(Token = "0x600013F")]
	[Address(RVA = "0xD299E0", Offset = "0xD299E0", VA = "0xD299E0")]
	public void AddConverter(fsBaseConverter converter)
	{
	}

	[Token(Token = "0x6000140")]
	[Address(RVA = "0xD2B0E4", Offset = "0xD2B0E4", VA = "0xD2B0E4")]
	private fsBaseConverter GetConverter(Type type, Type overrideConverterType)
	{
		return null;
	}

	[Token(Token = "0x6000141")]
	public fsResult TrySerialize<T>(T instance, out fsData data)
	{
		return default;
	}

	[Token(Token = "0x6000142")]
	public fsResult TryDeserialize<T>(fsData data, ref T instance)
	{
		return default;
	}

	[Token(Token = "0x6000143")]
	[Address(RVA = "0xD2B5B0", Offset = "0xD2B5B0", VA = "0xD2B5B0")]
	public fsResult TrySerialize(Type storageType, object instance, out fsData data)
	{
		return default;
	}

	[Token(Token = "0x6000144")]
	[Address(RVA = "0xD2B5C8", Offset = "0xD2B5C8", VA = "0xD2B5C8")]
	public fsResult TrySerialize(Type storageType, Type overrideConverterType, object instance, out fsData data)
	{
		return default;
	}

	[Token(Token = "0x6000145")]
	[Address(RVA = "0xD2B780", Offset = "0xD2B780", VA = "0xD2B780")]
	private fsResult InternalSerialize_1_ProcessCycles(Type storageType, Type overrideConverterType, object instance, out fsData data)
	{
		return default;
	}

	[Token(Token = "0x6000146")]
	[Address(RVA = "0xD2BA40", Offset = "0xD2BA40", VA = "0xD2BA40")]
	private fsResult InternalSerialize_2_Inheritance(Type storageType, Type overrideConverterType, object instance, out fsData data)
	{
		return default;
	}

	[Token(Token = "0x6000147")]
	[Address(RVA = "0xD2C398", Offset = "0xD2C398", VA = "0xD2C398")]
	private fsResult InternalSerialize_3_ProcessVersioning(Type overrideConverterType, object instance, out fsData data)
	{
		return default;
	}

	[Token(Token = "0x6000148")]
	[Address(RVA = "0xD2C9C4", Offset = "0xD2C9C4", VA = "0xD2C9C4")]
	private fsResult InternalSerialize_4_Converter(Type overrideConverterType, object instance, out fsData data)
	{
		return default;
	}

	[Token(Token = "0x6000149")]
	[Address(RVA = "0xD2CA48", Offset = "0xD2CA48", VA = "0xD2CA48")]
	public fsResult TryDeserialize(fsData data, Type storageType, ref object result)
	{
		return default;
	}

	[Token(Token = "0x600014A")]
	[Address(RVA = "0xD2CA58", Offset = "0xD2CA58", VA = "0xD2CA58")]
	public fsResult TryDeserialize(fsData data, Type storageType, Type overrideConverterType, ref object result)
	{
		return default;
	}

	[Token(Token = "0x600014B")]
	[Address(RVA = "0xD2CC54", Offset = "0xD2CC54", VA = "0xD2CC54")]
	private fsResult InternalDeserialize_1_CycleReference(Type overrideConverterType, fsData data, Type storageType, ref object result, out List<fsObjectProcessor> processors)
	{
		return default;
	}

	[Token(Token = "0x600014C")]
	[Address(RVA = "0xD2CF58", Offset = "0xD2CF58", VA = "0xD2CF58")]
	private fsResult InternalDeserialize_2_Version(Type overrideConverterType, fsData data, Type storageType, ref object result, out List<fsObjectProcessor> processors)
	{
		return default;
	}

	[Token(Token = "0x600014D")]
	[Address(RVA = "0xD2D79C", Offset = "0xD2D79C", VA = "0xD2D79C")]
	private fsResult InternalDeserialize_3_Inheritance(Type overrideConverterType, fsData data, Type storageType, ref object result, out List<fsObjectProcessor> processors)
	{
		return default;
	}

	[Token(Token = "0x600014E")]
	[Address(RVA = "0xD2E060", Offset = "0xD2E060", VA = "0xD2E060")]
	private fsResult InternalDeserialize_4_Cycles(Type overrideConverterType, fsData data, Type resultType, ref object result)
	{
		return default;
	}

	[Token(Token = "0x600014F")]
	[Address(RVA = "0xD2E1AC", Offset = "0xD2E1AC", VA = "0xD2E1AC")]
	private fsResult InternalDeserialize_5_Converter(Type overrideConverterType, fsData data, Type resultType, ref object result)
	{
		return default;
	}
}
