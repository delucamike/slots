using System.Collections.Generic;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Schema;

[Token(Token = "0x2000916")]
internal static class JsonSchemaConstants
{
	[Token(Token = "0x4002DA0")]
	public const string TypePropertyName = "type";

	[Token(Token = "0x4002DA1")]
	public const string PropertiesPropertyName = "properties";

	[Token(Token = "0x4002DA2")]
	public const string ItemsPropertyName = "items";

	[Token(Token = "0x4002DA3")]
	public const string RequiredPropertyName = "required";

	[Token(Token = "0x4002DA4")]
	public const string PatternPropertiesPropertyName = "patternProperties";

	[Token(Token = "0x4002DA5")]
	public const string AdditionalPropertiesPropertyName = "additionalProperties";

	[Token(Token = "0x4002DA6")]
	public const string RequiresPropertyName = "requires";

	[Token(Token = "0x4002DA7")]
	public const string IdentityPropertyName = "identity";

	[Token(Token = "0x4002DA8")]
	public const string MinimumPropertyName = "minimum";

	[Token(Token = "0x4002DA9")]
	public const string MaximumPropertyName = "maximum";

	[Token(Token = "0x4002DAA")]
	public const string ExclusiveMinimumPropertyName = "exclusiveMinimum";

	[Token(Token = "0x4002DAB")]
	public const string ExclusiveMaximumPropertyName = "exclusiveMaximum";

	[Token(Token = "0x4002DAC")]
	public const string MinimumItemsPropertyName = "minItems";

	[Token(Token = "0x4002DAD")]
	public const string MaximumItemsPropertyName = "maxItems";

	[Token(Token = "0x4002DAE")]
	public const string PatternPropertyName = "pattern";

	[Token(Token = "0x4002DAF")]
	public const string MaximumLengthPropertyName = "maxLength";

	[Token(Token = "0x4002DB0")]
	public const string MinimumLengthPropertyName = "minLength";

	[Token(Token = "0x4002DB1")]
	public const string EnumPropertyName = "enum";

	[Token(Token = "0x4002DB2")]
	public const string OptionsPropertyName = "options";

	[Token(Token = "0x4002DB3")]
	public const string ReadOnlyPropertyName = "readonly";

	[Token(Token = "0x4002DB4")]
	public const string TitlePropertyName = "title";

	[Token(Token = "0x4002DB5")]
	public const string DescriptionPropertyName = "description";

	[Token(Token = "0x4002DB6")]
	public const string FormatPropertyName = "format";

	[Token(Token = "0x4002DB7")]
	public const string DefaultPropertyName = "default";

	[Token(Token = "0x4002DB8")]
	public const string TransientPropertyName = "transient";

	[Token(Token = "0x4002DB9")]
	public const string DivisibleByPropertyName = "divisibleBy";

	[Token(Token = "0x4002DBA")]
	public const string HiddenPropertyName = "hidden";

	[Token(Token = "0x4002DBB")]
	public const string DisallowPropertyName = "disallow";

	[Token(Token = "0x4002DBC")]
	public const string ExtendsPropertyName = "extends";

	[Token(Token = "0x4002DBD")]
	public const string IdPropertyName = "id";

	[Token(Token = "0x4002DBE")]
	public const string OptionValuePropertyName = "value";

	[Token(Token = "0x4002DBF")]
	public const string OptionLabelPropertyName = "label";

	[Token(Token = "0x4002DC0")]
	public const string ReferencePropertyName = "$ref";

	[Token(Token = "0x4002DC1")]
	[FieldOffset(Offset = "0x0")]
	public static readonly IDictionary<string, JsonSchemaType> JsonSchemaTypeMapping;
}
