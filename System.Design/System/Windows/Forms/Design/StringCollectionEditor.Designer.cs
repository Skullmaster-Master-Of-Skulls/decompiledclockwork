using System;
using System.ComponentModel;
using System.ComponentModel.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x0200033A RID: 826
	internal class StringCollectionEditor : CollectionEditor
	{
		// Token: 0x06002081 RID: 8321 RVA: 0x00023ABB File Offset: 0x00021CBB
		public StringCollectionEditor(Type type)
			: base(type)
		{
		}

		// Token: 0x06002082 RID: 8322 RVA: 0x000C59A0 File Offset: 0x000C3BA0
		protected override CollectionEditor.CollectionForm CreateCollectionForm()
		{
			return new StringCollectionEditor.StringCollectionForm(this);
		}

		// Token: 0x170006E6 RID: 1766
		// (get) Token: 0x06002083 RID: 8323 RVA: 0x000C59A8 File Offset: 0x000C3BA8
		protected override string HelpTopic
		{
			get
			{
				return "net.ComponentModel.StringCollectionEditor";
			}
		}

		// Token: 0x0200058F RID: 1423
		private class StringCollectionForm : CollectionEditor.CollectionForm
		{
			// Token: 0x060032CF RID: 13007 RVA: 0x00113843 File Offset: 0x00111A43
			public StringCollectionForm(CollectionEditor editor)
				: base(editor)
			{
				this.editor = (StringCollectionEditor)editor;
				this.InitializeComponent();
				this.HookEvents();
			}

			// Token: 0x060032D0 RID: 13008 RVA: 0x00113864 File Offset: 0x00111A64
			private void Edit1_keyDown(object sender, KeyEventArgs e)
			{
				if (e.KeyCode == Keys.Escape)
				{
					this.cancelButton.PerformClick();
					e.Handled = true;
				}
			}

			// Token: 0x060032D1 RID: 13009 RVA: 0x00113882 File Offset: 0x00111A82
			private void StringCollectionEditor_HelpButtonClicked(object sender, CancelEventArgs e)
			{
				e.Cancel = true;
				this.editor.ShowHelp();
			}

			// Token: 0x060032D2 RID: 13010 RVA: 0x00113896 File Offset: 0x00111A96
			private void Form_HelpRequested(object sender, HelpEventArgs e)
			{
				this.editor.ShowHelp();
			}

			// Token: 0x060032D3 RID: 13011 RVA: 0x001138A4 File Offset: 0x00111AA4
			private void HookEvents()
			{
				this.textEntry.KeyDown += this.Edit1_keyDown;
				this.okButton.Click += this.OKButton_click;
				base.HelpButtonClicked += this.StringCollectionEditor_HelpButtonClicked;
			}

			// Token: 0x060032D4 RID: 13012 RVA: 0x001138F4 File Offset: 0x00111AF4
			private void InitializeComponent()
			{
				ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(StringCollectionEditor));
				this.instruction = new Label();
				this.textEntry = new TextBox();
				this.okButton = new Button();
				this.cancelButton = new Button();
				this.overarchingLayoutPanel = new TableLayoutPanel();
				this.overarchingLayoutPanel.SuspendLayout();
				base.SuspendLayout();
				componentResourceManager.ApplyResources(this.instruction, "instruction");
				this.overarchingLayoutPanel.SetColumnSpan(this.instruction, 2);
				this.instruction.Name = "instruction";
				componentResourceManager.ApplyResources(this.textEntry, "textEntry");
				this.overarchingLayoutPanel.SetColumnSpan(this.textEntry, 2);
				this.textEntry.AcceptsTab = true;
				this.textEntry.AcceptsReturn = true;
				this.textEntry.Name = "textEntry";
				componentResourceManager.ApplyResources(this.okButton, "okButton");
				this.okButton.DialogResult = DialogResult.OK;
				this.okButton.Name = "okButton";
				componentResourceManager.ApplyResources(this.cancelButton, "cancelButton");
				this.cancelButton.DialogResult = DialogResult.Cancel;
				this.cancelButton.Name = "cancelButton";
				componentResourceManager.ApplyResources(this.overarchingLayoutPanel, "overarchingLayoutPanel");
				this.overarchingLayoutPanel.Controls.Add(this.instruction, 0, 0);
				this.overarchingLayoutPanel.Controls.Add(this.textEntry, 0, 2);
				this.overarchingLayoutPanel.Controls.Add(this.okButton, 0, 3);
				this.overarchingLayoutPanel.Controls.Add(this.cancelButton, 1, 3);
				this.overarchingLayoutPanel.Name = "overarchingLayoutPanel";
				componentResourceManager.ApplyResources(this, "$this");
				base.AutoScaleMode = AutoScaleMode.Font;
				base.Controls.Add(this.overarchingLayoutPanel);
				base.HelpButton = true;
				base.MaximizeBox = false;
				base.MinimizeBox = false;
				base.Name = "StringCollectionEditor";
				base.ShowIcon = false;
				base.ShowInTaskbar = false;
				this.overarchingLayoutPanel.ResumeLayout(false);
				this.overarchingLayoutPanel.PerformLayout();
				base.HelpRequested += this.Form_HelpRequested;
				base.ResumeLayout(false);
				base.PerformLayout();
			}

			// Token: 0x060032D5 RID: 13013 RVA: 0x00113B3C File Offset: 0x00111D3C
			private void OKButton_click(object sender, EventArgs e)
			{
				char[] array = new char[] { '\n' };
				char[] array2 = new char[] { '\r' };
				string[] array3 = this.textEntry.Text.Split(array);
				object[] items = base.Items;
				int num = array3.Length;
				for (int i = 0; i < num; i++)
				{
					array3[i] = array3[i].Trim(array2);
				}
				bool flag = true;
				if (num == items.Length)
				{
					int num2 = 0;
					while (num2 < num && array3[num2].Equals((string)items[num2]))
					{
						num2++;
					}
					if (num2 == num)
					{
						flag = false;
					}
				}
				if (!flag)
				{
					base.DialogResult = DialogResult.Cancel;
					return;
				}
				if (array3.Length != 0 && array3[array3.Length - 1].Length == 0)
				{
					num--;
				}
				object[] array4 = new object[num];
				for (int j = 0; j < num; j++)
				{
					array4[j] = array3[j];
				}
				base.Items = array4;
			}

			// Token: 0x060032D6 RID: 13014 RVA: 0x00113C28 File Offset: 0x00111E28
			protected override void OnEditValueChanged()
			{
				object[] items = base.Items;
				string text = string.Empty;
				for (int i = 0; i < items.Length; i++)
				{
					if (items[i] is string)
					{
						text += (string)items[i];
						if (i != items.Length - 1)
						{
							text += "\r\n";
						}
					}
				}
				this.textEntry.Text = text;
			}

			// Token: 0x040021F1 RID: 8689
			private Label instruction;

			// Token: 0x040021F2 RID: 8690
			private TextBox textEntry;

			// Token: 0x040021F3 RID: 8691
			private Button okButton;

			// Token: 0x040021F4 RID: 8692
			private Button cancelButton;

			// Token: 0x040021F5 RID: 8693
			private TableLayoutPanel overarchingLayoutPanel;

			// Token: 0x040021F6 RID: 8694
			private StringCollectionEditor editor;
		}
	}
}
