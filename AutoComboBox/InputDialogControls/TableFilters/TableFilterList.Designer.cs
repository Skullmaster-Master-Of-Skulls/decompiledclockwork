namespace AutoComboBox.InputDialogControls.TableFilters
{
	// Token: 0x02000072 RID: 114
	public partial class TableFilterList : global::System.Windows.Forms.UserControl
	{
		// Token: 0x0600045D RID: 1117 RVA: 0x00023DF8 File Offset: 0x00022DF8
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				if (this.items.Count > 0)
				{
					foreach (object obj in this.items)
					{
						global::AutoComboBox.InputDialogControls.TableFilters.TableFilterControl tableFilterControl = (global::AutoComboBox.InputDialogControls.TableFilters.TableFilterControl)obj;
						base.Controls.Remove(tableFilterControl);
						tableFilterControl.RemoveItem -= new global::System.EventHandler(this.tfc_RemoveItem);
						tableFilterControl.AddItem -= new global::System.EventHandler(this.tfc_AddItem);
						tableFilterControl.Dispose();
					}
					this.items.Clear();
				}
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x00023EE4 File Offset: 0x00022EE4
		private void InitializeComponent()
		{
			base.SuspendLayout();
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Name = "TableFilterList";
			base.Size = new global::System.Drawing.Size(614, 358);
			base.Load += new global::System.EventHandler(this.TableFilterList_Load);
			base.ResumeLayout(false);
		}

		// Token: 0x040003E0 RID: 992
		private global::AutoComboBox.InputDialogControls.TableFilters.TableFilterControlCollection items;

		// Token: 0x040003E1 RID: 993
		private global::System.ComponentModel.IContainer components = null;
	}
}
