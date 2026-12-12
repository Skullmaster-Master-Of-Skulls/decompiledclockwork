using System;
using System.ComponentModel;
using System.Security.Permissions;

namespace System.Web.UI.Design
{
	/// <summary>Provides a type converter for a property representing a Boolean field in a data source schema.</summary>
	// Token: 0x0200002A RID: 42
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class DataSourceBooleanViewSchemaConverter : DataSourceViewSchemaConverter
	{
		/// <summary>Returns a list of available Boolean values that can be assigned to the associated field.</summary>
		/// <param name="context">A <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that provides a format context.</param>
		/// <returns>A collection of Boolean values.</returns>
		// Token: 0x06000151 RID: 337 RVA: 0x0000C344 File Offset: 0x0000A544
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			return this.GetStandardValues(context, typeof(bool));
		}
	}
}
