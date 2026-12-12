using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace AutoComboBox.MyControls.CustomTableControls
{
	// Token: 0x02000066 RID: 102
	public partial class FileNameEditor : ColumnTypeEditorPanel
	{
		// Token: 0x060003AC RID: 940 RVA: 0x0001D6CE File Offset: 0x0001C6CE
		public FileNameEditor(FileNameDef target)
			: this()
		{
			this.__target = target;
		}

		// Token: 0x060003AD RID: 941 RVA: 0x0001D6E0 File Offset: 0x0001C6E0
		private FileNameEditor()
		{
			this.InitializeComponent();
		}

		// Token: 0x060003AE RID: 942 RVA: 0x0001D6F9 File Offset: 0x0001C6F9
		public override void save()
		{
			this.__target.Value = this.textBox1.Text;
		}

		// Token: 0x060003AF RID: 943 RVA: 0x0001D713 File Offset: 0x0001C713
		private void FileNameEditor_Load(object sender, EventArgs e)
		{
			this.textBox1.Text = this.__target.Value;
		}

		// Token: 0x0400037A RID: 890
		private FileNameDef __target;
	}
}
