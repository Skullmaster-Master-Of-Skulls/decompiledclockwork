using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Schema
{
	// Token: 0x020000A0 RID: 160
	[Obsolete("JSON Schema validation has been moved to its own package. See http://www.newtonsoft.com/jsonschema for more details.")]
	internal class JsonSchemaModel
	{
		// Token: 0x1700018C RID: 396
		// (get) Token: 0x060008D1 RID: 2257 RVA: 0x00025E6C File Offset: 0x0002406C
		// (set) Token: 0x060008D2 RID: 2258 RVA: 0x00025E74 File Offset: 0x00024074
		public bool Required { get; set; }

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x060008D3 RID: 2259 RVA: 0x00025E7D File Offset: 0x0002407D
		// (set) Token: 0x060008D4 RID: 2260 RVA: 0x00025E85 File Offset: 0x00024085
		public JsonSchemaType Type { get; set; }

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x060008D5 RID: 2261 RVA: 0x00025E8E File Offset: 0x0002408E
		// (set) Token: 0x060008D6 RID: 2262 RVA: 0x00025E96 File Offset: 0x00024096
		public int? MinimumLength { get; set; }

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x060008D7 RID: 2263 RVA: 0x00025E9F File Offset: 0x0002409F
		// (set) Token: 0x060008D8 RID: 2264 RVA: 0x00025EA7 File Offset: 0x000240A7
		public int? MaximumLength { get; set; }

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x060008D9 RID: 2265 RVA: 0x00025EB0 File Offset: 0x000240B0
		// (set) Token: 0x060008DA RID: 2266 RVA: 0x00025EB8 File Offset: 0x000240B8
		public double? DivisibleBy { get; set; }

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x060008DB RID: 2267 RVA: 0x00025EC1 File Offset: 0x000240C1
		// (set) Token: 0x060008DC RID: 2268 RVA: 0x00025EC9 File Offset: 0x000240C9
		public double? Minimum { get; set; }

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x060008DD RID: 2269 RVA: 0x00025ED2 File Offset: 0x000240D2
		// (set) Token: 0x060008DE RID: 2270 RVA: 0x00025EDA File Offset: 0x000240DA
		public double? Maximum { get; set; }

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x060008DF RID: 2271 RVA: 0x00025EE3 File Offset: 0x000240E3
		// (set) Token: 0x060008E0 RID: 2272 RVA: 0x00025EEB File Offset: 0x000240EB
		public bool ExclusiveMinimum { get; set; }

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x060008E1 RID: 2273 RVA: 0x00025EF4 File Offset: 0x000240F4
		// (set) Token: 0x060008E2 RID: 2274 RVA: 0x00025EFC File Offset: 0x000240FC
		public bool ExclusiveMaximum { get; set; }

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x060008E3 RID: 2275 RVA: 0x00025F05 File Offset: 0x00024105
		// (set) Token: 0x060008E4 RID: 2276 RVA: 0x00025F0D File Offset: 0x0002410D
		public int? MinimumItems { get; set; }

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x060008E5 RID: 2277 RVA: 0x00025F16 File Offset: 0x00024116
		// (set) Token: 0x060008E6 RID: 2278 RVA: 0x00025F1E File Offset: 0x0002411E
		public int? MaximumItems { get; set; }

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x060008E7 RID: 2279 RVA: 0x00025F27 File Offset: 0x00024127
		// (set) Token: 0x060008E8 RID: 2280 RVA: 0x00025F2F File Offset: 0x0002412F
		public IList<string> Patterns { get; set; }

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x060008E9 RID: 2281 RVA: 0x00025F38 File Offset: 0x00024138
		// (set) Token: 0x060008EA RID: 2282 RVA: 0x00025F40 File Offset: 0x00024140
		public IList<JsonSchemaModel> Items { get; set; }

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x060008EB RID: 2283 RVA: 0x00025F49 File Offset: 0x00024149
		// (set) Token: 0x060008EC RID: 2284 RVA: 0x00025F51 File Offset: 0x00024151
		public IDictionary<string, JsonSchemaModel> Properties { get; set; }

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x060008ED RID: 2285 RVA: 0x00025F5A File Offset: 0x0002415A
		// (set) Token: 0x060008EE RID: 2286 RVA: 0x00025F62 File Offset: 0x00024162
		public IDictionary<string, JsonSchemaModel> PatternProperties { get; set; }

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x060008EF RID: 2287 RVA: 0x00025F6B File Offset: 0x0002416B
		// (set) Token: 0x060008F0 RID: 2288 RVA: 0x00025F73 File Offset: 0x00024173
		public JsonSchemaModel AdditionalProperties { get; set; }

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060008F1 RID: 2289 RVA: 0x00025F7C File Offset: 0x0002417C
		// (set) Token: 0x060008F2 RID: 2290 RVA: 0x00025F84 File Offset: 0x00024184
		public JsonSchemaModel AdditionalItems { get; set; }

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060008F3 RID: 2291 RVA: 0x00025F8D File Offset: 0x0002418D
		// (set) Token: 0x060008F4 RID: 2292 RVA: 0x00025F95 File Offset: 0x00024195
		public bool PositionalItemsValidation { get; set; }

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x060008F5 RID: 2293 RVA: 0x00025F9E File Offset: 0x0002419E
		// (set) Token: 0x060008F6 RID: 2294 RVA: 0x00025FA6 File Offset: 0x000241A6
		public bool AllowAdditionalProperties { get; set; }

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x060008F7 RID: 2295 RVA: 0x00025FAF File Offset: 0x000241AF
		// (set) Token: 0x060008F8 RID: 2296 RVA: 0x00025FB7 File Offset: 0x000241B7
		public bool AllowAdditionalItems { get; set; }

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060008F9 RID: 2297 RVA: 0x00025FC0 File Offset: 0x000241C0
		// (set) Token: 0x060008FA RID: 2298 RVA: 0x00025FC8 File Offset: 0x000241C8
		public bool UniqueItems { get; set; }

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060008FB RID: 2299 RVA: 0x00025FD1 File Offset: 0x000241D1
		// (set) Token: 0x060008FC RID: 2300 RVA: 0x00025FD9 File Offset: 0x000241D9
		public IList<JToken> Enum { get; set; }

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x060008FD RID: 2301 RVA: 0x00025FE2 File Offset: 0x000241E2
		// (set) Token: 0x060008FE RID: 2302 RVA: 0x00025FEA File Offset: 0x000241EA
		public JsonSchemaType Disallow { get; set; }

		// Token: 0x060008FF RID: 2303 RVA: 0x00025FF3 File Offset: 0x000241F3
		public JsonSchemaModel()
		{
			this.Type = JsonSchemaType.Any;
			this.AllowAdditionalProperties = true;
			this.AllowAdditionalItems = true;
			this.Required = false;
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x00026018 File Offset: 0x00024218
		public static JsonSchemaModel Create(IList<JsonSchema> schemata)
		{
			JsonSchemaModel jsonSchemaModel = new JsonSchemaModel();
			foreach (JsonSchema jsonSchema in schemata)
			{
				JsonSchemaModel.Combine(jsonSchemaModel, jsonSchema);
			}
			return jsonSchemaModel;
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x00026068 File Offset: 0x00024268
		private static void Combine(JsonSchemaModel model, JsonSchema schema)
		{
			model.Required = model.Required || (schema.Required ?? false);
			model.Type &= schema.Type ?? JsonSchemaType.Any;
			model.MinimumLength = MathUtils.Max(model.MinimumLength, schema.MinimumLength);
			model.MaximumLength = MathUtils.Min(model.MaximumLength, schema.MaximumLength);
			model.DivisibleBy = MathUtils.Max(model.DivisibleBy, schema.DivisibleBy);
			model.Minimum = MathUtils.Max(model.Minimum, schema.Minimum);
			model.Maximum = MathUtils.Max(model.Maximum, schema.Maximum);
			model.ExclusiveMinimum = model.ExclusiveMinimum || (schema.ExclusiveMinimum ?? false);
			model.ExclusiveMaximum = model.ExclusiveMaximum || (schema.ExclusiveMaximum ?? false);
			model.MinimumItems = MathUtils.Max(model.MinimumItems, schema.MinimumItems);
			model.MaximumItems = MathUtils.Min(model.MaximumItems, schema.MaximumItems);
			model.PositionalItemsValidation = model.PositionalItemsValidation || schema.PositionalItemsValidation;
			model.AllowAdditionalProperties = model.AllowAdditionalProperties && schema.AllowAdditionalProperties;
			model.AllowAdditionalItems = model.AllowAdditionalItems && schema.AllowAdditionalItems;
			model.UniqueItems = model.UniqueItems || schema.UniqueItems;
			if (schema.Enum != null)
			{
				if (model.Enum == null)
				{
					model.Enum = new List<JToken>();
				}
				model.Enum.AddRangeDistinct<JToken>(schema.Enum, JToken.EqualityComparer);
			}
			model.Disallow |= schema.Disallow ?? JsonSchemaType.None;
			if (schema.Pattern != null)
			{
				if (model.Patterns == null)
				{
					model.Patterns = new List<string>();
				}
				model.Patterns.AddDistinct(schema.Pattern);
			}
		}
	}
}
