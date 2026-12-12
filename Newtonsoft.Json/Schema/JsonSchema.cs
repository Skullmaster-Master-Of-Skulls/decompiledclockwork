using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Schema
{
	/// <summary>
	/// <para>
	/// An in-memory representation of a JSON Schema.
	/// </para>
	/// <note type="caution">
	/// JSON Schema validation has been moved to its own package. See <see href="http://www.newtonsoft.com/jsonschema">http://www.newtonsoft.com/jsonschema</see> for more details.
	/// </note>
	/// </summary>
	// Token: 0x0200009B RID: 155
	[Obsolete("JSON Schema validation has been moved to its own package. See http://www.newtonsoft.com/jsonschema for more details.")]
	public class JsonSchema
	{
		/// <summary>
		/// Gets or sets the id.
		/// </summary>
		// Token: 0x17000160 RID: 352
		// (get) Token: 0x0600084F RID: 2127 RVA: 0x00023F54 File Offset: 0x00022154
		// (set) Token: 0x06000850 RID: 2128 RVA: 0x00023F5C File Offset: 0x0002215C
		public string Id { get; set; }

		/// <summary>
		/// Gets or sets the title.
		/// </summary>
		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000851 RID: 2129 RVA: 0x00023F65 File Offset: 0x00022165
		// (set) Token: 0x06000852 RID: 2130 RVA: 0x00023F6D File Offset: 0x0002216D
		public string Title { get; set; }

		/// <summary>
		/// Gets or sets whether the object is required.
		/// </summary>
		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000853 RID: 2131 RVA: 0x00023F76 File Offset: 0x00022176
		// (set) Token: 0x06000854 RID: 2132 RVA: 0x00023F7E File Offset: 0x0002217E
		public bool? Required { get; set; }

		/// <summary>
		/// Gets or sets whether the object is read-only.
		/// </summary>
		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000855 RID: 2133 RVA: 0x00023F87 File Offset: 0x00022187
		// (set) Token: 0x06000856 RID: 2134 RVA: 0x00023F8F File Offset: 0x0002218F
		public bool? ReadOnly { get; set; }

		/// <summary>
		/// Gets or sets whether the object is visible to users.
		/// </summary>
		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000857 RID: 2135 RVA: 0x00023F98 File Offset: 0x00022198
		// (set) Token: 0x06000858 RID: 2136 RVA: 0x00023FA0 File Offset: 0x000221A0
		public bool? Hidden { get; set; }

		/// <summary>
		/// Gets or sets whether the object is transient.
		/// </summary>
		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000859 RID: 2137 RVA: 0x00023FA9 File Offset: 0x000221A9
		// (set) Token: 0x0600085A RID: 2138 RVA: 0x00023FB1 File Offset: 0x000221B1
		public bool? Transient { get; set; }

		/// <summary>
		/// Gets or sets the description of the object.
		/// </summary>
		// Token: 0x17000166 RID: 358
		// (get) Token: 0x0600085B RID: 2139 RVA: 0x00023FBA File Offset: 0x000221BA
		// (set) Token: 0x0600085C RID: 2140 RVA: 0x00023FC2 File Offset: 0x000221C2
		public string Description { get; set; }

		/// <summary>
		/// Gets or sets the types of values allowed by the object.
		/// </summary>
		/// <value>The type.</value>
		// Token: 0x17000167 RID: 359
		// (get) Token: 0x0600085D RID: 2141 RVA: 0x00023FCB File Offset: 0x000221CB
		// (set) Token: 0x0600085E RID: 2142 RVA: 0x00023FD3 File Offset: 0x000221D3
		public JsonSchemaType? Type { get; set; }

		/// <summary>
		/// Gets or sets the pattern.
		/// </summary>
		/// <value>The pattern.</value>
		// Token: 0x17000168 RID: 360
		// (get) Token: 0x0600085F RID: 2143 RVA: 0x00023FDC File Offset: 0x000221DC
		// (set) Token: 0x06000860 RID: 2144 RVA: 0x00023FE4 File Offset: 0x000221E4
		public string Pattern { get; set; }

		/// <summary>
		/// Gets or sets the minimum length.
		/// </summary>
		/// <value>The minimum length.</value>
		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000861 RID: 2145 RVA: 0x00023FED File Offset: 0x000221ED
		// (set) Token: 0x06000862 RID: 2146 RVA: 0x00023FF5 File Offset: 0x000221F5
		public int? MinimumLength { get; set; }

		/// <summary>
		/// Gets or sets the maximum length.
		/// </summary>
		/// <value>The maximum length.</value>
		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000863 RID: 2147 RVA: 0x00023FFE File Offset: 0x000221FE
		// (set) Token: 0x06000864 RID: 2148 RVA: 0x00024006 File Offset: 0x00022206
		public int? MaximumLength { get; set; }

		/// <summary>
		/// Gets or sets a number that the value should be divisible by.
		/// </summary>
		/// <value>A number that the value should be divisible by.</value>
		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000865 RID: 2149 RVA: 0x0002400F File Offset: 0x0002220F
		// (set) Token: 0x06000866 RID: 2150 RVA: 0x00024017 File Offset: 0x00022217
		public double? DivisibleBy { get; set; }

		/// <summary>
		/// Gets or sets the minimum.
		/// </summary>
		/// <value>The minimum.</value>
		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000867 RID: 2151 RVA: 0x00024020 File Offset: 0x00022220
		// (set) Token: 0x06000868 RID: 2152 RVA: 0x00024028 File Offset: 0x00022228
		public double? Minimum { get; set; }

		/// <summary>
		/// Gets or sets the maximum.
		/// </summary>
		/// <value>The maximum.</value>
		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000869 RID: 2153 RVA: 0x00024031 File Offset: 0x00022231
		// (set) Token: 0x0600086A RID: 2154 RVA: 0x00024039 File Offset: 0x00022239
		public double? Maximum { get; set; }

		/// <summary>
		/// Gets or sets a flag indicating whether the value can not equal the number defined by the <c>minimum</c> attribute (<see cref="P:Newtonsoft.Json.Schema.JsonSchema.Minimum" />).
		/// </summary>
		/// <value>A flag indicating whether the value can not equal the number defined by the <c>minimum</c> attribute (<see cref="P:Newtonsoft.Json.Schema.JsonSchema.Minimum" />).</value>
		// Token: 0x1700016E RID: 366
		// (get) Token: 0x0600086B RID: 2155 RVA: 0x00024042 File Offset: 0x00022242
		// (set) Token: 0x0600086C RID: 2156 RVA: 0x0002404A File Offset: 0x0002224A
		public bool? ExclusiveMinimum { get; set; }

		/// <summary>
		/// Gets or sets a flag indicating whether the value can not equal the number defined by the <c>maximum</c> attribute (<see cref="P:Newtonsoft.Json.Schema.JsonSchema.Maximum" />).
		/// </summary>
		/// <value>A flag indicating whether the value can not equal the number defined by the <c>maximum</c> attribute (<see cref="P:Newtonsoft.Json.Schema.JsonSchema.Maximum" />).</value>
		// Token: 0x1700016F RID: 367
		// (get) Token: 0x0600086D RID: 2157 RVA: 0x00024053 File Offset: 0x00022253
		// (set) Token: 0x0600086E RID: 2158 RVA: 0x0002405B File Offset: 0x0002225B
		public bool? ExclusiveMaximum { get; set; }

		/// <summary>
		/// Gets or sets the minimum number of items.
		/// </summary>
		/// <value>The minimum number of items.</value>
		// Token: 0x17000170 RID: 368
		// (get) Token: 0x0600086F RID: 2159 RVA: 0x00024064 File Offset: 0x00022264
		// (set) Token: 0x06000870 RID: 2160 RVA: 0x0002406C File Offset: 0x0002226C
		public int? MinimumItems { get; set; }

		/// <summary>
		/// Gets or sets the maximum number of items.
		/// </summary>
		/// <value>The maximum number of items.</value>
		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000871 RID: 2161 RVA: 0x00024075 File Offset: 0x00022275
		// (set) Token: 0x06000872 RID: 2162 RVA: 0x0002407D File Offset: 0x0002227D
		public int? MaximumItems { get; set; }

		/// <summary>
		/// Gets or sets the <see cref="T:Newtonsoft.Json.Schema.JsonSchema" /> of items.
		/// </summary>
		/// <value>The <see cref="T:Newtonsoft.Json.Schema.JsonSchema" /> of items.</value>
		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000873 RID: 2163 RVA: 0x00024086 File Offset: 0x00022286
		// (set) Token: 0x06000874 RID: 2164 RVA: 0x0002408E File Offset: 0x0002228E
		public IList<JsonSchema> Items { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether items in an array are validated using the <see cref="T:Newtonsoft.Json.Schema.JsonSchema" /> instance at their array position from <see cref="P:Newtonsoft.Json.Schema.JsonSchema.Items" />.
		/// </summary>
		/// <value>
		/// 	<c>true</c> if items are validated using their array position; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000875 RID: 2165 RVA: 0x00024097 File Offset: 0x00022297
		// (set) Token: 0x06000876 RID: 2166 RVA: 0x0002409F File Offset: 0x0002229F
		public bool PositionalItemsValidation { get; set; }

		/// <summary>
		/// Gets or sets the <see cref="T:Newtonsoft.Json.Schema.JsonSchema" /> of additional items.
		/// </summary>
		/// <value>The <see cref="T:Newtonsoft.Json.Schema.JsonSchema" /> of additional items.</value>
		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000877 RID: 2167 RVA: 0x000240A8 File Offset: 0x000222A8
		// (set) Token: 0x06000878 RID: 2168 RVA: 0x000240B0 File Offset: 0x000222B0
		public JsonSchema AdditionalItems { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether additional items are allowed.
		/// </summary>
		/// <value>
		/// 	<c>true</c> if additional items are allowed; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000879 RID: 2169 RVA: 0x000240B9 File Offset: 0x000222B9
		// (set) Token: 0x0600087A RID: 2170 RVA: 0x000240C1 File Offset: 0x000222C1
		public bool AllowAdditionalItems { get; set; }

		/// <summary>
		/// Gets or sets whether the array items must be unique.
		/// </summary>
		// Token: 0x17000176 RID: 374
		// (get) Token: 0x0600087B RID: 2171 RVA: 0x000240CA File Offset: 0x000222CA
		// (set) Token: 0x0600087C RID: 2172 RVA: 0x000240D2 File Offset: 0x000222D2
		public bool UniqueItems { get; set; }

		/// <summary>
		/// Gets or sets the <see cref="T:Newtonsoft.Json.Schema.JsonSchema" /> of properties.
		/// </summary>
		/// <value>The <see cref="T:Newtonsoft.Json.Schema.JsonSchema" /> of properties.</value>
		// Token: 0x17000177 RID: 375
		// (get) Token: 0x0600087D RID: 2173 RVA: 0x000240DB File Offset: 0x000222DB
		// (set) Token: 0x0600087E RID: 2174 RVA: 0x000240E3 File Offset: 0x000222E3
		public IDictionary<string, JsonSchema> Properties { get; set; }

		/// <summary>
		/// Gets or sets the <see cref="T:Newtonsoft.Json.Schema.JsonSchema" /> of additional properties.
		/// </summary>
		/// <value>The <see cref="T:Newtonsoft.Json.Schema.JsonSchema" /> of additional properties.</value>
		// Token: 0x17000178 RID: 376
		// (get) Token: 0x0600087F RID: 2175 RVA: 0x000240EC File Offset: 0x000222EC
		// (set) Token: 0x06000880 RID: 2176 RVA: 0x000240F4 File Offset: 0x000222F4
		public JsonSchema AdditionalProperties { get; set; }

		/// <summary>
		/// Gets or sets the pattern properties.
		/// </summary>
		/// <value>The pattern properties.</value>
		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000881 RID: 2177 RVA: 0x000240FD File Offset: 0x000222FD
		// (set) Token: 0x06000882 RID: 2178 RVA: 0x00024105 File Offset: 0x00022305
		public IDictionary<string, JsonSchema> PatternProperties { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether additional properties are allowed.
		/// </summary>
		/// <value>
		/// 	<c>true</c> if additional properties are allowed; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000883 RID: 2179 RVA: 0x0002410E File Offset: 0x0002230E
		// (set) Token: 0x06000884 RID: 2180 RVA: 0x00024116 File Offset: 0x00022316
		public bool AllowAdditionalProperties { get; set; }

		/// <summary>
		/// Gets or sets the required property if this property is present.
		/// </summary>
		/// <value>The required property if this property is present.</value>
		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000885 RID: 2181 RVA: 0x0002411F File Offset: 0x0002231F
		// (set) Token: 0x06000886 RID: 2182 RVA: 0x00024127 File Offset: 0x00022327
		public string Requires { get; set; }

		/// <summary>
		/// Gets or sets the a collection of valid enum values allowed.
		/// </summary>
		/// <value>A collection of valid enum values allowed.</value>
		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000887 RID: 2183 RVA: 0x00024130 File Offset: 0x00022330
		// (set) Token: 0x06000888 RID: 2184 RVA: 0x00024138 File Offset: 0x00022338
		public IList<JToken> Enum { get; set; }

		/// <summary>
		/// Gets or sets disallowed types.
		/// </summary>
		/// <value>The disallowed types.</value>
		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000889 RID: 2185 RVA: 0x00024141 File Offset: 0x00022341
		// (set) Token: 0x0600088A RID: 2186 RVA: 0x00024149 File Offset: 0x00022349
		public JsonSchemaType? Disallow { get; set; }

		/// <summary>
		/// Gets or sets the default value.
		/// </summary>
		/// <value>The default value.</value>
		// Token: 0x1700017E RID: 382
		// (get) Token: 0x0600088B RID: 2187 RVA: 0x00024152 File Offset: 0x00022352
		// (set) Token: 0x0600088C RID: 2188 RVA: 0x0002415A File Offset: 0x0002235A
		public JToken Default { get; set; }

		/// <summary>
		/// Gets or sets the collection of <see cref="T:Newtonsoft.Json.Schema.JsonSchema" /> that this schema extends.
		/// </summary>
		/// <value>The collection of <see cref="T:Newtonsoft.Json.Schema.JsonSchema" /> that this schema extends.</value>
		// Token: 0x1700017F RID: 383
		// (get) Token: 0x0600088D RID: 2189 RVA: 0x00024163 File Offset: 0x00022363
		// (set) Token: 0x0600088E RID: 2190 RVA: 0x0002416B File Offset: 0x0002236B
		public IList<JsonSchema> Extends { get; set; }

		/// <summary>
		/// Gets or sets the format.
		/// </summary>
		/// <value>The format.</value>
		// Token: 0x17000180 RID: 384
		// (get) Token: 0x0600088F RID: 2191 RVA: 0x00024174 File Offset: 0x00022374
		// (set) Token: 0x06000890 RID: 2192 RVA: 0x0002417C File Offset: 0x0002237C
		public string Format { get; set; }

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000891 RID: 2193 RVA: 0x00024185 File Offset: 0x00022385
		// (set) Token: 0x06000892 RID: 2194 RVA: 0x0002418D File Offset: 0x0002238D
		internal string Location { get; set; }

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000893 RID: 2195 RVA: 0x00024196 File Offset: 0x00022396
		internal string InternalId
		{
			get
			{
				return this._internalId;
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000894 RID: 2196 RVA: 0x0002419E File Offset: 0x0002239E
		// (set) Token: 0x06000895 RID: 2197 RVA: 0x000241A6 File Offset: 0x000223A6
		internal string DeferredReference { get; set; }

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000896 RID: 2198 RVA: 0x000241AF File Offset: 0x000223AF
		// (set) Token: 0x06000897 RID: 2199 RVA: 0x000241B7 File Offset: 0x000223B7
		internal bool ReferencesResolved { get; set; }

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Newtonsoft.Json.Schema.JsonSchema" /> class.
		/// </summary>
		// Token: 0x06000898 RID: 2200 RVA: 0x000241C0 File Offset: 0x000223C0
		public JsonSchema()
		{
			this.AllowAdditionalProperties = true;
			this.AllowAdditionalItems = true;
		}

		/// <summary>
		/// Reads a <see cref="T:Newtonsoft.Json.Schema.JsonSchema" /> from the specified <see cref="T:Newtonsoft.Json.JsonReader" />.
		/// </summary>
		/// <param name="reader">The <see cref="T:Newtonsoft.Json.JsonReader" /> containing the JSON Schema to read.</param>
		/// <returns>The <see cref="T:Newtonsoft.Json.Schema.JsonSchema" /> object representing the JSON Schema.</returns>
		// Token: 0x06000899 RID: 2201 RVA: 0x000241F9 File Offset: 0x000223F9
		public static JsonSchema Read(JsonReader reader)
		{
			return JsonSchema.Read(reader, new JsonSchemaResolver());
		}

		/// <summary>
		/// Reads a <see cref="T:Newtonsoft.Json.Schema.JsonSchema" /> from the specified <see cref="T:Newtonsoft.Json.JsonReader" />.
		/// </summary>
		/// <param name="reader">The <see cref="T:Newtonsoft.Json.JsonReader" /> containing the JSON Schema to read.</param>
		/// <param name="resolver">The <see cref="T:Newtonsoft.Json.Schema.JsonSchemaResolver" /> to use when resolving schema references.</param>
		/// <returns>The <see cref="T:Newtonsoft.Json.Schema.JsonSchema" /> object representing the JSON Schema.</returns>
		// Token: 0x0600089A RID: 2202 RVA: 0x00024206 File Offset: 0x00022406
		public static JsonSchema Read(JsonReader reader, JsonSchemaResolver resolver)
		{
			ValidationUtils.ArgumentNotNull(reader, "reader");
			ValidationUtils.ArgumentNotNull(resolver, "resolver");
			return new JsonSchemaBuilder(resolver).Read(reader);
		}

		/// <summary>
		/// Load a <see cref="T:Newtonsoft.Json.Schema.JsonSchema" /> from a string that contains JSON Schema.
		/// </summary>
		/// <param name="json">A <see cref="T:System.String" /> that contains JSON Schema.</param>
		/// <returns>A <see cref="T:Newtonsoft.Json.Schema.JsonSchema" /> populated from the string that contains JSON Schema.</returns>
		// Token: 0x0600089B RID: 2203 RVA: 0x0002422A File Offset: 0x0002242A
		public static JsonSchema Parse(string json)
		{
			return JsonSchema.Parse(json, new JsonSchemaResolver());
		}

		/// <summary>
		/// Load a <see cref="T:Newtonsoft.Json.Schema.JsonSchema" /> from a string that contains JSON Schema using the specified <see cref="T:Newtonsoft.Json.Schema.JsonSchemaResolver" />.
		/// </summary>
		/// <param name="json">A <see cref="T:System.String" /> that contains JSON Schema.</param>
		/// <param name="resolver">The resolver.</param>
		/// <returns>A <see cref="T:Newtonsoft.Json.Schema.JsonSchema" /> populated from the string that contains JSON Schema.</returns>
		// Token: 0x0600089C RID: 2204 RVA: 0x00024238 File Offset: 0x00022438
		public static JsonSchema Parse(string json, JsonSchemaResolver resolver)
		{
			ValidationUtils.ArgumentNotNull(json, "json");
			JsonSchema jsonSchema;
			using (JsonReader jsonReader = new JsonTextReader(new StringReader(json)))
			{
				jsonSchema = JsonSchema.Read(jsonReader, resolver);
			}
			return jsonSchema;
		}

		/// <summary>
		/// Writes this schema to a <see cref="T:Newtonsoft.Json.JsonWriter" />.
		/// </summary>
		/// <param name="writer">A <see cref="T:Newtonsoft.Json.JsonWriter" /> into which this method will write.</param>
		// Token: 0x0600089D RID: 2205 RVA: 0x00024284 File Offset: 0x00022484
		public void WriteTo(JsonWriter writer)
		{
			this.WriteTo(writer, new JsonSchemaResolver());
		}

		/// <summary>
		/// Writes this schema to a <see cref="T:Newtonsoft.Json.JsonWriter" /> using the specified <see cref="T:Newtonsoft.Json.Schema.JsonSchemaResolver" />.
		/// </summary>
		/// <param name="writer">A <see cref="T:Newtonsoft.Json.JsonWriter" /> into which this method will write.</param>
		/// <param name="resolver">The resolver used.</param>
		// Token: 0x0600089E RID: 2206 RVA: 0x00024292 File Offset: 0x00022492
		public void WriteTo(JsonWriter writer, JsonSchemaResolver resolver)
		{
			ValidationUtils.ArgumentNotNull(writer, "writer");
			ValidationUtils.ArgumentNotNull(resolver, "resolver");
			new JsonSchemaWriter(writer, resolver).WriteSchema(this);
		}

		/// <summary>
		/// Returns a <see cref="T:System.String" /> that represents the current <see cref="T:System.Object" />.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.String" /> that represents the current <see cref="T:System.Object" />.
		/// </returns>
		// Token: 0x0600089F RID: 2207 RVA: 0x000242B8 File Offset: 0x000224B8
		public override string ToString()
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			this.WriteTo(new JsonTextWriter(stringWriter)
			{
				Formatting = Formatting.Indented
			});
			return stringWriter.ToString();
		}

		// Token: 0x040002E2 RID: 738
		private readonly string _internalId = Guid.NewGuid().ToString("N");
	}
}
