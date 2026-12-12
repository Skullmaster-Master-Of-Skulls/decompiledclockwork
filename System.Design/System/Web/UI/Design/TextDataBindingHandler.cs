using System;
using System.ComponentModel.Design;
using System.Design;
using System.Reflection;
using System.Security.Permissions;

namespace System.Web.UI.Design
{
	/// <summary>Provides a data-binding handler for a data-bound control at design time.</summary>
	// Token: 0x02000075 RID: 117
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class TextDataBindingHandler : DataBindingHandler
	{
		/// <summary>Data-binds the specified control.</summary>
		/// <param name="designerHost">An object implementing <see cref="T:System.ComponentModel.Design.IDesignerHost" /> for the document that contains the control.</param>
		/// <param name="control">The <see cref="T:System.Web.UI.Control" /> to data-bind.</param>
		// Token: 0x060003B2 RID: 946 RVA: 0x0001225C File Offset: 0x0001045C
		public override void DataBindControl(IDesignerHost designerHost, Control control)
		{
			DataBinding dataBinding = ((IDataBindingsAccessor)control).DataBindings["Text"];
			if (dataBinding != null)
			{
				PropertyInfo property = control.GetType().GetProperty("Text");
				if (property != null && property.PropertyType == typeof(string))
				{
					DesignTimeDataBinding designTimeDataBinding = new DesignTimeDataBinding(dataBinding);
					string text = string.Empty;
					if (!designTimeDataBinding.IsCustom)
					{
						try
						{
							text = DataBinder.Eval(((IDataItemContainer)control.NamingContainer).DataItem, designTimeDataBinding.Field, designTimeDataBinding.Format);
						}
						catch
						{
						}
					}
					if (text == null || text.Length == 0)
					{
						text = SR.GetString("Sample_Databound_Text");
					}
					property.SetValue(control, text, null);
				}
			}
		}
	}
}
