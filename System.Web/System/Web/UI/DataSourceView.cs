using System;
using System.Collections;
using System.ComponentModel;

namespace System.Web.UI
{
	/// <summary>Serves as the base class for all data source view classes, which define the capabilities of data source controls.</summary>
	// Token: 0x0200027E RID: 638
	public abstract class DataSourceView
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.DataSourceView" /> class.</summary>
		/// <param name="owner">The data source control that the <see cref="T:System.Web.UI.DataSourceView" /> is associated with.</param>
		/// <param name="viewName">The name of the <see cref="T:System.Web.UI.DataSourceView" /> object.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="owner" /> is <see langword="null" />.- or -
		///         <paramref name="viewName" /> is <see langword="null" />.</exception>
		// Token: 0x06001E2D RID: 7725 RVA: 0x000612A0 File Offset: 0x0005F4A0
		protected DataSourceView(IDataSource owner, string viewName)
		{
			if (owner == null)
			{
				throw new ArgumentNullException("owner");
			}
			if (viewName == null)
			{
				throw new ArgumentNullException("viewName");
			}
			this._name = viewName;
			DataSourceControl dataSourceControl = owner as DataSourceControl;
			if (dataSourceControl != null)
			{
				dataSourceControl.DataSourceChangedInternal += this.OnDataSourceChangedInternal;
				return;
			}
			owner.DataSourceChanged += this.OnDataSourceChangedInternal;
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.DataSourceView" /> object associated with the current <see cref="T:System.Web.UI.DataSourceControl" /> object supports the <see cref="M:System.Web.UI.DataSourceView.ExecuteDelete(System.Collections.IDictionary,System.Collections.IDictionary)" /> operation.</summary>
		/// <returns>
		///     <see langword="true" /> if the operation is supported; otherwise, <see langword="false" />. The base class implementation returns <see langword="false" />.</returns>
		// Token: 0x17000873 RID: 2163
		// (get) Token: 0x06001E2E RID: 7726 RVA: 0x00007722 File Offset: 0x00005922
		public virtual bool CanDelete
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.DataSourceView" /> object associated with the current <see cref="T:System.Web.UI.DataSourceControl" /> object supports the <see cref="M:System.Web.UI.DataSourceView.ExecuteInsert(System.Collections.IDictionary)" /> operation.</summary>
		/// <returns>
		///     <see langword="true" /> if the operation is supported; otherwise, <see langword="false" />. The base class implementation returns <see langword="false" />.</returns>
		// Token: 0x17000874 RID: 2164
		// (get) Token: 0x06001E2F RID: 7727 RVA: 0x00007722 File Offset: 0x00005922
		public virtual bool CanInsert
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.DataSourceView" /> object associated with the current <see cref="T:System.Web.UI.DataSourceControl" /> object supports paging through the data retrieved by the <see cref="M:System.Web.UI.DataSourceView.ExecuteSelect(System.Web.UI.DataSourceSelectArguments)" /> method.</summary>
		/// <returns>
		///     <see langword="true" /> if the operation is supported; otherwise, <see langword="false" />. The base class implementation returns <see langword="false" />.</returns>
		// Token: 0x17000875 RID: 2165
		// (get) Token: 0x06001E30 RID: 7728 RVA: 0x00007722 File Offset: 0x00005922
		public virtual bool CanPage
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.DataSourceView" /> object associated with the current <see cref="T:System.Web.UI.DataSourceControl" /> object supports retrieving the total number of data rows, instead of the data.</summary>
		/// <returns>
		///     <see langword="true" /> if the operation is supported; otherwise, <see langword="false" />. The base class implementation returns <see langword="false" />.</returns>
		// Token: 0x17000876 RID: 2166
		// (get) Token: 0x06001E31 RID: 7729 RVA: 0x00007722 File Offset: 0x00005922
		public virtual bool CanRetrieveTotalRowCount
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.DataSourceView" /> object associated with the current <see cref="T:System.Web.UI.DataSourceControl" /> object supports a sorted view on the underlying data source.</summary>
		/// <returns>
		///     <see langword="true" /> if the operation is supported; otherwise, <see langword="false" />. The default implementation returns <see langword="false" />.</returns>
		// Token: 0x17000877 RID: 2167
		// (get) Token: 0x06001E32 RID: 7730 RVA: 0x00007722 File Offset: 0x00005922
		public virtual bool CanSort
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.DataSourceView" /> object associated with the current <see cref="T:System.Web.UI.DataSourceControl" /> object supports the <see cref="M:System.Web.UI.DataSourceView.ExecuteUpdate(System.Collections.IDictionary,System.Collections.IDictionary,System.Collections.IDictionary)" /> operation.</summary>
		/// <returns>
		///     <see langword="true" /> if the operation is supported; otherwise, <see langword="false" />. The default implementation returns <see langword="false" />.</returns>
		// Token: 0x17000878 RID: 2168
		// (get) Token: 0x06001E33 RID: 7731 RVA: 0x00007722 File Offset: 0x00005922
		public virtual bool CanUpdate
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a list of event-handler delegates for the data source view.</summary>
		/// <returns>The list of event-handler delegates.</returns>
		// Token: 0x17000879 RID: 2169
		// (get) Token: 0x06001E34 RID: 7732 RVA: 0x00061305 File Offset: 0x0005F505
		protected EventHandlerList Events
		{
			get
			{
				if (this._events == null)
				{
					this._events = new EventHandlerList();
				}
				return this._events;
			}
		}

		/// <summary>Gets the name of the data source view.</summary>
		/// <returns>The name of the <see cref="T:System.Web.UI.DataSourceView" />, if it has one. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x1700087A RID: 2170
		// (get) Token: 0x06001E35 RID: 7733 RVA: 0x00061320 File Offset: 0x0005F520
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		/// <summary>Occurs when the data source view has changed.</summary>
		// Token: 0x1400002E RID: 46
		// (add) Token: 0x06001E36 RID: 7734 RVA: 0x00061328 File Offset: 0x0005F528
		// (remove) Token: 0x06001E37 RID: 7735 RVA: 0x0006133B File Offset: 0x0005F53B
		public event EventHandler DataSourceViewChanged
		{
			add
			{
				this.Events.AddHandler(DataSourceView.EventDataSourceViewChanged, value);
			}
			remove
			{
				this.Events.RemoveHandler(DataSourceView.EventDataSourceViewChanged, value);
			}
		}

		/// <summary>Determines whether the specified command can be executed.</summary>
		/// <param name="commandName">The name of the command.</param>
		/// <returns>
		///     <see langword="true" /> if the command can be executed; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001E38 RID: 7736 RVA: 0x00007722 File Offset: 0x00005922
		public virtual bool CanExecute(string commandName)
		{
			return false;
		}

		/// <summary>Performs an asynchronous delete operation on the list of data that the <see cref="T:System.Web.UI.DataSourceView" /> object represents.</summary>
		/// <param name="keys">An <see cref="T:System.Collections.IDictionary" /> of object or row keys to be deleted by the <see cref="M:System.Web.UI.DataSourceView.ExecuteDelete(System.Collections.IDictionary,System.Collections.IDictionary)" /> operation.</param>
		/// <param name="oldValues">An <see cref="T:System.Collections.IDictionary" /> of name/value pairs that represent data elements and their original values.</param>
		/// <param name="callback">A <see cref="T:System.Web.UI.DataSourceViewOperationCallback" /> delegate that is used to notify a data-bound control when the asynchronous operation is complete.</param>
		/// <exception cref="T:System.ArgumentNullException">The <see cref="T:System.Web.UI.DataSourceViewOperationCallback" /> supplied is <see langword="null" />. </exception>
		// Token: 0x06001E39 RID: 7737 RVA: 0x00061350 File Offset: 0x0005F550
		public virtual void Delete(IDictionary keys, IDictionary oldValues, DataSourceViewOperationCallback callback)
		{
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			int num = 0;
			bool flag = false;
			try
			{
				num = this.ExecuteDelete(keys, oldValues);
			}
			catch (Exception ex)
			{
				flag = true;
				if (!callback(num, ex))
				{
					throw;
				}
			}
			finally
			{
				if (!flag)
				{
					callback(num, null);
				}
			}
		}

		/// <summary>Executes the specified command.</summary>
		/// <param name="commandName">The name of the command.</param>
		/// <param name="keys">A dictionary of object keys or row keys to act on.</param>
		/// <param name="values">A dictionary of name/value pairs that represent data elements and their values.</param>
		/// <param name="callback">A <see cref="T:System.Web.UI.DataSourceViewOperationCallback" /> object.</param>
		// Token: 0x06001E3A RID: 7738 RVA: 0x000613B4 File Offset: 0x0005F5B4
		public virtual void ExecuteCommand(string commandName, IDictionary keys, IDictionary values, DataSourceViewOperationCallback callback)
		{
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			int num = 0;
			bool flag = false;
			try
			{
				num = this.ExecuteCommand(commandName, keys, values);
			}
			catch (Exception ex)
			{
				flag = true;
				if (!callback(num, ex))
				{
					throw;
				}
			}
			finally
			{
				if (!flag)
				{
					callback(num, null);
				}
			}
		}

		/// <summary>Executes the specified command.</summary>
		/// <param name="commandName">The name of the command.</param>
		/// <param name="keys">A dictionary of object keys or row keys to act on.</param>
		/// <param name="values">A dictionary of name/value pairs that represent data elements and their values.</param>
		/// <returns>The number of items that were affected by the operation.</returns>
		// Token: 0x06001E3B RID: 7739 RVA: 0x00010D64 File Offset: 0x0000EF64
		protected virtual int ExecuteCommand(string commandName, IDictionary keys, IDictionary values)
		{
			throw new NotSupportedException();
		}

		/// <summary>Performs a delete operation on the list of data that the <see cref="T:System.Web.UI.DataSourceView" /> object represents.</summary>
		/// <param name="keys">An <see cref="T:System.Collections.IDictionary" /> of object or row keys to be deleted by the <see cref="M:System.Web.UI.DataSourceView.ExecuteDelete(System.Collections.IDictionary,System.Collections.IDictionary)" /> operation.</param>
		/// <param name="oldValues">An <see cref="T:System.Collections.IDictionary" /> of name/value pairs that represent data elements and their original values.</param>
		/// <returns>The number of items that were deleted from the underlying data storage.</returns>
		/// <exception cref="T:System.NotSupportedException">The <see cref="M:System.Web.UI.DataSourceView.ExecuteDelete(System.Collections.IDictionary,System.Collections.IDictionary)" /> operation is not supported by the <see cref="T:System.Web.UI.DataSourceView" />. </exception>
		// Token: 0x06001E3C RID: 7740 RVA: 0x00010D64 File Offset: 0x0000EF64
		protected virtual int ExecuteDelete(IDictionary keys, IDictionary oldValues)
		{
			throw new NotSupportedException();
		}

		/// <summary>Performs an insert operation on the list of data that the <see cref="T:System.Web.UI.DataSourceView" /> object represents.</summary>
		/// <param name="values">An <see cref="T:System.Collections.IDictionary" /> of name/value pairs used during an insert operation.</param>
		/// <returns>The number of items that were inserted into the underlying data storage.</returns>
		/// <exception cref="T:System.NotSupportedException">The <see cref="M:System.Web.UI.DataSourceView.ExecuteInsert(System.Collections.IDictionary)" /> operation is not supported by the <see cref="T:System.Web.UI.DataSourceView" />. </exception>
		// Token: 0x06001E3D RID: 7741 RVA: 0x00010D64 File Offset: 0x0000EF64
		protected virtual int ExecuteInsert(IDictionary values)
		{
			throw new NotSupportedException();
		}

		/// <summary>Gets a list of data from the underlying data storage.</summary>
		/// <param name="arguments">A <see cref="T:System.Web.UI.DataSourceSelectArguments" /> that is used to request operations on the data beyond basic data retrieval.</param>
		/// <returns>An <see cref="T:System.Collections.IEnumerable" /> list of data from the underlying data storage.</returns>
		// Token: 0x06001E3E RID: 7742
		protected internal abstract IEnumerable ExecuteSelect(DataSourceSelectArguments arguments);

		/// <summary>Performs an update operation on the list of data that the <see cref="T:System.Web.UI.DataSourceView" /> object represents.</summary>
		/// <param name="keys">An <see cref="T:System.Collections.IDictionary" /> of object or row keys to be updated by the update operation.</param>
		/// <param name="values">An <see cref="T:System.Collections.IDictionary" /> of name/value pairs that represent data elements and their new values.</param>
		/// <param name="oldValues">An <see cref="T:System.Collections.IDictionary" /> of name/value pairs that represent data elements and their original values.</param>
		/// <returns>The number of items that were updated in the underlying data storage.</returns>
		/// <exception cref="T:System.NotSupportedException">The <see cref="M:System.Web.UI.DataSourceView.ExecuteUpdate(System.Collections.IDictionary,System.Collections.IDictionary,System.Collections.IDictionary)" /> operation is not supported by the <see cref="T:System.Web.UI.DataSourceView" />. </exception>
		// Token: 0x06001E3F RID: 7743 RVA: 0x00010D64 File Offset: 0x0000EF64
		protected virtual int ExecuteUpdate(IDictionary keys, IDictionary values, IDictionary oldValues)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001E40 RID: 7744 RVA: 0x0006141C File Offset: 0x0005F61C
		private void OnDataSourceChangedInternal(object sender, EventArgs e)
		{
			this.OnDataSourceViewChanged(e);
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.DataSourceView.DataSourceViewChanged" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains event data.</param>
		// Token: 0x06001E41 RID: 7745 RVA: 0x00061428 File Offset: 0x0005F628
		protected virtual void OnDataSourceViewChanged(EventArgs e)
		{
			EventHandler eventHandler = this.Events[DataSourceView.EventDataSourceViewChanged] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>Performs an asynchronous insert operation on the list of data that the <see cref="T:System.Web.UI.DataSourceView" /> object represents.</summary>
		/// <param name="values">An <see cref="T:System.Collections.IDictionary" /> of name/value pairs used during an insert operation.</param>
		/// <param name="callback">A <see cref="T:System.Web.UI.DataSourceViewOperationCallback" /> delegate that is used to notify a data-bound control when the asynchronous operation is complete. </param>
		/// <exception cref="T:System.ArgumentNullException">The <see cref="T:System.Web.UI.DataSourceViewOperationCallback" /> supplied is <see langword="null" />.</exception>
		// Token: 0x06001E42 RID: 7746 RVA: 0x00061458 File Offset: 0x0005F658
		public virtual void Insert(IDictionary values, DataSourceViewOperationCallback callback)
		{
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			int num = 0;
			bool flag = false;
			try
			{
				num = this.ExecuteInsert(values);
			}
			catch (Exception ex)
			{
				flag = true;
				if (!callback(num, ex))
				{
					throw;
				}
			}
			finally
			{
				if (!flag)
				{
					callback(num, null);
				}
			}
		}

		/// <summary>Called by the <see cref="M:System.Web.UI.DataSourceSelectArguments.RaiseUnsupportedCapabilitiesError(System.Web.UI.DataSourceView)" /> method to compare the capabilities requested for an <see cref="M:System.Web.UI.DataSourceView.ExecuteSelect(System.Web.UI.DataSourceSelectArguments)" /> operation against those that the view supports.</summary>
		/// <param name="capability">One of the <see cref="T:System.Web.UI.DataSourceCapabilities" /> values that is compared against the capabilities that the view supports.</param>
		/// <exception cref="T:System.NotSupportedException">The data source view does not support the data source capability specified.</exception>
		// Token: 0x06001E43 RID: 7747 RVA: 0x000614BC File Offset: 0x0005F6BC
		protected internal virtual void RaiseUnsupportedCapabilityError(DataSourceCapabilities capability)
		{
			if (!this.CanPage && (capability & DataSourceCapabilities.Page) != DataSourceCapabilities.None)
			{
				throw new NotSupportedException(SR.GetString("DataSourceView_NoPaging"));
			}
			if (!this.CanSort && (capability & DataSourceCapabilities.Sort) != DataSourceCapabilities.None)
			{
				throw new NotSupportedException(SR.GetString("DataSourceView_NoSorting"));
			}
			if (!this.CanRetrieveTotalRowCount && (capability & DataSourceCapabilities.RetrieveTotalRowCount) != DataSourceCapabilities.None)
			{
				throw new NotSupportedException(SR.GetString("DataSourceView_NoRowCount"));
			}
		}

		/// <summary>Gets a list of data asynchronously from the underlying data storage.</summary>
		/// <param name="arguments">A <see cref="T:System.Web.UI.DataSourceSelectArguments" /> that is used to request operations on the data beyond basic data retrieval.</param>
		/// <param name="callback">A <see cref="T:System.Web.UI.DataSourceViewSelectCallback" /> delegate that is used to notify a data-bound control when the asynchronous operation is complete.</param>
		/// <exception cref="T:System.ArgumentNullException">The <see cref="T:System.Web.UI.DataSourceViewSelectCallback" /> supplied is <see langword="null" />.</exception>
		// Token: 0x06001E44 RID: 7748 RVA: 0x00061520 File Offset: 0x0005F720
		public virtual void Select(DataSourceSelectArguments arguments, DataSourceViewSelectCallback callback)
		{
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			callback(this.ExecuteSelect(arguments));
		}

		/// <summary>Performs an asynchronous update operation on the list of data that the <see cref="T:System.Web.UI.DataSourceView" /> object represents.</summary>
		/// <param name="keys">An <see cref="T:System.Collections.IDictionary" /> of object or row keys to be updated by the update operation.</param>
		/// <param name="values">An <see cref="T:System.Collections.IDictionary" /> of name/value pairs that represent data elements and their new values.</param>
		/// <param name="oldValues">An <see cref="T:System.Collections.IDictionary" /> of name/value pairs that represent data elements and their original values.</param>
		/// <param name="callback">A <see cref="T:System.Web.UI.DataSourceViewOperationCallback" /> delegate that is used to notify a data-bound control when the asynchronous operation is complete.</param>
		/// <exception cref="T:System.ArgumentNullException">The <see cref="T:System.Web.UI.DataSourceViewOperationCallback" /> supplied is <see langword="null" />.</exception>
		// Token: 0x06001E45 RID: 7749 RVA: 0x00061540 File Offset: 0x0005F740
		public virtual void Update(IDictionary keys, IDictionary values, IDictionary oldValues, DataSourceViewOperationCallback callback)
		{
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			int num = 0;
			bool flag = false;
			try
			{
				num = this.ExecuteUpdate(keys, values, oldValues);
			}
			catch (Exception ex)
			{
				flag = true;
				if (!callback(num, ex))
				{
					throw;
				}
			}
			finally
			{
				if (!flag)
				{
					callback(num, null);
				}
			}
		}

		// Token: 0x04001986 RID: 6534
		private static readonly object EventDataSourceViewChanged = new object();

		// Token: 0x04001987 RID: 6535
		private EventHandlerList _events;

		// Token: 0x04001988 RID: 6536
		private string _name;
	}
}
