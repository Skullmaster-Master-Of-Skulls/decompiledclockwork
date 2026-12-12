using System;
using System.Collections;
using System.ComponentModel.Design.Data;
using System.Design;
using System.Drawing;
using System.Web.UI.Design.Util;
using System.Web.UI.WebControls;
using System.Windows.Forms;

namespace System.Web.UI.Design.WebControls
{
	// Token: 0x02000110 RID: 272
	internal partial class SqlDataSourceDataConnectionChooserPanel : SqlDataSourceConnectionPanel
	{
		// Token: 0x060009C8 RID: 2504 RVA: 0x0003D2B0 File Offset: 0x0003B4B0
		public SqlDataSourceDataConnectionChooserPanel(SqlDataSourceDesigner sqlDataSourceDesigner, IDataEnvironment dataEnvironment)
			: base(sqlDataSourceDesigner)
		{
			this._sqlDataSourceDesigner = sqlDataSourceDesigner;
			this._sqlDataSource = (SqlDataSource)this._sqlDataSourceDesigner.Component;
			this._dataEnvironment = dataEnvironment;
			this.InitializeComponent();
			this.InitializeUI();
			DesignerDataConnection designerDataConnection = new DesignerDataConnection(SR.GetString("SqlDataSourceDataConnectionChooserPanel_CustomConnectionName"), this._sqlDataSource.ProviderName, this._sqlDataSource.ConnectionString);
			ExpressionBindingCollection expressions = ((IExpressionsAccessor)this._sqlDataSource).Expressions;
			ExpressionBinding expressionBinding = expressions["ConnectionString"];
			if (expressionBinding != null && string.Equals(expressionBinding.ExpressionPrefix, "ConnectionStrings", StringComparison.OrdinalIgnoreCase))
			{
				string text = expressionBinding.Expression;
				string text2 = "." + "ConnectionString".ToLowerInvariant();
				if (text.ToLowerInvariant().EndsWith(text2, StringComparison.Ordinal))
				{
					text = text.Substring(0, text.Length - text2.Length);
				}
				ICollection connections = this._dataEnvironment.Connections;
				if (connections != null)
				{
					foreach (object obj in connections)
					{
						DesignerDataConnection designerDataConnection2 = (DesignerDataConnection)obj;
						if (designerDataConnection2.IsConfigured && string.Equals(designerDataConnection2.Name, text, StringComparison.OrdinalIgnoreCase))
						{
							designerDataConnection = designerDataConnection2;
							break;
						}
					}
				}
			}
			this.SetConnectionSettings(designerDataConnection);
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x060009C9 RID: 2505 RVA: 0x0003D410 File Offset: 0x0003B610
		public override DesignerDataConnection DataConnection
		{
			get
			{
				return ((SqlDataSourceDataConnectionChooserPanel.DataConnectionItem)this._connectionsComboBox.SelectedItem).DesignerDataConnection;
			}
		}

		// Token: 0x060009CA RID: 2506 RVA: 0x0003D427 File Offset: 0x0003B627
		private void CheckShouldAllowNext()
		{
			if (base.ParentWizard != null)
			{
				base.ParentWizard.NextButton.Enabled = this._connectionsComboBox.SelectedItem != null;
			}
		}

		// Token: 0x060009CC RID: 2508 RVA: 0x0003D9BC File Offset: 0x0003BBBC
		private void InitializeUI()
		{
			this._newConnectionButton.Text = SR.GetString("SqlDataSourceDataConnectionChooserPanel_NewConnectionButton");
			this._chooseLabel.Text = SR.GetString("SqlDataSourceDataConnectionChooserPanel_ChooseLabel");
			this._connectionStringLabel.Text = SR.GetString("SqlDataSourceDataConnectionChooserPanel_ConnectionStringLabel");
			this._detailsButton.AccessibleName = SR.GetString("SqlDataSourceDataConnectionChooserPanel_DetailsButtonName");
			this._detailsButton.AccessibleDescription = SR.GetString("SqlDataSourceDataConnectionChooserPanel_DetailsButtonDesc");
			ICollection connections = this._dataEnvironment.Connections;
			foreach (object obj in connections)
			{
				DesignerDataConnection designerDataConnection = (DesignerDataConnection)obj;
				this._connectionsComboBox.Items.Add(new SqlDataSourceDataConnectionChooserPanel.DataConnectionItem(designerDataConnection));
			}
			this._connectionsComboBox.InvalidateDropDownWidth();
			base.Caption = SR.GetString("SqlDataSourceDataConnectionChooserPanel_PanelCaption");
			this.UpdateFonts();
		}

		// Token: 0x060009CD RID: 2509 RVA: 0x0003DAB8 File Offset: 0x0003BCB8
		protected internal override void OnComplete()
		{
			if (this._needsToPersistConnectionInfo)
			{
				SqlDataSourceSaveConfiguredConnectionPanel.PersistConnectionSettings(this._sqlDataSource, this._sqlDataSourceDesigner, this.DataConnection);
			}
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x0003DADC File Offset: 0x0003BCDC
		private void OnConnectionsComboBoxSelectedIndexChanged(object sender, EventArgs e)
		{
			this.CheckShouldAllowNext();
			SqlDataSourceDataConnectionChooserPanel.DataConnectionItem dataConnectionItem = this._connectionsComboBox.SelectedItem as SqlDataSourceDataConnectionChooserPanel.DataConnectionItem;
			if (dataConnectionItem == null)
			{
				return;
			}
			this._connectionStringTextBox.Text = dataConnectionItem.DesignerDataConnection.ConnectionString;
		}

		// Token: 0x060009CF RID: 2511 RVA: 0x0003DB1A File Offset: 0x0003BD1A
		private void OnDetailsButtonClick(object sender, EventArgs e)
		{
			this._connectionStringTextBox.Visible = !this._connectionStringTextBox.Visible;
		}

		// Token: 0x060009D0 RID: 2512 RVA: 0x0003DB35 File Offset: 0x0003BD35
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			this.UpdateFonts();
		}

		// Token: 0x060009D1 RID: 2513 RVA: 0x0003DB44 File Offset: 0x0003BD44
		private void OnNewConnectionButtonClick(object sender, EventArgs e)
		{
			DesignerDataConnection designerDataConnection = this._dataEnvironment.BuildConnection(this, null);
			if (designerDataConnection != null)
			{
				if (string.Equals(designerDataConnection.ProviderName, "Microsoft.SqlServerCe.Client.4.0", StringComparison.OrdinalIgnoreCase))
				{
					DesignerDataConnection designerDataConnection2 = new DesignerDataConnection(designerDataConnection.Name, "System.Data.SqlServerCe.4.0", designerDataConnection.ConnectionString, designerDataConnection.IsConfigured);
					designerDataConnection = designerDataConnection2;
				}
				if (!this.SelectConnection(designerDataConnection))
				{
					SqlDataSourceDataConnectionChooserPanel.DataConnectionItem dataConnectionItem = new SqlDataSourceDataConnectionChooserPanel.DataConnectionItem(designerDataConnection);
					this._connectionsComboBox.Items.Add(dataConnectionItem);
					this._connectionsComboBox.SelectedItem = dataConnectionItem;
					this._connectionsComboBox.InvalidateDropDownWidth();
				}
			}
		}

		// Token: 0x060009D2 RID: 2514 RVA: 0x0003DBD0 File Offset: 0x0003BDD0
		public override bool OnNext()
		{
			if (!base.CheckValidProvider())
			{
				return false;
			}
			DesignerDataConnection dataConnection = this.DataConnection;
			if (!dataConnection.IsConfigured)
			{
				this._needsToPersistConnectionInfo = false;
				SqlDataSourceSaveConfiguredConnectionPanel sqlDataSourceSaveConfiguredConnectionPanel = base.NextPanel as SqlDataSourceSaveConfiguredConnectionPanel;
				if (sqlDataSourceSaveConfiguredConnectionPanel == null)
				{
					sqlDataSourceSaveConfiguredConnectionPanel = ((SqlDataSourceWizardForm)base.ParentWizard).GetSaveConfiguredConnectionPanel();
					base.NextPanel = sqlDataSourceSaveConfiguredConnectionPanel;
				}
				if (!SqlDataSourceDesigner.ConnectionsEqual(dataConnection, sqlDataSourceSaveConfiguredConnectionPanel.CurrentConnection))
				{
					sqlDataSourceSaveConfiguredConnectionPanel.SetConnectionInfo(dataConnection);
				}
				return true;
			}
			this._needsToPersistConnectionInfo = true;
			return base.OnNext();
		}

		// Token: 0x060009D3 RID: 2515 RVA: 0x0003DC48 File Offset: 0x0003BE48
		protected override void OnVisibleChanged(EventArgs e)
		{
			base.OnVisibleChanged(e);
			if (base.Visible)
			{
				this.CheckShouldAllowNext();
			}
		}

		// Token: 0x060009D4 RID: 2516 RVA: 0x0003DC60 File Offset: 0x0003BE60
		private bool SelectConnection(DesignerDataConnection conn)
		{
			if (conn.IsConfigured)
			{
				using (IEnumerator enumerator = this._connectionsComboBox.Items.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						SqlDataSourceDataConnectionChooserPanel.DataConnectionItem dataConnectionItem = (SqlDataSourceDataConnectionChooserPanel.DataConnectionItem)obj;
						DesignerDataConnection designerDataConnection = dataConnectionItem.DesignerDataConnection;
						if (designerDataConnection.IsConfigured && designerDataConnection.Name == conn.Name)
						{
							this._connectionsComboBox.SelectedItem = dataConnectionItem;
							return true;
						}
					}
					return false;
				}
			}
			foreach (object obj2 in this._connectionsComboBox.Items)
			{
				SqlDataSourceDataConnectionChooserPanel.DataConnectionItem dataConnectionItem2 = (SqlDataSourceDataConnectionChooserPanel.DataConnectionItem)obj2;
				DesignerDataConnection designerDataConnection2 = dataConnectionItem2.DesignerDataConnection;
				if (!designerDataConnection2.IsConfigured && SqlDataSourceDesigner.ConnectionsEqual(designerDataConnection2, conn))
				{
					this._connectionsComboBox.SelectedItem = dataConnectionItem2;
					return true;
				}
			}
			return false;
		}

