using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000325 RID: 805
	internal class RichTextBoxDesigner : TextBoxBaseDesigner
	{
		// Token: 0x06001FD7 RID: 8151 RVA: 0x000C10C8 File Offset: 0x000BF2C8
		public override void InitializeNewComponent(IDictionary defaultValues)
		{
			base.InitializeNewComponent(defaultValues);
			Control control = this.Control;
			if (control != null && control.Handle != IntPtr.Zero)
			{
				NativeMethods.RevokeDragDrop(control.Handle);
			}
		}

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x06001FD8 RID: 8152 RVA: 0x000C1104 File Offset: 0x000BF304
		public override DesignerActionListCollection ActionLists
		{
			get
			{
				if (this._actionLists == null)
				{
					this._actionLists = new DesignerActionListCollection();
					this._actionLists.Add(new RichTextBoxActionList(this));
				}
				return this._actionLists;
			}
		}

		// Token: 0x06001FD9 RID: 8153 RVA: 0x000C1134 File Offset: 0x000BF334
		protected override void PreFilterProperties(IDictionary properties)
		{
			base.PreFilterProperties(properties);
			string[] array = new string[] { "Text" };
			Attribute[] array2 = new Attribute[0];
			for (int i = 0; i < array.Length; i++)
			{
				PropertyDescriptor propertyDescriptor = (PropertyDescriptor)properties[array[i]];
				if (propertyDescriptor != null)
				{
					properties[array[i]] = TypeDescriptor.CreateProperty(typeof(RichTextBoxDesigner), propertyDescriptor, array2);
				}
			}
		}

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x06001FDA RID: 8154 RVA: 0x000C1198 File Offset: 0x000BF398
		// (set) Token: 0x06001FDB RID: 8155 RVA: 0x000C11A8 File Offset: 0x000BF3A8
		private string Text
		{
			get
			{
				return this.Control.Text;
			}
			set
			{
				string text = this.Control.Text;
				if (value != null)
				{
					value = value.Replace("\r\n", "\n");
				}
				if (text != value)
				{
					this.Control.Text = value;
				}
			}
		}

		// Token: 0x04001897 RID: 6295
		private DesignerActionListCollection _actionLists;
	}
}
