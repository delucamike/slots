using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Linq;

[Token(Token = "0x20008FD")]
[AttributeAttribute(Name = "DefaultMemberAttribute", RVA = "0x856C24", Offset = "0x856C24")]
public abstract class JToken : IJEnumerable<JToken>, IJsonLineInfo, ICloneable, IEnumerable<JToken>, IEnumerable
{
	[Token(Token = "0x2000E85")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856CBC", Offset = "0x856CBC")]
	private sealed class _003CAncestors_003Ec__Iterator0 : IEnumerable, IEnumerable<JToken>, IEnumerator, IDisposable, IEnumerator<JToken>
	{
		[Token(Token = "0x40047F8")]
		[FieldOffset(Offset = "0x10")]
		internal JToken _003Cparent_003E__1;

		[Token(Token = "0x40047F9")]
		[FieldOffset(Offset = "0x18")]
		internal JToken _0024this;

		[Token(Token = "0x40047FA")]
		[FieldOffset(Offset = "0x20")]
		internal JToken _0024current;

		[Token(Token = "0x40047FB")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40047FC")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000DFE")]
		private JToken System_002ECollections_002EGeneric_002EIEnumerator_003CNewtonsoft_002EJson_002ELinq_002EJToken_003E_002ECurrent
		{
			[Token(Token = "0x6005BE5")]
			[Address(RVA = "0xDF2FB8", Offset = "0xDF2FB8", VA = "0xDF2FB8", Slot = "10")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000DFF")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005BE6")]
			[Address(RVA = "0xDF2FC0", Offset = "0xDF2FC0", VA = "0xDF2FC0", Slot = "6")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005BE3")]
		[Address(RVA = "0xDED0A4", Offset = "0xDED0A4", VA = "0xDED0A4")]
		[DebuggerHidden]
		public _003CAncestors_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005BE4")]
		[Address(RVA = "0xDF2F1C", Offset = "0xDF2F1C", VA = "0xDF2F1C", Slot = "7")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005BE7")]
		[Address(RVA = "0xDF2FC8", Offset = "0xDF2FC8", VA = "0xDF2FC8", Slot = "9")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005BE8")]
		[Address(RVA = "0xDF2FDC", Offset = "0xDF2FDC", VA = "0xDF2FDC", Slot = "8")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6005BE9")]
		[Address(RVA = "0xDF3040", Offset = "0xDF3040", VA = "0xDF3040", Slot = "4")]
		[DebuggerHidden]
		private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
		{
			return null;
		}

		[Token(Token = "0x6005BEA")]
		[Address(RVA = "0xDF3044", Offset = "0xDF3044", VA = "0xDF3044", Slot = "5")]
		[DebuggerHidden]
		private IEnumerator<JToken> System_002ECollections_002EGeneric_002EIEnumerable_003CNewtonsoft_002EJson_002ELinq_002EJToken_003E_002EGetEnumerator()
		{
			return null;
		}
	}

	[Token(Token = "0x2000E86")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856D3C", Offset = "0x856D3C")]
	private sealed class _003CAfterSelf_003Ec__Iterator1 : IEnumerable, IEnumerable<JToken>, IEnumerator, IDisposable, IEnumerator<JToken>
	{
		[Token(Token = "0x40047FD")]
		[FieldOffset(Offset = "0x10")]
		internal JToken _003Co_003E__1;

		[Token(Token = "0x40047FE")]
		[FieldOffset(Offset = "0x18")]
		internal JToken _0024this;

		[Token(Token = "0x40047FF")]
		[FieldOffset(Offset = "0x20")]
		internal JToken _0024current;

		[Token(Token = "0x4004800")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4004801")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000E00")]
		private JToken System_002ECollections_002EGeneric_002EIEnumerator_003CNewtonsoft_002EJson_002ELinq_002EJToken_003E_002ECurrent
		{
			[Token(Token = "0x6005BED")]
			[Address(RVA = "0xDF2DF8", Offset = "0xDF2DF8", VA = "0xDF2DF8", Slot = "10")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000E01")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005BEE")]
			[Address(RVA = "0xDF2E00", Offset = "0xDF2E00", VA = "0xDF2E00", Slot = "6")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005BEB")]
		[Address(RVA = "0xDED130", Offset = "0xDED130", VA = "0xDED130")]
		[DebuggerHidden]
		public _003CAfterSelf_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6005BEC")]
		[Address(RVA = "0xDF2D40", Offset = "0xDF2D40", VA = "0xDF2D40", Slot = "7")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005BEF")]
		[Address(RVA = "0xDF2E08", Offset = "0xDF2E08", VA = "0xDF2E08", Slot = "9")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005BF0")]
		[Address(RVA = "0xDF2E1C", Offset = "0xDF2E1C", VA = "0xDF2E1C", Slot = "8")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6005BF1")]
		[Address(RVA = "0xDF2E80", Offset = "0xDF2E80", VA = "0xDF2E80", Slot = "4")]
		[DebuggerHidden]
		private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
		{
			return null;
		}

		[Token(Token = "0x6005BF2")]
		[Address(RVA = "0xDF2E84", Offset = "0xDF2E84", VA = "0xDF2E84", Slot = "5")]
		[DebuggerHidden]
		private IEnumerator<JToken> System_002ECollections_002EGeneric_002EIEnumerable_003CNewtonsoft_002EJson_002ELinq_002EJToken_003E_002EGetEnumerator()
		{
			return null;
		}
	}

	[Token(Token = "0x2000E87")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856DBC", Offset = "0x856DBC")]
	private sealed class _003CBeforeSelf_003Ec__Iterator2 : IEnumerable, IEnumerable<JToken>, IEnumerator, IDisposable, IEnumerator<JToken>
	{
		[Token(Token = "0x4004802")]
		[FieldOffset(Offset = "0x10")]
		internal JToken _003Co_003E__1;

		[Token(Token = "0x4004803")]
		[FieldOffset(Offset = "0x18")]
		internal JToken _0024this;

		[Token(Token = "0x4004804")]
		[FieldOffset(Offset = "0x20")]
		internal JToken _0024current;

		[Token(Token = "0x4004805")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4004806")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000E02")]
		private JToken System_002ECollections_002EGeneric_002EIEnumerator_003CNewtonsoft_002EJson_002ELinq_002EJToken_003E_002ECurrent
		{
			[Token(Token = "0x6005BF5")]
			[Address(RVA = "0xDF31B8", Offset = "0xDF31B8", VA = "0xDF31B8", Slot = "10")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000E03")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005BF6")]
			[Address(RVA = "0xDF31C0", Offset = "0xDF31C0", VA = "0xDF31C0", Slot = "6")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005BF3")]
		[Address(RVA = "0xDED1BC", Offset = "0xDED1BC", VA = "0xDED1BC")]
		[DebuggerHidden]
		public _003CBeforeSelf_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6005BF4")]
		[Address(RVA = "0xDF30DC", Offset = "0xDF30DC", VA = "0xDF30DC", Slot = "7")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005BF7")]
		[Address(RVA = "0xDF31C8", Offset = "0xDF31C8", VA = "0xDF31C8", Slot = "9")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005BF8")]
		[Address(RVA = "0xDF31DC", Offset = "0xDF31DC", VA = "0xDF31DC", Slot = "8")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6005BF9")]
		[Address(RVA = "0xDF3240", Offset = "0xDF3240", VA = "0xDF3240", Slot = "4")]
		[DebuggerHidden]
		private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
		{
			return null;
		}

		[Token(Token = "0x6005BFA")]
		[Address(RVA = "0xDF3244", Offset = "0xDF3244", VA = "0xDF3244", Slot = "5")]
		[DebuggerHidden]
		private IEnumerator<JToken> System_002ECollections_002EGeneric_002EIEnumerable_003CNewtonsoft_002EJson_002ELinq_002EJToken_003E_002EGetEnumerator()
		{
			return null;
		}
	}

	[Token(Token = "0x4002D32")]
	[FieldOffset(Offset = "0x10")]
	private JContainer _parent;

	[Token(Token = "0x4002D33")]
	[FieldOffset(Offset = "0x18")]
	private JToken _previous;

	[Token(Token = "0x4002D34")]
	[FieldOffset(Offset = "0x20")]
	private JToken _next;

	[Token(Token = "0x4002D35")]
	[FieldOffset(Offset = "0x0")]
	private static JTokenEqualityComparer _equalityComparer;

	[Token(Token = "0x4002D36")]
	[FieldOffset(Offset = "0x28")]
	private int? _lineNumber;

	[Token(Token = "0x4002D37")]
	[FieldOffset(Offset = "0x30")]
	private int? _linePosition;

	// C# has no syntax for parameterized property 'Newtonsoft.Json.Linq.IJEnumerable<Newtonsoft.Json.Linq.JToken>.Item'.
	// Its 'property:' attributes below are ignored by the compiler (CS0657).
	[property: Token(Token = "0x170006D7")]
	[Token(Token = "0x60038DA")]
	[Address(RVA = "0xDF24E8", Offset = "0xDF24E8", VA = "0xDF24E8", Slot = "4")]
	private IJEnumerable<JToken> Newtonsoft_002EJson_002ELinq_002EIJEnumerable_003CNewtonsoft_002EJson_002ELinq_002EJToken_003E_002Eget_Item(object key)
	{
		return null;
	}

	[Token(Token = "0x170006D8")]
	private int Newtonsoft_002EJson_002EIJsonLineInfo_002ELineNumber
	{
		[Token(Token = "0x60038E7")]
		[Address(RVA = "0xDF2B98", Offset = "0xDF2B98", VA = "0xDF2B98", Slot = "8")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170006D9")]
	private int Newtonsoft_002EJson_002EIJsonLineInfo_002ELinePosition
	{
		[Token(Token = "0x60038E8")]
		[Address(RVA = "0xDF2C1C", Offset = "0xDF2C1C", VA = "0xDF2C1C", Slot = "9")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170006DA")]
	public static JTokenEqualityComparer EqualityComparer
	{
		[Token(Token = "0x600387B")]
		[Address(RVA = "0xDECDCC", Offset = "0xDECDCC", VA = "0xDECDCC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170006DB")]
	public JContainer Parent
	{
		[Token(Token = "0x600387C")]
		[Address(RVA = "0xDE3038", Offset = "0xDE3038", VA = "0xDE3038")]
		[DebuggerStepThrough]
		get
		{
			return null;
		}
		[Token(Token = "0x600387D")]
		[Address(RVA = "0xDE34E0", Offset = "0xDE34E0", VA = "0xDE34E0")]
		internal set
		{
		}
	}

	[Token(Token = "0x170006DC")]
	public JToken Root
	{
		[Token(Token = "0x600387E")]
		[Address(RVA = "0xDECE5C", Offset = "0xDECE5C", VA = "0xDECE5C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170006DD")]
	public abstract JTokenType Type
	{
		[Token(Token = "0x6003881")]
		get;
	}

	[Token(Token = "0x170006DE")]
	public abstract bool HasValues
	{
		[Token(Token = "0x6003882")]
		get;
	}

	[Token(Token = "0x170006DF")]
	public JToken Next
	{
		[Token(Token = "0x6003884")]
		[Address(RVA = "0xDE2C5C", Offset = "0xDE2C5C", VA = "0xDE2C5C")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003885")]
		[Address(RVA = "0xDE34F0", Offset = "0xDE34F0", VA = "0xDE34F0")]
		internal set
		{
		}
	}

	[Token(Token = "0x170006E0")]
	public JToken Previous
	{
		[Token(Token = "0x6003886")]
		[Address(RVA = "0xDECEA8", Offset = "0xDECEA8", VA = "0xDECEA8")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003887")]
		[Address(RVA = "0xDE34E8", Offset = "0xDE34E8", VA = "0xDE34E8")]
		internal set
		{
		}
	}

	// C# has no syntax for parameterized property 'Item'.
	// Its 'property:' attributes below are ignored by the compiler (CS0657).
	[property: Token(Token = "0x170006E1")]
	[Token(Token = "0x600388D")]
	[Address(RVA = "0xDED1C4", Offset = "0xDED1C4", VA = "0xDED1C4", Slot = "15")]
	public virtual JToken get_Item(object key)
	{
		return null;
	}

	[Token(Token = "0x600388E")]
	[Address(RVA = "0xDED304", Offset = "0xDED304", VA = "0xDED304", Slot = "16")]
	public virtual void set_Item(object key, JToken value)
	{
	}

	[Token(Token = "0x170006E2")]
	public virtual JToken First
	{
		[Token(Token = "0x6003890")]
		[Address(RVA = "0xDED444", Offset = "0xDED444", VA = "0xDED444", Slot = "18")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170006E3")]
	public virtual JToken Last
	{
		[Token(Token = "0x6003891")]
		[Address(RVA = "0xDED584", Offset = "0xDED584", VA = "0xDED584", Slot = "19")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x600387A")]
	[Address(RVA = "0xDE265C", Offset = "0xDE265C", VA = "0xDE265C")]
	internal JToken()
	{
	}

	[Token(Token = "0x600387F")]
	internal abstract JToken CloneToken();

	[Token(Token = "0x6003880")]
	internal abstract bool DeepEquals(JToken node);

	[Token(Token = "0x6003883")]
	[Address(RVA = "0xDECE70", Offset = "0xDECE70", VA = "0xDECE70")]
	public static bool DeepEquals(JToken t1, JToken t2)
	{
		return default;
	}

	[Token(Token = "0x6003888")]
	[Address(RVA = "0xDECEB0", Offset = "0xDECEB0", VA = "0xDECEB0")]
	public void AddAfterSelf(object content)
	{
	}

	[Token(Token = "0x6003889")]
	[Address(RVA = "0xDECF68", Offset = "0xDECF68", VA = "0xDECF68")]
	public void AddBeforeSelf(object content)
	{
	}

	[Token(Token = "0x600388A")]
	[Address(RVA = "0xDED020", Offset = "0xDED020", VA = "0xDED020")]
	[DebuggerHidden]
	public IEnumerable<JToken> Ancestors()
	{
		return null;
	}

	[Token(Token = "0x600388B")]
	[Address(RVA = "0xDED0AC", Offset = "0xDED0AC", VA = "0xDED0AC")]
	[DebuggerHidden]
	public IEnumerable<JToken> AfterSelf()
	{
		return null;
	}

	[Token(Token = "0x600388C")]
	[Address(RVA = "0xDED138", Offset = "0xDED138", VA = "0xDED138")]
	[DebuggerHidden]
	public IEnumerable<JToken> BeforeSelf()
	{
		return null;
	}

	[Token(Token = "0x600388F")]
	public virtual T Value<T>(object key)
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6003892")]
	[Address(RVA = "0xDED6C4", Offset = "0xDED6C4", VA = "0xDED6C4", Slot = "20")]
	public virtual JEnumerable<JToken> Children()
	{
		return default;
	}

	[Token(Token = "0x6003893")]
	public JEnumerable<T> Children<T>() where T : JToken
	{
		return default;
	}

	[Token(Token = "0x6003894")]
	public virtual IEnumerable<T> Values<T>()
	{
		return null;
	}

	[Token(Token = "0x6003895")]
	[Address(RVA = "0xDE8FA4", Offset = "0xDE8FA4", VA = "0xDE8FA4")]
	public void Remove()
	{
	}

	[Token(Token = "0x6003896")]
	[Address(RVA = "0xDE5FE8", Offset = "0xDE5FE8", VA = "0xDE5FE8")]
	public void Replace(JToken value)
	{
	}

	[Token(Token = "0x6003897")]
	public abstract void WriteTo(JsonWriter writer, params JsonConverter[] converters);

	[Token(Token = "0x6003898")]
	[Address(RVA = "0xDED72C", Offset = "0xDED72C", VA = "0xDED72C", Slot = "3")]
	public override string ToString()
	{
		return null;
	}

	[Token(Token = "0x6003899")]
	[Address(RVA = "0xDED798", Offset = "0xDED798", VA = "0xDED798")]
	public string ToString(Formatting formatting, params JsonConverter[] converters)
	{
		return null;
	}

	[Token(Token = "0x600389A")]
	[Address(RVA = "0xDED960", Offset = "0xDED960", VA = "0xDED960")]
	private static JValue EnsureValue(JToken value)
	{
		return null;
	}

	[Token(Token = "0x600389B")]
	[Address(RVA = "0xDEDAD0", Offset = "0xDEDAD0", VA = "0xDEDAD0")]
	private static string GetType(JToken token)
	{
		return null;
	}

	[Token(Token = "0x600389C")]
	[Address(RVA = "0xDEDC4C", Offset = "0xDEDC4C", VA = "0xDEDC4C")]
	private static bool IsNullable(JToken o)
	{
		return default;
	}

	[Token(Token = "0x600389D")]
	[Address(RVA = "0xDEDCA8", Offset = "0xDEDCA8", VA = "0xDEDCA8")]
	private static bool ValidateFloat(JToken o, bool nullable)
	{
		return default;
	}

	[Token(Token = "0x600389E")]
	[Address(RVA = "0xDEDD28", Offset = "0xDEDD28", VA = "0xDEDD28")]
	private static bool ValidateInteger(JToken o, bool nullable)
	{
		return default;
	}

	[Token(Token = "0x600389F")]
	[Address(RVA = "0xDEDD84", Offset = "0xDEDD84", VA = "0xDEDD84")]
	private static bool ValidateDate(JToken o, bool nullable)
	{
		return default;
	}

	[Token(Token = "0x60038A0")]
	[Address(RVA = "0xDEDDE0", Offset = "0xDEDDE0", VA = "0xDEDDE0")]
	private static bool ValidateBoolean(JToken o, bool nullable)
	{
		return default;
	}

	[Token(Token = "0x60038A1")]
	[Address(RVA = "0xDEDE3C", Offset = "0xDEDE3C", VA = "0xDEDE3C")]
	private static bool ValidateString(JToken o)
	{
		return default;
	}

	[Token(Token = "0x60038A2")]
	[Address(RVA = "0xDEDEBC", Offset = "0xDEDEBC", VA = "0xDEDEBC")]
	private static bool ValidateBytes(JToken o)
	{
		return default;
	}

	[Token(Token = "0x60038A3")]
	[Address(RVA = "0xDEDF0C", Offset = "0xDEDF0C", VA = "0xDEDF0C")]
	public static explicit operator bool(JToken value)
	{
		return default;
	}

	[Token(Token = "0x60038A4")]
	[Address(RVA = "0xDEE0FC", Offset = "0xDEE0FC", VA = "0xDEE0FC")]
	public static explicit operator DateTimeOffset(JToken value)
	{
		return default;
	}

	[Token(Token = "0x60038A5")]
	[Address(RVA = "0xDEE300", Offset = "0xDEE300", VA = "0xDEE300")]
	public static explicit operator bool?(JToken value)
	{
		return null;
	}

	[Token(Token = "0x60038A6")]
	[Address(RVA = "0xDEE504", Offset = "0xDEE504", VA = "0xDEE504")]
	public static explicit operator long(JToken value)
	{
		return default;
	}

	[Token(Token = "0x60038A7")]
	[Address(RVA = "0xDEE6F4", Offset = "0xDEE6F4", VA = "0xDEE6F4")]
	public static explicit operator DateTime?(JToken value)
	{
		return null;
	}

	[Token(Token = "0x60038A8")]
	[Address(RVA = "0xDEE8F0", Offset = "0xDEE8F0", VA = "0xDEE8F0")]
	public static explicit operator DateTimeOffset?(JToken value)
	{
		return null;
	}

	[Token(Token = "0x60038A9")]
	[Address(RVA = "0xDEEAEC", Offset = "0xDEEAEC", VA = "0xDEEAEC")]
	public static explicit operator decimal?(JToken value)
	{
		return null;
	}

	[Token(Token = "0x60038AA")]
	[Address(RVA = "0xDEED48", Offset = "0xDEED48", VA = "0xDEED48")]
	public static explicit operator double?(JToken value)
	{
		return null;
	}

	[Token(Token = "0x60038AB")]
	[Address(RVA = "0xDEEF50", Offset = "0xDEEF50", VA = "0xDEEF50")]
	public static explicit operator int(JToken value)
	{
		return default;
	}

	[Token(Token = "0x60038AC")]
	[Address(RVA = "0xDEF130", Offset = "0xDEF130", VA = "0xDEF130")]
	public static explicit operator short(JToken value)
	{
		return default;
	}

	[Token(Token = "0x60038AD")]
	[Address(RVA = "0xDEF310", Offset = "0xDEF310", VA = "0xDEF310")]
	public static explicit operator ushort(JToken value)
	{
		return default;
	}

	[Token(Token = "0x60038AE")]
	[Address(RVA = "0xDEF4F0", Offset = "0xDEF4F0", VA = "0xDEF4F0")]
	public static explicit operator int?(JToken value)
	{
		return null;
	}

	[Token(Token = "0x60038AF")]
	[Address(RVA = "0xDEF708", Offset = "0xDEF708", VA = "0xDEF708")]
	public static explicit operator short?(JToken value)
	{
		return null;
	}

	[Token(Token = "0x60038B0")]
	[Address(RVA = "0xDEF920", Offset = "0xDEF920", VA = "0xDEF920")]
	public static explicit operator ushort?(JToken value)
	{
		return null;
	}

	[Token(Token = "0x60038B1")]
	[Address(RVA = "0xDEFB38", Offset = "0xDEFB38", VA = "0xDEFB38")]
	public static explicit operator DateTime(JToken value)
	{
		return default;
	}

	[Token(Token = "0x60038B2")]
	[Address(RVA = "0xDEFD2C", Offset = "0xDEFD2C", VA = "0xDEFD2C")]
	public static explicit operator long?(JToken value)
	{
		return null;
	}

	[Token(Token = "0x60038B3")]
	[Address(RVA = "0xDEFF34", Offset = "0xDEFF34", VA = "0xDEFF34")]
	public static explicit operator float?(JToken value)
	{
		return null;
	}

	[Token(Token = "0x60038B4")]
	[Address(RVA = "0xDF0148", Offset = "0xDF0148", VA = "0xDF0148")]
	public static explicit operator decimal(JToken value)
	{
		return 0m;
	}

	[Token(Token = "0x60038B5")]
	[Address(RVA = "0xDF0324", Offset = "0xDF0324", VA = "0xDF0324")]
	public static explicit operator uint?(JToken value)
	{
		return null;
	}

	[Token(Token = "0x60038B6")]
	[Address(RVA = "0xDF0528", Offset = "0xDF0528", VA = "0xDF0528")]
	public static explicit operator ulong?(JToken value)
	{
		return null;
	}

	[Token(Token = "0x60038B7")]
	[Address(RVA = "0xDF0730", Offset = "0xDF0730", VA = "0xDF0730")]
	public static explicit operator double(JToken value)
	{
		return default;
	}

	[Token(Token = "0x60038B8")]
	[Address(RVA = "0xDF091C", Offset = "0xDF091C", VA = "0xDF091C")]
	public static explicit operator float(JToken value)
	{
		return default;
	}

	[Token(Token = "0x60038B9")]
	[Address(RVA = "0xDF0AF8", Offset = "0xDF0AF8", VA = "0xDF0AF8")]
	public static explicit operator string(JToken value)
	{
		return null;
	}

	[Token(Token = "0x60038BA")]
	[Address(RVA = "0xDF0CD0", Offset = "0xDF0CD0", VA = "0xDF0CD0")]
	public static explicit operator uint(JToken value)
	{
		return default;
	}

	[Token(Token = "0x60038BB")]
	[Address(RVA = "0xDF0EB0", Offset = "0xDF0EB0", VA = "0xDF0EB0")]
	public static explicit operator ulong(JToken value)
	{
		return default;
	}

	[Token(Token = "0x60038BC")]
	[Address(RVA = "0xDF1090", Offset = "0xDF1090", VA = "0xDF1090")]
	public static explicit operator byte[](JToken value)
	{
		return null;
	}

	[Token(Token = "0x60038BD")]
	[Address(RVA = "0xDF1270", Offset = "0xDF1270", VA = "0xDF1270")]
	public static implicit operator JToken(bool value)
	{
		return null;
	}

	[Token(Token = "0x60038BE")]
	[Address(RVA = "0xDF135C", Offset = "0xDF135C", VA = "0xDF135C")]
	public static implicit operator JToken(DateTimeOffset value)
	{
		return null;
	}

	[Token(Token = "0x60038BF")]
	[Address(RVA = "0xDF1414", Offset = "0xDF1414", VA = "0xDF1414")]
	public static implicit operator JToken(bool? value)
	{
		return null;
	}

	[Token(Token = "0x60038C0")]
	[Address(RVA = "0xDF14C0", Offset = "0xDF14C0", VA = "0xDF14C0")]
	public static implicit operator JToken(long value)
	{
		return null;
	}

	[Token(Token = "0x60038C1")]
	[Address(RVA = "0xDF15A8", Offset = "0xDF15A8", VA = "0xDF15A8")]
	public static implicit operator JToken(DateTime? value)
	{
		return null;
	}

	[Token(Token = "0x60038C2")]
	[Address(RVA = "0xDF1660", Offset = "0xDF1660", VA = "0xDF1660")]
	public static implicit operator JToken(DateTimeOffset? value)
	{
		return null;
	}

	[Token(Token = "0x60038C3")]
	[Address(RVA = "0xDF1718", Offset = "0xDF1718", VA = "0xDF1718")]
	public static implicit operator JToken(decimal? value)
	{
		return null;
	}

	[Token(Token = "0x60038C4")]
	[Address(RVA = "0xDF17D0", Offset = "0xDF17D0", VA = "0xDF17D0")]
	public static implicit operator JToken(double? value)
	{
		return null;
	}

	[Token(Token = "0x60038C5")]
	[Address(RVA = "0xDF1880", Offset = "0xDF1880", VA = "0xDF1880")]
	public static implicit operator JToken(short value)
	{
		return null;
	}

	[Token(Token = "0x60038C6")]
	[Address(RVA = "0xDF18E0", Offset = "0xDF18E0", VA = "0xDF18E0")]
	public static implicit operator JToken(ushort value)
	{
		return null;
	}

	[Token(Token = "0x60038C7")]
	[Address(RVA = "0xDF1940", Offset = "0xDF1940", VA = "0xDF1940")]
	public static implicit operator JToken(int value)
	{
		return null;
	}

	[Token(Token = "0x60038C8")]
	[Address(RVA = "0xDF19A0", Offset = "0xDF19A0", VA = "0xDF19A0")]
	public static implicit operator JToken(int? value)
	{
		return null;
	}

	[Token(Token = "0x60038C9")]
	[Address(RVA = "0xDF1A4C", Offset = "0xDF1A4C", VA = "0xDF1A4C")]
	public static implicit operator JToken(DateTime value)
	{
		return null;
	}

	[Token(Token = "0x60038CA")]
	[Address(RVA = "0xDF1B48", Offset = "0xDF1B48", VA = "0xDF1B48")]
	public static implicit operator JToken(long? value)
	{
		return null;
	}

	[Token(Token = "0x60038CB")]
	[Address(RVA = "0xDF1BF8", Offset = "0xDF1BF8", VA = "0xDF1BF8")]
	public static implicit operator JToken(float? value)
	{
		return null;
	}

	[Token(Token = "0x60038CC")]
	[Address(RVA = "0xDF1CA4", Offset = "0xDF1CA4", VA = "0xDF1CA4")]
	public static implicit operator JToken(decimal value)
	{
		return null;
	}

	[Token(Token = "0x60038CD")]
	[Address(RVA = "0xDF1D54", Offset = "0xDF1D54", VA = "0xDF1D54")]
	public static implicit operator JToken(short? value)
	{
		return null;
	}

	[Token(Token = "0x60038CE")]
	[Address(RVA = "0xDF1E00", Offset = "0xDF1E00", VA = "0xDF1E00")]
	public static implicit operator JToken(ushort? value)
	{
		return null;
	}

	[Token(Token = "0x60038CF")]
	[Address(RVA = "0xDF1EAC", Offset = "0xDF1EAC", VA = "0xDF1EAC")]
	public static implicit operator JToken(uint? value)
	{
		return null;
	}

	[Token(Token = "0x60038D0")]
	[Address(RVA = "0xDF1F58", Offset = "0xDF1F58", VA = "0xDF1F58")]
	public static implicit operator JToken(ulong? value)
	{
		return null;
	}

	[Token(Token = "0x60038D1")]
	[Address(RVA = "0xDF2008", Offset = "0xDF2008", VA = "0xDF2008")]
	public static implicit operator JToken(double value)
	{
		return null;
	}

	[Token(Token = "0x60038D2")]
	[Address(RVA = "0xDF20F8", Offset = "0xDF20F8", VA = "0xDF20F8")]
	public static implicit operator JToken(float value)
	{
		return null;
	}

	[Token(Token = "0x60038D3")]
	[Address(RVA = "0xDF2160", Offset = "0xDF2160", VA = "0xDF2160")]
	public static implicit operator JToken(string value)
	{
		return null;
	}

	[Token(Token = "0x60038D4")]
	[Address(RVA = "0xDF2200", Offset = "0xDF2200", VA = "0xDF2200")]
	public static implicit operator JToken(uint value)
	{
		return null;
	}

	[Token(Token = "0x60038D5")]
	[Address(RVA = "0xDF2260", Offset = "0xDF2260", VA = "0xDF2260")]
	public static implicit operator JToken(ulong value)
	{
		return null;
	}

	[Token(Token = "0x60038D6")]
	[Address(RVA = "0xDF2348", Offset = "0xDF2348", VA = "0xDF2348")]
	public static implicit operator JToken(byte[] value)
	{
		return null;
	}

	[Token(Token = "0x60038D7")]
	[Address(RVA = "0xDF23CC", Offset = "0xDF23CC", VA = "0xDF23CC", Slot = "6")]
	private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
	{
		return null;
	}

	[Token(Token = "0x60038D8")]
	[Address(RVA = "0xDF2470", Offset = "0xDF2470", VA = "0xDF2470", Slot = "5")]
	private IEnumerator<JToken> System_002ECollections_002EGeneric_002EIEnumerable_003CNewtonsoft_002EJson_002ELinq_002EJToken_003E_002EGetEnumerator()
	{
		return null;
	}

	[Token(Token = "0x60038D9")]
	internal abstract int GetDeepHashCode();

	[Token(Token = "0x60038DB")]
	[Address(RVA = "0xDF24F8", Offset = "0xDF24F8", VA = "0xDF24F8")]
	public JsonReader CreateReader()
	{
		return null;
	}

	[Token(Token = "0x60038DC")]
	[Address(RVA = "0xDE8864", Offset = "0xDE8864", VA = "0xDE8864")]
	internal static JToken FromObjectInternal(object o, JsonSerializer jsonSerializer)
	{
		return null;
	}

	[Token(Token = "0x60038DD")]
	[Address(RVA = "0xDF2650", Offset = "0xDF2650", VA = "0xDF2650")]
	public static JToken FromObject(object o)
	{
		return null;
	}

	[Token(Token = "0x60038DE")]
	[Address(RVA = "0xDF26B4", Offset = "0xDF26B4", VA = "0xDF26B4")]
	public static JToken FromObject(object o, JsonSerializer jsonSerializer)
	{
		return null;
	}

	[Token(Token = "0x60038DF")]
	public T ToObject<T>()
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x60038E0")]
	public T ToObject<T>(JsonSerializer jsonSerializer)
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x60038E1")]
	[Address(RVA = "0xDF26B8", Offset = "0xDF26B8", VA = "0xDF26B8")]
	public static JToken ReadFrom(JsonReader reader)
	{
		return null;
	}

	[Token(Token = "0x60038E2")]
	[Address(RVA = "0xDF29EC", Offset = "0xDF29EC", VA = "0xDF29EC")]
	public static JToken Parse(string json)
	{
		return null;
	}

	[Token(Token = "0x60038E3")]
	[Address(RVA = "0xDF2A70", Offset = "0xDF2A70", VA = "0xDF2A70")]
	public static JToken Load(JsonReader reader)
	{
		return null;
	}

	[Token(Token = "0x60038E4")]
	[Address(RVA = "0xDE5AD0", Offset = "0xDE5AD0", VA = "0xDE5AD0")]
	internal void SetLineInfo(IJsonLineInfo lineInfo)
	{
	}

	[Token(Token = "0x60038E5")]
	[Address(RVA = "0xDF2A74", Offset = "0xDF2A74", VA = "0xDF2A74")]
	internal void SetLineInfo(int lineNumber, int linePosition)
	{
	}

	[Token(Token = "0x60038E6")]
	[Address(RVA = "0xDF2B0C", Offset = "0xDF2B0C", VA = "0xDF2B0C", Slot = "7")]
	private bool Newtonsoft_002EJson_002EIJsonLineInfo_002EHasLineInfo()
	{
		return default;
	}

	[Token(Token = "0x60038E9")]
	[Address(RVA = "0xDF2CA0", Offset = "0xDF2CA0", VA = "0xDF2CA0")]
	public JToken SelectToken(string path)
	{
		return null;
	}

	[Token(Token = "0x60038EA")]
	[Address(RVA = "0xDF2CA8", Offset = "0xDF2CA8", VA = "0xDF2CA8")]
	public JToken SelectToken(string path, bool errorWhenNoMatch)
	{
		return null;
	}

	[Token(Token = "0x60038EB")]
	[Address(RVA = "0xDF2D28", Offset = "0xDF2D28", VA = "0xDF2D28", Slot = "10")]
	private object System_002EICloneable_002EClone()
	{
		return null;
	}

	[Token(Token = "0x60038EC")]
	[Address(RVA = "0xDF2D34", Offset = "0xDF2D34", VA = "0xDF2D34")]
	public JToken DeepClone()
	{
		return null;
	}
}
