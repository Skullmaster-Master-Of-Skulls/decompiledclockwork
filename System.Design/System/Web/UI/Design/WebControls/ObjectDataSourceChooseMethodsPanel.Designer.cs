namespace System.Web.UI.Design.WebControls
{
	// Token: 0x020000EC RID: 236
	internal sealed partial class ObjectDataSourceChooseMethodsPanel : global::System.Web.UI.Design.Util.WizardPanel
	{
		// Token: 0x06000818 RID: 2072 RVA: 0x0002CC80 File Offset: 0x0002AE80
		private void InitializeComponent()
		{
			this._methodsTabControl = new global::System.Windows.Forms.TabControl();
			this._selectTabPage = new global::System.Windows.Forms.TabPage();
			this._selectObjectDataSourceMethodEditor = new global::System.Web.UI.Design.WebControls.ObjectDataSourceMethodEditor();
			this._updateTabPage = new global::System.Windows.Forms.TabPage();
			this._updateObjectDataSourceMethodEditor = new global::System.Web.UI.Design.WebControls.ObjectDataSourceMethodEditor();
			this._insertTabPage = new global::System.Windows.Forms.TabPage();
			this._insertObjectDataSourceMethodEditor = new global::System.Web.UI.Design.WebControls.ObjectDataSourceMethodEditor();
			this._deleteTabPage = new global::System.Windows.Forms.TabPage();
			this._deleteObjectDataSourceMethodEditor = new global::System.Web.UI.Design.WebControls.ObjectDataSourceMethodEditor();
			this._methodsTabControl.SuspendLayout();
			this._selectTabPage.SuspendLayout();
			this._updateTabPage.SuspendLayout();
			this._insertTabPage.SuspendLayout();
			this._deleteTabPage.SuspendLayout();
			base.SuspendLayout();
			this._methodsTabControl.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._methodsTabControl.Controls.Add(this._selectTabPage);
			this._methodsTabControl.Controls.Add(this._updateTabPage);
			this._methodsTabControl.Controls.Add(this._insertTabPage);
			this._methodsTabControl.Controls.Add(this._deleteTabPage);
			this._methodsTabControl.Location = new global::System.Drawing.Point(0, 0);
			this._methodsTabControl.Name = "_methodsTabControl";
			this._methodsTabControl.SelectedIndex = 0;
			this._methodsTabControl.ShowToolTips = true;
			this._methodsTabControl.Size = new global::System.Drawing.Size(544, 274);
			this._methodsTabControl.TabIndex = 0;
			this._selectTabPage.Controls.Add(this._selectObjectDataSourceMethodEditor);
			this._selectTabPage.Location = new global::System.Drawing.Point(4, 22);
			this._selectTabPage.Name = "_selectTabPage";
			this._selectTabPage.Size = new global::System.Drawing.Size(536, 248);
			this._selectTabPage.TabIndex = 10;
			this._selectTabPage.Text = "SELECT";
			this._selectObjectDataSourceMethodEditor.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this._selectObjectDataSourceMethodEditor.Location = new global::System.Drawing.Point(0, 0);
			this._selectObjectDataSourceMethodEditor.Name = "_selectObjectDataSourceMethodEditor";
			this._selectObjectDataSourceMethodEditor.TabIndex = 0;
			this._selectObjectDataSourceMethodEditor.MethodChanged += new global::System.EventHandler(this.OnSelectMethodChanged);
			this._updateTabPage.Controls.Add(this._updateObjectDataSourceMethodEditor);
			this._updateTabPage.Location = new global::System.Drawing.Point(4, 22);
			this._updateTabPage.Name = "_updateTabPage";
			this._updateTabPage.Size = new global::System.Drawing.Size(536, 248);
			this._updateTabPage.TabIndex = 20;
			this._updateTabPage.Text = "UPDATE";
			this._updateObjectDataSourceMethodEditor.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this._updateObjectDataSourceMethodEditor.Location = new global::System.Drawing.Point(0, 0);
			this._updateObjectDataSourceMethodEditor.Name = "_updateObjectDataSourceMethodEditor";
			this._updateObjectDataSourceMethodEditor.TabIndex = 0;
			this._insertTabPage.Controls.Add(this._insertObjectDataSourceMethodEditor);
			this._insertTabPage.Location = new global::System.Drawing.Point(4, 22);
			this._insertTabPage.Name = "_insertTabPage";
			this._insertTabPage.Size = new global::System.Drawing.Size(536, 248);
			this._insertTabPage.TabIndex = 30;
			this._insertTabPage.Text = "INSERT";
			this._insertObjectDataSourceMethodEditor.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this._insertObjectDataSourceMethodEditor.Location = new global::System.Drawing.Point(0, 0);
			this._insertObjectDataSourceMethodEditor.Name = "_insertObjectDataSourceMethodEditor";
			this._insertObjectDataSourceMethodEditor.TabIndex = 0;
			this._deleteTabPage.Controls.Add(this._deleteObjectDataSourceMethodEditor);
			this._deleteTabPage.Location = new global::System.Drawing.Point(4, 22);
			this._deleteTabPage.Name = "_deleteTabPage";
			this._deleteTabPage.Size = new global::System.Drawing.Size(536, 248);
			this._deleteTabPage.TabIndex = 40;
			this._deleteTabPage.Text = "DELETE";
			this._deleteObjectDataSourceMethodEditor.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this._deleteObjectDataSourceMethodEditor.Location = new global::System.Drawing.Point(0, 0);
			this._deleteObjectDataSourceMethodEditor.Name = "_deleteObjectDataSourceMethodEditor";
			this._deleteObjectDataSourceMethodEditor.TabIndex = 0;
			base.Controls.Add(this._methodsTabControl);
			base.Name = "ObjectDataSourceChooseMethodsPanel";
			base.Size = new global::System.Drawing.Size(544, 274);
			this._methodsTabControl.ResumeLayout(false);
			this._selectTabPage.ResumeLayout(false);
			this._updateTabPage.ResumeLayout(false);
			this._insertTabPage.ResumeLayout(false);
			this._deleteTabPage.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x040004C1 RID: 1217
		private global::System.Windows.Forms.TabControl _methodsTabControl;

		// Token: 0x040004C2 RID: 1218
		private global::System.Windows.Forms.TabPage _selectTabPage;

		// Token: 0x040004C3 RID: 1219
		private global::System.Windows.Forms.TabPage _updateTabPage;

		// Token: 0x040004C4 RID: 1220
		private global::System.Windows.Forms.TabPage _insertTabPage;

		// Token: 0x040004C5 RID: 1221
		private global::System.Windows.Forms.TabPage _deleteTabPage;

		// Token: 0x040004C6 RID: 1222
		private global::System.Web.UI.Design.WebControls.ObjectDataSourceMethodEditor _updateObjectDataSourceMethodEditor;

		// Token: 0x040004C7 RID: 1223
		private global::System.Web.UI.Design.WebControls.ObjectDataSourceMethodEditor _selectObjectDataSourceMethodEditor;

		// Token: 0x040004C8 RID: 1224
		private global::System.Web.UI.Design.WebControls.ObjectDataSourceMethodEditor _insertObjectDataSourceMethodEditor;

		// Token: 0x040004C9 RID: 1225
		private global::System.Web.UI.Design.WebControls.ObjectDataSourceMethodEditor _deleteObjectDataSourceMethodEditor;
	}
}
