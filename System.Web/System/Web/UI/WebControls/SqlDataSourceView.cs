using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing.Design;
using System.Globalization;
using System.Text;
using System.Web.Caching;

namespace System.Web.UI.WebControls
{
	/// <summary>Supports the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> control and provides an interface for data-bound controls to perform SQL data operations against relational databases.</summary>
	// Token: 0x020004DA RID: 1242
	public class SqlDataSourceView : DataSourceView, IStateManager
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.SqlDataSourceView" /> class setting the specified <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> control as the owner of the current view.</summary>
		/// <param name="owner">The data source control with which the <see cref="T:System.Web.UI.WebControls.SqlDataSourceView" /> is associated. </param>
		/// <param name="name">A unique name for the data source view, within the scope of the data source control that owns it. </param>
		/// <param name="context">The current <see cref="T:System.Web.HttpContext" />.</param>
		// Token: 0x06003D9D RID: 15773 RVA: 0x000C6200 File Offset: 0x000C4400
		public SqlDataSourceView(SqlDataSource owner, string name, HttpContext context)
			: base(owner, name)
		{
			this._owner = owner;
			this._context = context;
		}

		/// <summary>Gets or sets a value indicating whether a data retrieval operation is canceled when any parameter that is contained in the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.SelectParameters" /> collection evaluates to <see langword="null" />.</summary>
		/// <returns>
		///     <see langword="true" />, if a data retrieval operation is canceled when a parameter contained in the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.SelectParameters" /> collection evaluated to <see langword="null" />; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x170011FE RID: 4606
		// (get) Token: 0x06003D9E RID: 15774 RVA: 0x000C621F File Offset: 0x000C441F
		// (set) Token: 0x06003D9F RID: 15775 RVA: 0x000C6227 File Offset: 0x000C4427
		public bool CancelSelectOnNullParameter
		{
			get
			{
				return this._cancelSelectOnNullParameter;
			}
			set
			{
				if (this.CancelSelectOnNullParameter != value)
				{
					this._cancelSelectOnNullParameter = value;
					this.OnDataSourceViewChanged(EventArgs.Empty);
				}
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.SqlDataSourceView" /> object that is associated with the current <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> control supports the delete operation.</summary>
		/// <returns>
		///     <see langword="true" />, if the operation is supported; otherwise, <see langword="false" />.</returns>
		// Token: 0x170011FF RID: 4607
		// (get) Token: 0x06003DA0 RID: 15776 RVA: 0x000C6244 File Offset: 0x000C4444
		public override bool CanDelete
		{
			get
			{
				return this.DeleteCommand.Length != 0;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.SqlDataSourceView" /> object that is associated with the current <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> control supports the insert operation.</summary>
		/// <returns>
		///     <see langword="true" />, if the operation is supported; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001200 RID: 4608
		// (get) Token: 0x06003DA1 RID: 15777 RVA: 0x000C6254 File Offset: 0x000C4454
		public override bool CanInsert
		{
			get
			{
				return this.InsertCommand.Length != 0;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.SqlDataSourceView" /> object that is associated with the current <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> control supports the paging of retrieved data.</summary>
		/// <returns>
		///     <see langword="false" /> in all cases.</returns>
		// Token: 0x17001201 RID: 4609
		// (get) Token: 0x06003DA2 RID: 15778 RVA: 0x00007722 File Offset: 0x00005922
		public override bool CanPage
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.SqlDataSourceView" /> object that is associated with the current <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> control supports retrieving the total number of data rows, in addition to the set of data.</summary>
		/// <returns>
		///     <see langword="false" /> in all cases.</returns>
		// Token: 0x17001202 RID: 4610
		// (get) Token: 0x06003DA3 RID: 15779 RVA: 0x00007722 File Offset: 0x00005922
		public override bool CanRetrieveTotalRowCount
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.SqlDataSourceView" /> object that is associated with the current <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> control supports a sorted view on the retrieved data.</summary>
		/// <returns>
		///     <see langword="true" />, if sorting is supported; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001203 RID: 4611
		// (get) Token: 0x06003DA4 RID: 15780 RVA: 0x000C6264 File Offset: 0x000C4464
		public override bool CanSort
		{
			get
			{
				return this._owner.DataSourceMode == SqlDataSourceMode.DataSet || this.SortParameterName.Length > 0;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.SqlDataSourceView" /> object that is associated with the current <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> control supports the update operation.</summary>
		/// <returns>
		///     <see langword="true" />, if the operation is supported; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001204 RID: 4612
		// (get) Token: 0x06003DA5 RID: 15781 RVA: 0x000C6284 File Offset: 0x000C4484
		public override bool CanUpdate
		{
			get
			{
				return this.UpdateCommand.Length != 0;
			}
		}

		/// <summary>Gets or sets the value indicating how the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> control performs updates and deletes when data in a row in the underlying database changes during the time of the operation.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.ConflictOptions" /> values. The default is the <see cref="F:System.Web.UI.ConflictOptions.OverwriteChanges" /> value.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The selected value is not one of the <see cref="T:System.Web.UI.ConflictOptions" /> values.</exception>
		// Token: 0x17001205 RID: 4613
		// (get) Token: 0x06003DA6 RID: 15782 RVA: 0x000C6294 File Offset: 0x000C4494
		// (set) Token: 0x06003DA7 RID: 15783 RVA: 0x000C629C File Offset: 0x000C449C
		public ConflictOptions ConflictDetection
		{
			get
			{
				return this._conflictDetection;
			}
			set
			{
				if (value < ConflictOptions.OverwriteChanges || value > ConflictOptions.CompareAllValues)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._conflictDetection = value;
				this.OnDataSourceViewChanged(EventArgs.Empty);
			}
		}

		/// <summary>Gets or sets the SQL string that the <see cref="T:System.Web.UI.WebControls.SqlDataSourceView" /> uses to delete data from the underlying database.</summary>
		/// <returns>An SQL string that the <see cref="T:System.Web.UI.WebControls.SqlDataSourceView" /> uses to delete data.</returns>
		// Token: 0x17001206 RID: 4614
		// (get) Token: 0x06003DA8 RID: 15784 RVA: 0x000C62C3 File Offset: 0x000C44C3
		// (set) Token: 0x06003DA9 RID: 15785 RVA: 0x000C62D9 File Offset: 0x000C44D9
		public string DeleteCommand
		{
			get
			{
				if (this._deleteCommand == null)
				{
					return string.Empty;
				}
				return this._deleteCommand;
			}
			set
			{
				this._deleteCommand = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the text in the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.DeleteCommand" /> property is a SQL statement or the name of a stored procedure.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.SqlDataSourceCommandType" /> values. The default is the <see cref="F:System.Web.UI.WebControls.SqlDataSourceCommandType.Text" /> value.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The selected value is not one of the <see cref="T:System.Web.UI.WebControls.SqlDataSourceCommandType" /> values.</exception>
		// Token: 0x17001207 RID: 4615
		// (get) Token: 0x06003DAA RID: 15786 RVA: 0x000C62E2 File Offset: 0x000C44E2
		// (set) Token: 0x06003DAB RID: 15787 RVA: 0x000C62EA File Offset: 0x000C44EA
		public SqlDataSourceCommandType DeleteCommandType
		{
			get
			{
				return this._deleteCommandType;
			}
			set
			{
				if (value < SqlDataSourceCommandType.Text || value > SqlDataSourceCommandType.StoredProcedure)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._deleteCommandType = value;
			}
		}

		/// <summary>Gets the parameters collection containing the parameters that are used by the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.DeleteCommand" /> property.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.ParameterCollection" /> that contains the parameters used by the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.DeleteCommand" /> property.</returns>
		// Token: 0x17001208 RID: 4616
		// (get) Token: 0x06003DAC RID: 15788 RVA: 0x000C6306 File Offset: 0x000C4506
		[DefaultValue(null)]
		[Editor("System.Web.UI.Design.WebControls.ParameterCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("SqlDataSource_DeleteParameters")]
		public ParameterCollection DeleteParameters
		{
			get
			{
				if (this._deleteParameters == null)
				{
					this._deleteParameters = new ParameterCollection();
				}
				return this._deleteParameters;
			}
		}

		/// <summary>Gets or sets a filtering expression that is applied when the <see cref="Overload:System.Web.UI.WebControls.SqlDataSourceView.Select" /> method is called.</summary>
		/// <returns>A string that represents a filtering expression applied when data is retrieved using the <see cref="M:System.Web.UI.WebControls.SqlDataSource.Select(System.Web.UI.DataSourceSelectArguments)" /> method.</returns>
		/// <exception cref="T:System.NotSupportedException">The <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.FilterExpression" /> property was set when the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> is in the <see cref="F:System.Web.UI.WebControls.SqlDataSourceMode.DataReader" /> mode. </exception>
		// Token: 0x17001209 RID: 4617
		// (get) Token: 0x06003DAD RID: 15789 RVA: 0x000C6321 File Offset: 0x000C4521
		// (set) Token: 0x06003DAE RID: 15790 RVA: 0x000C6337 File Offset: 0x000C4537
		public string FilterExpression
		{
			get
			{
				if (this._filterExpression == null)
				{
					return string.Empty;
				}
				return this._filterExpression;
			}
			set
			{
				if (this.FilterExpression != value)
				{
					this._filterExpression = value;
					this.OnDataSourceViewChanged(EventArgs.Empty);
				}
			}
		}

		/// <summary>Gets a collection of parameters that are associated with any parameter placeholders in the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.FilterExpression" /> string.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.ParameterCollection" /> that contains a set of parameters associated with any parameter placeholders found in the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.FilterExpression" /> property.</returns>
		// Token: 0x1700120A RID: 4618
		// (get) Token: 0x06003DAF RID: 15791 RVA: 0x000C635C File Offset: 0x000C455C
		[DefaultValue(null)]
		[Editor("System.Web.UI.Design.WebControls.ParameterCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("SqlDataSource_FilterParameters")]
		public ParameterCollection FilterParameters
		{
			get
			{
				if (this._filterParameters == null)
				{
					this._filterParameters = new ParameterCollection();
					this._filterParameters.ParametersChanged += this.SelectParametersChangedEventHandler;
					if (this._tracking)
					{
						((IStateManager)this._filterParameters).TrackViewState();
					}
				}
				return this._filterParameters;
			}
		}

		/// <summary>Gets or sets the SQL string that the <see cref="T:System.Web.UI.WebControls.SqlDataSourceView" /> object uses to insert data into the underlying database.</summary>
		/// <returns>An SQL string that the <see cref="T:System.Web.UI.WebControls.SqlDataSourceView" /> uses to insert data.</returns>
		// Token: 0x1700120B RID: 4619
		// (get) Token: 0x06003DB0 RID: 15792 RVA: 0x000C63AC File Offset: 0x000C45AC
		// (set) Token: 0x06003DB1 RID: 15793 RVA: 0x000C63C2 File Offset: 0x000C45C2
		public string InsertCommand
		{
			get
			{
				if (this._insertCommand == null)
				{
					return string.Empty;
				}
				return this._insertCommand;
			}
			set
			{
				this._insertCommand = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the text in the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.InsertCommand" /> property is a SQL statement or the name of a stored procedure.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.SqlDataSourceCommandType" /> values. The value is the <see cref="F:System.Web.UI.WebControls.SqlDataSourceCommandType.Text" /> value.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The selected value is not one of the <see cref="T:System.Web.UI.WebControls.SqlDataSourceCommandType" /> values.</exception>
		// Token: 0x1700120C RID: 4620
		// (get) Token: 0x06003DB2 RID: 15794 RVA: 0x000C63CB File Offset: 0x000C45CB
		// (set) Token: 0x06003DB3 RID: 15795 RVA: 0x000C63D3 File Offset: 0x000C45D3
		public SqlDataSourceCommandType InsertCommandType
		{
			get
			{
				return this._insertCommandType;
			}
			set
			{
				if (value < SqlDataSourceCommandType.Text || value > SqlDataSourceCommandType.StoredProcedure)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._insertCommandType = value;
			}
		}

		/// <summary>Gets the parameters collection containing the parameters that are used by the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.InsertCommand" /> property.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.ParameterCollection" /> that contains the parameters used by the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.InsertCommand" /> property.</returns>
		// Token: 0x1700120D RID: 4621
		// (get) Token: 0x06003DB4 RID: 15796 RVA: 0x000C63EF File Offset: 0x000C45EF
		[DefaultValue(null)]
		[Editor("System.Web.UI.Design.WebControls.ParameterCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("SqlDataSource_InsertParameters")]
		public ParameterCollection InsertParameters
		{
			get
			{
				if (this._insertParameters == null)
				{
					this._insertParameters = new ParameterCollection();
				}
				return this._insertParameters;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.SqlDataSourceView" /> object is saving changes to its view state.</summary>
		/// <returns>
		///     <see langword="true" />, if the data source view is marked to save its state; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700120E RID: 4622
		// (get) Token: 0x06003DB5 RID: 15797 RVA: 0x000C640A File Offset: 0x000C460A
		protected bool IsTrackingViewState
		{
			get
			{
				return this._tracking;
			}
		}

		/// <summary>Gets or sets a format string to apply to the names of any parameters that are passed to the <see cref="Overload:System.Web.UI.WebControls.SqlDataSourceView.Delete" /> or <see cref="Overload:System.Web.UI.WebControls.SqlDataSourceView.Update" /> method. </summary>
		/// <returns>A string that represents a format string applied to the names of any <paramref name="oldValues" /> parameters passed to the <see cref="Overload:System.Web.UI.WebControls.SqlDataSourceView.Delete" /> or <see cref="Overload:System.Web.UI.WebControls.SqlDataSourceView.Update" /> methods. The default is "{0}".</returns>
		// Token: 0x1700120F RID: 4623
		// (get) Token: 0x06003DB6 RID: 15798 RVA: 0x000C6412 File Offset: 0x000C4612
		// (set) Token: 0x06003DB7 RID: 15799 RVA: 0x000C6428 File Offset: 0x000C4628
		[DefaultValue("{0}")]
		[WebCategory("Data")]
		[WebSysDescription("DataSource_OldValuesParameterFormatString")]
		public string OldValuesParameterFormatString
		{
			get
			{
				if (this._oldValuesParameterFormatString == null)
				{
					return "{0}";
				}
				return this._oldValuesParameterFormatString;
			}
			set
			{
				this._oldValuesParameterFormatString = value;
				this.OnDataSourceViewChanged(EventArgs.Empty);
			}
		}

		/// <summary>Gets the string that is used to prefix a parameter placeholder in a parameterized SQL query.</summary>
		/// <returns>The "@" string.</returns>
		// Token: 0x17001210 RID: 4624
		// (get) Token: 0x06003DB8 RID: 15800 RVA: 0x000C643C File Offset: 0x000C463C
		protected virtual string ParameterPrefix
		{
			get
			{
				if (string.IsNullOrEmpty(this._owner.ProviderName) || string.Equals(this._owner.ProviderName, "System.Data.SqlClient", StringComparison.OrdinalIgnoreCase))
				{
					return "@";
				}
				return string.Empty;
			}
		}

		/// <summary>Gets or sets the SQL string that the <see cref="T:System.Web.UI.WebControls.SqlDataSourceView" /> object uses to retrieve data from the underlying database.</summary>
		/// <returns>An SQL string that the <see cref="T:System.Web.UI.WebControls.SqlDataSourceView" /> uses to retrieve data.</returns>
		// Token: 0x17001211 RID: 4625
		// (get) Token: 0x06003DB9 RID: 15801 RVA: 0x000C6473 File Offset: 0x000C4673
		// (set) Token: 0x06003DBA RID: 15802 RVA: 0x000C6489 File Offset: 0x000C4689
		public string SelectCommand
		{
			get
			{
				if (this._selectCommand == null)
				{
					return string.Empty;
				}
				return this._selectCommand;
			}
			set
			{
				if (this.SelectCommand != value)
				{
					this._selectCommand = value;
					this.OnDataSourceViewChanged(EventArgs.Empty);
				}
			}
		}

		/// <summary>Gets or sets a value indicating whether the text in the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.SelectCommand" /> property is a SQL query or the name of a stored procedure.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.SqlDataSourceCommandType" /> values. The default is the <see cref="F:System.Web.UI.WebControls.SqlDataSourceCommandType.Text" /> value.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The selected value is not one of the <see cref="T:System.Web.UI.WebControls.SqlDataSourceCommandType" /> values.</exception>
		// Token: 0x17001212 RID: 4626
		// (get) Token: 0x06003DBB RID: 15803 RVA: 0x000C64AB File Offset: 0x000C46AB
		// (set) Token: 0x06003DBC RID: 15804 RVA: 0x000C64B3 File Offset: 0x000C46B3
		public SqlDataSourceCommandType SelectCommandType
		{
			get
			{
				return this._selectCommandType;
			}
			set
			{
				if (value < SqlDataSourceCommandType.Text || value > SqlDataSourceCommandType.StoredProcedure)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._selectCommandType = value;
			}
		}

		/// <summary>Gets the parameters collection containing the parameters that are used by the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.SelectCommand" /> property.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.ParameterCollection" /> that contains the parameters used by the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.SelectCommand" /> property.</returns>
		// Token: 0x17001213 RID: 4627
		// (get) Token: 0x06003DBD RID: 15805 RVA: 0x000C64D0 File Offset: 0x000C46D0
		public ParameterCollection SelectParameters
		{
			get
			{
				if (this._selectParameters == null)
				{
					this._selectParameters = new ParameterCollection();
					this._selectParameters.ParametersChanged += this.SelectParametersChangedEventHandler;
					if (this._tracking)
					{
						((IStateManager)this._selectParameters).TrackViewState();
					}
				}
				return this._selectParameters;
			}
		}

		/// <summary>Gets or sets the name of a stored procedure parameter that is used to sort retrieved data when data retrieval is performed using a stored procedure.</summary>
		/// <returns>The name of a stored procedure parameter used to sort retrieved data when data retrieval is performed using a stored procedure.</returns>
		// Token: 0x17001214 RID: 4628
		// (get) Token: 0x06003DBE RID: 15806 RVA: 0x000C6520 File Offset: 0x000C4720
		// (set) Token: 0x06003DBF RID: 15807 RVA: 0x000C6536 File Offset: 0x000C4736
		public string SortParameterName
		{
			get
			{
				if (this._sortParameterName == null)
				{
					return string.Empty;
				}
				return this._sortParameterName;
			}
			set
			{
				if (this.SortParameterName != value)
				{
					this._sortParameterName = value;
					this.OnDataSourceViewChanged(EventArgs.Empty);
				}
			}
		}

		/// <summary>Gets or sets the SQL string that the <see cref="T:System.Web.UI.WebControls.SqlDataSourceView" /> object uses to update data in the underlying database.</summary>
		/// <returns>A SQL string that the <see cref="T:System.Web.UI.WebControls.SqlDataSourceView" /> uses to update data.</returns>
		// Token: 0x17001215 RID: 4629
		// (get) Token: 0x06003DC0 RID: 15808 RVA: 0x000C6558 File Offset: 0x000C4758
		// (set) Token: 0x06003DC1 RID: 15809 RVA: 0x000C656E File Offset: 0x000C476E
		public string UpdateCommand
		{
			get
			{
				if (this._updateCommand == null)
				{
					return string.Empty;
				}
				return this._updateCommand;
			}
			set
			{
				this._updateCommand = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the text in the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.UpdateCommand" /> property is a SQL statement or the name of a stored procedure.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.SqlDataSourceCommandType" /> values. The default is the <see cref="F:System.Web.UI.WebControls.SqlDataSourceCommandType.Text" /> value.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The selected value is not one of the <see cref="T:System.Web.UI.WebControls.SqlDataSourceCommandType" /> values.</exception>
		// Token: 0x17001216 RID: 4630
		// (get) Token: 0x06003DC2 RID: 15810 RVA: 0x000C6577 File Offset: 0x000C4777
		// (set) Token: 0x06003DC3 RID: 15811 RVA: 0x000C657F File Offset: 0x000C477F
		public SqlDataSourceCommandType UpdateCommandType
		{
			get
			{
				return this._updateCommandType;
			}
			set
			{
				if (value < SqlDataSourceCommandType.Text || value > SqlDataSourceCommandType.StoredProcedure)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._updateCommandType = value;
			}
		}

		/// <summary>Gets the parameters collection containing the parameters that are used by the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.UpdateCommand" /> property.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.ParameterCollection" /> that contains the parameters used by the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.UpdateCommand" /> property.</returns>
		// Token: 0x17001217 RID: 4631
		// (get) Token: 0x06003DC4 RID: 15812 RVA: 0x000C659B File Offset: 0x000C479B
		[DefaultValue(null)]
		[Editor("System.Web.UI.Design.WebControls.ParameterCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("SqlDataSource_UpdateParameters")]
		public ParameterCollection UpdateParameters
		{
			get
			{
				if (this._updateParameters == null)
				{
					this._updateParameters = new ParameterCollection();
				}
				return this._updateParameters;
			}
		}

		/// <summary>Occurs when a delete operation has completed.</summary>
		// Token: 0x140000F4 RID: 244
		// (add) Token: 0x06003DC5 RID: 15813 RVA: 0x000C65B6 File Offset: 0x000C47B6
		// (remove) Token: 0x06003DC6 RID: 15814 RVA: 0x000C65C9 File Offset: 0x000C47C9
		public event SqlDataSourceStatusEventHandler Deleted
		{
			add
			{
				base.Events.AddHandler(SqlDataSourceView.EventDeleted, value);
			}
			remove
			{
				base.Events.RemoveHandler(SqlDataSourceView.EventDeleted, value);
			}
		}

		/// <summary>Occurs before a delete operation.</summary>
		// Token: 0x140000F5 RID: 245
		// (add) Token: 0x06003DC7 RID: 15815 RVA: 0x000C65DC File Offset: 0x000C47DC
		// (remove) Token: 0x06003DC8 RID: 15816 RVA: 0x000C65EF File Offset: 0x000C47EF
		public event SqlDataSourceCommandEventHandler Deleting
		{
			add
			{
				base.Events.AddHandler(SqlDataSourceView.EventDeleting, value);
			}
			remove
			{
				base.Events.RemoveHandler(SqlDataSourceView.EventDeleting, value);
			}
		}

		/// <summary>Occurs before a filter operation.</summary>
		// Token: 0x140000F6 RID: 246
		// (add) Token: 0x06003DC9 RID: 15817 RVA: 0x000C6602 File Offset: 0x000C4802
		// (remove) Token: 0x06003DCA RID: 15818 RVA: 0x000C6615 File Offset: 0x000C4815
		public event SqlDataSourceFilteringEventHandler Filtering
		{
			add
			{
				base.Events.AddHandler(SqlDataSourceView.EventFiltering, value);
			}
			remove
			{
				base.Events.RemoveHandler(SqlDataSourceView.EventFiltering, value);
			}
		}

		/// <summary>Occurs when an insert operation has completed.</summary>
		// Token: 0x140000F7 RID: 247
		// (add) Token: 0x06003DCB RID: 15819 RVA: 0x000C6628 File Offset: 0x000C4828
		// (remove) Token: 0x06003DCC RID: 15820 RVA: 0x000C663B File Offset: 0x000C483B
		public event SqlDataSourceStatusEventHandler Inserted
		{
			add
			{
				base.Events.AddHandler(SqlDataSourceView.EventInserted, value);
			}
			remove
			{
				base.Events.RemoveHandler(SqlDataSourceView.EventInserted, value);
			}
		}

		/// <summary>Occurs before an insert operation.</summary>
		// Token: 0x140000F8 RID: 248
		// (add) Token: 0x06003DCD RID: 15821 RVA: 0x000C664E File Offset: 0x000C484E
		// (remove) Token: 0x06003DCE RID: 15822 RVA: 0x000C6661 File Offset: 0x000C4861
		public event SqlDataSourceCommandEventHandler Inserting
		{
			add
			{
				base.Events.AddHandler(SqlDataSourceView.EventInserting, value);
			}
			remove
			{
				base.Events.RemoveHandler(SqlDataSourceView.EventInserting, value);
			}
		}

		/// <summary>Occurs when a data retrieval operation has completed.</summary>
		// Token: 0x140000F9 RID: 249
		// (add) Token: 0x06003DCF RID: 15823 RVA: 0x000C6674 File Offset: 0x000C4874
		// (remove) Token: 0x06003DD0 RID: 15824 RVA: 0x000C6687 File Offset: 0x000C4887
		public event SqlDataSourceStatusEventHandler Selected
		{
			add
			{
				base.Events.AddHandler(SqlDataSourceView.EventSelected, value);
			}
			remove
			{
				base.Events.RemoveHandler(SqlDataSourceView.EventSelected, value);
			}
		}

		/// <summary>Occurs before a data retrieval operation.</summary>
		// Token: 0x140000FA RID: 250
		// (add) Token: 0x06003DD1 RID: 15825 RVA: 0x000C669A File Offset: 0x000C489A
		// (remove) Token: 0x06003DD2 RID: 15826 RVA: 0x000C66AD File Offset: 0x000C48AD
		public event SqlDataSourceSelectingEventHandler Selecting
		{
			add
			{
				base.Events.AddHandler(SqlDataSourceView.EventSelecting, value);
			}
			remove
			{
				base.Events.RemoveHandler(SqlDataSourceView.EventSelecting, value);
			}
		}

		/// <summary>Occurs when an update operation has completed.</summary>
		// Token: 0x140000FB RID: 251
		// (add) Token: 0x06003DD3 RID: 15827 RVA: 0x000C66C0 File Offset: 0x000C48C0
		// (remove) Token: 0x06003DD4 RID: 15828 RVA: 0x000C66D3 File Offset: 0x000C48D3
		public event SqlDataSourceStatusEventHandler Updated
		{
			add
			{
				base.Events.AddHandler(SqlDataSourceView.EventUpdated, value);
			}
			remove
			{
				base.Events.RemoveHandler(SqlDataSourceView.EventUpdated, value);
			}
		}

		/// <summary>Occurs before an update operation.</summary>
		// Token: 0x140000FC RID: 252
		// (add) Token: 0x06003DD5 RID: 15829 RVA: 0x000C66E6 File Offset: 0x000C48E6
		// (remove) Token: 0x06003DD6 RID: 15830 RVA: 0x000C66F9 File Offset: 0x000C48F9
		public event SqlDataSourceCommandEventHandler Updating
		{
			add
			{
				base.Events.AddHandler(SqlDataSourceView.EventUpdating, value);
			}
			remove
			{
				base.Events.RemoveHandler(SqlDataSourceView.EventUpdating, value);
			}
		}

		// Token: 0x06003DD7 RID: 15831 RVA: 0x000C670C File Offset: 0x000C490C
		private void AddParameters(DbCommand command, ParameterCollection reference, IDictionary parameters, IDictionary exclusionList, string oldValuesParameterFormatString)
		{
			IDictionary dictionary = null;
			if (exclusionList != null)
			{
				dictionary = new ListDictionary(StringComparer.OrdinalIgnoreCase);
				foreach (object obj in exclusionList)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					dictionary.Add(dictionaryEntry.Key, dictionaryEntry.Value);
				}
			}
			if (parameters != null)
			{
				string parameterPrefix = this.ParameterPrefix;
				foreach (object obj2 in parameters)
				{
					DictionaryEntry dictionaryEntry2 = (DictionaryEntry)obj2;
					string text = (string)dictionaryEntry2.Key;
					if (dictionary == null || !dictionary.Contains(text))
					{
						string text2;
						if (oldValuesParameterFormatString == null)
						{
							text2 = text;
						}
						else
						{
							text2 = string.Format(CultureInfo.InvariantCulture, oldValuesParameterFormatString, new object[] { text });
						}
						object obj3 = dictionaryEntry2.Value;
						Parameter parameter = reference[text2];
						if (parameter != null)
						{
							obj3 = parameter.GetValue(dictionaryEntry2.Value, false);
						}
						text2 = parameterPrefix + text2;
						if (command.Parameters.Contains(text2))
						{
							if (obj3 != null)
							{
								command.Parameters[text2].Value = obj3;
							}
						}
						else
						{
							DbParameter dbParameter = this._owner.CreateParameter(text2, obj3);
							command.Parameters.Add(dbParameter);
						}
					}
				}
			}
		}

		// Token: 0x06003DD8 RID: 15832 RVA: 0x000C6890 File Offset: 0x000C4A90
		private Exception BuildCustomException(Exception ex, DataSourceOperation operation, DbCommand command, out bool isCustomException)
		{
			SqlException ex2 = ex as SqlException;
			if (ex2 != null && (ex2.Number == 137 || ex2.Number == 201))
			{
				string text;
				if (command.Parameters.Count > 0)
				{
					StringBuilder stringBuilder = new StringBuilder();
					bool flag = true;
					foreach (object obj in command.Parameters)
					{
						DbParameter dbParameter = (DbParameter)obj;
						if (!flag)
						{
							stringBuilder.Append(", ");
						}
						stringBuilder.Append(dbParameter.ParameterName);
						flag = false;
					}
					text = stringBuilder.ToString();
				}
				else
				{
					text = SR.GetString("SqlDataSourceView_NoParameters");
				}
				isCustomException = true;
				return new InvalidOperationException(SR.GetString("SqlDataSourceView_MissingParameters", new object[]
				{
					operation,
					this._owner.ID,
					text
				}));
			}
			isCustomException = false;
			return ex;
		}

		/// <summary>Performs a delete operation using the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.DeleteCommand" /> SQL string, any parameters that are specified in the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.DeleteParameters" /> collection, and the values that are in the specified <paramref name="keys" /> and <paramref name="oldValues" /> collections.</summary>
		/// <param name="keys">An <see cref="T:System.Collections.IDictionary" /> of object or row key values for the <see cref="M:System.Web.UI.WebControls.SqlDataSourceView.ExecuteDelete(System.Collections.IDictionary,System.Collections.IDictionary)" /> operation to delete.</param>
		/// <param name="oldValues">An <see cref="T:System.Collections.IDictionary" /> that contains row values that are evaluated only if the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.ConflictDetection" /> property is set to the <see cref="F:System.Web.UI.ConflictOptions.CompareAllValues" /> value.</param>
		/// <returns>A value that represents the number of rows deleted from the underlying database.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> cannot establish a connection with the underlying data source. - or -The <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.ConflictDetection" /> property is set to the <see cref="F:System.Web.UI.ConflictOptions.CompareAllValues" /> value and no <paramref name="oldValues" /> parameters are passed.</exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.CanDelete" /> property is <see langword="false" />. </exception>
		// Token: 0x06003DD9 RID: 15833 RVA: 0x000BB4FB File Offset: 0x000B96FB
		public int Delete(IDictionary keys, IDictionary oldValues)
		{
			return this.ExecuteDelete(keys, oldValues);
		}

		// Token: 0x06003DDA RID: 15834 RVA: 0x000C6998 File Offset: 0x000C4B98
		private int ExecuteDbCommand(DbCommand command, DataSourceOperation operation)
		{
			int num = 0;
			bool flag = false;
			try
			{
				if (command.Connection.State != ConnectionState.Open)
				{
					command.Connection.Open();
				}
				num = command.ExecuteNonQuery();
				if (num > 0)
				{
					this.OnDataSourceViewChanged(EventArgs.Empty);
					DataSourceCache cache = this._owner.Cache;
					if (cache != null && cache.Enabled)
					{
						this._owner.InvalidateCacheEntry();
					}
				}
				flag = true;
				SqlDataSourceStatusEventArgs e = new SqlDataSourceStatusEventArgs(command, num, null);
				switch (operation)
				{
				case DataSourceOperation.Delete:
					this.OnDeleted(e);
					break;
				case DataSourceOperation.Insert:
					this.OnInserted(e);
					break;
				case DataSourceOperation.Update:
					this.OnUpdated(e);
					break;
				}
			}
			catch (Exception ex)
			{
				if (!flag)
				{
					SqlDataSourceStatusEventArgs e2 = new SqlDataSourceStatusEventArgs(command, num, ex);
					switch (operation)
					{
					case DataSourceOperation.Delete:
						this.OnDeleted(e2);
						break;
					case DataSourceOperation.Insert:
						this.OnInserted(e2);
						break;
					case DataSourceOperation.Update:
						this.OnUpdated(e2);
						break;
					}
					if (!e2.ExceptionHandled)
					{
						throw;
					}
				}
				else
				{
					bool flag2;
					ex = this.BuildCustomException(ex, operation, command, out flag2);
					if (flag2)
					{
						throw ex;
					}
					throw;
				}
			}
			finally
			{
				if (command.Connection.State == ConnectionState.Open)
				{
					command.Connection.Close();
				}
			}
			return num;
		}

		/// <summary>Performs a delete operation using the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.DeleteCommand" /> SQL string, any parameters that are specified in the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.DeleteParameters" /> collection, and the values that are in the specified <paramref name="keys" /> and <paramref name="oldValues" /> collections.</summary>
		/// <param name="keys">An <see cref="T:System.Collections.IDictionary" /> of object or row key values for the <see cref="M:System.Web.UI.WebControls.SqlDataSourceView.ExecuteDelete(System.Collections.IDictionary,System.Collections.IDictionary)" /> operation to delete.</param>
		/// <param name="oldValues">An <see cref="T:System.Collections.IDictionary" /> that contains row values that are evaluated only if the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.ConflictDetection" /> property is set to the <see cref="F:System.Web.UI.ConflictOptions.CompareAllValues" /> value.</param>
		/// <returns>A value that represents the number of rows deleted from the underlying database.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> cannot establish a connection with the underlying data source. - or -The <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.ConflictDetection" /> property is set to the <see cref="F:System.Web.UI.ConflictOptions.CompareAllValues" /> value and no <paramref name="oldValues" /> parameters are passed. </exception>
		/// <exception cref="T:System.Web.HttpException">The current user does not have the correct permissions to access to the database.- or -The instance of the control is an <see cref="T:System.Web.UI.WebControls.AccessDataSource" /> control and access is denied to the path specified for the <see cref="P:System.Web.UI.WebControls.AccessDataSource.DataFile" /> property.</exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.CanDelete" /> property is <see langword="false" />. - or -A design-time relative path was not mapped correctly by the designer before using an instance of the <see cref="T:System.Web.UI.WebControls.AccessDataSource" /> control.</exception>
		// Token: 0x06003DDB RID: 15835 RVA: 0x000C6ADC File Offset: 0x000C4CDC
		protected override int ExecuteDelete(IDictionary keys, IDictionary oldValues)
		{
			if (!this.CanDelete)
			{
				throw new NotSupportedException(SR.GetString("SqlDataSourceView_DeleteNotSupported", new object[] { this._owner.ID }));
			}
			DbConnection dbConnection = this._owner.CreateConnection(this._owner.ConnectionString);
			if (dbConnection == null)
			{
				throw new InvalidOperationException(SR.GetString("SqlDataSourceView_CouldNotCreateConnection", new object[] { this._owner.ID }));
			}
			string oldValuesParameterFormatString = this.OldValuesParameterFormatString;
			DbCommand dbCommand = this._owner.CreateCommand(this.DeleteCommand, dbConnection);
			this.InitializeParameters(dbCommand, this.DeleteParameters, oldValues);
			this.AddParameters(dbCommand, this.DeleteParameters, keys, null, oldValuesParameterFormatString);
			if (this.ConflictDetection == ConflictOptions.CompareAllValues)
			{
				if (oldValues == null || oldValues.Count == 0)
				{
					throw new InvalidOperationException(SR.GetString("SqlDataSourceView_Pessimistic", new object[]
					{
						SR.GetString("DataSourceView_delete"),
						this._owner.ID,
						"values"
					}));
				}
				this.AddParameters(dbCommand, this.DeleteParameters, oldValues, null, oldValuesParameterFormatString);
			}
			dbCommand.CommandType = SqlDataSourceView.GetCommandType(this.DeleteCommandType);
			SqlDataSourceCommandEventArgs e = new SqlDataSourceCommandEventArgs(dbCommand);
			this.OnDeleting(e);
			if (e.Cancel)
			{
				return 0;
			}
			this.ReplaceNullValues(dbCommand);
			return this.ExecuteDbCommand(dbCommand, DataSourceOperation.Delete);
		}

		/// <summary>Performs an insert operation using the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.InsertCommand" /> SQL string, any parameters that are specified in the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.InsertParameters" /> collection, and the values that are in the specified <paramref name="values" /> collection.</summary>
		/// <param name="values">An <see cref="T:System.Collections.IDictionary" /> of values used with the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.InsertCommand" /> property to perform the insert database operation. If there are no parameters associated with the query or if the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.InsertCommand" /> property is not a parameterized SQL query, pass <see langword="null" />.</param>
		/// <returns>A value that represents the number of rows inserted into the underlying database.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> cannot establish a connection with the underlying data source. </exception>
		/// <exception cref="T:System.Web.HttpException">The current user does not have the correct permissions to gain access to the database.</exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.CanInsert" /> property is <see langword="false" />. </exception>
		// Token: 0x06003DDC RID: 15836 RVA: 0x000C6C20 File Offset: 0x000C4E20
		protected override int ExecuteInsert(IDictionary values)
		{
			if (!this.CanInsert)
			{
				throw new NotSupportedException(SR.GetString("SqlDataSourceView_InsertNotSupported", new object[] { this._owner.ID }));
			}
			DbConnection dbConnection = this._owner.CreateConnection(this._owner.ConnectionString);
			if (dbConnection == null)
			{
				throw new InvalidOperationException(SR.GetString("SqlDataSourceView_CouldNotCreateConnection", new object[] { this._owner.ID }));
			}
			DbCommand dbCommand = this._owner.CreateCommand(this.InsertCommand, dbConnection);
			this.InitializeParameters(dbCommand, this.InsertParameters, null);
			this.AddParameters(dbCommand, this.InsertParameters, values, null, null);
			dbCommand.CommandType = SqlDataSourceView.GetCommandType(this.InsertCommandType);
			SqlDataSourceCommandEventArgs e = new SqlDataSourceCommandEventArgs(dbCommand);
			this.OnInserting(e);
			if (e.Cancel)
			{
				return 0;
			}
			this.ReplaceNullValues(dbCommand);
			return this.ExecuteDbCommand(dbCommand, DataSourceOperation.Insert);
		}

		/// <summary>Retrieves data from the underlying database using the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.SelectCommand" /> SQL string and any parameters that are in the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.SelectParameters" /> collection.</summary>
		/// <param name="arguments">A <see cref="T:System.Web.UI.DataSourceSelectArguments" /> object used to request operations on the data beyond basic data retrieval.</param>
		/// <returns>An <see cref="T:System.Collections.IEnumerable" /> list of data rows.</returns>
		/// <exception cref="T:System.NotSupportedException">The <paramref name="arguments" /> passed to the <see cref="M:System.Web.UI.WebControls.SqlDataSourceView.ExecuteSelect(System.Web.UI.DataSourceSelectArguments)" /> method specify that the data source should perform some additional work while retrieving data to enable paging or sorting through the retrieved data, but the data source control does not support the requested capability.- or -Caching is enabled but the <see cref="P:System.Web.UI.WebControls.SqlDataSource.DataSourceMode" /> property of the data source is not set to <see cref="F:System.Web.UI.WebControls.SqlDataSourceMode.DataSet" />.- or -The <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.SortParameterName" /> property is set but <see cref="P:System.Data.SqlClient.SqlCommand.CommandType" /> is not set to <see cref="F:System.Data.CommandType.StoredProcedure" />. </exception>
		/// <exception cref="T:System.InvalidOperationException">The data source cannot create a database connection.- or -Caching is enabled but the internal cache and command types do not match.</exception>
		// Token: 0x06003DDD RID: 15837 RVA: 0x000C6D00 File Offset: 0x000C4F00
		protected internal override IEnumerable ExecuteSelect(DataSourceSelectArguments arguments)
		{
			if (this.SelectCommand.Length == 0)
			{
				return null;
			}
			DbConnection dbConnection = this._owner.CreateConnection(this._owner.ConnectionString);
			if (dbConnection == null)
			{
				throw new InvalidOperationException(SR.GetString("SqlDataSourceView_CouldNotCreateConnection", new object[] { this._owner.ID }));
			}
			DataSourceCache cache = this._owner.Cache;
			bool flag = cache != null && cache.Enabled;
			string text = arguments.SortExpression;
			if (this.CanPage)
			{
				arguments.AddSupportedCapabilities(DataSourceCapabilities.Page);
			}
			if (this.CanSort)
			{
				arguments.AddSupportedCapabilities(DataSourceCapabilities.Sort);
			}
			if (this.CanRetrieveTotalRowCount)
			{
				arguments.AddSupportedCapabilities(DataSourceCapabilities.RetrieveTotalRowCount);
			}
			if (flag)
			{
				if (this._owner.DataSourceMode != SqlDataSourceMode.DataSet)
				{
					throw new NotSupportedException(SR.GetString("SqlDataSourceView_CacheNotSupported", new object[] { this._owner.ID }));
				}
				arguments.RaiseUnsupportedCapabilitiesError(this);
				DataSet dataSet = this._owner.LoadDataFromCache(0, -1) as DataSet;
				if (dataSet != null)
				{
					IOrderedDictionary values = this.FilterParameters.GetValues(this._context, this._owner);
					if (this.FilterExpression.Length > 0)
					{
						SqlDataSourceFilteringEventArgs e = new SqlDataSourceFilteringEventArgs(values);
						this.OnFiltering(e);
						if (e.Cancel)
						{
							return null;
						}
					}
					return FilteredDataSetHelper.CreateFilteredDataView(dataSet.Tables[0], text, this.FilterExpression, values);
				}
			}
			DbCommand dbCommand = this._owner.CreateCommand(this.SelectCommand, dbConnection);
			this.InitializeParameters(dbCommand, this.SelectParameters, null);
			dbCommand.CommandType = SqlDataSourceView.GetCommandType(this.SelectCommandType);
			SqlDataSourceSelectingEventArgs e2 = new SqlDataSourceSelectingEventArgs(dbCommand, arguments);
			this.OnSelecting(e2);
			if (e2.Cancel)
			{
				return null;
			}
			string sortParameterName = this.SortParameterName;
			if (sortParameterName.Length > 0)
			{
				if (dbCommand.CommandType != CommandType.StoredProcedure)
				{
					throw new NotSupportedException(SR.GetString("SqlDataSourceView_SortParameterRequiresStoredProcedure", new object[] { this._owner.ID }));
				}
				dbCommand.Parameters.Add(this._owner.CreateParameter(this.ParameterPrefix + sortParameterName, text));
				arguments.SortExpression = string.Empty;
			}
			arguments.RaiseUnsupportedCapabilitiesError(this);
			text = arguments.SortExpression;
			if (this.CancelSelectOnNullParameter)
			{
				int count = dbCommand.Parameters.Count;
				for (int i = 0; i < count; i++)
				{
					DbParameter dbParameter = dbCommand.Parameters[i];
					if (dbParameter != null && dbParameter.Value == null && (dbParameter.Direction == ParameterDirection.Input || dbParameter.Direction == ParameterDirection.InputOutput))
					{
						return null;
					}
				}
			}
			this.ReplaceNullValues(dbCommand);
			IEnumerable enumerable = null;
			SqlDataSourceMode dataSourceMode = this._owner.DataSourceMode;
			if (dataSourceMode != SqlDataSourceMode.DataReader)
			{
				if (dataSourceMode == SqlDataSourceMode.DataSet)
				{
					SqlCacheDependency sqlCacheDependency = null;
					if (flag && cache is SqlDataSourceCache)
					{
						SqlDataSourceCache sqlDataSourceCache = (SqlDataSourceCache)cache;
						if (string.Equals(sqlDataSourceCache.SqlCacheDependency, "CommandNotification", StringComparison.OrdinalIgnoreCase))
						{
							if (!(dbCommand is SqlCommand))
							{
								throw new InvalidOperationException(SR.GetString("SqlDataSourceView_CommandNotificationNotSupported", new object[] { this._owner.ID }));
							}
							sqlCacheDependency = new SqlCacheDependency((SqlCommand)dbCommand);
						}
					}
					DbDataAdapter dbDataAdapter = this._owner.CreateDataAdapter(dbCommand);
					DataSet dataSet2 = new DataSet();
					int num = 0;
					bool flag2 = false;
					try
					{
						num = dbDataAdapter.Fill(dataSet2, base.Name);
						flag2 = true;
						SqlDataSourceStatusEventArgs e3 = new SqlDataSourceStatusEventArgs(dbCommand, num, null);
						this.OnSelected(e3);
					}
					catch (Exception ex)
					{
						if (!flag2)
						{
							SqlDataSourceStatusEventArgs e4 = new SqlDataSourceStatusEventArgs(dbCommand, num, ex);
							this.OnSelected(e4);
							if (!e4.ExceptionHandled)
							{
								throw;
							}
						}
						else
						{
							bool flag3;
							ex = this.BuildCustomException(ex, DataSourceOperation.Select, dbCommand, out flag3);
							if (flag3)
							{
								throw ex;
							}
							throw;
						}
					}
					finally
					{
						if (dbConnection.State == ConnectionState.Open)
						{
							dbConnection.Close();
						}
					}
					DataTable dataTable = ((dataSet2.Tables.Count > 0) ? dataSet2.Tables[0] : null);
					if (flag && dataTable != null)
					{
						this._owner.SaveDataToCache(0, -1, dataSet2, sqlCacheDependency);
					}
					if (dataTable != null)
					{
						IOrderedDictionary values2 = this.FilterParameters.GetValues(this._context, this._owner);
						if (this.FilterExpression.Length > 0)
						{
							SqlDataSourceFilteringEventArgs e5 = new SqlDataSourceFilteringEventArgs(values2);
							this.OnFiltering(e5);
							if (e5.Cancel)
							{
								return null;
							}
						}
						enumerable = FilteredDataSetHelper.CreateFilteredDataView(dataTable, text, this.FilterExpression, values2);
					}
				}
			}
			else
			{
				if (this.FilterExpression.Length > 0)
				{
					throw new NotSupportedException(SR.GetString("SqlDataSourceView_FilterNotSupported", new object[] { this._owner.ID }));
				}
				if (text.Length > 0)
				{
					throw new NotSupportedException(SR.GetString("SqlDataSourceView_SortNotSupported", new object[] { this._owner.ID }));
				}
				bool flag4 = false;
				try
				{
					if (dbConnection.State != ConnectionState.Open)
					{
						dbConnection.Open();
					}
					enumerable = dbCommand.ExecuteReader(CommandBehavior.CloseConnection);
					flag4 = true;
					SqlDataSourceStatusEventArgs e6 = new SqlDataSourceStatusEventArgs(dbCommand, 0, null);
					this.OnSelected(e6);
				}
				catch (Exception ex2)
				{
					if (!flag4)
					{
						SqlDataSourceStatusEventArgs e7 = new SqlDataSourceStatusEventArgs(dbCommand, 0, ex2);
						this.OnSelected(e7);
						if (!e7.ExceptionHandled)
						{
							throw;
						}
					}
					else
					{
						bool flag5;
						ex2 = this.BuildCustomException(ex2, DataSourceOperation.Select, dbCommand, out flag5);
						if (flag5)
						{
							throw ex2;
						}
						throw;
					}
				}
			}
			return enumerable;
		}

		/// <summary>Performs an update operation using the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.UpdateCommand" /> SQL string, any parameters that are in the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.UpdateParameters" /> collection, and the values that are in the specified <paramref name="keys" />, <paramref name="values" />, and <paramref name="oldValues" /> collections.</summary>
		/// <param name="keys">An <see cref="T:System.Collections.IDictionary" /> of primary keys to use with the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.UpdateCommand" /> property to perform the update database operation. If there are no keys associated with the query or if the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.UpdateCommand" /> property is not a parameterized SQL query, pass <see langword="null" />.</param>
		/// <param name="values">An <see cref="T:System.Collections.IDictionary" /> of values to use with the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.UpdateCommand" /> property to perform the update database operation. If there are no parameters associated with the query or if the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.UpdateCommand" /> is not a parameterized SQL query, pass <see langword="null" />. </param>
		/// <param name="oldValues">An <see cref="T:System.Collections.IDictionary" /> that represents the original values in the database. If there are no parameters associated with the query or if the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.UpdateCommand" /> property is not a parameterized SQL query, pass <see langword="null" />.</param>
		/// <returns>A value that represents the number of rows updated in the underlying database.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> cannot establish a connection with the underlying data source. - or -The <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.ConflictDetection" /> property is set to the <see cref="F:System.Web.UI.ConflictOptions.CompareAllValues" /> value and no <paramref name="oldValues" /> parameters are passed.</exception>
		/// <exception cref="T:System.Web.HttpException">The current user does not have the correct permissions to gain access to the database.</exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.CanUpdate" /> property is <see langword="false" />. </exception>
		// Token: 0x06003DDE RID: 15838 RVA: 0x000C7244 File Offset: 0x000C5444
		protected override int ExecuteUpdate(IDictionary keys, IDictionary values, IDictionary oldValues)
		{
			if (!this.CanUpdate)
			{
				throw new NotSupportedException(SR.GetString("SqlDataSourceView_UpdateNotSupported", new object[] { this._owner.ID }));
			}
			DbConnection dbConnection = this._owner.CreateConnection(this._owner.ConnectionString);
			if (dbConnection == null)
			{
				throw new InvalidOperationException(SR.GetString("SqlDataSourceView_CouldNotCreateConnection", new object[] { this._owner.ID }));
			}
			string oldValuesParameterFormatString = this.OldValuesParameterFormatString;
			DbCommand dbCommand = this._owner.CreateCommand(this.UpdateCommand, dbConnection);
			this.InitializeParameters(dbCommand, this.UpdateParameters, keys);
			this.AddParameters(dbCommand, this.UpdateParameters, values, null, null);
			this.AddParameters(dbCommand, this.UpdateParameters, keys, null, oldValuesParameterFormatString);
			if (this.ConflictDetection == ConflictOptions.CompareAllValues)
			{
				if (oldValues == null || oldValues.Count == 0)
				{
					throw new InvalidOperationException(SR.GetString("SqlDataSourceView_Pessimistic", new object[]
					{
						SR.GetString("DataSourceView_update"),
						this._owner.ID,
						"oldValues"
					}));
				}
				this.AddParameters(dbCommand, this.UpdateParameters, oldValues, null, oldValuesParameterFormatString);
			}
			dbCommand.CommandType = SqlDataSourceView.GetCommandType(this.UpdateCommandType);
			SqlDataSourceCommandEventArgs e = new SqlDataSourceCommandEventArgs(dbCommand);
			this.OnUpdating(e);
			if (e.Cancel)
			{
				return 0;
			}
			this.ReplaceNullValues(dbCommand);
			return this.ExecuteDbCommand(dbCommand, DataSourceOperation.Update);
		}

		// Token: 0x06003DDF RID: 15839 RVA: 0x000C7398 File Offset: 0x000C5598
		private static CommandType GetCommandType(SqlDataSourceCommandType commandType)
		{
			if (commandType == SqlDataSourceCommandType.Text)
			{
				return CommandType.Text;
			}
			return CommandType.StoredProcedure;
		}

		// Token: 0x06003DE0 RID: 15840 RVA: 0x000C73A0 File Offset: 0x000C55A0
		private void InitializeParameters(DbCommand command, ParameterCollection parameters, IDictionary exclusionList)
		{
			string parameterPrefix = this.ParameterPrefix;
			IDictionary dictionary = null;
			if (exclusionList != null)
			{
				dictionary = new ListDictionary(StringComparer.OrdinalIgnoreCase);
				foreach (object obj in exclusionList)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					dictionary.Add(dictionaryEntry.Key, dictionaryEntry.Value);
				}
			}
			IOrderedDictionary values = parameters.GetValues(this._context, this._owner);
			for (int i = 0; i < parameters.Count; i++)
			{
				Parameter parameter = parameters[i];
				if (dictionary == null || !dictionary.Contains(parameter.Name))
				{
					DbParameter dbParameter = this._owner.CreateParameter(parameterPrefix + parameter.Name, values[i]);
					dbParameter.Direction = parameter.Direction;
					dbParameter.Size = parameter.Size;
					if (parameter.DbType != DbType.Object || (parameter.Type != TypeCode.Empty && parameter.Type != TypeCode.DBNull))
					{
						SqlParameter sqlParameter = dbParameter as SqlParameter;
						if (sqlParameter == null)
						{
							dbParameter.DbType = parameter.GetDatabaseType();
						}
						else
						{
							DbType databaseType = parameter.GetDatabaseType();
							if (databaseType != DbType.Date)
							{
								if (databaseType == DbType.Time)
								{
									sqlParameter.SqlDbType = SqlDbType.Time;
								}
								else
								{
									dbParameter.DbType = parameter.GetDatabaseType();
								}
							}
							else
							{
								sqlParameter.SqlDbType = SqlDbType.Date;
							}
						}
					}
					command.Parameters.Add(dbParameter);
				}
			}
		}

		/// <summary>Performs an insert operation using the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.InsertCommand" /> SQL string, any parameters that are specified in the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.InsertParameters" /> collection, and the values that are in the specified <paramref name="values" /> collection.</summary>
		/// <param name="values">An <see cref="T:System.Collections.IDictionary" /> of parameters for the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.InsertCommand" /> property to use to perform the insert database operation. If there are no parameters associated with the query or if the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.InsertCommand" /> is not a parameterized SQL query, pass <see langword="null" />. </param>
		/// <returns>A value that represents the number of rows inserted into the underlying database.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> cannot establish a connection with the underlying data source. </exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.CanInsert" /> property is <see langword="false" />. </exception>
		// Token: 0x06003DE1 RID: 15841 RVA: 0x000BC66A File Offset: 0x000BA86A
		public int Insert(IDictionary values)
		{
			return this.ExecuteInsert(values);
		}

		/// <summary>Restores the previously saved view state for the data source view.</summary>
		/// <param name="savedState">An object that represents the <see cref="T:System.Web.UI.WebControls.SqlDataSourceView" /> state to restore. </param>
		// Token: 0x06003DE2 RID: 15842 RVA: 0x000C7528 File Offset: 0x000C5728
		protected virtual void LoadViewState(object savedState)
		{
			if (savedState == null)
			{
				return;
			}
			Pair pair = (Pair)savedState;
			if (pair.First != null)
			{
				((IStateManager)this.SelectParameters).LoadViewState(pair.First);
			}
			if (pair.Second != null)
			{
				((IStateManager)this.FilterParameters).LoadViewState(pair.Second);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.SqlDataSourceView.Deleted" /> event after the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> control has completed a delete operation.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.SqlDataSourceStatusEventArgs" /> that contains the event data. </param>
		// Token: 0x06003DE3 RID: 15843 RVA: 0x000C7574 File Offset: 0x000C5774
		protected virtual void OnDeleted(SqlDataSourceStatusEventArgs e)
		{
			SqlDataSourceStatusEventHandler sqlDataSourceStatusEventHandler = base.Events[SqlDataSourceView.EventDeleted] as SqlDataSourceStatusEventHandler;
			if (sqlDataSourceStatusEventHandler != null)
			{
				sqlDataSourceStatusEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.SqlDataSourceView.Deleting" /> event before the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> control attempts a delete operation.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.SqlDataSourceCommandEventArgs" /> that contains the event data. </param>
		// Token: 0x06003DE4 RID: 15844 RVA: 0x000C75A4 File Offset: 0x000C57A4
		protected virtual void OnDeleting(SqlDataSourceCommandEventArgs e)
		{
			SqlDataSourceCommandEventHandler sqlDataSourceCommandEventHandler = base.Events[SqlDataSourceView.EventDeleting] as SqlDataSourceCommandEventHandler;
			if (sqlDataSourceCommandEventHandler != null)
			{
				sqlDataSourceCommandEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.SqlDataSourceView.Filtering" /> event before the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> control filters the results of a select operation.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.SqlDataSourceFilteringEventArgs" /> that contains the event data. </param>
		// Token: 0x06003DE5 RID: 15845 RVA: 0x000C75D4 File Offset: 0x000C57D4
		protected virtual void OnFiltering(SqlDataSourceFilteringEventArgs e)
		{
			SqlDataSourceFilteringEventHandler sqlDataSourceFilteringEventHandler = base.Events[SqlDataSourceView.EventFiltering] as SqlDataSourceFilteringEventHandler;
			if (sqlDataSourceFilteringEventHandler != null)
			{
				sqlDataSourceFilteringEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.SqlDataSourceView.Inserted" /> event after the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> control has completed an insert operation.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.SqlDataSourceStatusEventArgs" /> that contains the event data. </param>
		// Token: 0x06003DE6 RID: 15846 RVA: 0x000C7604 File Offset: 0x000C5804
		protected virtual void OnInserted(SqlDataSourceStatusEventArgs e)
		{
			SqlDataSourceStatusEventHandler sqlDataSourceStatusEventHandler = base.Events[SqlDataSourceView.EventInserted] as SqlDataSourceStatusEventHandler;
			if (sqlDataSourceStatusEventHandler != null)
			{
				sqlDataSourceStatusEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.SqlDataSourceView.Inserting" /> event before the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> control attempts an insert operation.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.SqlDataSourceCommandEventArgs" /> that contains the event data. </param>
		// Token: 0x06003DE7 RID: 15847 RVA: 0x000C7634 File Offset: 0x000C5834
		protected virtual void OnInserting(SqlDataSourceCommandEventArgs e)
		{
			SqlDataSourceCommandEventHandler sqlDataSourceCommandEventHandler = base.Events[SqlDataSourceView.EventInserting] as SqlDataSourceCommandEventHandler;
			if (sqlDataSourceCommandEventHandler != null)
			{
				sqlDataSourceCommandEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.SqlDataSourceView.Selected" /> event after the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> control has completed a data retrieval operation.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.SqlDataSourceStatusEventArgs" /> that contains the event data. </param>
		// Token: 0x06003DE8 RID: 15848 RVA: 0x000C7664 File Offset: 0x000C5864
		protected virtual void OnSelected(SqlDataSourceStatusEventArgs e)
		{
			SqlDataSourceStatusEventHandler sqlDataSourceStatusEventHandler = base.Events[SqlDataSourceView.EventSelected] as SqlDataSourceStatusEventHandler;
			if (sqlDataSourceStatusEventHandler != null)
			{
				sqlDataSourceStatusEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.SqlDataSourceView.Selecting" /> event before the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> control attempts a data retrieval operation.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.SqlDataSourceSelectingEventArgs" /> that contains the event data. </param>
		// Token: 0x06003DE9 RID: 15849 RVA: 0x000C7694 File Offset: 0x000C5894
		protected virtual void OnSelecting(SqlDataSourceSelectingEventArgs e)
		{
			SqlDataSourceSelectingEventHandler sqlDataSourceSelectingEventHandler = base.Events[SqlDataSourceView.EventSelecting] as SqlDataSourceSelectingEventHandler;
			if (sqlDataSourceSelectingEventHandler != null)
			{
				sqlDataSourceSelectingEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.SqlDataSourceView.Updated" /> event after the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> control has completed an update operation.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.SqlDataSourceStatusEventArgs" /> that contains the event data. </param>
		// Token: 0x06003DEA RID: 15850 RVA: 0x000C76C4 File Offset: 0x000C58C4
		protected virtual void OnUpdated(SqlDataSourceStatusEventArgs e)
		{
			SqlDataSourceStatusEventHandler sqlDataSourceStatusEventHandler = base.Events[SqlDataSourceView.EventUpdated] as SqlDataSourceStatusEventHandler;
			if (sqlDataSourceStatusEventHandler != null)
			{
				sqlDataSourceStatusEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.SqlDataSourceView.Updating" /> event before the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> control attempts an update operation.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.SqlDataSourceCommandEventArgs" /> that contains the event data. </param>
		// Token: 0x06003DEB RID: 15851 RVA: 0x000C76F4 File Offset: 0x000C58F4
		protected virtual void OnUpdating(SqlDataSourceCommandEventArgs e)
		{
			SqlDataSourceCommandEventHandler sqlDataSourceCommandEventHandler = base.Events[SqlDataSourceView.EventUpdating] as SqlDataSourceCommandEventHandler;
			if (sqlDataSourceCommandEventHandler != null)
			{
				sqlDataSourceCommandEventHandler(this, e);
			}
		}

		/// <summary>Compares the capabilities that are requested for an <see cref="M:System.Web.UI.WebControls.SqlDataSourceView.ExecuteSelect(System.Web.UI.DataSourceSelectArguments)" /> operation against those that the view supports and is called by the <see cref="M:System.Web.UI.DataSourceSelectArguments.RaiseUnsupportedCapabilitiesError(System.Web.UI.DataSourceView)" /> method.</summary>
		/// <param name="capability">One of the <see cref="T:System.Web.UI.DataSourceCapabilities" /> values that is compared against the capabilities that the view supports.</param>
		/// <exception cref="T:System.NotSupportedException">The data source does not have the selected <paramref name="capability" /> enabled.</exception>
		// Token: 0x06003DEC RID: 15852 RVA: 0x000C7724 File Offset: 0x000C5924
		protected internal override void RaiseUnsupportedCapabilityError(DataSourceCapabilities capability)
		{
			if (!this.CanPage && (capability & DataSourceCapabilities.Page) != DataSourceCapabilities.None)
			{
				throw new NotSupportedException(SR.GetString("SqlDataSourceView_NoPaging", new object[] { this._owner.ID }));
			}
			if (!this.CanSort && (capability & DataSourceCapabilities.Sort) != DataSourceCapabilities.None)
			{
				throw new NotSupportedException(SR.GetString("SqlDataSourceView_NoSorting", new object[] { this._owner.ID }));
			}
			if (!this.CanRetrieveTotalRowCount && (capability & DataSourceCapabilities.RetrieveTotalRowCount) != DataSourceCapabilities.None)
			{
				throw new NotSupportedException(SR.GetString("SqlDataSourceView_NoRowCount", new object[] { this._owner.ID }));
			}
			base.RaiseUnsupportedCapabilityError(capability);
		}

		// Token: 0x06003DED RID: 15853 RVA: 0x000C77CC File Offset: 0x000C59CC
		private void ReplaceNullValues(DbCommand command)
		{
			int count = command.Parameters.Count;
			foreach (object obj in command.Parameters)
			{
				DbParameter dbParameter = (DbParameter)obj;
				if (dbParameter.Value == null)
				{
					dbParameter.Value = DBNull.Value;
				}
			}
		}

		/// <summary>Saves the changes to the view state for the  <see cref="T:System.Web.UI.WebControls.SqlDataSourceView" /> control since the time that the page was posted back to the server.</summary>
		/// <returns>The object that contains the changes to the <see cref="T:System.Web.UI.WebControls.SqlDataSourceView" /> view state; otherwise, <see langword="null" />, if there is no view state associated with the object.</returns>
		// Token: 0x06003DEE RID: 15854 RVA: 0x000C7840 File Offset: 0x000C5A40
		protected virtual object SaveViewState()
		{
			Pair pair = new Pair();
			pair.First = ((this._selectParameters != null) ? ((IStateManager)this._selectParameters).SaveViewState() : null);
			pair.Second = ((this._filterParameters != null) ? ((IStateManager)this._filterParameters).SaveViewState() : null);
			if (pair.First == null && pair.Second == null)
			{
				return null;
			}
			return pair;
		}

		/// <summary>Retrieves data from the underlying database using the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.SelectCommand" /> SQL string and any parameters that are in the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.SelectParameters" /> collection.</summary>
		/// <param name="arguments">A <see cref="T:System.Web.UI.DataSourceSelectArguments" /> used to request operations on the data beyond basic data retrieval.</param>
		/// <returns>An <see cref="T:System.Collections.IEnumerable" /> list of data rows.</returns>
		/// <exception cref="T:System.NotSupportedException">The <paramref name="selectArgs" /> passed to the <see cref="M:System.Web.UI.WebControls.SqlDataSourceView.Select(System.Web.UI.DataSourceSelectArguments)" /> method specify that the data source should perform some additional work while retrieving data to enable paging or sorting through the retrieved data, but the data source control does not support the requested capability.</exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> cannot establish a connection with the underlying data source. </exception>
		// Token: 0x06003DEF RID: 15855 RVA: 0x000B9054 File Offset: 0x000B7254
		public IEnumerable Select(DataSourceSelectArguments arguments)
		{
			return this.ExecuteSelect(arguments);
		}

		// Token: 0x06003DF0 RID: 15856 RVA: 0x000B98F0 File Offset: 0x000B7AF0
		private void SelectParametersChangedEventHandler(object o, EventArgs e)
		{
			this.OnDataSourceViewChanged(EventArgs.Empty);
		}

		/// <summary>Causes the <see cref="T:System.Web.UI.WebControls.SqlDataSourceView" /> object to track changes to its view state so that the changes can be stored in the <see cref="T:System.Web.UI.StateBag" /> object for the control and persisted across requests for the same page.</summary>
		// Token: 0x06003DF1 RID: 15857 RVA: 0x000C789E File Offset: 0x000C5A9E
		protected virtual void TrackViewState()
		{
			this._tracking = true;
			if (this._selectParameters != null)
			{
				((IStateManager)this._selectParameters).TrackViewState();
			}
			if (this._filterParameters != null)
			{
				((IStateManager)this._filterParameters).TrackViewState();
			}
		}

		/// <summary>Performs an update operation using the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.UpdateCommand" /> SQL string, any parameters that are in the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.UpdateParameters" /> collection, and the values that are in the specified <paramref name="keys" />, <paramref name="values" />, and <paramref name="oldValues" /> collections.</summary>
		/// <param name="keys">An <see cref="T:System.Collections.IDictionary" /> of primary keys to use with the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.UpdateCommand" /> property to perform the update database operation. If there are no keys associated with the query or if the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.UpdateCommand" /> is not a parameterized SQL query, pass <see langword="null" />.</param>
		/// <param name="values">An <see cref="T:System.Collections.IDictionary" /> of values to use with the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.UpdateCommand" /> property to perform the update database operation. If there are no parameters associated with the query or if the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.UpdateCommand" /> is not a parameterized SQL query, pass <see langword="null" />. </param>
		/// <param name="oldValues">An <see cref="T:System.Collections.IDictionary" /> that represents the original values in the database. If there are no parameters associated with the query or if the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.UpdateCommand" /> is not a parameterized SQL query, pass <see langword="null" />.</param>
		/// <returns>A value that represents the number of rows updated in the underlying database.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> cannot establish a connection with the underlying data source. </exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.CanUpdate" /> property is <see langword="false" />. </exception>
		// Token: 0x06003DF2 RID: 15858 RVA: 0x000B905D File Offset: 0x000B725D
		public int Update(IDictionary keys, IDictionary values, IDictionary oldValues)
		{
			return this.ExecuteUpdate(keys, values, oldValues);
		}

		/// <summary>For a description of this member, see <see cref="P:System.Web.UI.IStateManager.IsTrackingViewState" />.</summary>
		/// <returns>
		///     <see langword="true" />, if the data source view is marked to save its state; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001218 RID: 4632
		// (get) Token: 0x06003DF3 RID: 15859 RVA: 0x000C78CD File Offset: 0x000C5ACD
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this.IsTrackingViewState;
			}
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.IStateManager.LoadViewState(System.Object)" />.</summary>
		/// <param name="savedState">An object that represents the <see cref="T:System.Web.UI.WebControls.SqlDataSourceView" /> state to restore.</param>
		// Token: 0x06003DF4 RID: 15860 RVA: 0x000C78D5 File Offset: 0x000C5AD5
		void IStateManager.LoadViewState(object savedState)
		{
			this.LoadViewState(savedState);
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.IStateManager.SaveViewState" />.</summary>
		/// <returns>The object that contains the changes to the <see cref="T:System.Web.UI.WebControls.SqlDataSourceView" /> view state; otherwise, <see langword="null" />, if there is no view state associated with the object.</returns>
		// Token: 0x06003DF5 RID: 15861 RVA: 0x000C78DE File Offset: 0x000C5ADE
		object IStateManager.SaveViewState()
		{
			return this.SaveViewState();
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.IStateManager.TrackViewState" />.</summary>
		// Token: 0x06003DF6 RID: 15862 RVA: 0x000C78E6 File Offset: 0x000C5AE6
		void IStateManager.TrackViewState()
		{
			this.TrackViewState();
		}

		// Token: 0x040023C9 RID: 9161
		private const int MustDeclareVariableSqlExceptionNumber = 137;

		// Token: 0x040023CA RID: 9162
		private const int ProcedureExpectsParameterSqlExceptionNumber = 201;

		// Token: 0x040023CB RID: 9163
		private static readonly object EventDeleted = new object();

		// Token: 0x040023CC RID: 9164
		private static readonly object EventDeleting = new object();

		// Token: 0x040023CD RID: 9165
		private static readonly object EventFiltering = new object();

		// Token: 0x040023CE RID: 9166
		private static readonly object EventInserted = new object();

		// Token: 0x040023CF RID: 9167
		private static readonly object EventInserting = new object();

		// Token: 0x040023D0 RID: 9168
		private static readonly object EventSelected = new object();

		// Token: 0x040023D1 RID: 9169
		private static readonly object EventSelecting = new object();

		// Token: 0x040023D2 RID: 9170
		private static readonly object EventUpdated = new object();

		// Token: 0x040023D3 RID: 9171
		private static readonly object EventUpdating = new object();

		// Token: 0x040023D4 RID: 9172
		private HttpContext _context;

		// Token: 0x040023D5 RID: 9173
		private SqlDataSource _owner;

		// Token: 0x040023D6 RID: 9174
		private bool _tracking;

		// Token: 0x040023D7 RID: 9175
		private bool _cancelSelectOnNullParameter = true;

		// Token: 0x040023D8 RID: 9176
		private ConflictOptions _conflictDetection;

		// Token: 0x040023D9 RID: 9177
		private string _deleteCommand;

		// Token: 0x040023DA RID: 9178
		private SqlDataSourceCommandType _deleteCommandType;

		// Token: 0x040023DB RID: 9179
		private ParameterCollection _deleteParameters;

		// Token: 0x040023DC RID: 9180
		private string _filterExpression;

		// Token: 0x040023DD RID: 9181
		private ParameterCollection _filterParameters;

		// Token: 0x040023DE RID: 9182
		private string _insertCommand;

		// Token: 0x040023DF RID: 9183
		private SqlDataSourceCommandType _insertCommandType;

		// Token: 0x040023E0 RID: 9184
		private ParameterCollection _insertParameters;

		// Token: 0x040023E1 RID: 9185
		private string _oldValuesParameterFormatString;

		// Token: 0x040023E2 RID: 9186
		private string _selectCommand;

		// Token: 0x040023E3 RID: 9187
		private SqlDataSourceCommandType _selectCommandType;

		// Token: 0x040023E4 RID: 9188
		private ParameterCollection _selectParameters;

		// Token: 0x040023E5 RID: 9189
		private string _sortParameterName;

		// Token: 0x040023E6 RID: 9190
		private string _updateCommand;

		// Token: 0x040023E7 RID: 9191
		private SqlDataSourceCommandType _updateCommandType;

		// Token: 0x040023E8 RID: 9192
		private ParameterCollection _updateParameters;
	}
}
