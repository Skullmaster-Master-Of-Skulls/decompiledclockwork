using System;
using System.Collections.Generic;
using System.Linq;

namespace Newtonsoft.Json.Schema
{
	/// <summary>
	/// <para>
	/// Resolves <see cref="T:Newtonsoft.Json.Schema.JsonSchema" /> from an id.
	/// </para>
	/// <note type="caution">
	/// JSON Schema validation has been moved to its own package. See <see href="http://www.newtonsoft.com/jsonschema">http://www.newtonsoft.com/jsonschema</see> for more details.
	/// </note>
	/// </summary>
	// Token: 0x020000A4 RID: 164
	[Obsolete("JSON Schema validation has been moved to its own package. See http://www.newtonsoft.com/jsonschema for more details.")]
	public class JsonSchemaResolver
	{
		/// <summary>
		/// Gets or sets the loaded schemas.
		/// </summary>
		/// <value>The loaded schemas.</value>
		// Token: 0x170001AA RID: 426
		// (get) Token: 0x0600091A RID: 2330 RVA: 0x000268BD File Offset: 0x00024ABD
		// (set) Token: 0x0600091B RID: 2331 RVA: 0x000268C5 File Offset: 0x00024AC5
		public IList<JsonSchema> LoadedSchemas { get; protected set; }

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Newtonsoft.Json.Schema.JsonSchemaResolver" /> class.
		/// </summary>
		// Token: 0x0600091C RID: 2332 RVA: 0x000268CE File Offset: 0x00024ACE
		public JsonSchemaResolver()
		{
			this.LoadedSchemas = new List<JsonSchema>();
		}

		/// <summary>
		/// Gets a <see cref="T:Newtonsoft.Json.Schema.JsonSchema" /> for the specified reference.
		/// </summary>
		/// <param name="reference">The id.</param>
		/// <returns>A <see cref="T:Newtonsoft.Json.Schema.JsonSchema" /> for the specified reference.</returns>
		// Token: 0x0600091D RID: 2333 RVA: 0x000268E4 File Offset: 0x00024AE4
		public virtual JsonSchema GetSchema(string reference)
		{
			JsonSchema jsonSchema = this.LoadedSchemas.SingleOrDefault<JsonSchema>((JsonSchema s) => string.Equals(s.Id, reference, StringComparison.Ordinal));
			if (jsonSchema == null)
			{
				jsonSchema = this.LoadedSchemas.SingleOrDefault<JsonSchema>((JsonSchema s) => string.Equals(s.Location, reference, StringComparison.Ordinal));
			}
			return jsonSchema;
		}
	}
}
