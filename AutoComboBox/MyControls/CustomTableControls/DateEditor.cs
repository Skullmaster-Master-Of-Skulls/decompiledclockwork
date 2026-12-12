using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace AutoComboBox.MyControls.CustomTableControls
{
	// Token: 0x0200003A RID: 58
	public partial class DateEditor : ColumnTypeEditorPanel
	{
		// Token: 0x060001F9 RID: 505 RVA: 0x0001211C File Offset: 0x0001111C
		public DateEditor(DateDef target)
			: this()
		{
			this.__target = target;
		}

		// Token: 0x060001FA RID: 506 RVA: 0x0001212E File Offset: 0x0001112E
		private DateEditor()
		{
			this.InitializeComponent();
		}

		// Token: 0x060001FB RID: 507 RVA: 0x00012147 File Offset: 0x00011147
		public override void save()
		{
			this.__target.Value = this.textBox1.Text;
		}

		// Token: 0x060001FC RID: 508 RVA: 0x00012161 File Offset: 0x00011161
		private void DateEditor_Load(object sender, EventArgs e)
		{
			this.textBox1.Text = this.__target.Value;
		}

		// Token: 0x040001D4 RID: 468
		private DateDef __target;
	}
}
