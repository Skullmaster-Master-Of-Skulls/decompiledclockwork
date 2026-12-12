using System;

namespace Newtonsoft.Json.Schema
{
	/// <summary>
	/// <para>
	/// Specifies undefined schema Id handling options for the <see cref="T:Newtonsoft.Json.Schema.JsonSchemaGenerator" />.
	/// </para>
	/// <note type="caution">
	/// JSON Schema validation has been moved to its own package. See <see href="http://www.newtonsoft.com/jsonschema">http://www.newtonsoft.com/jsonschema</see> for more details.
	/// </note>
	/// </summary>
	// Token: 0x020000A7 RID: 167
	[Obsolete("JSON Schema validation has been moved to its own package. See http://www.newtonsoft.com/jsonschema for more details.")]
	public enum UndefinedSchemaIdHandling
	{
		/// <summary>
		/// Do not infer a schema Id.
		/// </summary>
		// Token: 0x04000342 RID: 834
		None,
		/// <summary>
		/// Use the .NET type name as the schema Id.
		/// </summary>
		// Token: 0x04000343 RID: 835
		UseTypeName,
		/// <summary>
		/// Use the assembly qualified .NET type name as the schema Id.
		/// </summary>
		// Token: 0x04000344 RID: 836
		UseAssemblyQualifiedName
	}
}
