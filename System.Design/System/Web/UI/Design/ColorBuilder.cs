using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Windows.Forms;

namespace System.Web.UI.Design
{
	/// <summary>Provides an HTML color string builder at design time that allows a user to select a color.</summary>
	// Token: 0x02000012 RID: 18
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public sealed class ColorBuilder
	{
		// Token: 0x06000034 RID: 52 RVA: 0x0000362F File Offset: 0x0000182F
		private ColorBuilder()
		{
		}

		/// <summary>Starts a color editor to build an HTML color property value.</summary>
		/// <param name="component">The <see cref="T:System.ComponentModel.IComponent" /> whose site is to be used to access design-time services.</param>
		/// <param name="owner">The <see cref="T:System.Web.UI.Control" /> used to parent the picker window.</param>
		/// <param name="initialColor">The initial color to be shown in the picker window, in a valid HTML color format.</param>
		/// <returns>The color value, represented as a string in an HTML color format, or <see langword="null" /> if the builder service could not be retrieved.</returns>
		// Token: 0x06000035 RID: 53 RVA: 0x00003638 File Offset: 0x00001838
		public static string BuildColor(IComponent component, Control owner, string initialColor)
		{
			string text = null;
			ISite site = component.Site;
			if (site == null)
			{
				return null;
			}
			if (site != null)
			{
				IWebFormsBuilderUIService webFormsBuilderUIService = (IWebFormsBuilderUIService)site.GetService(typeof(IWebFormsBuilderUIService));
				if (webFormsBuilderUIService != null)
				{
					text = webFormsBuilderUIService.BuildColor(owner, initialColor);
				}
			}
			return text;
		}
	}
}
