using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// This enum specifies the web service data type of the <see cref="T:Telerik.Web.UI.RadClientDataSource" />.
	/// </summary>
	// Token: 0x02000103 RID: 259
	public enum ClientDataSourceServiceType
	{
		/// <summary>
		/// ClientDataSourceServiceType is set to "Default".
		///             </summary>
		///             <value>  Default = 1</value>
		// Token: 0x0400029E RID: 670
		Default = 1,
		/// <summary>
		/// ClientDataSourceServiceType is set to "OData".
		///             </summary>
		///             <value>  OData = 2</value>
		// Token: 0x0400029F RID: 671
		OData,
		/// <summary>
		/// ClientDataSourceServiceType is set to "XML".
		///             </summary>
		///             <value>  XML = 3</value>
		// Token: 0x040002A0 RID: 672
		XML,
		/// <summary>
		/// ClientDataSourceServiceType is set to "GeoJSON".
		///             </summary>
		///             <value>  GeoJSON = 4</value>
		// Token: 0x040002A1 RID: 673
		GeoJSON
	}
}