		// Token: 0x060009D5 RID: 2517 RVA: 0x0003DD78 File Offset: 0x0003BF78
		private void SetConnectionSettings(DesignerDataConnection conn)
		{
			bool flag = this.SelectConnection(conn);
			string text = conn.ProviderName;
			string connectionString = conn.ConnectionString;
			if (!flag && (text.Length > 0 || connectionString.Length > 0))
			{
				if (text.Length == 0)
				{
					text = "System.Data.SqlClient";
				}
				this._connectionsComboBox.Items.Insert(0, new SqlDataSourceDataConnectionChooserPanel.DataConnectionItem(new DesignerDataConnection(conn.Name, text, connectionString)));
				this._connectionsComboBox.SelectedIndex = 0;
				this._connectionsComboBox.InvalidateDropDownWidth();
			}
			this._connectionStringTextBox.Text = connectionString;
		}

		// Token: 0x060009D6 RID: 2518 RVA: 0x0003DE04 File Offset: 0x0003C004
		private void UpdateFonts()
		{
			this._chooseLabel.Font = new Font(this.Font, FontStyle.Bold);
		}

		// Token: 0x040005EF RID: 1519
		private SqlDataSource _sqlDataSource;

		// Token: 0x040005F0 RID: 1520
		private SqlDataSourceDesigner _sqlDataSourceDesigner;

