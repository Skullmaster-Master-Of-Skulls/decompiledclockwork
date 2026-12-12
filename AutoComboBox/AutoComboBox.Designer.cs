namespace AutoComboBox
{
	// Token: 0x0200006B RID: 107
	public partial class AutoComboBox : global::System.Windows.Forms.ComboBox, global::AutoComboBox.MyControls.MyDynamicControl
	{
		// Token: 0x060003FE RID: 1022 RVA: 0x0002154C File Offset: 0x0002054C
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.syncedCheckbox = null;
				this.MaskedTextBox = null;
				if (this.components != null)
				{
					this.components.Dispose();
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x00021598 File Offset: 0x00020598
		private void InitializeComponent()
		{
			base.AccessibleRole = global::System.Windows.Forms.AccessibleRole.ComboBox;
			base.CausesValidation = false;
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.comboBox1_KeyDown);
			base.KeyUp += new global::System.Windows.Forms.KeyEventHandler(this.comboBox1_KeyUp);
			base.TextChanged += new global::System.EventHandler(this.AutoComboBox_TextChanged);
			base.DataSourceChanged += new global::System.EventHandler(this.UserControl1_DataSourceChanged);
			base.MouseUp += new global::System.Windows.Forms.MouseEventHandler(this.AutoComboBox_MouseUp);
			base.SelectionChangeCommitted += new global::System.EventHandler(this.UserControl1_SelectionChangeCommitted);
		}

		// Token: 0x040003BA RID: 954
		private global::System.ComponentModel.Container components = null;

		// Token: 0x040003C5 RID: 965
		private global::AutoComboBox.MyCheckBox syncedCheckbox = null;
	}
}
