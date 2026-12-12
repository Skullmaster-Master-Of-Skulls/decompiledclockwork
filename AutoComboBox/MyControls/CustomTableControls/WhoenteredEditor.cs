using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DevComponents.DotNetBar.Controls;

namespace AutoComboBox.MyControls.CustomTableControls
{
	// Token: 0x0200009B RID: 155
	public partial class WhoenteredEditor : ColumnTypeEditorPanel
	{
		// Token: 0x06000601 RID: 1537 RVA: 0x000312A5 File Offset: 0x000302A5
		public WhoenteredEditor(WhoenteredDef target)
			: this()
		{
			this.__target = target;
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x000312B7 File Offset: 0x000302B7
		private WhoenteredEditor()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x000312D0 File Offset: 0x000302D0
		public override void save()
		{
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x000312D3 File Offset: 0x000302D3
		private void WhoenteredEditor_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x040004D3 RID: 1235
		private WhoenteredDef __target;
	}
}
