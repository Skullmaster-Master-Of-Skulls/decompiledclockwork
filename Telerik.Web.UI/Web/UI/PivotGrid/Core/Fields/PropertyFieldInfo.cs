using System;

namespace Telerik.Web.UI.PivotGrid.Core.Fields
{
	/// <summary>
	/// Represents an abstraction of a property info that can set and get values.
	/// </summary>
	// Token: 0x020006B4 RID: 1716
	public abstract class PropertyFieldInfo : PivotFieldInfo
	{
		/// <summary>
		/// Gets the value of the property.
		/// </summary>
		/// <param name="item">The item.</param>
		/// <returns></returns>
		// Token: 0x06003DD1 RID: 15825
		public abstract object GetValue(object item);

		/// <summary>
		/// Sets the value of the property.
		/// </summary>
		/// <param name="item">The item.</param>
		/// <param name="fieldValue">The field value.</param>
		// Token: 0x06003DD2 RID: 15826
		public abstract void SetValue(object item, object fieldValue);
	}
}
