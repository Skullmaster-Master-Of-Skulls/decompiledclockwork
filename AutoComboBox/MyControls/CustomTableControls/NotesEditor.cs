using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace AutoComboBox.MyControls.CustomTableControls
{
	// Token: 0x02000025 RID: 37
	public partial class NotesEditor : ColumnTypeEditorPanel
	{
		// Token: 0x0600010F RID: 271 RVA: 0x0000BDF0 File Offset: 0x0000ADF0
		public NotesEditor(NotesDef target)
			: this()
		{
			this.__target = target;
		}

		// Token: 0x06000110 RID: 272 RVA: 0x0000BE02 File Offset: 0x0000AE02
		private NotesEditor()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000111 RID: 273 RVA: 0x0000BE1B File Offset: 0x0000AE1B
		public override void save()
		{
			this.__target.Value = this.textBox1.Text;
		}

		// Token: 0x06000112 RID: 274 RVA: 0x0000BE35 File Offset: 0x0000AE35
		private void NotesEditor_Load(object sender, EventArgs e)
		{
			this.textBox1.Text = this.__target.Value;
		}

		// Token: 0x04000159 RID: 345
		private NotesDef __target;
	}
}
