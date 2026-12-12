using System;

namespace Newtonsoft.Json.Schema
{
	/// <summary>
	/// <para>
	/// The value types allowed by the <see cref="T:Newtonsoft.Json.Schema.JsonSchema" />.
	/// </para>
	/// <note type="caution">
	/// JSON Schema validation has been moved to its own package. See <see href="http://www.newtonsoft.com/jsonschema">http://www.newtonsoft.com/jsonschema</see> for more details.
	/// </note>
	/// </summary>
	// Token: 0x020000A5 RID: 165
	[Flags]
	[Obsolete("JSON Schema validation has been moved to its own package. See http://www.newtonsoft.com/jsonschema for more details.")]
	public enum JsonSchemaType
	{
		/// <summary>
		/// No type specified.
		/// </summary>
		// Token: 0x04000336 RID: 822
		None = 0,
		/// <summary>
		/// String type.
		/// </summary>
		// Token: 0x04000337 RID: 823
		String = 1,
		/// <summary>
		/// Float type.
		/// </summary>
		// Token: 0x04000338 RID: 824
		Float = 2,
		/// <summary>
		/// Integer type.
		/// </summary>
		// Token: 0x04000339 RID: 825
		Integer = 4,
		/// <summary>
		/// Boolean type.
		/// </summary>
		// Token: 0x0400033A RID: 826
		Boolean = 8,
		/// <summary>
		/// Object type.
		/// </summary>
		// Token: 0x0400033B RID: 827
		Object = 16,
		/// <summary>
		/// Array type.
		/// </summary>
		// Token: 0x0400033C RID: 828
		Array = 32,
		/// <summary>
		/// Null type.
		/// </summary>
		// Token: 0x0400033D RID: 829
		Null = 64,
		/// <summary>
		/// Any type.
		/// </summary>
		// Token: 0x0400033E RID: 830
		Any = 127
	}
}
