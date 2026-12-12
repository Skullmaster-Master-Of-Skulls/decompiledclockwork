using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Security.Permissions;
using System.Web.UI.WebControls;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Provides design-time support in a visual designer for the <see cref="T:System.Web.UI.WebControls.ValidationSummary" /> control.</summary>
	// Token: 0x02000130 RID: 304
	[SupportsPreviewControl(true)]
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class ValidationSummaryDesigner : PreviewControlDesigner
	{
		/// <summary>Returns a copy of the associated control for viewing or rendering on the design surface.</summary>
		/// <returns>A Web server control.</returns>
		// Token: 0x06000B06 RID: 2822 RVA: 0x00047728 File Offset: 0x00045928
		protected override Control CreateViewControl()
		{
			ValidationSummary validationSummary = (ValidationSummary)base.CreateViewControl();
			validationSummary.ForeColor = ((ValidationSummary)base.Component).ForeColor;
			return validationSummary;
		}

		/// <summary>Used by the designer to remove properties from or add properties to the display in the properties grid or to shadow properties of the associated control.</summary>
		/// <param name="properties">A collection that implements a dictionary of the added and shadowed properties.</param>
		// Token: 0x06000B07 RID: 2823 RVA: 0x00047758 File Offset: 0x00045958
		protected override void PreFilterProperties(IDictionary properties)
		{
			base.PreFilterProperties(properties);
			if (((ValidationSummary)base.Component).RenderingCompatibility < new Version(4, 0))
			{
				return;
			}
			PropertyDescriptor propertyDescriptor = (PropertyDescriptor)properties["ForeColor"];
			properties["ForeColor"] = TypeDescriptor.CreateProperty(propertyDescriptor.ComponentType, propertyDescriptor, new Attribute[]
			{
				new DefaultValueAttribute(typeof(Color), "")
			});
		}
	}
}
