using System;

namespace Newtonsoft.Json.Schema
{
	/// <summary>
	/// <para>
	/// Represents the callback method that will handle JSON schema validation events and the <see cref="T:Newtonsoft.Json.Schema.ValidationEventArgs" />.
	/// </para>
	/// <note type="caution">
	/// JSON Schema validation has been moved to its own package. See <see href="http://www.newtonsoft.com/jsonschema">http://www.newtonsoft.com/jsonschema</see> for more details.
	/// </note>
	/// </summary>
	// Token: 0x020000A9 RID: 169
	// (Invoke) Token: 0x0600092A RID: 2346
	[Obsolete("JSON Schema validation has been moved to its own package. See http://www.newtonsoft.com/jsonschema for more details.")]
	public delegate void ValidationEventHandler(object sender, ValidationEventArgs e);
}
