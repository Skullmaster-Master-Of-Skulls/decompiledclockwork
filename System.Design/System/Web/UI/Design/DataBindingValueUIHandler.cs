using System;
using System.Collections;
using System.ComponentModel;
using System.Design;
using System.Drawing;
using System.Drawing.Design;
using System.Security.Permissions;

namespace System.Web.UI.Design
{
	/// <summary>Provides a UI handler for data binding values.</summary>
	// Token: 0x02000023 RID: 35
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class DataBindingValueUIHandler
	{
		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000126 RID: 294 RVA: 0x0000BBFD File Offset: 0x00009DFD
		private Bitmap DataBindingBitmap
		{
			get
			{
				if (this.dataBindingBitmap == null)
				{
					this.dataBindingBitmap = BitmapSelector.CreateBitmap(typeof(DataBindingValueUIHandler), "DataBindingGlyph.bmp");
					this.dataBindingBitmap.MakeTransparent();
				}
				return this.dataBindingBitmap;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000127 RID: 295 RVA: 0x0000BC32 File Offset: 0x00009E32
		private string DataBindingToolTip
		{
			get
			{
				if (this.dataBindingToolTip == null)
				{
					this.dataBindingToolTip = SR.GetString("DataBindingGlyph_ToolTip");
				}
				return this.dataBindingToolTip;
			}
		}

		/// <summary>Adds a data binding for the specified property and the specified value item list, if the current control has data bindings and the current object does not already have a binding.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> object that can provide additional context information.</param>
		/// <param name="propDesc">A <see cref="T:System.ComponentModel.PropertyDescriptor" /> that represents the property to add a data binding for.</param>
		/// <param name="valueUIItemList">An <see cref="T:System.Collections.ArrayList" /> of items that have data bindings.</param>
		// Token: 0x06000128 RID: 296 RVA: 0x0000BC54 File Offset: 0x00009E54
		public void OnGetUIValueItem(ITypeDescriptorContext context, PropertyDescriptor propDesc, ArrayList valueUIItemList)
		{
			Control control = context.Instance as Control;
			if (control != null)
			{
				IDataBindingsAccessor dataBindingsAccessor = control;
				if (dataBindingsAccessor.HasDataBindings)
				{
					DataBinding dataBinding = dataBindingsAccessor.DataBindings[propDesc.Name];
					if (dataBinding != null)
					{
						valueUIItemList.Add(new DataBindingValueUIHandler.DataBindingUIItem(this));
					}
				}
			}
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00003937 File Offset: 0x00001B37
		private void OnValueUIItemInvoke(ITypeDescriptorContext context, PropertyDescriptor propDesc, PropertyValueUIItem invokedItem)
		{
		}

		// Token: 0x0400010E RID: 270
		private Bitmap dataBindingBitmap;

		// Token: 0x0400010F RID: 271
		private string dataBindingToolTip;

		// Token: 0x020003AD RID: 941
		private class DataBindingUIItem : PropertyValueUIItem
		{
			// Token: 0x060025F2 RID: 9714 RVA: 0x000EC3B3 File Offset: 0x000EA5B3
			public DataBindingUIItem(DataBindingValueUIHandler handler)
				: base(handler.DataBindingBitmap, new PropertyValueUIItemInvokeHandler(handler.OnValueUIItemInvoke), handler.DataBindingToolTip)
			{
			}
		}
	}
}
