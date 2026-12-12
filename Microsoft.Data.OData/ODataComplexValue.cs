using System;
using System.Collections.Generic;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// OData representation of a complex value.
	/// </summary>
	// Token: 0x020002AB RID: 683
	public sealed class ODataComplexValue : ODataValue
	{
		/// <summary>Gets or sets the properties and values of the complex value.</summary>
		/// <returns>The properties and values of the complex value.</returns>
		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x0600170B RID: 5899 RVA: 0x00053BDA File Offset: 0x00051DDA
		// (set) Token: 0x0600170C RID: 5900 RVA: 0x00053BE2 File Offset: 0x00051DE2
		public IEnumerable<ODataProperty> Properties { get; set; }

		/// <summary>Gets or sets the type of the complex value.</summary>
		/// <returns>The type of the complex value.</returns>
		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x0600170D RID: 5901 RVA: 0x00053BEB File Offset: 0x00051DEB
		// (set) Token: 0x0600170E RID: 5902 RVA: 0x00053BF3 File Offset: 0x00051DF3
		public string TypeName { get; set; }
	}
}
