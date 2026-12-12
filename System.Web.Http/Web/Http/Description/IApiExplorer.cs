using System;
using System.Collections.ObjectModel;

namespace System.Web.Http.Description
{
	/// <summary> Defines the interface for getting a collection of <see cref="T:System.Web.Http.Description.ApiDescription" />. </summary>
	// Token: 0x020000BB RID: 187
	public interface IApiExplorer
	{
		/// <summary> Gets the API descriptions. </summary>
		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000438 RID: 1080
		Collection<ApiDescription> ApiDescriptions { get; }
	}
}
