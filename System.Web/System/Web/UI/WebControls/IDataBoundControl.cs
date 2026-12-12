using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Defines properties that are shared by data-bound controls.</summary>
	// Token: 0x0200043C RID: 1084
	public interface IDataBoundControl
	{
		/// <summary>Gets or sets the ID of the data source control from which the data-bound control retrieves a list of data items.</summary>
		/// <returns>The ID of the data source control that contains the list of data items that the data-bound control retrieves.</returns>
		// Token: 0x17000F36 RID: 3894
		// (get) Token: 0x0600347C RID: 13436
		// (set) Token: 0x0600347D RID: 13437
		string DataSourceID { get; set; }

		/// <summary>Gets the data source object from which the data-bound control retrieves a list of data items.</summary>
		/// <returns>The data source object that contains the list of data items that the data-bound control retrieves. </returns>
		// Token: 0x17000F37 RID: 3895
		// (get) Token: 0x0600347E RID: 13438
		IDataSource DataSourceObject { get; }

		/// <summary>Gets or sets the object from which the data-bound control retrieves a list of data items.</summary>
		/// <returns>The object that contains the list of data that the data-bound control retrieves.</returns>
		// Token: 0x17000F38 RID: 3896
		// (get) Token: 0x0600347F RID: 13439
		// (set) Token: 0x06003480 RID: 13440
		object DataSource { get; set; }

		/// <summary>Gets or sets an array that contains the names of the primary-key fields of the items that are displayed in a data-bound control.</summary>
		/// <returns>An array that contains the names of the primary-key fields of the items that are displayed in a data-bound control.</returns>
		// Token: 0x17000F39 RID: 3897
		// (get) Token: 0x06003481 RID: 13441
		// (set) Token: 0x06003482 RID: 13442
		string[] DataKeyNames { get; set; }

		/// <summary>Gets or sets the name of the list of data that the data-bound control binds to when the data source contains more than one list of data items.</summary>
		/// <returns>The name of the list of data that the data-bound control binds to.</returns>
		// Token: 0x17000F3A RID: 3898
		// (get) Token: 0x06003483 RID: 13443
		// (set) Token: 0x06003484 RID: 13444
		string DataMember { get; set; }
	}
}