		// Token: 0x040005F1 RID: 1521
		private IDataEnvironment _dataEnvironment;

		// Token: 0x040005F2 RID: 1522
		private bool _needsToPersistConnectionInfo;

		// Token: 0x02000442 RID: 1090
		private sealed class DataConnectionItem
		{
			// Token: 0x060028FE RID: 10494 RVA: 0x000F9404 File Offset: 0x000F7604
			public DataConnectionItem(DesignerDataConnection designerDataConnection)
			{
				this._designerDataConnection = designerDataConnection;
			}

			// Token: 0x170008A7 RID: 2215
			// (get) Token: 0x060028FF RID: 10495 RVA: 0x000F9413 File Offset: 0x000F7613
			public DesignerDataConnection DesignerDataConnection
			{
				get
				{
					return this._designerDataConnection;
				}
			}

			// Token: 0x06002900 RID: 10496 RVA: 0x000F941B File Offset: 0x000F761B
			public override string ToString()
			{
				return this._designerDataConnection.Name;
			}

			// Token: 0x04001D16 RID: 7446
			private DesignerDataConnection _designerDataConnection;
		}

		// Token: 0x02000443 RID: 1091
		private sealed class DetailsButton : global::System.Windows.Forms.Button
		{
			// Token: 0x06002902 RID: 10498 RVA: 0x000F9430 File Offset: 0x000F7630
			protected override void OnClick(EventArgs e)
			{
				this._details = !this._details;
				base.OnClick(e);
				base.Invalidate();
			}

			// Token: 0x06002903 RID: 10499 RVA: 0x000F9450 File Offset: 0x000F7650
			protected override void OnPaint(PaintEventArgs e)
			{
				base.OnPaint(e);
				e.Graphics.DrawLine(SystemPens.ControlText, base.Width / 2 - 3, base.Height / 2, base.Width / 2 + 3, base.Height / 2);
				if (!this._details)
				{
					e.Graphics.DrawLine(SystemPens.ControlText, base.Width / 2, base.Height / 2 - 3, base.Width / 2, base.Height / 2 + 3);
				}
			}

			// Token: 0x04001D17 RID: 7447
			private const int PlusLineLength = 3;

			// Token: 0x04001D18 RID: 7448
			private bool _details;
		}
	}
}
