using System;
using System.ComponentModel.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002DA RID: 730
	internal class DesignerVerbToolStripMenuItem : ToolStripMenuItem
	{
		// Token: 0x06001D1A RID: 7450 RVA: 0x000AFA23 File Offset: 0x000ADC23
		public DesignerVerbToolStripMenuItem(DesignerVerb verb)
		{
			this.verb = verb;
			this.Text = verb.Text;
			this.RefreshItem();
		}

		// Token: 0x06001D1B RID: 7451 RVA: 0x000AFA44 File Offset: 0x000ADC44
		public void RefreshItem()
		{
			if (this.verb != null)
			{
				base.Visible = this.verb.Visible;
				this.Enabled = this.verb.Enabled;
				base.Checked = this.verb.Checked;
			}
		}

		// Token: 0x06001D1C RID: 7452 RVA: 0x000AFA81 File Offset: 0x000ADC81
		protected override void OnClick(EventArgs e)
		{
			if (this.verb != null)
			{
				this.verb.Invoke();
			}
		}

		// Token: 0x0400174C RID: 5964
		private DesignerVerb verb;
	}
}
