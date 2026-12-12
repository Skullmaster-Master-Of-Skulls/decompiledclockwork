using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Newtonsoft.Json.Schema
{
	// Token: 0x020000A2 RID: 162
	[Obsolete("JSON Schema validation has been moved to its own package. See http://www.newtonsoft.com/jsonschema for more details.")]
	internal class JsonSchemaNode
	{
		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x0600090B RID: 2315 RVA: 0x00026702 File Offset: 0x00024902
		public string Id { get; }

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x0600090C RID: 2316 RVA: 0x0002670A File Offset: 0x0002490A
		public ReadOnlyCollection<JsonSchema> Schemas { get; }

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x0600090D RID: 2317 RVA: 0x00026712 File Offset: 0x00024912
		public Dictionary<string, JsonSchemaNode> Properties { get; }

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x0600090E RID: 2318 RVA: 0x0002671A File Offset: 0x0002491A
		public Dictionary<string, JsonSchemaNode> PatternProperties { get; }

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x0600090F RID: 2319 RVA: 0x00026722 File Offset: 0x00024922
		public List<JsonSchemaNode> Items { get; }

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000910 RID: 2320 RVA: 0x0002672A File Offset: 0x0002492A
		// (set) Token: 0x06000911 RID: 2321 RVA: 0x00026732 File Offset: 0x00024932
		public JsonSchemaNode AdditionalProperties { get; set; }

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000912 RID: 2322 RVA: 0x0002673B File Offset: 0x0002493B
		// (set) Token: 0x06000913 RID: 2323 RVA: 0x00026743 File Offset: 0x00024943
		public JsonSchemaNode AdditionalItems { get; set; }

		// Token: 0x06000914 RID: 2324 RVA: 0x0002674C File Offset: 0x0002494C
		public JsonSchemaNode(JsonSchema schema)
		{
			this.Schemas = new ReadOnlyCollection<JsonSchema>(new JsonSchema[] { schema });
			this.Properties = new Dictionary<string, JsonSchemaNode>();
			this.PatternProperties = new Dictionary<string, JsonSchemaNode>();
			this.Items = new List<JsonSchemaNode>();
			this.Id = JsonSchemaNode.GetId(this.Schemas);
		}

		// Token: 0x06000915 RID: 2325 RVA: 0x000267A8 File Offset: 0x000249A8
		private JsonSchemaNode(JsonSchemaNode source, JsonSchema schema)
		{
			this.Schemas = new ReadOnlyCollection<JsonSchema>(source.Schemas.Union<JsonSchema>(new JsonSchema[] { schema }).ToList<JsonSchema>());
			this.Properties = new Dictionary<string, JsonSchemaNode>(source.Properties);
			this.PatternProperties = new Dictionary<string, JsonSchemaNode>(source.PatternProperties);
			this.Items = new List<JsonSchemaNode>(source.Items);
			this.AdditionalProperties = source.AdditionalProperties;
			this.AdditionalItems = source.AdditionalItems;
			this.Id = JsonSchemaNode.GetId(this.Schemas);
		}

		// Token: 0x06000916 RID: 2326 RVA: 0x0002683C File Offset: 0x00024A3C
		public JsonSchemaNode Combine(JsonSchema schema)
		{
			return new JsonSchemaNode(this, schema);
		}

		// Token: 0x06000917 RID: 2327 RVA: 0x00026848 File Offset: 0x00024A48
		public static string GetId(IEnumerable<JsonSchema> schemata)
		{
			return string.Join("-", schemata.Select<JsonSchema, string>((JsonSchema s) => s.InternalId).OrderBy<string, string>((string id) => id, StringComparer.Ordinal));
		}
	}
}
