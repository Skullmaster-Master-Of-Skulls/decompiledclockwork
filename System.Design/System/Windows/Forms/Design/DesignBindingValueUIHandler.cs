using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002D0 RID: 720
	internal class DesignBindingValueUIHandler : IDisposable
	{
		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x06001C8C RID: 7308 RVA: 0x000AC344 File Offset: 0x000AA544
		internal Bitmap DataBitmap
		{
			get
			{
				if (this.dataBitmap == null)
				{
					this.dataBitmap = new Bitmap(BitmapSelector.GetResourceStream(typeof(DesignBindingValueUIHandler), "BoundProperty.bmp"));
					this.dataBitmap.MakeTransparent();
				}
				return this.dataBitmap;
			}
		}

		// Token: 0x06001C8D RID: 7309 RVA: 0x000AC380 File Offset: 0x000AA580
		internal void OnGetUIValueItem(ITypeDescriptorContext context, PropertyDescriptor propDesc, ArrayList valueUIItemList)
		{
			if (context.Instance is Control)
			{
				Control control = (Control)context.Instance;
				foreach (object obj in control.DataBindings)
				{
					Binding binding = (Binding)obj;
					if ((binding.DataSource is IListSource || binding.DataSource is IList || binding.DataSource is Array) && binding.PropertyName.Equals(propDesc.Name))
					{
						valueUIItemList.Add(new DesignBindingValueUIHandler.LocalUIItem(this, binding));
					}
				}
			}
		}

		// Token: 0x06001C8E RID: 7310 RVA: 0x000AC438 File Offset: 0x000AA638
		private void OnPropertyValueUIItemInvoke(ITypeDescriptorContext context, PropertyDescriptor descriptor, PropertyValueUIItem invokedItem)
		{
			DesignBindingValueUIHandler.LocalUIItem localUIItem = (DesignBindingValueUIHandler.LocalUIItem)invokedItem;
			IServiceProvider serviceProvider = null;
			Control control = localUIItem.Binding.Control;
			if (control.Site != null)
			{
				serviceProvider = (IServiceProvider)control.Site.GetService(typeof(IServiceProvider));
			}
			if (serviceProvider != null)
			{
				AdvancedBindingPropertyDescriptor.advancedBindingEditor.EditValue(context, serviceProvider, control.DataBindings);
			}
		}

		// Token: 0x06001C8F RID: 7311 RVA: 0x000AC493 File Offset: 0x000AA693
		public void Dispose()
		{
			if (this.dataBitmap != null)
			{
				this.dataBitmap.Dispose();
			}
		}

		// Token: 0x040016F2 RID: 5874
		private Bitmap dataBitmap;

		// Token: 0x02000567 RID: 1383
		private class LocalUIItem : PropertyValueUIItem
		{
			// Token: 0x060031AE RID: 12718 RVA: 0x0010DFD1 File Offset: 0x0010C1D1
			internal LocalUIItem(DesignBindingValueUIHandler handler, Binding binding)
				: base(handler.DataBitmap, new PropertyValueUIItemInvokeHandler(handler.OnPropertyValueUIItemInvoke), DesignBindingValueUIHandler.LocalUIItem.GetToolTip(binding))
			{
				this.binding = binding;
			}

			// Token: 0x170009A7 RID: 2471
			// (get) Token: 0x060031AF RID: 12719 RVA: 0x0010DFF8 File Offset: 0x0010C1F8
			internal Binding Binding
			{
				get
				{
					return this.binding;
				}
			}

			// Token: 0x060031B0 RID: 12720 RVA: 0x0010E000 File Offset: 0x0010C200
			private static string GetToolTip(Binding binding)
			{
				string text = "";
				if (binding.DataSource is IComponent)
				{
					IComponent component = (IComponent)binding.DataSource;
					if (component.Site != null)
					{
						text = component.Site.Name;
					}
				}
				if (text.Length == 0)
				{
					text = "(List)";
				}
				return text + " - " + binding.BindingMemberInfo.BindingMember;
			}

			// Token: 0x04002136 RID: 8502
			private Binding binding;
		}
	}
}
