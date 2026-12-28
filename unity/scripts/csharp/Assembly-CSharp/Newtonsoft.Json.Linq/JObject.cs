using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Linq;

[Token(Token = "0x20008F7")]
[AttributeAttribute(Name = "DefaultMemberAttribute", RVA = "0x856A54", Offset = "0x856A54")]
public class JObject : JContainer, IDictionary<string, JToken>, INotifyPropertyChanged, ICustomTypeDescriptor, ICollection<KeyValuePair<string, JToken>>, IEnumerable<KeyValuePair<string, JToken>>, IEnumerable
{
	[Token(Token = "0x20008F8")]
	public class JPropertKeyedCollection : KeyedCollection<string, JToken>
	{
		[Token(Token = "0x170006CD")]
		public new IDictionary<string, JToken> Dictionary
		{
			[Token(Token = "0x600384F")]
			[Address(RVA = "0xDE79A0", Offset = "0xDE79A0", VA = "0xDE79A0")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600384C")]
		[Address(RVA = "0xDE7018", Offset = "0xDE7018", VA = "0xDE7018")]
		public JPropertKeyedCollection(IEqualityComparer<string> comparer)
		{
		}

		[Token(Token = "0x600384D")]
		[Address(RVA = "0xDEA5CC", Offset = "0xDEA5CC", VA = "0xDEA5CC", Slot = "37")]
		protected override string GetKeyForItem(JToken item)
		{
			return null;
		}

		[Token(Token = "0x600384E")]
		[Address(RVA = "0xDEA6E8", Offset = "0xDEA6E8", VA = "0xDEA6E8", Slot = "34")]
		protected override void InsertItem(int index, JToken item)
		{
		}
	}

	[Token(Token = "0x2000E84")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856B18", Offset = "0x856B18")]
	private sealed class _003CGetEnumerator_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<KeyValuePair<string, JToken>>
	{
		[Token(Token = "0x40047F2")]
		[FieldOffset(Offset = "0x10")]
		internal IEnumerator<JToken> _0024locvar0;

		[Token(Token = "0x40047F3")]
		[FieldOffset(Offset = "0x18")]
		internal JProperty _003Cproperty_003E__1;

		[Token(Token = "0x40047F4")]
		[FieldOffset(Offset = "0x20")]
		internal JObject _0024this;

		[Token(Token = "0x40047F5")]
		[FieldOffset(Offset = "0x28")]
		internal KeyValuePair<string, JToken> _0024current;

		[Token(Token = "0x40047F6")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x40047F7")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x17000DFC")]
		private KeyValuePair<string, JToken> System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002ECollections_002EGeneric_002EKeyValuePair_003Cstring_002CNewtonsoft_002EJson_002ELinq_002EJToken_003E_003E_002ECurrent
		{
			[Token(Token = "0x6005BDF")]
			[Address(RVA = "0xDEA424", Offset = "0xDEA424", VA = "0xDEA424", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x17000DFD")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005BE0")]
			[Address(RVA = "0xDEA430", Offset = "0xDEA430", VA = "0xDEA430", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005BDD")]
		[Address(RVA = "0xDE98F8", Offset = "0xDE98F8", VA = "0xDE98F8")]
		[DebuggerHidden]
		public _003CGetEnumerator_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005BDE")]
		[Address(RVA = "0xDEA05C", Offset = "0xDEA05C", VA = "0xDEA05C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005BE1")]
		[Address(RVA = "0xDEA494", Offset = "0xDEA494", VA = "0xDEA494", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005BE2")]
		[Address(RVA = "0xDEA568", Offset = "0xDEA568", VA = "0xDEA568", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4002D29")]
	[FieldOffset(Offset = "0x48")]
	private JPropertKeyedCollection _properties;

	[Token(Token = "0x4002D2A")]
	[FieldOffset(Offset = "0x50")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856A8C", Offset = "0x856A8C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x856A8C", Offset = "0x856A8C")]
	private PropertyChangedEventHandler m_PropertyChanged;

	[Token(Token = "0x4002D2B")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856AC8", Offset = "0x856AC8")]
	private static Func<JProperty, JToken> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x170006C6")]
	private ICollection<string> System_002ECollections_002EGeneric_002EIDictionary_003Cstring_002CNewtonsoft_002EJson_002ELinq_002EJToken_003E_002EKeys
	{
		[Token(Token = "0x6003831")]
		[Address(RVA = "0xDE8EB4", Offset = "0xDE8EB4", VA = "0xDE8EB4", Slot = "69")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170006C7")]
	private ICollection<JToken> System_002ECollections_002EGeneric_002EIDictionary_003Cstring_002CNewtonsoft_002EJson_002ELinq_002EJToken_003E_002EValues
	{
		[Token(Token = "0x6003834")]
		[Address(RVA = "0xDE9078", Offset = "0xDE9078", VA = "0xDE9078", Slot = "70")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170006C8")]
	private bool System_002ECollections_002EGeneric_002EICollection_003CSystem_002ECollections_002EGeneric_002EKeyValuePair_003Cstring_002CNewtonsoft_002EJson_002ELinq_002EJToken_003E_003E_002EIsReadOnly
	{
		[Token(Token = "0x6003839")]
		[Address(RVA = "0xDE971C", Offset = "0xDE971C", VA = "0xDE971C", Slot = "72")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170006C9")]
	protected override IList<JToken> ChildrenTokens
	{
		[Token(Token = "0x6003819")]
		[Address(RVA = "0xDE71E4", Offset = "0xDE71E4", VA = "0xDE71E4", Slot = "51")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170006CA")]
	public override JTokenType Type
	{
		[Token(Token = "0x6003822")]
		[Address(RVA = "0xDE7A90", Offset = "0xDE7A90", VA = "0xDE7A90", Slot = "13")]
		get
		{
			return default;
		}
	}

	// C# has no syntax for parameterized property 'Item'.
	// Its 'property:' attributes below are ignored by the compiler (CS0657).
	[property: Token(Token = "0x170006CB")]
	[Token(Token = "0x6003826")]
	[Address(RVA = "0xDE7BFC", Offset = "0xDE7BFC", VA = "0xDE7BFC", Slot = "15")]
	public override JToken get_Item(object key)
	{
		return null;
	}

	[Token(Token = "0x6003827")]
	[Address(RVA = "0xDE7E20", Offset = "0xDE7E20", VA = "0xDE7E20", Slot = "16")]
	public override void set_Item(object key, JToken value)
	{
	}

	// C# has no syntax for parameterized property 'Item'.
	// Its 'property:' attributes below are ignored by the compiler (CS0657).
	[property: Token(Token = "0x170006CC")]
	[Token(Token = "0x6003828")]
	[Address(RVA = "0xDE7D94", Offset = "0xDE7D94", VA = "0xDE7D94", Slot = "67")]
	public JToken get_Item(string propertyName)
	{
		return null;
	}

	[Token(Token = "0x6003829")]
	[Address(RVA = "0xDE7FC0", Offset = "0xDE7FC0", VA = "0xDE7FC0", Slot = "68")]
	public void set_Item(string propertyName, JToken value)
	{
	}

	[Token(Token = "0x1400011F")]
	public event PropertyChangedEventHandler PropertyChanged
	{
		[Token(Token = "0x600381A")]
		[Address(RVA = "0xDE71EC", Offset = "0xDE71EC", VA = "0xDE71EC", Slot = "91")]
		add
		{
		}
		[Token(Token = "0x600381B")]
		[Address(RVA = "0xDE72D4", Offset = "0xDE72D4", VA = "0xDE72D4", Slot = "92")]
		remove
		{
		}
	}

	[Token(Token = "0x6003815")]
	[Address(RVA = "0xDE5C74", Offset = "0xDE5C74", VA = "0xDE5C74")]
	public JObject()
	{
	}

	[Token(Token = "0x6003816")]
	[Address(RVA = "0xDE7078", Offset = "0xDE7078", VA = "0xDE7078")]
	public JObject(JObject other)
	{
	}

	[Token(Token = "0x6003817")]
	[Address(RVA = "0xDE7120", Offset = "0xDE7120", VA = "0xDE7120")]
	public JObject(params object[] content)
	{
	}

	[Token(Token = "0x6003818")]
	[Address(RVA = "0xDE7124", Offset = "0xDE7124", VA = "0xDE7124")]
	public JObject(object content)
	{
	}

	[Token(Token = "0x600381C")]
	[Address(RVA = "0xDE73BC", Offset = "0xDE73BC", VA = "0xDE73BC", Slot = "12")]
	internal override bool DeepEquals(JToken node)
	{
		return default;
	}

	[Token(Token = "0x600381D")]
	[Address(RVA = "0xDE745C", Offset = "0xDE745C", VA = "0xDE745C", Slot = "52")]
	internal override void InsertItem(int index, JToken item)
	{
	}

	[Token(Token = "0x600381E")]
	[Address(RVA = "0xDE74C0", Offset = "0xDE74C0", VA = "0xDE74C0", Slot = "61")]
	internal override void ValidateToken(JToken o, JToken existing)
	{
	}

	[Token(Token = "0x600381F")]
	[Address(RVA = "0xDE79F0", Offset = "0xDE79F0", VA = "0xDE79F0")]
	internal void InternalPropertyChanged(JProperty childProperty)
	{
	}

	[Token(Token = "0x6003820")]
	[Address(RVA = "0xDE7A2C", Offset = "0xDE7A2C", VA = "0xDE7A2C")]
	internal void InternalPropertyChanging(JProperty childProperty)
	{
	}

	[Token(Token = "0x6003821")]
	[Address(RVA = "0xDE7A30", Offset = "0xDE7A30", VA = "0xDE7A30", Slot = "11")]
	internal override JToken CloneToken()
	{
		return null;
	}

	[Token(Token = "0x6003823")]
	[Address(RVA = "0xDE7A98", Offset = "0xDE7A98", VA = "0xDE7A98")]
	public IEnumerable<JProperty> Properties()
	{
		return null;
	}

	[Token(Token = "0x6003824")]
	[Address(RVA = "0xDE5E60", Offset = "0xDE5E60", VA = "0xDE5E60")]
	public JProperty Property(string name)
	{
		return null;
	}

	[Token(Token = "0x6003825")]
	[Address(RVA = "0xDE7B00", Offset = "0xDE7B00", VA = "0xDE7B00")]
	public JEnumerable<JToken> PropertyValues()
	{
		return default;
	}

	[Token(Token = "0x600382A")]
	[Address(RVA = "0xDE82C0", Offset = "0xDE82C0", VA = "0xDE82C0")]
	public new static JObject Load(JsonReader reader)
	{
		return null;
	}

	[Token(Token = "0x600382B")]
	[Address(RVA = "0xDE8558", Offset = "0xDE8558", VA = "0xDE8558")]
	public new static JObject Parse(string json)
	{
		return null;
	}

	[Token(Token = "0x600382C")]
	[Address(RVA = "0xDE85DC", Offset = "0xDE85DC", VA = "0xDE85DC")]
	public new static JObject FromObject(object o)
	{
		return null;
	}

	[Token(Token = "0x600382D")]
	[Address(RVA = "0xDE8640", Offset = "0xDE8640", VA = "0xDE8640")]
	public new static JObject FromObject(object o, JsonSerializer jsonSerializer)
	{
		return null;
	}

	[Token(Token = "0x600382E")]
	[Address(RVA = "0xDE89D8", Offset = "0xDE89D8", VA = "0xDE89D8", Slot = "22")]
	public override void WriteTo(JsonWriter writer, params JsonConverter[] converters)
	{
	}

	[Token(Token = "0x600382F")]
	[Address(RVA = "0xDE8D2C", Offset = "0xDE8D2C", VA = "0xDE8D2C", Slot = "63")]
	public void Add(string propertyName, JToken value)
	{
	}

	[Token(Token = "0x6003830")]
	[Address(RVA = "0xDE8DB0", Offset = "0xDE8DB0", VA = "0xDE8DB0", Slot = "64")]
	private bool System_002ECollections_002EGeneric_002EIDictionary_003Cstring_002CNewtonsoft_002EJson_002ELinq_002EJToken_003E_002EContainsKey(string key)
	{
		return default;
	}

	[Token(Token = "0x6003832")]
	[Address(RVA = "0xDE8F7C", Offset = "0xDE8F7C", VA = "0xDE8F7C", Slot = "65")]
	public bool Remove(string propertyName)
	{
		return default;
	}

	[Token(Token = "0x6003833")]
	[Address(RVA = "0xDE903C", Offset = "0xDE903C", VA = "0xDE903C", Slot = "66")]
	public bool TryGetValue(string propertyName, out JToken value)
	{
		return default;
	}

	[Token(Token = "0x6003835")]
	[Address(RVA = "0xDE9140", Offset = "0xDE9140", VA = "0xDE9140", Slot = "73")]
	private void System_002ECollections_002EGeneric_002EICollection_003CSystem_002ECollections_002EGeneric_002EKeyValuePair_003Cstring_002CNewtonsoft_002EJson_002ELinq_002EJToken_003E_003E_002EAdd(KeyValuePair<string, JToken> item)
	{
	}

	[Token(Token = "0x6003836")]
	[Address(RVA = "0xDE91FC", Offset = "0xDE91FC", VA = "0xDE91FC", Slot = "74")]
	private void System_002ECollections_002EGeneric_002EICollection_003CSystem_002ECollections_002EGeneric_002EKeyValuePair_003Cstring_002CNewtonsoft_002EJson_002ELinq_002EJToken_003E_003E_002EClear()
	{
	}

	[Token(Token = "0x6003837")]
	[Address(RVA = "0xDE920C", Offset = "0xDE920C", VA = "0xDE920C", Slot = "75")]
	private bool System_002ECollections_002EGeneric_002EICollection_003CSystem_002ECollections_002EGeneric_002EKeyValuePair_003Cstring_002CNewtonsoft_002EJson_002ELinq_002EJToken_003E_003E_002EContains(KeyValuePair<string, JToken> item)
	{
		return default;
	}

	[Token(Token = "0x6003838")]
	[Address(RVA = "0xDE92A4", Offset = "0xDE92A4", VA = "0xDE92A4", Slot = "76")]
	private void System_002ECollections_002EGeneric_002EICollection_003CSystem_002ECollections_002EGeneric_002EKeyValuePair_003Cstring_002CNewtonsoft_002EJson_002ELinq_002EJToken_003E_003E_002ECopyTo(KeyValuePair<string, JToken>[] array, int arrayIndex)
	{
	}

	[Token(Token = "0x600383A")]
	[Address(RVA = "0xDE9724", Offset = "0xDE9724", VA = "0xDE9724", Slot = "77")]
	private bool System_002ECollections_002EGeneric_002EICollection_003CSystem_002ECollections_002EGeneric_002EKeyValuePair_003Cstring_002CNewtonsoft_002EJson_002ELinq_002EJToken_003E_003E_002ERemove(KeyValuePair<string, JToken> item)
	{
		return default;
	}

	[Token(Token = "0x600383B")]
	[Address(RVA = "0xDE9888", Offset = "0xDE9888", VA = "0xDE9888", Slot = "23")]
	internal override int GetDeepHashCode()
	{
		return default;
	}

	[Token(Token = "0x600383C")]
	[Address(RVA = "0xDE988C", Offset = "0xDE988C", VA = "0xDE988C", Slot = "78")]
	[DebuggerHidden]
	public IEnumerator<KeyValuePair<string, JToken>> GetEnumerator()
	{
		return null;
	}

	[Token(Token = "0x600383D")]
	[Address(RVA = "0xDE9900", Offset = "0xDE9900", VA = "0xDE9900", Slot = "93")]
	protected virtual void OnPropertyChanged(string propertyName)
	{
	}

	[Token(Token = "0x600383E")]
	[Address(RVA = "0xDE9994", Offset = "0xDE9994", VA = "0xDE9994", Slot = "88")]
	private PropertyDescriptorCollection System_002EComponentModel_002EICustomTypeDescriptor_002EGetProperties()
	{
		return null;
	}

	[Token(Token = "0x600383F")]
	[Address(RVA = "0xDE9A40", Offset = "0xDE9A40", VA = "0xDE9A40")]
	private static Type GetTokenPropertyType(JToken token)
	{
		return null;
	}

	[Token(Token = "0x6003840")]
	[Address(RVA = "0xDE9B28", Offset = "0xDE9B28", VA = "0xDE9B28", Slot = "89")]
	private PropertyDescriptorCollection System_002EComponentModel_002EICustomTypeDescriptor_002EGetProperties(Attribute[] attributes)
	{
		return null;
	}

	[Token(Token = "0x6003841")]
	[Address(RVA = "0xDE9E70", Offset = "0xDE9E70", VA = "0xDE9E70", Slot = "79")]
	private AttributeCollection System_002EComponentModel_002EICustomTypeDescriptor_002EGetAttributes()
	{
		return null;
	}

	[Token(Token = "0x6003842")]
	[Address(RVA = "0xDE9ED8", Offset = "0xDE9ED8", VA = "0xDE9ED8", Slot = "80")]
	private string System_002EComponentModel_002EICustomTypeDescriptor_002EGetClassName()
	{
		return null;
	}

	[Token(Token = "0x6003843")]
	[Address(RVA = "0xDE9EE0", Offset = "0xDE9EE0", VA = "0xDE9EE0", Slot = "81")]
	private string System_002EComponentModel_002EICustomTypeDescriptor_002EGetComponentName()
	{
		return null;
	}

	[Token(Token = "0x6003844")]
	[Address(RVA = "0xDE9EE8", Offset = "0xDE9EE8", VA = "0xDE9EE8", Slot = "82")]
	private TypeConverter System_002EComponentModel_002EICustomTypeDescriptor_002EGetConverter()
	{
		return null;
	}

	[Token(Token = "0x6003845")]
	[Address(RVA = "0xDE9F44", Offset = "0xDE9F44", VA = "0xDE9F44", Slot = "83")]
	private EventDescriptor System_002EComponentModel_002EICustomTypeDescriptor_002EGetDefaultEvent()
	{
		return null;
	}

	[Token(Token = "0x6003846")]
	[Address(RVA = "0xDE9F4C", Offset = "0xDE9F4C", VA = "0xDE9F4C", Slot = "84")]
	private PropertyDescriptor System_002EComponentModel_002EICustomTypeDescriptor_002EGetDefaultProperty()
	{
		return null;
	}

	[Token(Token = "0x6003847")]
	[Address(RVA = "0xDE9F54", Offset = "0xDE9F54", VA = "0xDE9F54", Slot = "85")]
	private object System_002EComponentModel_002EICustomTypeDescriptor_002EGetEditor(Type editorBaseType)
	{
		return null;
	}

	[Token(Token = "0x6003848")]
	[Address(RVA = "0xDE9F5C", Offset = "0xDE9F5C", VA = "0xDE9F5C", Slot = "87")]
	private EventDescriptorCollection System_002EComponentModel_002EICustomTypeDescriptor_002EGetEvents(Attribute[] attributes)
	{
		return null;
	}

	[Token(Token = "0x6003849")]
	[Address(RVA = "0xDE9FC4", Offset = "0xDE9FC4", VA = "0xDE9FC4", Slot = "86")]
	private EventDescriptorCollection System_002EComponentModel_002EICustomTypeDescriptor_002EGetEvents()
	{
		return null;
	}

	[Token(Token = "0x600384A")]
	[Address(RVA = "0xDEA02C", Offset = "0xDEA02C", VA = "0xDEA02C", Slot = "90")]
	private object System_002EComponentModel_002EICustomTypeDescriptor_002EGetPropertyOwner(PropertyDescriptor pd)
	{
		return null;
	}

	[Token(Token = "0x600384B")]
	[Address(RVA = "0xDEA034", Offset = "0xDEA034", VA = "0xDEA034")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856B08", Offset = "0x856B08")]
	private static JToken _003CPropertyValues_003Em__0(JProperty p)
	{
		return null;
	}
}
