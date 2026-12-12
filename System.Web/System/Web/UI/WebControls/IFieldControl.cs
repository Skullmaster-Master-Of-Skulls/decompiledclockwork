using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a contract that exposes properties that automatically generate fields that are based on data in a data-bound control.</summary>
	// Token: 0x0200043F RID: 1087
	public interface IFieldControl
	{
		/// <summary>Gets or sets the <see cref="T:System.Web.UI.IAutoFieldGenerator" /> interface, which is the interface that generates fields in a data-bound control.</summary>
		/// <returns>The interface that generates fields in data-bound controls.</returns>
		// Token: 0x17000F42 RID: 3906
		// (get) Token: 0x0600348F RID: 13455
		// (set) Token: 0x06003490 RID: 13456
		IAutoFieldGenerator FieldsGenerator { get; set; }
	}
}
