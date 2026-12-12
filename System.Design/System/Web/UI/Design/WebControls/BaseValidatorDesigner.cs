using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Security.Permissions;
using System.Web.UI.WebControls;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Provides design-time support in a visual designer for Web server controls that are derived from the <see cref="T:System.Web.UI.WebControls.BaseValidator" /> class.</summary>
	// Token: 0x020000A0 RID: 160
	[SupportsPreviewControl(true)]
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class BaseValidatorDesigner : PreviewControlDesigner
	{
		/// <summary>Returns a copy of the associated control to render on the design surface.</summary>
		/// <returns>A Web server control.</returns>
		// Token: 0x060004ED RID: 1261 RVA: 0x00016C20 File Offset: 0x00014E20
		protected override Control CreateViewControl()
		{
			BaseValidator baseValidator = (BaseValidator)base.CreateViewControl();
			baseValidator.ForeColor = ((BaseValidator)base.Component).ForeColor;
			return baseValidator;
		}

		/// <summary>Gets the markup that is used to render the associated control at design time.</summary>
		/// <returns>A string containing the markup used to render the <see cref="T:System.Web.UI.WebControls.BaseValidator" /> at design time.</returns>
		// Token: 0x060004EE RID: 1262 RVA: 0x00016C50 File Offset: 0x00014E50
		public override string GetDesignTimeHtml()
		{
			BaseValidator baseValidator = (BaseValidator)base.ViewControl;
			baseValidator.IsValid = false;
			string errorMessage = baseValidator.ErrorMessage;
			ValidatorDisplay display = baseValidator.Display;
			bool flag = display == ValidatorDisplay.None || (errorMessage.Trim().Length == 0 && baseValidator.Text.Trim().Length == 0);
			if (flag)
			{
				baseValidator.ErrorMessage = "[" + baseValidator.ID + "]";
				baseValidator.Display = ValidatorDisplay.Static;
			}
			string designTimeHtml = base.GetDesignTimeHtml();
			if (flag)
			{
				baseValidator.ErrorMessage = errorMessage;
				baseValidator.Display = display;
			}
			return designTimeHtml;
		}

		/// <summary>Used by the designer to remove or add properties in the properties grid, or to shadow properties of the associated control.</summary>
		/// <param name="properties">A collection that implements the <see cref="T:System.Collections.IDictionary" /> of the added and shadowed properties.</param>
		// Token: 0x060004EF RID: 1263 RVA: 0x00016CE8 File Offset: 0x00014EE8
		protected override void PreFilterProperties(IDictionary properties)
		{
			base.PreFilterProperties(properties);
			if (((BaseValidator)base.Component).RenderingCompatibility < new Version(4, 0))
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
