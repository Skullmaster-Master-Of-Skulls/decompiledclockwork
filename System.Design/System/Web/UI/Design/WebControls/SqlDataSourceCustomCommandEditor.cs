using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design.Data;
using System.Data;
using System.Data.Common;
using System.Design;
using System.Drawing;
using System.Web.UI.Design.Util;
using System.Web.UI.WebControls;
using System.Windows.Forms;

namespace System.Web.UI.Design.WebControls
{
	// Token: 0x0200010E RID: 270
	internal partial class SqlDataSourceCustomCommandEditor : UserControl
	{
		// Token: 0x060009AB RID: 2475 RVA: 0x0003BBDE File Offset: 0x00039DDE
		public SqlDataSourceCustomCommandEditor()
		{
			this.InitializeComponent();
			this.InitializeUI();
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x060009AC RID: 2476 RVA: 0x0003BBF4 File Offset: 0x00039DF4
		public bool HasQuery
		{
			get
			{
				if (this._sqlRadioButton.Checked)
				{
					return this._commandTextBox.Text.Trim().Length > 0;
				}
				SqlDataSourceCustomCommandEditor.StoredProcedureItem storedProcedureItem = this._storedProcedureComboBox.SelectedItem as SqlDataSourceCustomCommandEditor.StoredProcedureItem;
				return storedProcedureItem != null;
			}
		}

		// Token: 0x14000014 RID: 20
		// (add) Token: 0x060009AD RID: 2477 RVA: 0x0003BC3C File Offset: 0x00039E3C
		// (remove) Token: 0x060009AE RID: 2478 RVA: 0x0003BC4F File Offset: 0x00039E4F
		public event EventHandler CommandChanged
		{
			add
			{
				base.Events.AddHandler(SqlDataSourceCustomCommandEditor.EventCommandChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(SqlDataSourceCustomCommandEditor.EventCommandChanged, value);
			}
		}

		// Token: 0x060009B0 RID: 2480 RVA: 0x0003C090 File Offset: 0x0003A290
		public SqlDataSourceQuery GetQuery()
		{
			Cursor cursor = Cursor.Current;
			SqlDataSourceQuery sqlDataSourceQuery;
			try
			{
				Cursor.Current = Cursors.WaitCursor;
				if (this._sqlRadioButton.Checked)
				{
					if (this._commandTextBox.Text.Trim().Length > 0)
					{
						SqlDataSourceCommandType sqlDataSourceCommandType;
						if (string.Equals(this._commandTextBox.Text, this._originalCommand, StringComparison.OrdinalIgnoreCase))
						{
							sqlDataSourceCommandType = this._commandType;
						}
						else
						{
							sqlDataSourceCommandType = SqlDataSourceCommandType.Text;
						}
						DbProviderFactory dbProviderFactory = SqlDataSourceDesigner.GetDbProviderFactory(this._dataConnection.ProviderName);
						ICollection collection;
						if (this._editorMode == QueryBuilderMode.Select || SqlDataSourceDesigner.SupportsNamedParameters(dbProviderFactory))
						{
							Parameter[] array = this._sqlDataSourceDesigner.InferParameterNames(this._dataConnection, this._commandTextBox.Text, sqlDataSourceCommandType);
							if (array == null)
							{
								return null;
							}
							ArrayList arrayList = new ArrayList(array);
							collection = this.MergeParameters(this._parameters, arrayList, SqlDataSourceDesigner.SupportsNamedParameters(dbProviderFactory));
						}
						else
						{
							collection = this._parameters;
						}
						sqlDataSourceQuery = new SqlDataSourceQuery(this._commandTextBox.Text, sqlDataSourceCommandType, collection);
					}
					else
					{
						sqlDataSourceQuery = new SqlDataSourceQuery(string.Empty, SqlDataSourceCommandType.Text, new Parameter[0]);
					}
				}
				else
				{
					SqlDataSourceCustomCommandEditor.StoredProcedureItem storedProcedureItem = this._storedProcedureComboBox.SelectedItem as SqlDataSourceCustomCommandEditor.StoredProcedureItem;
					if (storedProcedureItem == null)
					{
						sqlDataSourceQuery = new SqlDataSourceQuery(string.Empty, SqlDataSourceCommandType.Text, new Parameter[0]);
					}
					else
					{
						ArrayList arrayList2 = new ArrayList();
						ICollection collection2 = null;
						try
						{
							collection2 = storedProcedureItem.DesignerDataStoredProcedure.Parameters;
						}
						catch (Exception ex)
						{
							UIServiceHelper.ShowError(this._sqlDataSourceDesigner.Component.Site, ex, SR.GetString("SqlDataSourceCustomCommandEditor_CouldNotGetStoredProcedureSchema"));
							return null;
						}
						DbProviderFactory dbProviderFactory = SqlDataSourceDesigner.GetDbProviderFactory(this._dataConnection.ProviderName);
						if (collection2 != null && collection2.Count > 0)
						{
							foreach (object obj in collection2)
							{
								DesignerDataParameter designerDataParameter = (DesignerDataParameter)obj;
								string text = SqlDataSourceDesigner.StripParameterPrefix(designerDataParameter.Name);
								Parameter parameter = SqlDataSourceDesigner.CreateParameter(dbProviderFactory, text, designerDataParameter.DataType);
								parameter.Direction = designerDataParameter.Direction;
								arrayList2.Add(parameter);
							}
						}
						ICollection collection3 = this.MergeParameters(this._parameters, arrayList2, SqlDataSourceDesigner.SupportsNamedParameters(dbProviderFactory));
						sqlDataSourceQuery = new SqlDataSourceQuery(storedProcedureItem.DesignerDataStoredProcedure.Name, SqlDataSourceCommandType.StoredProcedure, collection3);
					}
				}
			}
			finally
			{
				Cursor.Current = cursor;
			}
			return sqlDataSourceQuery;
		}

		// Token: 0x060009B1 RID: 2481 RVA: 0x0003C328 File Offset: 0x0003A528
		private void InitializeUI()
		{
			this._queryBuilderButton.Text = SR.GetString("SqlDataSourceCustomCommandEditor_QueryBuilderButton");
			this._sqlRadioButton.Text = SR.GetString("SqlDataSourceCustomCommandEditor_SqlLabel");
			this._storedProcedureRadioButton.Text = SR.GetString("SqlDataSourceCustomCommandEditor_StoredProcedureLabel");
		}

		// Token: 0x060009B2 RID: 2482 RVA: 0x0003C374 File Offset: 0x0003A574
		private ICollection MergeParameters(ICollection originalParameters, ArrayList newParameters, bool useNamedParameters)
		{
			List<Parameter> list = new List<Parameter>();
			foreach (object obj in originalParameters)
			{
				Parameter parameter = (Parameter)obj;
				list.Add(parameter);
			}
			List<Parameter> list2 = new List<Parameter>();
			for (int i = 0; i < newParameters.Count; i++)
			{
				Parameter parameter2 = (Parameter)newParameters[i];
				Parameter parameter3 = null;
				foreach (Parameter parameter4 in list)
				{
					bool flag = (useNamedParameters ? (string.Equals(parameter4.Name, parameter2.Name, StringComparison.OrdinalIgnoreCase) && parameter4.Direction == parameter2.Direction) : (parameter4.Direction == parameter2.Direction));
					bool flag2 = parameter4.Direction == ParameterDirection.ReturnValue && parameter2.Direction == ParameterDirection.ReturnValue;
					if (flag || flag2)
					{
						parameter3 = parameter4;
						break;
					}
				}
				if (parameter3 != null)
				{
					list2.Add(parameter3);
					list.Remove(parameter3);
				}
				else if (parameter2.Direction == ParameterDirection.Input || parameter2.Direction == ParameterDirection.InputOutput)
				{
					list2.Add(parameter2);
				}
			}
			return list2;
		}

		// Token: 0x060009B3 RID: 2483 RVA: 0x0003C4D8 File Offset: 0x0003A6D8
		private void OnCommandChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[SqlDataSourceCustomCommandEditor.EventCommandChanged] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060009B4 RID: 2484 RVA: 0x0003C506 File Offset: 0x0003A706
		private void OnCommandTextBoxTextChanged(object sender, EventArgs e)
		{
			this.OnCommandChanged(EventArgs.Empty);
		}

		// Token: 0x060009B5 RID: 2485 RVA: 0x0003C514 File Offset: 0x0003A714
		private void OnQueryBuilderButtonClick(object sender, EventArgs e)
		{
			IServiceProvider site = this._sqlDataSourceDesigner.Component.Site;
			if (this._dataConnection.ConnectionString != null && this._dataConnection.ConnectionString.Trim().Length == 0)
			{
				UIServiceHelper.ShowError(site, SR.GetString("SqlDataSourceCustomCommandEditor_NoConnectionString"));
				return;
			}
			DesignerDataConnection designerDataConnection = this._dataConnection;
			if (string.IsNullOrEmpty(this._dataConnection.ProviderName))
			{
				designerDataConnection = new DesignerDataConnection(this._dataConnection.Name, "System.Data.SqlClient", this._dataConnection.ConnectionString, this._dataConnection.IsConfigured);
			}
			string text = this._dataEnvironment.BuildQuery(this, designerDataConnection, this._editorMode, this._commandTextBox.Text);
			if (text != null && text.Length > 0)
			{
				this._commandTextBox.Text = text;
				this._commandTextBox.Focus();
				this._commandTextBox.Select(0, 0);
			}
		}

		// Token: 0x060009B6 RID: 2486 RVA: 0x0003C5FC File Offset: 0x0003A7FC
		private void OnSqlRadioButtonCheckedChanged(object sender, EventArgs e)
		{
			this.UpdateEnabledState();
		}

		// Token: 0x060009B7 RID: 2487 RVA: 0x0003C506 File Offset: 0x0003A706
		private void OnStoredProcedureComboBoxSelectedIndexChanged(object sender, EventArgs e)
		{
			this.OnCommandChanged(EventArgs.Empty);
		}

		// Token: 0x060009B8 RID: 2488 RVA: 0x0003C604 File Offset: 0x0003A804
		public void SetCommandData(SqlDataSourceDesigner sqlDataSourceDesigner, QueryBuilderMode editorMode)
		{
			this._sqlDataSourceDesigner = sqlDataSourceDesigner;
			this._editorMode = editorMode;
			this._queryBuilderButton.Enabled = false;
			IServiceProvider site = this._sqlDataSourceDesigner.Component.Site;
			if (site != null)
			{
				this._dataEnvironment = (IDataEnvironment)site.GetService(typeof(IDataEnvironment));
			}
		}

		// Token: 0x060009B9 RID: 2489 RVA: 0x0003C65A File Offset: 0x0003A85A
		public void SetConnection(DesignerDataConnection dataConnection)
		{
			this._dataConnection = dataConnection;
		}

		// Token: 0x060009BA RID: 2490 RVA: 0x0003C664 File Offset: 0x0003A864
		public void SetQuery(SqlDataSourceQuery query)
		{
			this._storedProcedureComboBox.SelectedIndex = -1;
			if (this._storedProcedures != null)
			{
				foreach (object obj in this._storedProcedureComboBox.Items)
				{
					SqlDataSourceCustomCommandEditor.StoredProcedureItem storedProcedureItem = (SqlDataSourceCustomCommandEditor.StoredProcedureItem)obj;
					if (storedProcedureItem.DesignerDataStoredProcedure.Name == query.Command)
					{
						this._storedProcedureComboBox.SelectedItem = storedProcedureItem;
						break;
					}
				}
			}
			if (this._storedProcedureComboBox.SelectedIndex != -1)
			{
				this._sqlRadioButton.Checked = false;
				this._storedProcedureRadioButton.Checked = true;
			}
			else
			{
				this._sqlRadioButton.Checked = true;
				this._storedProcedureRadioButton.Checked = false;
				if (this._storedProcedureComboBox.Items.Count > 0)
				{
					this._storedProcedureComboBox.SelectedIndex = 0;
				}
			}
			if (!this._queryInitialized)
			{
				this._commandTextBox.Text = query.Command;
				this._originalCommand = query.Command;
				this._commandType = query.CommandType;
				this._parameters = query.Parameters;
				this._queryInitialized = true;
			}
			this.UpdateEnabledState();
		}

		// Token: 0x060009BB RID: 2491 RVA: 0x0003C7A0 File Offset: 0x0003A9A0
		public void SetStoredProcedures(ICollection storedProcedures)
		{
			this._storedProcedures = storedProcedures;
			bool flag = this._storedProcedures != null && this._storedProcedures.Count > 0;
			this._storedProcedureRadioButton.Enabled = flag;
			this._storedProcedureComboBox.Items.Clear();
			if (flag)
			{
				List<SqlDataSourceCustomCommandEditor.StoredProcedureItem> list = new List<SqlDataSourceCustomCommandEditor.StoredProcedureItem>();
				foreach (object obj in this._storedProcedures)
				{
					DesignerDataStoredProcedure designerDataStoredProcedure = (DesignerDataStoredProcedure)obj;
					list.Add(new SqlDataSourceCustomCommandEditor.StoredProcedureItem(designerDataStoredProcedure));
				}
				list.Sort((SqlDataSourceCustomCommandEditor.StoredProcedureItem a, SqlDataSourceCustomCommandEditor.StoredProcedureItem b) => string.Compare(a.DesignerDataStoredProcedure.Name, b.DesignerDataStoredProcedure.Name, StringComparison.InvariantCultureIgnoreCase));
				ComboBox.ObjectCollection items = this._storedProcedureComboBox.Items;
				object[] array = list.ToArray();
				items.AddRange(array);
				this._storedProcedureComboBox.InvalidateDropDownWidth();
			}
		}

		// Token: 0x060009BC RID: 2492 RVA: 0x0003C894 File Offset: 0x0003AA94
		private void UpdateEnabledState()
		{
			bool @checked = this._sqlRadioButton.Checked;
			this._commandTextBox.Enabled = @checked;
			this._queryBuilderButton.Enabled = @checked;
			this._storedProcedureComboBox.Enabled = !@checked;
			this.OnCommandChanged(EventArgs.Empty);
		}

		// Token: 0x040005CA RID: 1482
		private static readonly object EventCommandChanged = new object();

		// Token: 0x040005D2 RID: 1490
		private QueryBuilderMode _editorMode;

		// Token: 0x040005D3 RID: 1491
		private SqlDataSourceDesigner _sqlDataSourceDesigner;

		// Token: 0x040005D4 RID: 1492
		private DesignerDataConnection _dataConnection;

		// Token: 0x040005D5 RID: 1493
		private ICollection _storedProcedures;

		// Token: 0x040005D6 RID: 1494
		private IDataEnvironment _dataEnvironment;

		// Token: 0x040005D7 RID: 1495
		private ICollection _parameters;

		// Token: 0x040005D8 RID: 1496
		private string _originalCommand;

		// Token: 0x040005D9 RID: 1497
		private SqlDataSourceCommandType _commandType;

		// Token: 0x040005DA RID: 1498
		private bool _queryInitialized;

		// Token: 0x02000440 RID: 1088
		private sealed class StoredProcedureItem
		{
			// Token: 0x060028F8 RID: 10488 RVA: 0x000F93B6 File Offset: 0x000F75B6
			public StoredProcedureItem(DesignerDataStoredProcedure designerDataStoredProcedure)
			{
				this._designerDataStoredProcedure = designerDataStoredProcedure;
			}

			// Token: 0x170008A6 RID: 2214
			// (get) Token: 0x060028F9 RID: 10489 RVA: 0x000F93C5 File Offset: 0x000F75C5
			public DesignerDataStoredProcedure DesignerDataStoredProcedure
			{
				get
				{
					return this._designerDataStoredProcedure;
				}
			}

			// Token: 0x060028FA RID: 10490 RVA: 0x000F93CD File Offset: 0x000F75CD
			public override string ToString()
			{
				return this._designerDataStoredProcedure.Name;
			}

			// Token: 0x04001D13 RID: 7443
			private DesignerDataStoredProcedure _designerDataStoredProcedure;
		}
	}
}
