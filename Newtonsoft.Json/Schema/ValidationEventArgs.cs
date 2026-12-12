using System;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Schema
{
	/// <summary>
	/// <para>
	/// Returns detailed information related to the <see cref="T:Newtonsoft.Json.Schema.ValidationEventHandler" />.
	/// </para>
	/// <note type="caution">
	/// JSON Schema validation has been moved to its own package. See <see href="http://www.newtonsoft.com/jsonschema">http://www.newtonsoft.com/jsonschema</see> for more details.
	/// </note>
	/// </summary>
	// Token: 0x020000A8 RID: 168
	[Obsolete("JSON Schema validation has been moved to its own package. See http://www.newtonsoft.com/jsonschema for more details.")]
	public class ValidationEventArgs : EventArgs
	{
		// Token: 0x06000925 RID: 2341 RVA: 0x00027083 File Offset: 0x00025283
		internal ValidationEventArgs(JsonSchemaException ex)
		{
			ValidationUtils.ArgumentNotNull(ex, "ex");
			this._ex = ex;
		}

		/// <summary>
		/// Gets the <see cref="T:Newtonsoft.Json.Schema.JsonSchemaException" /> associated with the validation error.
		/// </summary>
		/// <value>The JsonSchemaException associated with the validation error.</value>
		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000926 RID: 2342 RVA: 0x0002709D File Offset: 0x0002529D
		public JsonSchemaException Exception
		{
			get
			{
				return this._ex;
			}
		}

		/// <summary>
		/// Gets the path of the JSON location where the validation error occurred.
		/// </summary>
		/// <value>The path of the JSON location where the validation error occurred.</value>
		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000927 RID: 2343 RVA: 0x000270A5 File Offset: 0x000252A5
		public string Path
		{
			get
			{
				return this._ex.Path;
			}
		}

		/// <summary>
		/// Gets the text description corresponding to the validation error.
		/// </summary>
		/// <value>The text description.</value>
		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000928 RID: 2344 RVA: 0x000270B2 File Offset: 0x000252B2
		public string Message
		{
			get
			{
				return this._ex.Message;
			}
		}

		// Token: 0x04000345 RID: 837
		private readonly JsonSchemaException _ex;
	}
}
