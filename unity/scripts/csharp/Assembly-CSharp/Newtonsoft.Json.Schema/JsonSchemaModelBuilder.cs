using System.Collections.Generic;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Schema;

[Token(Token = "0x200091B")]
internal class JsonSchemaModelBuilder
{
	[Token(Token = "0x4002DDE")]
	[FieldOffset(Offset = "0x10")]
	private JsonSchemaNodeCollection _nodes;

	[Token(Token = "0x4002DDF")]
	[FieldOffset(Offset = "0x18")]
	private Dictionary<JsonSchemaNode, JsonSchemaModel> _nodeModels;

	[Token(Token = "0x4002DE0")]
	[FieldOffset(Offset = "0x20")]
	private JsonSchemaNode _node;

	[Token(Token = "0x6003A31")]
	[Address(RVA = "0xE01CEC", Offset = "0xE01CEC", VA = "0xE01CEC")]
	public JsonSchemaModelBuilder()
	{
	}

	[Token(Token = "0x6003A32")]
	[Address(RVA = "0xE01DC8", Offset = "0xE01DC8", VA = "0xE01DC8")]
	public JsonSchemaModel Build(JsonSchema schema)
	{
		return null;
	}

	[Token(Token = "0x6003A33")]
	[Address(RVA = "0xE01E74", Offset = "0xE01E74", VA = "0xE01E74")]
	public JsonSchemaNode AddSchema(JsonSchemaNode existingNode, JsonSchema schema)
	{
		return null;
	}

	[Token(Token = "0x6003A34")]
	[Address(RVA = "0xE02BE8", Offset = "0xE02BE8", VA = "0xE02BE8")]
	public void AddProperties(IDictionary<string, JsonSchema> source, IDictionary<string, JsonSchemaNode> target)
	{
	}

	[Token(Token = "0x6003A35")]
	[Address(RVA = "0xE0305C", Offset = "0xE0305C", VA = "0xE0305C")]
	public void AddProperty(IDictionary<string, JsonSchemaNode> target, string propertyName, JsonSchema schema)
	{
	}

	[Token(Token = "0x6003A36")]
	[Address(RVA = "0xE02EA4", Offset = "0xE02EA4", VA = "0xE02EA4")]
	public void AddItem(JsonSchemaNode parentNode, int index, JsonSchema schema)
	{
	}

	[Token(Token = "0x6003A37")]
	[Address(RVA = "0xE02FF0", Offset = "0xE02FF0", VA = "0xE02FF0")]
	public void AddAdditionalProperties(JsonSchemaNode parentNode, JsonSchema schema)
	{
	}

	[Token(Token = "0x6003A38")]
	[Address(RVA = "0xE0225C", Offset = "0xE0225C", VA = "0xE0225C")]
	private JsonSchemaModel BuildNodeModel(JsonSchemaNode node)
	{
		return null;
	}
}
