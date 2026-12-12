using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Reflection;
using System.Web.Compilation;

namespace System.Web.UI.WebControls
{
	/// <summary>Supports the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> control and provides an interface for data-bound controls to perform data operations with business and data objects.</summary>
	// Token: 0x02000491 RID: 1169
	public class ObjectDataSourceView : DataSourceView, IStateManager
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> class.</summary>
		/// <param name="owner">The <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> that the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> is associated with. </param>
		/// <param name="name">A unique name for the data source view, within the scope of the data source control that owns it.</param>
		/// <param name="context">The current <see cref="T:System.Web.HttpContext" />.</param>
		// Token: 0x060039C0 RID: 14784 RVA: 0x000BAB3D File Offset: 0x000B8D3D
		public ObjectDataSourceView(ObjectDataSource owner, string name, HttpContext context)
			: base(owner, name)
		{
			this._owner = owner;
			this._context = context;
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> object that is associated with the current <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> control supports the delete operation.</summary>
		/// <returns>
		///     <see langword="true" />, if the operation is supported; otherwise, <see langword="false" />. Deletion is not supported, if the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.DeleteMethod" /> property is an empty string ("").</returns>
		// Token: 0x170010D2 RID: 4306
		// (get) Token: 0x060039C1 RID: 14785 RVA: 0x000BAB55 File Offset: 0x000B8D55
		public override bool CanDelete
		{
			get
			{
				return this.DeleteMethod.Length != 0;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> object that is associated with the current <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> control supports the insert operation.</summary>
		/// <returns>
		///     <see langword="true" />, if the operation is supported; otherwise, <see langword="false" />. Insertion is not supported, if the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.InsertMethod" /> property is an empty string.</returns>
		// Token: 0x170010D3 RID: 4307
		// (get) Token: 0x060039C2 RID: 14786 RVA: 0x000BAB65 File Offset: 0x000B8D65
		public override bool CanInsert
		{
			get
			{
				return this.InsertMethod.Length != 0;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> object that is associated with the current <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> control supports paging through the retrieved data.</summary>
		/// <returns>
		///     <see langword="true" />, if the <see cref="P:System.Web.UI.WebControls.ObjectDataSource.EnablePaging" /> value is set to <see langword="true" />; otherwise, <see langword="false" />. </returns>
		// Token: 0x170010D4 RID: 4308
		// (get) Token: 0x060039C3 RID: 14787 RVA: 0x000BAB75 File Offset: 0x000B8D75
		public override bool CanPage
		{
			get
			{
				return this.EnablePaging;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> object that is associated with the current <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> control supports retrieving the total number of data rows, in addition to the set of data.</summary>
		/// <returns>
		///     <see langword="true" />, if the operation is supported; otherwise, <see langword="false" />.</returns>
		// Token: 0x170010D5 RID: 4309
		// (get) Token: 0x060039C4 RID: 14788 RVA: 0x000BAB7D File Offset: 0x000B8D7D
		public override bool CanRetrieveTotalRowCount
		{
			get
			{
				return this.SelectCountMethod.Length > 0 || !this.EnablePaging;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> object that is associated with the current <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> control supports a sorted view on the underlying data source.</summary>
		/// <returns>
		///     <see langword="true" />.</returns>
		// Token: 0x170010D6 RID: 4310
		// (get) Token: 0x060039C5 RID: 14789 RVA: 0x000097B7 File Offset: 0x000079B7
		public override bool CanSort
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> object that is associated with the current <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> control supports the update operation.</summary>
		/// <returns>
		///     <see langword="true" />, if the operation is supported; otherwise, <see langword="false" />. Updating is not supported if the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.UpdateMethod" /> property is an empty string ("").</returns>
		// Token: 0x170010D7 RID: 4311
		// (get) Token: 0x060039C6 RID: 14790 RVA: 0x000BAB98 File Offset: 0x000B8D98
		public override bool CanUpdate
		{
			get
			{
				return this.UpdateMethod.Length != 0;
			}
		}

		/// <summary>Gets or sets a value that determines how the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> control performs updates and deletes when data in a row in the underlying data storage changes during the time of the operation.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.ConflictOptions" /> values. The default is the <see cref="F:System.Web.UI.ConflictOptions.OverwriteChanges" /> value.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The selected value is not one of the <see cref="T:System.Web.UI.ConflictOptions" /> values.</exception>
		// Token: 0x170010D8 RID: 4312
		// (get) Token: 0x060039C7 RID: 14791 RVA: 0x000BABA8 File Offset: 0x000B8DA8
		// (set) Token: 0x060039C8 RID: 14792 RVA: 0x000BABB0 File Offset: 0x000B8DB0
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

		/// <summary>Gets or sets a value indicating whether <see cref="T:System.Web.UI.WebControls.Parameter" /> values that are passed to an update, insert, or delete operation are automatically converted from <see langword="null" /> to the <see cref="F:System.DBNull.Value" /> value.</summary>
		/// <returns>
		///     <see langword="true" />, if <see langword="null" /> in <see cref="T:System.Web.UI.WebControls.Parameter" /> objects passed to the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> is automatically converted to the <see cref="F:System.DBNull.Value" /> value; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170010D9 RID: 4313
		// (get) Token: 0x060039C9 RID: 14793 RVA: 0x000BABD7 File Offset: 0x000B8DD7
		// (set) Token: 0x060039CA RID: 14794 RVA: 0x000BABDF File Offset: 0x000B8DDF
		public bool ConvertNullToDBNull
		{
			get
			{
				return this._convertNullToDBNull;
			}
			set
			{
				this._convertNullToDBNull = value;
			}
		}

		/// <summary>Gets or sets the name of a class that the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> control uses for a parameter in a data operation. The <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> control uses the specified class instead of the <see cref="T:System.Web.UI.WebControls.Parameter" /> objects that are in the various parameters collections.</summary>
		/// <returns>A partially or fully qualified class name that identifies the type of the object that the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> can use as a parameter for a <see cref="M:System.Web.UI.WebControls.ObjectDataSource.Insert" />, <see cref="M:System.Web.UI.WebControls.ObjectDataSource.Update" />, or <see cref="M:System.Web.UI.WebControls.ObjectDataSource.Delete" /> operation. The default is an empty string ("").</returns>
		// Token: 0x170010DA RID: 4314
		// (get) Token: 0x060039CB RID: 14795 RVA: 0x000BABE8 File Offset: 0x000B8DE8
		// (set) Token: 0x060039CC RID: 14796 RVA: 0x000BABFE File Offset: 0x000B8DFE
		public string DataObjectTypeName
		{
			get
			{
				if (this._dataObjectTypeName == null)
				{
					return string.Empty;
				}
				return this._dataObjectTypeName;
			}
			set
			{
				if (this.DataObjectTypeName != value)
				{
					this._dataObjectTypeName = value;
					this.OnDataSourceViewChanged(EventArgs.Empty);
				}
			}
		}

		/// <summary>Gets or sets the name of the method or function that the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> object invokes to delete data.</summary>
		/// <returns>A string that represents the name of the method or function that the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> uses to delete data. The default is an empty string ("").</returns>
		// Token: 0x170010DB RID: 4315
		// (get) Token: 0x060039CD RID: 14797 RVA: 0x000BAC20 File Offset: 0x000B8E20
		// (set) Token: 0x060039CE RID: 14798 RVA: 0x000BAC36 File Offset: 0x000B8E36
		public string DeleteMethod
		{
			get
			{
				if (this._deleteMethod == null)
				{
					return string.Empty;
				}
				return this._deleteMethod;
			}
			set
			{
				this._deleteMethod = value;
			}
		}

		/// <summary>Gets the parameters collection that contains the parameters that are used by the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.DeleteMethod" /> method.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.ParameterCollection" /> that contains the parameters used by the method specified by the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.DeleteMethod" /> property.</returns>
		// Token: 0x170010DC RID: 4316
		// (get) Token: 0x060039CF RID: 14799 RVA: 0x000BAC3F File Offset: 0x000B8E3F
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

		/// <summary>Gets or sets a value indicating whether the data source control supports paging through the set of data that it retrieves.</summary>
		/// <returns>
		///     <see langword="true" />, if the data source control supports paging through the data it retrieves; otherwise, <see langword="false" />.</returns>
		// Token: 0x170010DD RID: 4317
		// (get) Token: 0x060039D0 RID: 14800 RVA: 0x000BAC5A File Offset: 0x000B8E5A
		// (set) Token: 0x060039D1 RID: 14801 RVA: 0x000BAC62 File Offset: 0x000B8E62
		public bool EnablePaging
		{
			get
			{
				return this._enablePaging;
			}
			set
			{
				if (this.EnablePaging != value)
				{
					this._enablePaging = value;
					this.OnDataSourceViewChanged(EventArgs.Empty);
				}
			}
		}

		/// <summary>Gets or sets a filtering expression that is applied when the business object method that is identified by the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.SelectMethod" /> property is called.</summary>
		/// <returns>A string that represents a filtering expression applied when data is retrieved using the business object method identified by the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.SelectMethod" /> property.</returns>
		/// <exception cref="T:System.NotSupportedException">The <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.FilterExpression" /> property was set and the <see cref="M:System.Web.UI.WebControls.ObjectDataSourceView.Select(System.Web.UI.DataSourceSelectArguments)" /> method does not return a <see cref="T:System.Data.DataSet" />. </exception>
		// Token: 0x170010DE RID: 4318
		// (get) Token: 0x060039D2 RID: 14802 RVA: 0x000BAC7F File Offset: 0x000B8E7F
		// (set) Token: 0x060039D3 RID: 14803 RVA: 0x000BAC95 File Offset: 0x000B8E95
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

		/// <summary>Gets a collection of parameters that are associated with any parameter placeholders that are in the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.FilterExpression" /> string.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.ParameterCollection" /> that contains a set of parameters associated with any parameter placeholders found in the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.FilterExpression" /> property.</returns>
		/// <exception cref="T:System.NotSupportedException">The <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.FilterExpression" /> property was set and the <see cref="M:System.Web.UI.WebControls.ObjectDataSourceView.Select(System.Web.UI.DataSourceSelectArguments)" /> method does not return a <see cref="T:System.Data.DataSet" />. </exception>
		// Token: 0x170010DF RID: 4319
		// (get) Token: 0x060039D4 RID: 14804 RVA: 0x000BACB8 File Offset: 0x000B8EB8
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

		/// <summary>Gets or sets the name of the method or function that the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> object invokes to insert data.</summary>
		/// <returns>A string that represents the name of the method or function that the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> uses to insert data. The default value is an empty string ("").</returns>
		// Token: 0x170010E0 RID: 4320
		// (get) Token: 0x060039D5 RID: 14805 RVA: 0x000BAD08 File Offset: 0x000B8F08
		// (set) Token: 0x060039D6 RID: 14806 RVA: 0x000BAD1E File Offset: 0x000B8F1E
		public string InsertMethod
		{
			get
			{
				if (this._insertMethod == null)
				{
					return string.Empty;
				}
				return this._insertMethod;
			}
			set
			{
				this._insertMethod = value;
			}
		}

		/// <summary>Gets the parameters collection that contains the parameters that are used by the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.InsertMethod" /> method.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.ParameterCollection" /> that contains the parameters used by the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.InsertMethod" /> property.</returns>
		// Token: 0x170010E1 RID: 4321
		// (get) Token: 0x060039D7 RID: 14807 RVA: 0x000BAD27 File Offset: 0x000B8F27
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

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> object is saving changes to its view state.</summary>
		/// <returns>
		///     <see langword="true" />, if the data source view is marked to save its state; otherwise, <see langword="false" />.</returns>
		// Token: 0x170010E2 RID: 4322
		// (get) Token: 0x060039D8 RID: 14808 RVA: 0x000BAD42 File Offset: 0x000B8F42
		protected bool IsTrackingViewState
		{
			get
			{
				return this._tracking;
			}
		}

		/// <summary>Gets or sets the name of the data retrieval method parameter that is used to indicate the number of records to retrieve for data source paging support.</summary>
		/// <returns>The name of the method parameter used to indicate the number of records to retrieve. The default is "maximumRows".</returns>
		// Token: 0x170010E3 RID: 4323
		// (get) Token: 0x060039D9 RID: 14809 RVA: 0x000BAD4A File Offset: 0x000B8F4A
		// (set) Token: 0x060039DA RID: 14810 RVA: 0x000BAD60 File Offset: 0x000B8F60
		public string MaximumRowsParameterName
		{
			get
			{
				if (this._maximumRowsParameterName == null)
				{
					return "maximumRows";
				}
				return this._maximumRowsParameterName;
			}
			set
			{
				if (this.MaximumRowsParameterName != value)
				{
					this._maximumRowsParameterName = value;
					this.OnDataSourceViewChanged(EventArgs.Empty);
				}
			}
		}

		/// <summary>Gets or sets a format string to apply to the names of the parameters for original values that are passed to the <see langword="Delete" /> or <see langword="Update" /> methods.</summary>
		/// <returns>A string that represents a format string applied to the names of any <paramref name="oldValues" /> passed to the <see cref="Overload:System.Web.UI.WebControls.ObjectDataSourceView.Delete" /> or <see cref="Overload:System.Web.UI.WebControls.ObjectDataSourceView.Update" /> method. The default is "{0}", which means the parameter name is simply the field name.</returns>
		// Token: 0x170010E4 RID: 4324
		// (get) Token: 0x060039DB RID: 14811 RVA: 0x000BAD82 File Offset: 0x000B8F82
		// (set) Token: 0x060039DC RID: 14812 RVA: 0x000BAD98 File Offset: 0x000B8F98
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

		/// <summary>Gets or sets the name of the method or function that the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> control invokes to retrieve a row count.</summary>
		/// <returns>A string that represents the name of the method or function that the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> uses to retrieve a row count. The default is an empty string (""). </returns>
		// Token: 0x170010E5 RID: 4325
		// (get) Token: 0x060039DD RID: 14813 RVA: 0x000BADAC File Offset: 0x000B8FAC
		// (set) Token: 0x060039DE RID: 14814 RVA: 0x000BADC2 File Offset: 0x000B8FC2
		public string SelectCountMethod
		{
			get
			{
				if (this._selectCountMethod == null)
				{
					return string.Empty;
				}
				return this._selectCountMethod;
			}
			set
			{
				if (this.SelectCountMethod != value)
				{
					this._selectCountMethod = value;
					this.OnDataSourceViewChanged(EventArgs.Empty);
				}
			}
		}

		/// <summary>Gets or sets the name of the method or function that the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> control invokes to retrieve data.</summary>
		/// <returns>A string that represents the name of the method or function that the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> uses to retrieve data. The default is an empty string ("").</returns>
		// Token: 0x170010E6 RID: 4326
		// (get) Token: 0x060039DF RID: 14815 RVA: 0x000BADE4 File Offset: 0x000B8FE4
		// (set) Token: 0x060039E0 RID: 14816 RVA: 0x000BADFA File Offset: 0x000B8FFA
		public string SelectMethod
		{
			get
			{
				if (this._selectMethod == null)
				{
					return string.Empty;
				}
				return this._selectMethod;
			}
			set
			{
				if (this.SelectMethod != value)
				{
					this._selectMethod = value;
					this.OnDataSourceViewChanged(EventArgs.Empty);
				}
			}
		}

		/// <summary>Gets the parameters collection containing the parameters that are used by the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.SelectMethod" /> method.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.ParameterCollection" /> that contains the parameters used by the method specified by the <see cref="P:System.Web.UI.WebControls.ObjectDataSource.SelectMethod" /> property.</returns>
		// Token: 0x170010E7 RID: 4327
		// (get) Token: 0x060039E1 RID: 14817 RVA: 0x000BAE1C File Offset: 0x000B901C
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

		/// <summary>Gets or sets the name of the data retrieval method parameter that is used to specify a sort expression for data source sorting support.</summary>
		/// <returns>The name of the method parameter used to indicate the parameter that accepts this sort expression value. The default is an empty string ("").</returns>
		// Token: 0x170010E8 RID: 4328
		// (get) Token: 0x060039E2 RID: 14818 RVA: 0x000BAE6C File Offset: 0x000B906C
		// (set) Token: 0x060039E3 RID: 14819 RVA: 0x000BAE82 File Offset: 0x000B9082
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

		/// <summary>Gets or sets the name of the data retrieval method parameter that is used to indicate the integer index of the first record to retrieve from the results set for data source paging support.</summary>
		/// <returns>The name of the business object method parameter used to indicate the first record to retrieve. The default is "startRowIndex".</returns>
		// Token: 0x170010E9 RID: 4329
		// (get) Token: 0x060039E4 RID: 14820 RVA: 0x000BAEA4 File Offset: 0x000B90A4
		// (set) Token: 0x060039E5 RID: 14821 RVA: 0x000BAEBA File Offset: 0x000B90BA
		public string StartRowIndexParameterName
		{
			get
			{
				if (this._startRowIndexParameterName == null)
				{
					return "startRowIndex";
				}
				return this._startRowIndexParameterName;
			}
			set
			{
				if (this.StartRowIndexParameterName != value)
				{
					this._startRowIndexParameterName = value;
					this.OnDataSourceViewChanged(EventArgs.Empty);
				}
			}
		}

		/// <summary>Gets or sets the name of the class that the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> control represents.</summary>
		/// <returns>A partially or fully qualified class name that identifies the type of the object that the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> represents. The default is an empty string.</returns>
		// Token: 0x170010EA RID: 4330
		// (get) Token: 0x060039E6 RID: 14822 RVA: 0x000BAEDC File Offset: 0x000B90DC
		// (set) Token: 0x060039E7 RID: 14823 RVA: 0x000BAEF2 File Offset: 0x000B90F2
		public string TypeName
		{
			get
			{
				if (this._typeName == null)
				{
					return string.Empty;
				}
				return this._typeName;
			}
			set
			{
				if (this.TypeName != value)
				{
					this._typeName = value;
					this.OnDataSourceViewChanged(EventArgs.Empty);
				}
			}
		}

		/// <summary>Gets or sets the name of the method or function that the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> object invokes to update data.</summary>
		/// <returns>A string that represents the name of the method or function that the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> uses to update data. The default is an empty string ("").</returns>
		// Token: 0x170010EB RID: 4331
		// (get) Token: 0x060039E8 RID: 14824 RVA: 0x000BAF14 File Offset: 0x000B9114
		// (set) Token: 0x060039E9 RID: 14825 RVA: 0x000BAF2A File Offset: 0x000B912A
		public string UpdateMethod
		{
			get
			{
				if (this._updateMethod == null)
				{
					return string.Empty;
				}
				return this._updateMethod;
			}
			set
			{
				this._updateMethod = value;
			}
		}

		/// <summary>Gets the parameters collection containing the parameters that are used by the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.UpdateMethod" /> method.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.ParameterCollection" /> that contains the parameters used by the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.UpdateMethod" /> property.</returns>
		// Token: 0x170010EC RID: 4332
		// (get) Token: 0x060039EA RID: 14826 RVA: 0x000BAF33 File Offset: 0x000B9133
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

		/// <summary>Gets a or sets a value that indicates what culture information is used when converting string values to actual property types in order to construct an object of the type indicated by <see cref="P:System.Web.UI.WebControls.ObjectDataSource.DataObjectTypeName" />.</summary>
		/// <returns>The culture information. The default value is <see cref="F:System.Web.UI.WebControls.ParsingCulture.Invariant" />.</returns>
		// Token: 0x170010ED RID: 4333
		// (get) Token: 0x060039EB RID: 14827 RVA: 0x000BAF4E File Offset: 0x000B914E
		// (set) Token: 0x060039EC RID: 14828 RVA: 0x000BAF56 File Offset: 0x000B9156
		public ParsingCulture ParsingCulture { get; set; }

		/// <summary>Occurs when a <see cref="Overload:System.Web.UI.WebControls.ObjectDataSourceView.Delete" /> operation has completed.</summary>
		// Token: 0x140000CD RID: 205
		// (add) Token: 0x060039ED RID: 14829 RVA: 0x000BAF5F File Offset: 0x000B915F
		// (remove) Token: 0x060039EE RID: 14830 RVA: 0x000BAF72 File Offset: 0x000B9172
		public event ObjectDataSourceStatusEventHandler Deleted
		{
			add
			{
				base.Events.AddHandler(ObjectDataSourceView.EventDeleted, value);
			}
			remove
			{
				base.Events.RemoveHandler(ObjectDataSourceView.EventDeleted, value);
			}
		}

		/// <summary>Occurs before a <see cref="Overload:System.Web.UI.WebControls.ObjectDataSourceView.Delete" /> operation.</summary>
		// Token: 0x140000CE RID: 206
		// (add) Token: 0x060039EF RID: 14831 RVA: 0x000BAF85 File Offset: 0x000B9185
		// (remove) Token: 0x060039F0 RID: 14832 RVA: 0x000BAF98 File Offset: 0x000B9198
		public event ObjectDataSourceMethodEventHandler Deleting
		{
			add
			{
				base.Events.AddHandler(ObjectDataSourceView.EventDeleting, value);
			}
			remove
			{
				base.Events.RemoveHandler(ObjectDataSourceView.EventDeleting, value);
			}
		}

		/// <summary>Occurs before a filter operation.</summary>
		// Token: 0x140000CF RID: 207
		// (add) Token: 0x060039F1 RID: 14833 RVA: 0x000BAFAB File Offset: 0x000B91AB
		// (remove) Token: 0x060039F2 RID: 14834 RVA: 0x000BAFBE File Offset: 0x000B91BE
		public event ObjectDataSourceFilteringEventHandler Filtering
		{
			add
			{
				base.Events.AddHandler(ObjectDataSourceView.EventFiltering, value);
			}
			remove
			{
				base.Events.RemoveHandler(ObjectDataSourceView.EventFiltering, value);
			}
		}

		/// <summary>Occurs when an <see cref="Overload:System.Web.UI.WebControls.ObjectDataSourceView.Insert" /> operation has completed.</summary>
		// Token: 0x140000D0 RID: 208
		// (add) Token: 0x060039F3 RID: 14835 RVA: 0x000BAFD1 File Offset: 0x000B91D1
		// (remove) Token: 0x060039F4 RID: 14836 RVA: 0x000BAFE4 File Offset: 0x000B91E4
		public event ObjectDataSourceStatusEventHandler Inserted
		{
			add
			{
				base.Events.AddHandler(ObjectDataSourceView.EventInserted, value);
			}
			remove
			{
				base.Events.RemoveHandler(ObjectDataSourceView.EventInserted, value);
			}
		}

		/// <summary>Occurs before an <see cref="Overload:System.Web.UI.WebControls.ObjectDataSourceView.Insert" /> operation.</summary>
		// Token: 0x140000D1 RID: 209
		// (add) Token: 0x060039F5 RID: 14837 RVA: 0x000BAFF7 File Offset: 0x000B91F7
		// (remove) Token: 0x060039F6 RID: 14838 RVA: 0x000BB00A File Offset: 0x000B920A
		public event ObjectDataSourceMethodEventHandler Inserting
		{
			add
			{
				base.Events.AddHandler(ObjectDataSourceView.EventInserting, value);
			}
			remove
			{
				base.Events.RemoveHandler(ObjectDataSourceView.EventInserting, value);
			}
		}

		/// <summary>Occurs after the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> object creates an instance of the type that is identified by the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.TypeName" /> property.</summary>
		// Token: 0x140000D2 RID: 210
		// (add) Token: 0x060039F7 RID: 14839 RVA: 0x000BB01D File Offset: 0x000B921D
		// (remove) Token: 0x060039F8 RID: 14840 RVA: 0x000BB030 File Offset: 0x000B9230
		public event ObjectDataSourceObjectEventHandler ObjectCreated
		{
			add
			{
				base.Events.AddHandler(ObjectDataSourceView.EventObjectCreated, value);
			}
			remove
			{
				base.Events.RemoveHandler(ObjectDataSourceView.EventObjectCreated, value);
			}
		}

		/// <summary>Occurs before the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> object creates an instance of the type that is identified by the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.TypeName" /> property.</summary>
		// Token: 0x140000D3 RID: 211
		// (add) Token: 0x060039F9 RID: 14841 RVA: 0x000BB043 File Offset: 0x000B9243
		// (remove) Token: 0x060039FA RID: 14842 RVA: 0x000BB056 File Offset: 0x000B9256
		public event ObjectDataSourceObjectEventHandler ObjectCreating
		{
			add
			{
				base.Events.AddHandler(ObjectDataSourceView.EventObjectCreating, value);
			}
			remove
			{
				base.Events.RemoveHandler(ObjectDataSourceView.EventObjectCreating, value);
			}
		}

		/// <summary>Occurs when the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> object discards an instance of an object that it has created. </summary>
		// Token: 0x140000D4 RID: 212
		// (add) Token: 0x060039FB RID: 14843 RVA: 0x000BB069 File Offset: 0x000B9269
		// (remove) Token: 0x060039FC RID: 14844 RVA: 0x000BB07C File Offset: 0x000B927C
		public event ObjectDataSourceDisposingEventHandler ObjectDisposing
		{
			add
			{
				base.Events.AddHandler(ObjectDataSourceView.EventObjectDisposing, value);
			}
			remove
			{
				base.Events.RemoveHandler(ObjectDataSourceView.EventObjectDisposing, value);
			}
		}

		/// <summary>Occurs when a data retrieval operation has completed.</summary>
		// Token: 0x140000D5 RID: 213
		// (add) Token: 0x060039FD RID: 14845 RVA: 0x000BB08F File Offset: 0x000B928F
		// (remove) Token: 0x060039FE RID: 14846 RVA: 0x000BB0A2 File Offset: 0x000B92A2
		public event ObjectDataSourceStatusEventHandler Selected
		{
			add
			{
				base.Events.AddHandler(ObjectDataSourceView.EventSelected, value);
			}
			remove
			{
				base.Events.RemoveHandler(ObjectDataSourceView.EventSelected, value);
			}
		}

		/// <summary>Occurs before a data retrieval operation.</summary>
		// Token: 0x140000D6 RID: 214
		// (add) Token: 0x060039FF RID: 14847 RVA: 0x000BB0B5 File Offset: 0x000B92B5
		// (remove) Token: 0x06003A00 RID: 14848 RVA: 0x000BB0C8 File Offset: 0x000B92C8
		public event ObjectDataSourceSelectingEventHandler Selecting
		{
			add
			{
				base.Events.AddHandler(ObjectDataSourceView.EventSelecting, value);
			}
			remove
			{
				base.Events.RemoveHandler(ObjectDataSourceView.EventSelecting, value);
			}
		}

		/// <summary>Occurs when an <see cref="Overload:System.Web.UI.WebControls.ObjectDataSourceView.Update" /> operation has completed.</summary>
		// Token: 0x140000D7 RID: 215
		// (add) Token: 0x06003A01 RID: 14849 RVA: 0x000BB0DB File Offset: 0x000B92DB
		// (remove) Token: 0x06003A02 RID: 14850 RVA: 0x000BB0EE File Offset: 0x000B92EE
		public event ObjectDataSourceStatusEventHandler Updated
		{
			add
			{
				base.Events.AddHandler(ObjectDataSourceView.EventUpdated, value);
			}
			remove
			{
				base.Events.RemoveHandler(ObjectDataSourceView.EventUpdated, value);
			}
		}

		/// <summary>Occurs before an <see cref="Overload:System.Web.UI.WebControls.ObjectDataSourceView.Update" /> operation.</summary>
		// Token: 0x140000D8 RID: 216
		// (add) Token: 0x06003A03 RID: 14851 RVA: 0x000BB101 File Offset: 0x000B9301
		// (remove) Token: 0x06003A04 RID: 14852 RVA: 0x000BB114 File Offset: 0x000B9314
		public event ObjectDataSourceMethodEventHandler Updating
		{
			add
			{
				base.Events.AddHandler(ObjectDataSourceView.EventUpdating, value);
			}
			remove
			{
				base.Events.RemoveHandler(ObjectDataSourceView.EventUpdating, value);
			}
		}

		// Token: 0x06003A05 RID: 14853 RVA: 0x000BB128 File Offset: 0x000B9328
		private object BuildDataObject(Type dataObjectType, IDictionary inputParameters)
		{
			object obj = Activator.CreateInstance(dataObjectType);
			PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(obj);
			foreach (object obj2 in inputParameters)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj2;
				string text = ((dictionaryEntry.Key == null) ? string.Empty : dictionaryEntry.Key.ToString());
				PropertyDescriptor propertyDescriptor = properties.Find(text, true);
				if (propertyDescriptor == null)
				{
					throw new InvalidOperationException(SR.GetString("ObjectDataSourceView_DataObjectPropertyNotFound", new object[]
					{
						text,
						this._owner.ID
					}));
				}
				if (propertyDescriptor.IsReadOnly)
				{
					throw new InvalidOperationException(SR.GetString("ObjectDataSourceView_DataObjectPropertyReadOnly", new object[]
					{
						text,
						this._owner.ID
					}));
				}
				object obj3 = ObjectDataSourceView.BuildObjectValue(dictionaryEntry.Value, propertyDescriptor.PropertyType, text, this.ParsingCulture);
				propertyDescriptor.SetValue(obj, obj3);
			}
			return obj;
		}

		// Token: 0x06003A06 RID: 14854 RVA: 0x000BB23C File Offset: 0x000B943C
		private static object BuildObjectValue(object value, Type destinationType, string paramName, ParsingCulture parsingCulture)
		{
			if (value != null && !destinationType.IsInstanceOfType(value))
			{
				Type type = destinationType;
				bool flag = false;
				if (destinationType.IsGenericType && destinationType.GetGenericTypeDefinition() == typeof(Nullable<>))
				{
					type = destinationType.GetGenericArguments()[0];
					flag = true;
				}
				else if (destinationType.IsByRef)
				{
					type = destinationType.GetElementType();
				}
				value = ObjectDataSourceView.ConvertType(value, type, paramName, parsingCulture);
				if (flag)
				{
					Type type2 = value.GetType();
					if (type != type2)
					{
						throw new InvalidOperationException(SR.GetString("ObjectDataSourceView_CannotConvertType", new object[]
						{
							paramName,
							type2.FullName,
							string.Format(CultureInfo.InvariantCulture, "Nullable<{0}>", new object[] { destinationType.GetGenericArguments()[0].FullName })
						}));
					}
				}
			}
			return value;
		}

		// Token: 0x06003A07 RID: 14855 RVA: 0x000BB304 File Offset: 0x000B9504
		private static object ConvertType(object value, Type type, string paramName, ParsingCulture parsingCulture)
		{
			string text = value as string;
			if (text != null)
			{
				TypeConverter converter = TypeDescriptor.GetConverter(type);
				if (converter != null)
				{
					try
					{
						if (parsingCulture == ParsingCulture.Current)
						{
							value = converter.ConvertFromString(null, CultureInfo.CurrentCulture, text);
						}
						else
						{
							value = converter.ConvertFromInvariantString(text);
						}
					}
					catch (NotSupportedException)
					{
						throw new InvalidOperationException(SR.GetString("ObjectDataSourceView_CannotConvertType", new object[]
						{
							paramName,
							typeof(string).FullName,
							type.FullName
						}));
					}
					catch (FormatException)
					{
						throw new InvalidOperationException(SR.GetString("ObjectDataSourceView_CannotConvertType", new object[]
						{
							paramName,
							typeof(string).FullName,
							type.FullName
						}));
					}
				}
			}
			return value;
		}

		// Token: 0x06003A08 RID: 14856 RVA: 0x000BB3D4 File Offset: 0x000B95D4
		private IEnumerable CreateEnumerableData(object dataObject, DataSourceSelectArguments arguments)
		{
			if (this.FilterExpression.Length > 0)
			{
				throw new NotSupportedException(SR.GetString("ObjectDataSourceView_FilterNotSupported", new object[] { this._owner.ID }));
			}
			if (!string.IsNullOrEmpty(arguments.SortExpression))
			{
				throw new NotSupportedException(SR.GetString("ObjectDataSourceView_SortNotSupportedOnIEnumerable", new object[] { this._owner.ID }));
			}
			IEnumerable enumerable = dataObject as IEnumerable;
			if (enumerable != null)
			{
				if (!this.EnablePaging && arguments.RetrieveTotalRowCount && this.SelectCountMethod.Length == 0)
				{
					ICollection collection = enumerable as ICollection;
					if (collection != null)
					{
						arguments.TotalRowCount = collection.Count;
					}
				}
				return enumerable;
			}
			if (arguments.RetrieveTotalRowCount && this.SelectCountMethod.Length == 0)
			{
				arguments.TotalRowCount = 1;
			}
			return new object[] { dataObject };
		}

		// Token: 0x06003A09 RID: 14857 RVA: 0x000BB4AC File Offset: 0x000B96AC
		private IEnumerable CreateFilteredDataView(DataTable dataTable, string sortExpression, string filterExpression)
		{
			IOrderedDictionary values = this.FilterParameters.GetValues(this._context, this._owner);
			if (filterExpression.Length > 0)
			{
				ObjectDataSourceFilteringEventArgs e = new ObjectDataSourceFilteringEventArgs(values);
				this.OnFiltering(e);
				if (e.Cancel)
				{
					return null;
				}
			}
			return FilteredDataSetHelper.CreateFilteredDataView(dataTable, sortExpression, filterExpression, values);
		}

		/// <summary>Performs a delete operation by calling the business object method that is identified by the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.DeleteMethod" /> property using the specified <paramref name="keys" /> and <paramref name="oldValues" /> collections.</summary>
		/// <param name="keys">A <see cref="T:System.Collections.IDictionary" /> of the key values used to identify the item to delete. These parameters are used with the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.DeleteMethod" /> property to perform the delete operation. If there are no parameters associated with the method, pass <see langword="null" />.</param>
		/// <param name="oldValues">A <see cref="T:System.Collections.IDictionary" /> that contains the additional non-key values used to match the item in the data source. Row values are passed to the method only if the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.ConflictDetection" /> property is set to the <see cref="F:System.Web.UI.ConflictOptions.CompareAllValues" /> field.</param>
		/// <returns>The number of rows deleted; otherwise, -1, if the number is not known.</returns>
		// Token: 0x06003A0A RID: 14858 RVA: 0x000BB4FB File Offset: 0x000B96FB
		public int Delete(IDictionary keys, IDictionary oldValues)
		{
			return this.ExecuteDelete(keys, oldValues);
		}

		/// <summary>Performs a delete operation using the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.DeleteMethod" /> method and the specified <paramref name="keys" /> and <paramref name="oldValues" /> collection.</summary>
		/// <param name="keys">A <see cref="T:System.Collections.IDictionary" /> of parameters used with the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.DeleteMethod" /> property to perform the delete operation. If there are no parameters associated with the method, pass <see langword="null" />.</param>
		/// <param name="oldValues">A <see cref="T:System.Collections.IDictionary" /> that contains row values that are evaluated, only if the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.ConflictDetection" /> property is set to the  <see cref="F:System.Web.UI.ConflictOptions.CompareAllValues" /> field.</param>
		/// <returns>The number of rows deleted; otherwise, -1, if the number is not known. For more information, see <see cref="Overload:System.Web.UI.WebControls.ObjectDataSourceView.Delete" />.</returns>
		/// <exception cref="T:System.NotSupportedException">The <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.CanDelete" /> property returns <see langword="false" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.ConflictDetection" /> property is set to the <see cref="F:System.Web.UI.ConflictOptions.CompareAllValues" /> value, and no values are passed in the <paramref name="oldValues" /> collection.</exception>
		// Token: 0x06003A0B RID: 14859 RVA: 0x000BB508 File Offset: 0x000B9708
		protected override int ExecuteDelete(IDictionary keys, IDictionary oldValues)
		{
			if (!this.CanDelete)
			{
				throw new NotSupportedException(SR.GetString("ObjectDataSourceView_DeleteNotSupported", new object[] { this._owner.ID }));
			}
			Type type = this.GetType(this.TypeName);
			Type type2 = this.TryGetDataObjectType();
			ObjectDataSourceView.ObjectDataSourceMethod objectDataSourceMethod;
			if (type2 != null)
			{
				IDictionary dictionary = new OrderedDictionary(StringComparer.OrdinalIgnoreCase);
				ObjectDataSourceView.MergeDictionaries(this.DeleteParameters, keys, dictionary);
				if (this.ConflictDetection == ConflictOptions.CompareAllValues)
				{
					if (oldValues == null)
					{
						throw new InvalidOperationException(SR.GetString("ObjectDataSourceView_Pessimistic", new object[]
						{
							SR.GetString("DataSourceView_delete"),
							this._owner.ID,
							"oldValues"
						}));
					}
					ObjectDataSourceView.MergeDictionaries(this.DeleteParameters, oldValues, dictionary);
				}
				object obj = this.BuildDataObject(type2, dictionary);
				objectDataSourceMethod = this.GetResolvedMethodData(type, this.DeleteMethod, type2, obj, null, DataSourceOperation.Delete);
				ObjectDataSourceMethodEventArgs e = new ObjectDataSourceMethodEventArgs(objectDataSourceMethod.Parameters);
				this.OnDeleting(e);
				if (e.Cancel)
				{
					return 0;
				}
			}
			else
			{
				IOrderedDictionary orderedDictionary = new OrderedDictionary(StringComparer.OrdinalIgnoreCase);
				string oldValuesParameterFormatString = this.OldValuesParameterFormatString;
				ObjectDataSourceView.MergeDictionaries(this.DeleteParameters, this.DeleteParameters.GetValues(this._context, this._owner), orderedDictionary);
				ObjectDataSourceView.MergeDictionaries(this.DeleteParameters, keys, orderedDictionary, oldValuesParameterFormatString);
				if (this.ConflictDetection == ConflictOptions.CompareAllValues)
				{
					if (oldValues == null)
					{
						throw new InvalidOperationException(SR.GetString("ObjectDataSourceView_Pessimistic", new object[]
						{
							SR.GetString("DataSourceView_delete"),
							this._owner.ID,
							"oldValues"
						}));
					}
					ObjectDataSourceView.MergeDictionaries(this.DeleteParameters, oldValues, orderedDictionary, oldValuesParameterFormatString);
				}
				ObjectDataSourceMethodEventArgs e2 = new ObjectDataSourceMethodEventArgs(orderedDictionary);
				this.OnDeleting(e2);
				if (e2.Cancel)
				{
					return 0;
				}
				objectDataSourceMethod = this.GetResolvedMethodData(type, this.DeleteMethod, orderedDictionary, DataSourceOperation.Delete);
			}
			ObjectDataSourceView.ObjectDataSourceResult objectDataSourceResult = this.InvokeMethod(objectDataSourceMethod);
			if (this._owner.Cache.Enabled)
			{
				this._owner.InvalidateCacheEntry();
			}
			this.OnDataSourceViewChanged(EventArgs.Empty);
			return objectDataSourceResult.AffectedRows;
		}

		/// <summary>Performs an insert operation by calling the business object method that is identified by the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.InsertMethod" /> property using the specified <paramref name="values" /> collection.</summary>
		/// <param name="values">A <see cref="T:System.Collections.IDictionary" /> of parameters used with the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.InsertMethod" /> property to perform the insert operation. If there are no parameters associated with the method, pass <see langword="null" />.</param>
		/// <returns>The number of rows inserted; otherwise, -1, if the number is not known. For more information, see <see cref="Overload:System.Web.UI.WebControls.ObjectDataSourceView.Insert" />.</returns>
		/// <exception cref="T:System.NotSupportedException">The <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.CanInsert" /> property returns <see langword="false" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///         <paramref name="values" /> is <see langword="null" /> or empty.</exception>
		// Token: 0x06003A0C RID: 14860 RVA: 0x000BB710 File Offset: 0x000B9910
		protected override int ExecuteInsert(IDictionary values)
		{
			if (!this.CanInsert)
			{
				throw new NotSupportedException(SR.GetString("ObjectDataSourceView_InsertNotSupported", new object[] { this._owner.ID }));
			}
			Type type = this.GetType(this.TypeName);
			Type type2 = this.TryGetDataObjectType();
			ObjectDataSourceView.ObjectDataSourceMethod objectDataSourceMethod;
			if (type2 != null)
			{
				if (values == null || values.Count == 0)
				{
					throw new InvalidOperationException(SR.GetString("ObjectDataSourceView_InsertRequiresValues", new object[] { this._owner.ID }));
				}
				IDictionary dictionary = new OrderedDictionary(StringComparer.OrdinalIgnoreCase);
				ObjectDataSourceView.MergeDictionaries(this.InsertParameters, values, dictionary);
				object obj = this.BuildDataObject(type2, dictionary);
				objectDataSourceMethod = this.GetResolvedMethodData(type, this.InsertMethod, type2, null, obj, DataSourceOperation.Insert);
				ObjectDataSourceMethodEventArgs e = new ObjectDataSourceMethodEventArgs(objectDataSourceMethod.Parameters);
				this.OnInserting(e);
				if (e.Cancel)
				{
					return 0;
				}
			}
			else
			{
				IOrderedDictionary orderedDictionary = new OrderedDictionary(StringComparer.OrdinalIgnoreCase);
				ObjectDataSourceView.MergeDictionaries(this.InsertParameters, this.InsertParameters.GetValues(this._context, this._owner), orderedDictionary);
				ObjectDataSourceView.MergeDictionaries(this.InsertParameters, values, orderedDictionary);
				ObjectDataSourceMethodEventArgs e2 = new ObjectDataSourceMethodEventArgs(orderedDictionary);
				this.OnInserting(e2);
				if (e2.Cancel)
				{
					return 0;
				}
				objectDataSourceMethod = this.GetResolvedMethodData(type, this.InsertMethod, orderedDictionary, DataSourceOperation.Insert);
			}
			ObjectDataSourceView.ObjectDataSourceResult objectDataSourceResult = this.InvokeMethod(objectDataSourceMethod);
			if (this._owner.Cache.Enabled)
			{
				this._owner.InvalidateCacheEntry();
			}
			this.OnDataSourceViewChanged(EventArgs.Empty);
			return objectDataSourceResult.AffectedRows;
		}

		/// <summary>Retrieves data from the object that is identified by the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.TypeName" /> property by calling the method that is identified by the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.SelectMethod" /> property and passing any values in the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.SelectParameters" /> collection.</summary>
		/// <param name="arguments">A <see cref="T:System.Web.UI.DataSourceSelectArguments" /> used to request operations on the data beyond basic data retrieval.</param>
		/// <returns>A <see cref="T:System.Collections.IEnumerable" /> list of data rows.</returns>
		/// <exception cref="T:System.NotSupportedException">The <paramref name="arguments" /> passed to the <see cref="M:System.Web.UI.WebControls.ObjectDataSourceView.ExecuteSelect(System.Web.UI.DataSourceSelectArguments)" /> method specify that the data source should perform some additional work while retrieving data to enable paging or sorting through the retrieved data, but the data source control does not support the requested capability.- or -The object returned by the <see cref="M:System.Web.UI.WebControls.ObjectDataSourceView.ExecuteSelect(System.Web.UI.DataSourceSelectArguments)" /> method is not a <see cref="T:System.Data.DataSet" /> or <see cref="T:System.Data.DataTable" />, and caching is enabled. Only <see cref="T:System.Data.DataSet" /> and <see cref="T:System.Data.DataTable" /> objects can be cached for the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> control.- or -Both caching and client impersonation are enabled. The <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> does not support caching when client impersonation is enabled.</exception>
		/// <exception cref="T:System.InvalidOperationException">The object returned by the <see cref="M:System.Web.UI.WebControls.ObjectDataSourceView.ExecuteSelect(System.Web.UI.DataSourceSelectArguments)" /> method is a <see cref="T:System.Data.DataSet" />, but has no tables in its <see cref="P:System.Data.DataSet.Tables" /> collection.- or - The <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.EnablePaging" /> property is set to <see langword="true" />, but the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.StartRowIndexParameterName" /> and <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.MaximumRowsParameterName" /> properties are not set.</exception>
		// Token: 0x06003A0D RID: 14861 RVA: 0x000BB894 File Offset: 0x000B9A94
		protected internal override IEnumerable ExecuteSelect(DataSourceSelectArguments arguments)
		{
			if (this.SelectMethod.Length == 0)
			{
				throw new InvalidOperationException(SR.GetString("ObjectDataSourceView_SelectNotSupported", new object[] { this._owner.ID }));
			}
			if (this.CanSort)
			{
				arguments.AddSupportedCapabilities(DataSourceCapabilities.Sort);
			}
			if (this.CanPage)
			{
				arguments.AddSupportedCapabilities(DataSourceCapabilities.Page);
			}
			if (this.CanRetrieveTotalRowCount)
			{
				arguments.AddSupportedCapabilities(DataSourceCapabilities.RetrieveTotalRowCount);
			}
			arguments.RaiseUnsupportedCapabilitiesError(this);
			IOrderedDictionary orderedDictionary = new OrderedDictionary(StringComparer.OrdinalIgnoreCase);
			IDictionary values = this.SelectParameters.GetValues(this._context, this._owner);
			foreach (object obj in values)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				orderedDictionary[dictionaryEntry.Key] = dictionaryEntry.Value;
			}
			bool enabled = this._owner.Cache.Enabled;
			if (enabled)
			{
				object obj2 = this._owner.LoadDataFromCache(arguments.StartRowIndex, arguments.MaximumRows);
				if (obj2 != null)
				{
					DataView dataView = obj2 as DataView;
					if (dataView != null)
					{
						if (arguments.RetrieveTotalRowCount && this.SelectCountMethod.Length == 0)
						{
							arguments.TotalRowCount = dataView.Count;
						}
						if (this.FilterExpression.Length > 0)
						{
							throw new NotSupportedException(SR.GetString("ObjectDataSourceView_FilterNotSupported", new object[] { this._owner.ID }));
						}
						if (string.IsNullOrEmpty(arguments.SortExpression))
						{
							return dataView;
						}
					}
					else
					{
						DataTable dataTable = FilteredDataSetHelper.GetDataTable(this._owner, obj2);
						if (dataTable != null)
						{
							this.ProcessPagingData(arguments, orderedDictionary);
							return this.CreateFilteredDataView(dataTable, arguments.SortExpression, this.FilterExpression);
						}
						IEnumerable enumerable = this.CreateEnumerableData(obj2, arguments);
						this.ProcessPagingData(arguments, orderedDictionary);
						return enumerable;
					}
				}
			}
			ObjectDataSourceSelectingEventArgs e = new ObjectDataSourceSelectingEventArgs(orderedDictionary, arguments, false);
			this.OnSelecting(e);
			if (e.Cancel)
			{
				return null;
			}
			OrderedDictionary orderedDictionary2 = new OrderedDictionary(orderedDictionary.Count);
			foreach (object obj3 in orderedDictionary)
			{
				DictionaryEntry dictionaryEntry2 = (DictionaryEntry)obj3;
				orderedDictionary2.Add(dictionaryEntry2.Key, dictionaryEntry2.Value);
			}
			string sortParameterName = this.SortParameterName;
			if (sortParameterName.Length > 0)
			{
				orderedDictionary[sortParameterName] = arguments.SortExpression;
				arguments.SortExpression = string.Empty;
			}
			if (this.EnablePaging)
			{
				string maximumRowsParameterName = this.MaximumRowsParameterName;
				string startRowIndexParameterName = this.StartRowIndexParameterName;
				if (string.IsNullOrEmpty(maximumRowsParameterName) || string.IsNullOrEmpty(startRowIndexParameterName))
				{
					throw new InvalidOperationException(SR.GetString("ObjectDataSourceView_MissingPagingSettings", new object[] { this._owner.ID }));
				}
				IDictionary dictionary = new OrderedDictionary(StringComparer.OrdinalIgnoreCase);
				dictionary[maximumRowsParameterName] = arguments.MaximumRows;
				dictionary[startRowIndexParameterName] = arguments.StartRowIndex;
				ObjectDataSourceView.MergeDictionaries(this.SelectParameters, dictionary, orderedDictionary);
			}
			Type type = this.GetType(this.TypeName);
			object obj4 = null;
			ObjectDataSourceView.ObjectDataSourceResult objectDataSourceResult = null;
			try
			{
				ObjectDataSourceView.ObjectDataSourceMethod resolvedMethodData = this.GetResolvedMethodData(type, this.SelectMethod, orderedDictionary, DataSourceOperation.Select);
				objectDataSourceResult = this.InvokeMethod(resolvedMethodData, false, ref obj4);
				if (objectDataSourceResult.ReturnValue == null)
				{
					return null;
				}
				if (arguments.RetrieveTotalRowCount && this.SelectCountMethod.Length > 0)
				{
					int num = -1;
					if (enabled)
					{
						num = this._owner.LoadTotalRowCountFromCache();
						if (num >= 0)
						{
							arguments.TotalRowCount = num;
						}
					}
					if (num < 0)
					{
						num = this.QueryTotalRowCount(orderedDictionary2, arguments, true, ref obj4);
						arguments.TotalRowCount = num;
						if (enabled)
						{
							this._owner.SaveTotalRowCountToCache(num);
						}
					}
				}
			}
			finally
			{
				if (obj4 != null)
				{
					this.ReleaseInstance(obj4);
				}
			}
			DataView dataView2 = objectDataSourceResult.ReturnValue as DataView;
			if (dataView2 != null)
			{
				if (arguments.RetrieveTotalRowCount && this.SelectCountMethod.Length == 0)
				{
					arguments.TotalRowCount = dataView2.Count;
				}
				if (this.FilterExpression.Length > 0)
				{
					throw new NotSupportedException(SR.GetString("ObjectDataSourceView_FilterNotSupported", new object[] { this._owner.ID }));
				}
				if (!string.IsNullOrEmpty(arguments.SortExpression))
				{
					if (enabled)
					{
						throw new NotSupportedException(SR.GetString("ObjectDataSourceView_CacheNotSupportedOnSortedDataView", new object[] { this._owner.ID }));
					}
					dataView2.Sort = arguments.SortExpression;
				}
				if (enabled)
				{
					this.SaveDataAndRowCountToCache(arguments, objectDataSourceResult.ReturnValue);
				}
				return dataView2;
			}
			else
			{
				DataTable dataTable2 = FilteredDataSetHelper.GetDataTable(this._owner, objectDataSourceResult.ReturnValue);
				if (dataTable2 != null)
				{
					if (arguments.RetrieveTotalRowCount && this.SelectCountMethod.Length == 0)
					{
						arguments.TotalRowCount = dataTable2.Rows.Count;
					}
					if (enabled)
					{
						this.SaveDataAndRowCountToCache(arguments, objectDataSourceResult.ReturnValue);
					}
					return this.CreateFilteredDataView(dataTable2, arguments.SortExpression, this.FilterExpression);
				}
				IEnumerable enumerable2 = this.CreateEnumerableData(objectDataSourceResult.ReturnValue, arguments);
				if (enabled)
				{
					if (enumerable2 is IDataReader)
					{
						throw new NotSupportedException(SR.GetString("ObjectDataSourceView_CacheNotSupportedOnIDataReader", new object[] { this._owner.ID }));
					}
					this.SaveDataAndRowCountToCache(arguments, enumerable2);
				}
				return enumerable2;
			}
			IEnumerable enumerable3;
			return enumerable3;
		}

		/// <summary>Performs an update operation by calling the method that is identified by the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.UpdateMethod" /> property and using any parameters that are supplied in the <paramref name="keys" />, <paramref name="values" />, or <paramref name="oldValues" /> collections.</summary>
		/// <param name="keys">A <see cref="T:System.Collections.IDictionary" /> of primary keys to use with the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.UpdateMethod" /> property to perform the update database operation. If there are no keys associated with the method, pass <see langword="null" />.</param>
		/// <param name="values">A <see cref="T:System.Collections.IDictionary" /> of values to be used with the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.UpdateMethod" /> to perform the update database operation. If there are no parameters associated with the method, pass <see langword="null" />. </param>
		/// <param name="oldValues">A <see cref="T:System.Collections.IDictionary" /> that represents the original values in the underlying data store. If there are no parameters associated with the query, pass <see langword="null" />.</param>
		/// <returns>The number of rows updated; or -1, if the number is not known. For more information, see <see cref="M:System.Web.UI.WebControls.ObjectDataSource.Update" />.</returns>
		/// <exception cref="T:System.NotSupportedException">The <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.CanInsert" /> property returns <see langword="false" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///         <paramref name="oldValues" /> is <see langword="null" /> or empty and <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.ConflictDetection" /> is set to <see cref="F:System.Web.UI.ConflictOptions.CompareAllValues" />.</exception>
		// Token: 0x06003A0E RID: 14862 RVA: 0x000BBDE4 File Offset: 0x000B9FE4
		protected override int ExecuteUpdate(IDictionary keys, IDictionary values, IDictionary oldValues)
		{
			if (!this.CanUpdate)
			{
				throw new NotSupportedException(SR.GetString("ObjectDataSourceView_UpdateNotSupported", new object[] { this._owner.ID }));
			}
			Type type = this.GetType(this.TypeName);
			Type type2 = this.TryGetDataObjectType();
			ObjectDataSourceView.ObjectDataSourceMethod objectDataSourceMethod;
			if (type2 != null)
			{
				if (this.ConflictDetection == ConflictOptions.CompareAllValues)
				{
					if (oldValues == null)
					{
						throw new InvalidOperationException(SR.GetString("ObjectDataSourceView_Pessimistic", new object[]
						{
							SR.GetString("DataSourceView_update"),
							this._owner.ID,
							"oldValues"
						}));
					}
					IDictionary dictionary = new OrderedDictionary(StringComparer.OrdinalIgnoreCase);
					ObjectDataSourceView.MergeDictionaries(this.UpdateParameters, oldValues, dictionary);
					ObjectDataSourceView.MergeDictionaries(this.UpdateParameters, keys, dictionary);
					ObjectDataSourceView.MergeDictionaries(this.UpdateParameters, values, dictionary);
					if (oldValues == null)
					{
						throw new InvalidOperationException(SR.GetString("ObjectDataSourceView_Pessimistic", new object[]
						{
							SR.GetString("DataSourceView_update"),
							this._owner.ID,
							"oldValues"
						}));
					}
					IDictionary dictionary2 = new OrderedDictionary(StringComparer.OrdinalIgnoreCase);
					ObjectDataSourceView.MergeDictionaries(this.UpdateParameters, oldValues, dictionary2);
					ObjectDataSourceView.MergeDictionaries(this.UpdateParameters, keys, dictionary2);
					object obj = this.BuildDataObject(type2, dictionary);
					object obj2 = this.BuildDataObject(type2, dictionary2);
					objectDataSourceMethod = this.GetResolvedMethodData(type, this.UpdateMethod, type2, obj2, obj, DataSourceOperation.Update);
				}
				else
				{
					IDictionary dictionary3 = new OrderedDictionary(StringComparer.OrdinalIgnoreCase);
					ObjectDataSourceView.MergeDictionaries(this.UpdateParameters, oldValues, dictionary3);
					ObjectDataSourceView.MergeDictionaries(this.UpdateParameters, keys, dictionary3);
					ObjectDataSourceView.MergeDictionaries(this.UpdateParameters, values, dictionary3);
					object obj3 = this.BuildDataObject(type2, dictionary3);
					objectDataSourceMethod = this.GetResolvedMethodData(type, this.UpdateMethod, type2, null, obj3, DataSourceOperation.Update);
				}
				ObjectDataSourceMethodEventArgs e = new ObjectDataSourceMethodEventArgs(objectDataSourceMethod.Parameters);
				this.OnUpdating(e);
				if (e.Cancel)
				{
					return 0;
				}
			}
			else
			{
				IOrderedDictionary orderedDictionary = new OrderedDictionary(StringComparer.OrdinalIgnoreCase);
				string oldValuesParameterFormatString = this.OldValuesParameterFormatString;
				IDictionary values2 = this.UpdateParameters.GetValues(this._context, this._owner);
				if (keys != null)
				{
					foreach (object obj4 in keys)
					{
						DictionaryEntry dictionaryEntry = (DictionaryEntry)obj4;
						if (values2.Contains(dictionaryEntry.Key))
						{
							values2.Remove(dictionaryEntry.Key);
						}
					}
				}
				ObjectDataSourceView.MergeDictionaries(this.UpdateParameters, values2, orderedDictionary);
				ObjectDataSourceView.MergeDictionaries(this.UpdateParameters, values, orderedDictionary);
				if (this.ConflictDetection == ConflictOptions.CompareAllValues)
				{
					ObjectDataSourceView.MergeDictionaries(this.UpdateParameters, oldValues, orderedDictionary, oldValuesParameterFormatString);
				}
				ObjectDataSourceView.MergeDictionaries(this.UpdateParameters, keys, orderedDictionary, oldValuesParameterFormatString);
				ObjectDataSourceMethodEventArgs e2 = new ObjectDataSourceMethodEventArgs(orderedDictionary);
				this.OnUpdating(e2);
				if (e2.Cancel)
				{
					return 0;
				}
				objectDataSourceMethod = this.GetResolvedMethodData(type, this.UpdateMethod, orderedDictionary, DataSourceOperation.Update);
			}
			ObjectDataSourceView.ObjectDataSourceResult objectDataSourceResult = this.InvokeMethod(objectDataSourceMethod);
			if (this._owner.Cache.Enabled)
			{
				this._owner.InvalidateCacheEntry();
			}
			this.OnDataSourceViewChanged(EventArgs.Empty);
			return objectDataSourceResult.AffectedRows;
		}

		// Token: 0x06003A0F RID: 14863 RVA: 0x000BC104 File Offset: 0x000BA304
		private static DataObjectMethodType GetMethodTypeFromOperation(DataSourceOperation operation)
		{
			switch (operation)
			{
			case DataSourceOperation.Delete:
				return DataObjectMethodType.Delete;
			case DataSourceOperation.Insert:
				return DataObjectMethodType.Insert;
			case DataSourceOperation.Select:
				return DataObjectMethodType.Select;
			case DataSourceOperation.Update:
				return DataObjectMethodType.Update;
			default:
				throw new ArgumentOutOfRangeException("operation");
			}
		}

		// Token: 0x06003A10 RID: 14864 RVA: 0x000BC130 File Offset: 0x000BA330
		private IDictionary GetOutputParameters(ParameterInfo[] parameters, object[] values)
		{
			IDictionary dictionary = new OrderedDictionary(StringComparer.OrdinalIgnoreCase);
			for (int i = 0; i < parameters.Length; i++)
			{
				ParameterInfo parameterInfo = parameters[i];
				if (parameterInfo.ParameterType.IsByRef)
				{
					dictionary[parameterInfo.Name] = values[i];
				}
			}
			return dictionary;
		}

		// Token: 0x06003A11 RID: 14865 RVA: 0x000BC178 File Offset: 0x000BA378
		private ObjectDataSourceView.ObjectDataSourceMethod GetResolvedMethodData(Type type, string methodName, Type dataObjectType, object oldDataObject, object newDataObject, DataSourceOperation operation)
		{
			MethodInfo[] methods = type.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy);
			MethodInfo methodInfo = null;
			ParameterInfo[] array = null;
			int num;
			if (oldDataObject == null)
			{
				num = 1;
			}
			else if (newDataObject == null)
			{
				num = 1;
			}
			else
			{
				num = 2;
			}
			foreach (MethodInfo methodInfo2 in methods)
			{
				if (string.Equals(methodName, methodInfo2.Name, StringComparison.OrdinalIgnoreCase) && !methodInfo2.IsGenericMethodDefinition)
				{
					ParameterInfo[] parameters = methodInfo2.GetParameters();
					int num2 = parameters.Length;
					if (num2 == num)
					{
						if (num == 1 && parameters[0].ParameterType == dataObjectType)
						{
							methodInfo = methodInfo2;
							array = parameters;
							break;
						}
						if (num == 2 && parameters[0].ParameterType == dataObjectType && parameters[1].ParameterType == dataObjectType)
						{
							methodInfo = methodInfo2;
							array = parameters;
							break;
						}
					}
				}
			}
			if (methodInfo == null)
			{
				throw new InvalidOperationException(SR.GetString("ObjectDataSourceView_MethodNotFoundForDataObject", new object[]
				{
					this._owner.ID,
					methodName,
					dataObjectType.FullName
				}));
			}
			OrderedDictionary orderedDictionary = new OrderedDictionary(2, StringComparer.OrdinalIgnoreCase);
			if (oldDataObject == null)
			{
				orderedDictionary.Add(array[0].Name, newDataObject);
			}
			else if (newDataObject == null)
			{
				orderedDictionary.Add(array[0].Name, oldDataObject);
			}
			else
			{
				string name = array[0].Name;
				string name2 = array[1].Name;
				string text = string.Format(CultureInfo.InvariantCulture, this.OldValuesParameterFormatString, new object[] { name });
				if (string.Equals(name2, text, StringComparison.OrdinalIgnoreCase))
				{
					orderedDictionary.Add(name, newDataObject);
					orderedDictionary.Add(name2, oldDataObject);
				}
				else
				{
					text = string.Format(CultureInfo.InvariantCulture, this.OldValuesParameterFormatString, new object[] { name2 });
					if (!string.Equals(name, text, StringComparison.OrdinalIgnoreCase))
					{
						throw new InvalidOperationException(SR.GetString("ObjectDataSourceView_NoOldValuesParams", new object[] { this._owner.ID }));
					}
					orderedDictionary.Add(name, oldDataObject);
					orderedDictionary.Add(name2, newDataObject);
				}
			}
			return new ObjectDataSourceView.ObjectDataSourceMethod(operation, type, methodInfo, orderedDictionary.AsReadOnly());
		}

		// Token: 0x06003A12 RID: 14866 RVA: 0x000BC384 File Offset: 0x000BA584
		private ObjectDataSourceView.ObjectDataSourceMethod GetResolvedMethodData(Type type, string methodName, IDictionary allParameters, DataSourceOperation operation)
		{
			bool flag = operation == DataSourceOperation.SelectCount;
			DataObjectMethodType dataObjectMethodType = DataObjectMethodType.Select;
			if (!flag)
			{
				dataObjectMethodType = ObjectDataSourceView.GetMethodTypeFromOperation(operation);
			}
			MethodInfo[] methods = type.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy);
			MethodInfo methodInfo = null;
			ParameterInfo[] array = null;
			int num = -1;
			bool flag2 = false;
			int count = allParameters.Count;
			foreach (MethodInfo methodInfo2 in methods)
			{
				if (string.Equals(methodName, methodInfo2.Name, StringComparison.OrdinalIgnoreCase) && !methodInfo2.IsGenericMethodDefinition)
				{
					ParameterInfo[] parameters = methodInfo2.GetParameters();
					int num2 = parameters.Length;
					if (num2 == count)
					{
						bool flag3 = false;
						foreach (ParameterInfo parameterInfo in parameters)
						{
							if (!allParameters.Contains(parameterInfo.Name))
							{
								flag3 = true;
								break;
							}
						}
						if (!flag3)
						{
							int num3 = 0;
							if (!flag)
							{
								DataObjectMethodAttribute dataObjectMethodAttribute = Attribute.GetCustomAttribute(methodInfo2, typeof(DataObjectMethodAttribute), true) as DataObjectMethodAttribute;
								if (dataObjectMethodAttribute != null && dataObjectMethodAttribute.MethodType == dataObjectMethodType)
								{
									if (dataObjectMethodAttribute.IsDefault)
									{
										num3 = 2;
									}
									else
									{
										num3 = 1;
									}
								}
							}
							if (num3 == num)
							{
								flag2 = true;
							}
							else if (num3 > num)
							{
								num = num3;
								flag2 = false;
								methodInfo = methodInfo2;
								array = parameters;
							}
						}
					}
				}
			}
			if (flag2)
			{
				throw new InvalidOperationException(SR.GetString("ObjectDataSourceView_MultipleOverloads", new object[] { this._owner.ID }));
			}
			if (!(methodInfo == null))
			{
				OrderedDictionary orderedDictionary = null;
				int num4 = array.Length;
				if (num4 > 0)
				{
					orderedDictionary = new OrderedDictionary(num4, StringComparer.OrdinalIgnoreCase);
					bool convertNullToDBNull = this.ConvertNullToDBNull;
					foreach (ParameterInfo parameterInfo2 in array)
					{
						string name = parameterInfo2.Name;
						object obj = allParameters[name];
						if (convertNullToDBNull && obj == null)
						{
							obj = DBNull.Value;
						}
						else
						{
							obj = ObjectDataSourceView.BuildObjectValue(obj, parameterInfo2.ParameterType, name, this.ParsingCulture);
						}
						orderedDictionary.Add(name, obj);
					}
				}
				return new ObjectDataSourceView.ObjectDataSourceMethod(operation, type, methodInfo, orderedDictionary);
			}
			if (count == 0)
			{
				throw new InvalidOperationException(SR.GetString("ObjectDataSourceView_MethodNotFoundNoParams", new object[]
				{
					this._owner.ID,
					methodName
				}));
			}
			string[] array4 = new string[count];
			allParameters.Keys.CopyTo(array4, 0);
			string text = string.Join(", ", array4);
			throw new InvalidOperationException(SR.GetString("ObjectDataSourceView_MethodNotFoundWithParams", new object[]
			{
				this._owner.ID,
				methodName,
				text
			}));
		}

		// Token: 0x06003A13 RID: 14867 RVA: 0x000BC5F0 File Offset: 0x000BA7F0
		private Type GetType(string typeName)
		{
			if (this.TypeName.Length == 0)
			{
				throw new InvalidOperationException(SR.GetString("ObjectDataSourceView_TypeNotSpecified", new object[] { this._owner.ID }));
			}
			Type type = BuildManager.GetType(this.TypeName, false, true);
			if (type == null)
			{
				throw new InvalidOperationException(SR.GetString("ObjectDataSourceView_TypeNotFound", new object[] { this._owner.ID }));
			}
			return type;
		}

		/// <summary>Performs an insert operation by calling the business object method that is identified by the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.InsertMethod" /> property using the specified <paramref name="values" /> collection.</summary>
		/// <param name="values">A <see cref="T:System.Collections.IDictionary" /> collection of parameters used with the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.InsertMethod" /> property to perform the insert operation. If there are no parameters associated with the method, pass <see langword="null" />.</param>
		/// <returns>The number of rows inserted; otherwise, -1, if the number is not known.</returns>
		/// <exception cref="T:System.NotSupportedException">The <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.CanInsert" /> property returns <see langword="false" />.</exception>
		// Token: 0x06003A14 RID: 14868 RVA: 0x000BC66A File Offset: 0x000BA86A
		public int Insert(IDictionary values)
		{
			return this.ExecuteInsert(values);
		}

		// Token: 0x06003A15 RID: 14869 RVA: 0x000BC674 File Offset: 0x000BA874
		private ObjectDataSourceView.ObjectDataSourceResult InvokeMethod(ObjectDataSourceView.ObjectDataSourceMethod method)
		{
			object obj = null;
			return this.InvokeMethod(method, true, ref obj);
		}

		// Token: 0x06003A16 RID: 14870 RVA: 0x000BC690 File Offset: 0x000BA890
		private ObjectDataSourceView.ObjectDataSourceResult InvokeMethod(ObjectDataSourceView.ObjectDataSourceMethod method, bool disposeInstance, ref object instance)
		{
			if (method.MethodInfo.IsStatic)
			{
				if (instance != null)
				{
					this.ReleaseInstance(instance);
				}
				instance = null;
			}
			else if (instance == null)
			{
				ObjectDataSourceEventArgs e = new ObjectDataSourceEventArgs(null);
				this.OnObjectCreating(e);
				if (e.ObjectInstance == null)
				{
					e.ObjectInstance = Activator.CreateInstance(method.Type);
					this.OnObjectCreated(e);
				}
				instance = e.ObjectInstance;
			}
			object obj = null;
			int num = -1;
			bool flag = false;
			object[] array = null;
			if (method.Parameters != null && method.Parameters.Count > 0)
			{
				array = new object[method.Parameters.Count];
				for (int i = 0; i < method.Parameters.Count; i++)
				{
					array[i] = method.Parameters[i];
				}
			}
			try
			{
				obj = method.MethodInfo.Invoke(instance, array);
			}
			catch (Exception ex)
			{
				IDictionary outputParameters = this.GetOutputParameters(method.MethodInfo.GetParameters(), array);
				ObjectDataSourceStatusEventArgs e2 = new ObjectDataSourceStatusEventArgs(obj, outputParameters, ex);
				flag = true;
				switch (method.Operation)
				{
				case DataSourceOperation.Delete:
					this.OnDeleted(e2);
					break;
				case DataSourceOperation.Insert:
					this.OnInserted(e2);
					break;
				case DataSourceOperation.Select:
					this.OnSelected(e2);
					break;
				case DataSourceOperation.Update:
					this.OnUpdated(e2);
					break;
				case DataSourceOperation.SelectCount:
					this.OnSelected(e2);
					break;
				}
				num = e2.AffectedRows;
				if (!e2.ExceptionHandled)
				{
					throw;
				}
			}
			finally
			{
				try
				{
					if (!flag)
					{
						IDictionary outputParameters2 = this.GetOutputParameters(method.MethodInfo.GetParameters(), array);
						ObjectDataSourceStatusEventArgs e3 = new ObjectDataSourceStatusEventArgs(obj, outputParameters2);
						switch (method.Operation)
						{
						case DataSourceOperation.Delete:
							this.OnDeleted(e3);
							break;
						case DataSourceOperation.Insert:
							this.OnInserted(e3);
							break;
						case DataSourceOperation.Select:
							this.OnSelected(e3);
							break;
						case DataSourceOperation.Update:
							this.OnUpdated(e3);
							break;
						case DataSourceOperation.SelectCount:
							this.OnSelected(e3);
							break;
						}
						num = e3.AffectedRows;
					}
				}
				finally
				{
					if (instance != null && disposeInstance)
					{
						this.ReleaseInstance(instance);
						instance = null;
					}
				}
			}
			return new ObjectDataSourceView.ObjectDataSourceResult(obj, num);
		}

		/// <summary>Restores previously saved view state for the data source view.</summary>
		/// <param name="savedState">An object that represents the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> state to restore.</param>
		// Token: 0x06003A17 RID: 14871 RVA: 0x000BC8C4 File Offset: 0x000BAAC4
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

		// Token: 0x06003A18 RID: 14872 RVA: 0x000BC90E File Offset: 0x000BAB0E
		private static void MergeDictionaries(ParameterCollection reference, IDictionary source, IDictionary destination)
		{
			ObjectDataSourceView.MergeDictionaries(reference, source, destination, null);
		}

		// Token: 0x06003A19 RID: 14873 RVA: 0x000BC91C File Offset: 0x000BAB1C
		private static void MergeDictionaries(ParameterCollection reference, IDictionary source, IDictionary destination, string parameterNameFormatString)
		{
			if (source != null)
			{
				foreach (object obj in source)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					object obj2 = dictionaryEntry.Value;
					Parameter parameter = null;
					string text = (string)dictionaryEntry.Key;
					if (parameterNameFormatString != null)
					{
						text = string.Format(CultureInfo.InvariantCulture, parameterNameFormatString, new object[] { text });
					}
					foreach (object obj3 in reference)
					{
						Parameter parameter2 = (Parameter)obj3;
						if (string.Equals(parameter2.Name, text, StringComparison.OrdinalIgnoreCase))
						{
							parameter = parameter2;
							break;
						}
					}
					if (parameter != null)
					{
						obj2 = parameter.GetValue(obj2, true);
					}
					destination[text] = obj2;
				}
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.ObjectDataSourceView.Deleted" /> event after the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> object has completed a delete operation.</summary>
		/// <param name="e">An  <see cref="T:System.Web.UI.WebControls.ObjectDataSourceStatusEventArgs" /> that contains the event data.</param>
		// Token: 0x06003A1A RID: 14874 RVA: 0x000BCA1C File Offset: 0x000BAC1C
		protected virtual void OnDeleted(ObjectDataSourceStatusEventArgs e)
		{
			ObjectDataSourceStatusEventHandler objectDataSourceStatusEventHandler = base.Events[ObjectDataSourceView.EventDeleted] as ObjectDataSourceStatusEventHandler;
			if (objectDataSourceStatusEventHandler != null)
			{
				objectDataSourceStatusEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.ObjectDataSourceView.Deleting" /> event before the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> object attempts a delete operation.</summary>
		/// <param name="e">An <see cref="T:System.Web.UI.WebControls.ObjectDataSourceMethodEventArgs" /> that contains the event data.</param>
		// Token: 0x06003A1B RID: 14875 RVA: 0x000BCA4C File Offset: 0x000BAC4C
		protected virtual void OnDeleting(ObjectDataSourceMethodEventArgs e)
		{
			ObjectDataSourceMethodEventHandler objectDataSourceMethodEventHandler = base.Events[ObjectDataSourceView.EventDeleting] as ObjectDataSourceMethodEventHandler;
			if (objectDataSourceMethodEventHandler != null)
			{
				objectDataSourceMethodEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.ObjectDataSourceView.Filtering" /> event before the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> object attempts a filtering operation.</summary>
		/// <param name="e">An <see cref="T:System.Web.UI.WebControls.ObjectDataSourceFilteringEventArgs" /> that contains the event data.</param>
		// Token: 0x06003A1C RID: 14876 RVA: 0x000BCA7C File Offset: 0x000BAC7C
		protected virtual void OnFiltering(ObjectDataSourceFilteringEventArgs e)
		{
			ObjectDataSourceFilteringEventHandler objectDataSourceFilteringEventHandler = base.Events[ObjectDataSourceView.EventFiltering] as ObjectDataSourceFilteringEventHandler;
			if (objectDataSourceFilteringEventHandler != null)
			{
				objectDataSourceFilteringEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.ObjectDataSourceView.Inserted" /> event after the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> object has completed an insert operation.</summary>
		/// <param name="e">An  <see cref="T:System.Web.UI.WebControls.ObjectDataSourceStatusEventArgs" /> that contains the event data.</param>
		// Token: 0x06003A1D RID: 14877 RVA: 0x000BCAAC File Offset: 0x000BACAC
		protected virtual void OnInserted(ObjectDataSourceStatusEventArgs e)
		{
			ObjectDataSourceStatusEventHandler objectDataSourceStatusEventHandler = base.Events[ObjectDataSourceView.EventInserted] as ObjectDataSourceStatusEventHandler;
			if (objectDataSourceStatusEventHandler != null)
			{
				objectDataSourceStatusEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.ObjectDataSourceView.Inserting" /> event before the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> object attempts an insert operation.</summary>
		/// <param name="e">An <see cref="T:System.Web.UI.WebControls.ObjectDataSourceMethodEventArgs" /> that contains the event data.</param>
		// Token: 0x06003A1E RID: 14878 RVA: 0x000BCADC File Offset: 0x000BACDC
		protected virtual void OnInserting(ObjectDataSourceMethodEventArgs e)
		{
			ObjectDataSourceMethodEventHandler objectDataSourceMethodEventHandler = base.Events[ObjectDataSourceView.EventInserting] as ObjectDataSourceMethodEventHandler;
			if (objectDataSourceMethodEventHandler != null)
			{
				objectDataSourceMethodEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.ObjectDataSourceView.ObjectCreated" /> event after the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> creates an instance of the object that is identified by the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.TypeName" /> property. </summary>
		/// <param name="e">An  <see cref="T:System.Web.UI.WebControls.ObjectDataSourceEventArgs" /> that contains the event data.</param>
		// Token: 0x06003A1F RID: 14879 RVA: 0x000BCB0C File Offset: 0x000BAD0C
		protected virtual void OnObjectCreated(ObjectDataSourceEventArgs e)
		{
			ObjectDataSourceObjectEventHandler objectDataSourceObjectEventHandler = base.Events[ObjectDataSourceView.EventObjectCreated] as ObjectDataSourceObjectEventHandler;
			if (objectDataSourceObjectEventHandler != null)
			{
				objectDataSourceObjectEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.ObjectDataSourceView.ObjectCreating" /> event before the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> object creates an instance of a business object to perform a data operation.</summary>
		/// <param name="e">An <see cref="T:System.Web.UI.WebControls.ObjectDataSourceEventArgs" /> that contains the event data.</param>
		// Token: 0x06003A20 RID: 14880 RVA: 0x000BCB3C File Offset: 0x000BAD3C
		protected virtual void OnObjectCreating(ObjectDataSourceEventArgs e)
		{
			ObjectDataSourceObjectEventHandler objectDataSourceObjectEventHandler = base.Events[ObjectDataSourceView.EventObjectCreating] as ObjectDataSourceObjectEventHandler;
			if (objectDataSourceObjectEventHandler != null)
			{
				objectDataSourceObjectEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.ObjectDataSourceView.ObjectDisposing" /> event before the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> object discards an instantiated type. </summary>
		/// <param name="e">An  <see cref="T:System.Web.UI.WebControls.ObjectDataSourceDisposingEventArgs" /> that contains the event data.</param>
		// Token: 0x06003A21 RID: 14881 RVA: 0x000BCB6C File Offset: 0x000BAD6C
		protected virtual void OnObjectDisposing(ObjectDataSourceDisposingEventArgs e)
		{
			ObjectDataSourceDisposingEventHandler objectDataSourceDisposingEventHandler = base.Events[ObjectDataSourceView.EventObjectDisposing] as ObjectDataSourceDisposingEventHandler;
			if (objectDataSourceDisposingEventHandler != null)
			{
				objectDataSourceDisposingEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.ObjectDataSourceView.Selected" /> event after the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> object has completed a data retrieval operation.</summary>
		/// <param name="e">An  <see cref="T:System.Web.UI.WebControls.ObjectDataSourceStatusEventArgs" /> that contains the event data. </param>
		// Token: 0x06003A22 RID: 14882 RVA: 0x000BCB9C File Offset: 0x000BAD9C
		protected virtual void OnSelected(ObjectDataSourceStatusEventArgs e)
		{
			ObjectDataSourceStatusEventHandler objectDataSourceStatusEventHandler = base.Events[ObjectDataSourceView.EventSelected] as ObjectDataSourceStatusEventHandler;
			if (objectDataSourceStatusEventHandler != null)
			{
				objectDataSourceStatusEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.ObjectDataSourceView.Selecting" /> event before the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> object attempts a data retrieval operation.</summary>
		/// <param name="e">An <see cref="T:System.Web.UI.WebControls.ObjectDataSourceSelectingEventArgs" /> that contains the event data.</param>
		// Token: 0x06003A23 RID: 14883 RVA: 0x000BCBCC File Offset: 0x000BADCC
		protected virtual void OnSelecting(ObjectDataSourceSelectingEventArgs e)
		{
			ObjectDataSourceSelectingEventHandler objectDataSourceSelectingEventHandler = base.Events[ObjectDataSourceView.EventSelecting] as ObjectDataSourceSelectingEventHandler;
			if (objectDataSourceSelectingEventHandler != null)
			{
				objectDataSourceSelectingEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.ObjectDataSourceView.Updated" /> event after the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> object has completed an update operation.</summary>
		/// <param name="e">An  <see cref="T:System.Web.UI.WebControls.ObjectDataSourceStatusEventArgs" /> that contains the event data.</param>
		// Token: 0x06003A24 RID: 14884 RVA: 0x000BCBFC File Offset: 0x000BADFC
		protected virtual void OnUpdated(ObjectDataSourceStatusEventArgs e)
		{
			ObjectDataSourceStatusEventHandler objectDataSourceStatusEventHandler = base.Events[ObjectDataSourceView.EventUpdated] as ObjectDataSourceStatusEventHandler;
			if (objectDataSourceStatusEventHandler != null)
			{
				objectDataSourceStatusEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.ObjectDataSourceView.Updating" /> event before the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> object attempts an update operation.</summary>
		/// <param name="e">An <see cref="T:System.Web.UI.WebControls.ObjectDataSourceMethodEventArgs" /> that contains the event data.</param>
		// Token: 0x06003A25 RID: 14885 RVA: 0x000BCC2C File Offset: 0x000BAE2C
		protected virtual void OnUpdating(ObjectDataSourceMethodEventArgs e)
		{
			ObjectDataSourceMethodEventHandler objectDataSourceMethodEventHandler = base.Events[ObjectDataSourceView.EventUpdating] as ObjectDataSourceMethodEventHandler;
			if (objectDataSourceMethodEventHandler != null)
			{
				objectDataSourceMethodEventHandler(this, e);
			}
		}

		// Token: 0x06003A26 RID: 14886 RVA: 0x000BCC5C File Offset: 0x000BAE5C
		private void ProcessPagingData(DataSourceSelectArguments arguments, IOrderedDictionary parameters)
		{
			if (arguments.RetrieveTotalRowCount)
			{
				int num = this._owner.LoadTotalRowCountFromCache();
				if (num >= 0)
				{
					arguments.TotalRowCount = num;
					return;
				}
				object obj = null;
				num = this.QueryTotalRowCount(parameters, arguments, true, ref obj);
				arguments.TotalRowCount = num;
				this._owner.SaveTotalRowCountToCache(num);
			}
		}

		// Token: 0x06003A27 RID: 14887 RVA: 0x000BCCAC File Offset: 0x000BAEAC
		private int QueryTotalRowCount(IOrderedDictionary mergedParameters, DataSourceSelectArguments arguments, bool disposeInstance, ref object instance)
		{
			if (this.SelectCountMethod.Length > 0)
			{
				ObjectDataSourceSelectingEventArgs e = new ObjectDataSourceSelectingEventArgs(mergedParameters, arguments, true);
				this.OnSelecting(e);
				if (e.Cancel)
				{
					return -1;
				}
				Type type = this.GetType(this.TypeName);
				ObjectDataSourceView.ObjectDataSourceMethod resolvedMethodData = this.GetResolvedMethodData(type, this.SelectCountMethod, mergedParameters, DataSourceOperation.SelectCount);
				ObjectDataSourceView.ObjectDataSourceResult objectDataSourceResult = this.InvokeMethod(resolvedMethodData, disposeInstance, ref instance);
				if (objectDataSourceResult.ReturnValue != null && objectDataSourceResult.ReturnValue is int)
				{
					return (int)objectDataSourceResult.ReturnValue;
				}
			}
			return -1;
		}

		// Token: 0x06003A28 RID: 14888 RVA: 0x000BCD2C File Offset: 0x000BAF2C
		private void ReleaseInstance(object instance)
		{
			ObjectDataSourceDisposingEventArgs e = new ObjectDataSourceDisposingEventArgs(instance);
			this.OnObjectDisposing(e);
			if (!e.Cancel)
			{
				IDisposable disposable = instance as IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
			}
		}

		// Token: 0x06003A29 RID: 14889 RVA: 0x000BCD60 File Offset: 0x000BAF60
		private void SaveDataAndRowCountToCache(DataSourceSelectArguments arguments, object data)
		{
			if (arguments.RetrieveTotalRowCount)
			{
				int num = this._owner.LoadTotalRowCountFromCache();
				if (num != arguments.TotalRowCount)
				{
					this._owner.SaveTotalRowCountToCache(arguments.TotalRowCount);
				}
			}
			this._owner.SaveDataToCache(arguments.StartRowIndex, arguments.MaximumRows, data);
		}

		/// <summary>Saves the changes to the view state for the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> object since the time when the page was posted back to the server.</summary>
		/// <returns>The object that contains the changes to the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> view state; otherwise <see langword="null" />, if there is no view state associated with the object.</returns>
		// Token: 0x06003A2A RID: 14890 RVA: 0x000BCDB4 File Offset: 0x000BAFB4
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

		/// <summary>Retrieves data from the object that is identified by the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.TypeName" /> property by calling the method that is identified by the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.SelectMethod" /> property and passing any values in the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.SelectParameters" /> collection.</summary>
		/// <param name="arguments">A <see cref="T:System.Web.UI.DataSourceSelectArguments" /> used to request operations on the data beyond basic data retrieval.</param>
		/// <returns>An <see cref="T:System.Collections.IEnumerable" /> list of data rows. For more information, see <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.SelectMethod" />.</returns>
		/// <exception cref="T:System.NotSupportedException">The <paramref name="arguments" /> passed to the <see cref="M:System.Web.UI.WebControls.ObjectDataSourceView.Select(System.Web.UI.DataSourceSelectArguments)" /> method specify that the data source should perform some additional work while retrieving data to enable paging or sorting through the retrieved data, but the data source control does not support the requested capability.</exception>
		// Token: 0x06003A2B RID: 14891 RVA: 0x000B9054 File Offset: 0x000B7254
		public IEnumerable Select(DataSourceSelectArguments arguments)
		{
			return this.ExecuteSelect(arguments);
		}

		// Token: 0x06003A2C RID: 14892 RVA: 0x000B98F0 File Offset: 0x000B7AF0
		private void SelectParametersChangedEventHandler(object o, EventArgs e)
		{
			this.OnDataSourceViewChanged(EventArgs.Empty);
		}

		/// <summary>Causes the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> object to track changes to its view state so that the changes can be stored in the <see cref="P:System.Web.UI.Control.ViewState" /> object for the control and persisted across requests for the same page.</summary>
		// Token: 0x06003A2D RID: 14893 RVA: 0x000BCE12 File Offset: 0x000BB012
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

		// Token: 0x06003A2E RID: 14894 RVA: 0x000BCE44 File Offset: 0x000BB044
		private Type TryGetDataObjectType()
		{
			string dataObjectTypeName = this.DataObjectTypeName;
			if (dataObjectTypeName.Length == 0)
			{
				return null;
			}
			Type type = BuildManager.GetType(dataObjectTypeName, false, true);
			if (type == null)
			{
				throw new InvalidOperationException(SR.GetString("ObjectDataSourceView_DataObjectTypeNotFound", new object[] { this._owner.ID }));
			}
			return type;
		}

		/// <summary>Performs an update operation by calling the method that is identified by the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.UpdateMethod" /> property and using any parameters that are supplied in the <paramref name="keys" />, <paramref name="values" />, or <paramref name="oldValues" /> collections.</summary>
		/// <param name="keys">A <see cref="T:System.Collections.IDictionary" /> of the key values used to identify the item to update. These parameters are used with the method specified by the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.UpdateMethod" /> property to perform the update operation. If there are no parameters associated with the method, pass <see langword="null" />.</param>
		/// <param name="values">A <see cref="T:System.Collections.IDictionary" /> of new values to apply to the data source. These parameters are used with the method specified by the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.UpdateMethod" /> property to perform the update database operation. If there are no parameters associated with the method, pass <see langword="null" />. </param>
		/// <param name="oldValues">A <see cref="T:System.Collections.IDictionary" /> that contains the additional non-key values used to match the item in the data source. Row values are passed to the delete method, only if the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceView.ConflictDetection" /> property is set to the <see cref="F:System.Web.UI.ConflictOptions.CompareAllValues" /> field.</param>
		/// <returns>The number of rows updated; otherwise, -1, if the number is not known.</returns>
		// Token: 0x06003A2F RID: 14895 RVA: 0x000B905D File Offset: 0x000B725D
		public int Update(IDictionary keys, IDictionary values, IDictionary oldValues)
		{
			return this.ExecuteUpdate(keys, values, oldValues);
		}

		/// <summary>For a description of this member, see <see cref="P:System.Web.UI.IStateManager.IsTrackingViewState" />.</summary>
		/// <returns>
		///     <see langword="true" />, if the data source view is marked to save its state; otherwise, <see langword="false" />.</returns>
		// Token: 0x170010EE RID: 4334
		// (get) Token: 0x06003A30 RID: 14896 RVA: 0x000BCE99 File Offset: 0x000BB099
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this.IsTrackingViewState;
			}
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.IStateManager.LoadViewState(System.Object)" />.</summary>
		/// <param name="savedState">An object that represents the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> state to restore.</param>
		// Token: 0x06003A31 RID: 14897 RVA: 0x000BCEA1 File Offset: 0x000BB0A1
		void IStateManager.LoadViewState(object savedState)
		{
			this.LoadViewState(savedState);
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.IStateManager.SaveViewState" />.</summary>
		/// <returns>The object that contains the changes to the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> view state; otherwise, <see langword="null" />.</returns>
		// Token: 0x06003A32 RID: 14898 RVA: 0x000BCEAA File Offset: 0x000BB0AA
		object IStateManager.SaveViewState()
		{
			return this.SaveViewState();
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.IStateManager.TrackViewState" />.</summary>
		// Token: 0x06003A33 RID: 14899 RVA: 0x000BCEB2 File Offset: 0x000BB0B2
		void IStateManager.TrackViewState()
		{
			this.TrackViewState();
		}

		// Token: 0x040022C0 RID: 8896
		private static readonly object EventDeleted = new object();

		// Token: 0x040022C1 RID: 8897
		private static readonly object EventDeleting = new object();

		// Token: 0x040022C2 RID: 8898
		private static readonly object EventFiltering = new object();

		// Token: 0x040022C3 RID: 8899
		private static readonly object EventInserted = new object();

		// Token: 0x040022C4 RID: 8900
		private static readonly object EventInserting = new object();

		// Token: 0x040022C5 RID: 8901
		private static readonly object EventObjectCreated = new object();

		// Token: 0x040022C6 RID: 8902
		private static readonly object EventObjectCreating = new object();

		// Token: 0x040022C7 RID: 8903
		private static readonly object EventObjectDisposing = new object();

		// Token: 0x040022C8 RID: 8904
		private static readonly object EventSelected = new object();

		// Token: 0x040022C9 RID: 8905
		private static readonly object EventSelecting = new object();

		// Token: 0x040022CA RID: 8906
		private static readonly object EventUpdated = new object();

		// Token: 0x040022CB RID: 8907
		private static readonly object EventUpdating = new object();

		// Token: 0x040022CC RID: 8908
		private HttpContext _context;

		// Token: 0x040022CD RID: 8909
		private ObjectDataSource _owner;

		// Token: 0x040022CE RID: 8910
		private bool _tracking;

		// Token: 0x040022CF RID: 8911
		private ConflictOptions _conflictDetection;

		// Token: 0x040022D0 RID: 8912
		private bool _convertNullToDBNull;

		// Token: 0x040022D1 RID: 8913
		private string _dataObjectTypeName;

		// Token: 0x040022D2 RID: 8914
		private string _deleteMethod;

		// Token: 0x040022D3 RID: 8915
		private ParameterCollection _deleteParameters;

		// Token: 0x040022D4 RID: 8916
		private bool _enablePaging;

		// Token: 0x040022D5 RID: 8917
		private string _filterExpression;

		// Token: 0x040022D6 RID: 8918
		private ParameterCollection _filterParameters;

		// Token: 0x040022D7 RID: 8919
		private string _insertMethod;

		// Token: 0x040022D8 RID: 8920
		private ParameterCollection _insertParameters;

		// Token: 0x040022D9 RID: 8921
		private string _maximumRowsParameterName;

		// Token: 0x040022DA RID: 8922
		private string _oldValuesParameterFormatString;

		// Token: 0x040022DB RID: 8923
		private string _selectCountMethod;

		// Token: 0x040022DC RID: 8924
		private string _selectMethod;

		// Token: 0x040022DD RID: 8925
		private ParameterCollection _selectParameters;

		// Token: 0x040022DE RID: 8926
		private string _sortParameterName;

		// Token: 0x040022DF RID: 8927
		private string _startRowIndexParameterName;

		// Token: 0x040022E0 RID: 8928
		private string _typeName;

		// Token: 0x040022E1 RID: 8929
		private string _updateMethod;

		// Token: 0x040022E2 RID: 8930
		private ParameterCollection _updateParameters;

		// Token: 0x020009B7 RID: 2487
		private struct ObjectDataSourceMethod
		{
			// Token: 0x06006BF1 RID: 27633 RVA: 0x00181F57 File Offset: 0x00180157
			internal ObjectDataSourceMethod(DataSourceOperation operation, Type type, MethodInfo methodInfo, OrderedDictionary parameters)
			{
				this.Operation = operation;
				this.Type = type;
				this.Parameters = parameters;
				this.MethodInfo = methodInfo;
			}

			// Token: 0x04003970 RID: 14704
			internal DataSourceOperation Operation;

			// Token: 0x04003971 RID: 14705
			internal Type Type;

			// Token: 0x04003972 RID: 14706
			internal OrderedDictionary Parameters;

			// Token: 0x04003973 RID: 14707
			internal MethodInfo MethodInfo;
		}

		// Token: 0x020009B8 RID: 2488
		private class ObjectDataSourceResult
		{
			// Token: 0x06006BF2 RID: 27634 RVA: 0x00181F76 File Offset: 0x00180176
			internal ObjectDataSourceResult(object returnValue, int affectedRows)
			{
				this.ReturnValue = returnValue;
				this.AffectedRows = affectedRows;
			}

			// Token: 0x04003974 RID: 14708
			internal object ReturnValue;

			// Token: 0x04003975 RID: 14709
			internal int AffectedRows;
		}
	}
}
