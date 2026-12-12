using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Converts a value that represents the location (target) in which to display the content resulting from a Web navigation to a string. This class also converts a string to a target value.
	/// </summary>
	// Token: 0x02000449 RID: 1097
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	internal class MarkerShapeStringConverter : StringConverter
	{
		/// <summary>
		/// Returns a collection of standard values from the default context for the data type this type converter is designed for.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.ComponentModel.TypeConverter.StandardValuesCollection" /> containing a standard set of valid values, or null if the data type does not support a standard set of values.
		/// </returns>
		/// <param name="context">
		/// System.ComponentModel.ITypeDescriptorContext" /&gt; that provides a format context.
		/// </param>
		// Token: 0x0600278F RID: 10127 RVA: 0x00080586 File Offset: 0x0007E786
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			if (this.values == null)
			{
				this.values = new TypeConverter.StandardValuesCollection(MarkerShapeStringConverter.shapes);
			}
			return this.values;
		}

		/// <summary>
		/// Returns a value that indicates whether the collection of standard values returned from the GetStandardValues method is an exclusive list.
		/// </summary>
		/// <param name="context">
		/// System.ComponentModel.ITypeDescriptorContext" /&gt; that provides a format context.
		/// </param>
		// Token: 0x06002790 RID: 10128 RVA: 0x000805A6 File Offset: 0x0007E7A6
		public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
		{
			return false;
		}

		/// <summary>
		/// Returns a value that indicates whether this object supports a standard set of values that can be picked from a list, using the specified context.
		/// </summary>
		/// <param name="context">
		/// An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that provides a format context.
		/// </param>
		// Token: 0x06002791 RID: 10129 RVA: 0x000805A9 File Offset: 0x0007E7A9
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x04000A15 RID: 2581
		private static string[] shapes = new string[] { "pin", "pinTarget" };

		// Token: 0x04000A16 RID: 2582
		private TypeConverter.StandardValuesCollection values;
	}
}
