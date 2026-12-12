using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000347 RID: 839
	internal class TextBoxDesigner : TextBoxBaseDesigner
	{
		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x06002140 RID: 8512 RVA: 0x000CB3E4 File Offset: 0x000C95E4
		public override DesignerActionListCollection ActionLists
		{
			get
			{
				if (this._actionLists == null)
				{
					this._actionLists = new DesignerActionListCollection();
					this._actionLists.Add(new TextBoxActionList(this));
				}
				return this._actionLists;
			}
		}

		// Token: 0x06002141 RID: 8513 RVA: 0x000CB414 File Offset: 0x000C9614
		protected override void PreFilterProperties(IDictionary properties)
		{
			base.PreFilterProperties(properties);
			string[] array = new string[] { "PasswordChar" };
			Attribute[] array2 = new Attribute[0];
			for (int i = 0; i < array.Length; i++)
			{
				PropertyDescriptor propertyDescriptor = (PropertyDescriptor)properties[array[i]];
				if (propertyDescriptor != null)
				{
					properties[array[i]] = TypeDescriptor.CreateProperty(typeof(TextBoxDesigner), propertyDescriptor, array2);
				}
			}
		}

		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x06002142 RID: 8514 RVA: 0x000CB478 File Offset: 0x000C9678
		// (set) Token: 0x06002143 RID: 8515 RVA: 0x000CB4A8 File Offset: 0x000C96A8
		private char PasswordChar
		{
			get
			{
				TextBox textBox = this.Control as TextBox;
				if (textBox.UseSystemPasswordChar)
				{
					return this.passwordChar;
				}
				return textBox.PasswordChar;
			}
			set
			{
				TextBox textBox = this.Control as TextBox;
				this.passwordChar = value;
				textBox.PasswordChar = value;
			}
		}

		// Token: 0x0400192E RID: 6446
		private char passwordChar;

		// Token: 0x0400192F RID: 6447
		private DesignerActionListCollection _actionLists;
	}
}
