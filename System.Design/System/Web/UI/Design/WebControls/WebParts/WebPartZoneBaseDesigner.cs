using System;
using System.Collections;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web.UI.WebControls.WebParts;

namespace System.Web.UI.Design.WebControls.WebParts
{
	/// <summary>Provides design-time support for <see cref="T:System.Web.UI.Design.WebControls.WebParts.WebPartZoneBaseDesigner" /> controls.</summary>
	// Token: 0x02000154 RID: 340
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class WebPartZoneBaseDesigner : WebZoneDesigner
	{
		/// <summary>Initializes an instance of the designer bound to the associated <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZoneBase" /> control.</summary>
		/// <param name="component">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZoneBase" /> control associated with this designer.</param>
		// Token: 0x06000BE3 RID: 3043 RVA: 0x0004B55E File Offset: 0x0004975E
		public override void Initialize(IComponent component)
		{
			ControlDesigner.VerifyInitializeArgument(component, typeof(WebPartZoneBase));
			base.Initialize(component);
		}

		/// <summary>Hides the <see cref="P:System.Web.UI.WebControls.WebParts.WebZone.VerbStyle" /> property at design time.</summary>
		/// <param name="properties">An <see cref="T:System.Collections.IDictionary" /> of the set of properties associated with the control.</param>
		// Token: 0x06000BE4 RID: 3044 RVA: 0x0004B578 File Offset: 0x00049778
		protected override void PreFilterProperties(IDictionary properties)
		{
			base.PreFilterProperties(properties);
			Attribute[] array = new Attribute[]
			{
				new BrowsableAttribute(false),
				new EditorBrowsableAttribute(EditorBrowsableState.Never),
				new ThemeableAttribute(false)
			};
			string text = "VerbStyle";
			PropertyDescriptor propertyDescriptor = (PropertyDescriptor)properties[text];
			if (propertyDescriptor != null)
			{
				properties[text] = TypeDescriptor.CreateProperty(propertyDescriptor.ComponentType, propertyDescriptor, array);
			}
		}
	}
}
