using System;

namespace System.Web.UI
{
	/// <summary>Allows a type converter to access schema information stored on an object.</summary>
	// Token: 0x020002A1 RID: 673
	public interface IDataSourceViewSchemaAccessor
	{
		/// <summary>When implemented, gets or sets the schema associated with the object.</summary>
		/// <returns>An <see cref="T:System.Object" /> that represents the schema.</returns>
		// Token: 0x170008BC RID: 2236
		// (get) Token: 0x06001F83 RID: 8067
		// (set) Token: 0x06001F84 RID: 8068
		object DataSourceViewSchema { get; set; }
	}
}
