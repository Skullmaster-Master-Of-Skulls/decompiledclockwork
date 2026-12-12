namespace AutoComboBox
{
	// Token: 0x0200009A RID: 154
	public partial class MyDateTimePicker : global::System.Windows.Forms.DateTimePicker, global::AutoComboBox.MyControls.MyDynamicControl
	{
		// Token: 0x060005E5 RID: 1509 RVA: 0x000308B0 File Offset: 0x0002F8B0
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.syncedCheckbox = null;
				if (this.components != null)
				{
					this.components.Dispose();
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x00030BEC File Offset: 0x0002FBEC
		private void InitializeComponent()
		{
			base.CustomFormat = "MMMM dd, yyyy";
			this.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.Format = global::System.Windows.Forms.DateTimePickerFormat.Custom;
			base.Enter += new global::System.EventHandler(this.MyDateTimePicker_Enter_1);
			base.KeyUp += new global::System.Windows.Forms.KeyEventHandler(this.MyDateTimePicker_KeyUp);
			base.Leave += new global::System.EventHandler(this.MyDateTimePicker_Leave_1);
			base.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.MyDateTimePicker_KeyPress);
		}

		// Token: 0x040004C7 RID: 1223
		private global::System.ComponentModel.Container components = null;

		// Token: 0x040004CF RID: 1231
		private global::AutoComboBox.MyCheckBox syncedCheckbox = null;
	}
}
