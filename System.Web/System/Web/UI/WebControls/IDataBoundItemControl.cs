using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Exposes the properties that are used to display a single item in a data-bound control.</summary>
	// Token: 0x0200043D RID: 1085
	public interface IDataBoundItemControl : IDataBoundControl
	{
		/// <summary>Gets the object that represents the data-key value of the row in a data-bound control.</summary>
		/// <returns>The object that represents the data-key value of the row in the data-bound control.</returns>
		// Token: 0x17000F3B RID: 3899
		// (get) Token: 0x06003485 RID: 13445
		DataKey DataKey { get; }

		/// <summary>Gets the current mode of a data-bound control.</summary>
		/// <returns>The current mode of the data-bound control.</returns>
		// Token: 0x17000F3C RID: 3900
		// (get) Token: 0x06003486 RID: 13446
		DataBoundControlMode Mode { get; }
	}
}
