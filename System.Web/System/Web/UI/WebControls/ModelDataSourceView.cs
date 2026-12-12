using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Compilation;
using System.Web.ModelBinding;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a single view of a <see cref="T:System.Web.UI.WebControls.ModelDataSource" /> control.</summary>
	// Token: 0x0200047A RID: 1146
	public class ModelDataSourceView : DataSourceView, IStateManager
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.ModelDataSourceView" /> class.</summary>
		/// <param name="owner">The model data source that owns this view.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="owner" /> parameter is <see langword="null" />.</exception>
		// Token: 0x060038A6 RID: 14502 RVA: 0x000B8060 File Offset: 0x000B6260
		public ModelDataSourceView(ModelDataSource owner)
			: base(owner, "DefaultView")
		{
			if (owner == null)
			{
				throw new ArgumentNullException("owner");
			}
			this._owner = owner;
			if (owner.DataControl.Page != null)
			{
				owner.DataControl.Page.LoadComplete += this.OnPageLoadComplete;
			}
		}

		/// <summary>Gets a value that indicates whether the <see cref="T:System.Web.UI.WebControls.ModelDataSourceView" /> object that is associated with the current <see cref="T:System.Web.UI.WebControls.ModelDataSource" /> control supports the delete operation.</summary>
		/// <returns>
		///     <see langword="true" /> if the operation is supported; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001091 RID: 4241
		// (get) Token: 0x060038A7 RID: 14503 RVA: 0x000B80B7 File Offset: 0x000B62B7
		public override bool CanDelete
		{
			get
			{
				return this.DeleteMethod.Length != 0;
			}
		}

		/// <summary>Gets a value that indicates whether the <see cref="T:System.Web.UI.WebControls.ModelDataSourceView" /> object that is associated with the current <see cref="T:System.Web.UI.WebControls.ModelDataSource" /> control supports the insert operation.</summary>
		/// <returns>
		///     <see langword="true" /> if the operation is supported; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001092 RID: 4242
		// (get) Token: 0x060038A8 RID: 14504 RVA: 0x000B80C7 File Offset: 0x000B62C7
		public override bool CanInsert
		{
			get
			{
				return this.InsertMethod.Length != 0;
			}
		}

		/// <summary>Gets a value that indicates whether the <see cref="T:System.Web.UI.WebControls.ModelDataSourceView" /> object that is associated with the current <see cref="T:System.Web.UI.WebControls.ModelDataSource" /> control supports paging through the retrieved data.</summary>
		/// <returns>
		///     <see langword="true" /> if the operation is supported; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001093 RID: 4243
		// (get) Token: 0x060038A9 RID: 14505 RVA: 0x000097B7 File Offset: 0x000079B7
		public override bool CanPage
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets a value that indicates whether the <see cref="T:System.Web.UI.WebControls.ModelDataSourceView" /> object that is associated with the current <see cref="T:System.Web.UI.WebControls.ModelDataSource" /> control supports a sorted view on the underlying data source.</summary>
		/// <returns>
		///     <see langword="true" /> if the operation is supported; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001094 RID: 4244
		// (get) Token: 0x060038AA RID: 14506 RVA: 0x000097B7 File Offset: 0x000079B7
		public override bool CanSort
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets a value that indicates whether the <see cref="T:System.Web.UI.WebControls.ModelDataSourceView" /> object that is associated with the current <see cref="T:System.Web.UI.WebControls.ModelDataSource" /> control supports retrieving the total number of data rows, in addition to the set of data.</summary>
		/// <returns>
		///     <see langword="true" /> if the operation is supported; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001095 RID: 4245
		// (get) Token: 0x060038AB RID: 14507 RVA: 0x000097B7 File Offset: 0x000079B7
		public override bool CanRetrieveTotalRowCount
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets a value that indicates whether the <see cref="T:System.Web.UI.WebControls.ModelDataSourceView" /> object that is associated with the current <see cref="T:System.Web.UI.WebControls.ModelDataSource" /> control supports the update operation.</summary>
		/// <returns>
		///     <see langword="true" /> if the operation is supported; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001096 RID: 4246
		// (get) Token: 0x060038AC RID: 14508 RVA: 0x000B80D7 File Offset: 0x000B62D7
		public override bool CanUpdate
		{
			get
			{
				return this.UpdateMethod.Length != 0;
			}
		}

		/// <summary>Gets the data type name for the data bound control.</summary>
		/// <returns>The data type name for the data bound control.</returns>
		// Token: 0x17001097 RID: 4247
		// (get) Token: 0x060038AD RID: 14509 RVA: 0x000B80E7 File Offset: 0x000B62E7
		// (set) Token: 0x060038AE RID: 14510 RVA: 0x000B80F8 File Offset: 0x000B62F8
		public string ModelTypeName
		{
			get
			{
				return this._modelTypeName ?? string.Empty;
			}
			internal set
			{
				if (this._modelTypeName != value)
				{
					this._modelTypeName = value;
					this.OnDataSourceViewChanged(EventArgs.Empty);
				}
			}
		}

		/// <summary>Gets or sets the name of the method that the <see cref="T:System.Web.UI.WebControls.ModelDataSourceView" /> object invokes to delete data.</summary>
		/// <returns>A string that represents the name of the method or that the <see cref="T:System.Web.UI.WebControls.ModelDataSourceView" /> uses to delete data.</returns>
		// Token: 0x17001098 RID: 4248
		// (get) Token: 0x060038AF RID: 14511 RVA: 0x000B811A File Offset: 0x000B631A
		// (set) Token: 0x060038B0 RID: 14512 RVA: 0x000B812B File Offset: 0x000B632B
		public string DeleteMethod
		{
			get
			{
				return this._deleteMethod ?? string.Empty;
			}
			internal set
			{
				this._deleteMethod = value;
			}
		}

		/// <summary>Gets or sets the name of the method that the <see cref="T:System.Web.UI.WebControls.ModelDataSourceView" /> object invokes to insert data.</summary>
		/// <returns>A string that represents the name of the method that the <see cref="T:System.Web.UI.WebControls.ModelDataSourceView" /> uses to insert data.</returns>
		// Token: 0x17001099 RID: 4249
		// (get) Token: 0x060038B1 RID: 14513 RVA: 0x000B8134 File Offset: 0x000B6334
		// (set) Token: 0x060038B2 RID: 14514 RVA: 0x000B8145 File Offset: 0x000B6345
		public string InsertMethod
		{
			get
			{
				return this._insertMethod ?? string.Empty;
			}
			internal set
			{
				this._insertMethod = value;
			}
		}

		/// <summary>Gets or sets the name of the method that the <see cref="T:System.Web.UI.WebControls.ModelDataSourceView" /> control invokes to retrieve data.</summary>
		/// <returns>A string that represents the name of the method that the <see cref="T:System.Web.UI.WebControls.ModelDataSourceView" /> uses to retrieve data.</returns>
		// Token: 0x1700109A RID: 4250
		// (get) Token: 0x060038B3 RID: 14515 RVA: 0x000B814E File Offset: 0x000B634E
		// (set) Token: 0x060038B4 RID: 14516 RVA: 0x000B815F File Offset: 0x000B635F
		public string SelectMethod
		{
			get
			{
				return this._selectMethod ?? string.Empty;
			}
			internal set
			{
				if (this._selectMethod != value)
				{
					this._selectMethod = value;
					this.OnDataSourceViewChanged(EventArgs.Empty);
				}
			}
		}

		/// <summary>Gets or sets the name of the method that the <see cref="T:System.Web.UI.WebControls.ModelDataSourceView" /> object invokes to update data.</summary>
		/// <returns>A string that represents the name of the method that the <see cref="T:System.Web.UI.WebControls.ModelDataSourceView" /> uses to update data.</returns>
		// Token: 0x1700109B RID: 4251
		// (get) Token: 0x060038B5 RID: 14517 RVA: 0x000B8181 File Offset: 0x000B6381
		// (set) Token: 0x060038B6 RID: 14518 RVA: 0x000B8192 File Offset: 0x000B6392
		public string UpdateMethod
		{
			get
			{
				return this._updateMethod ?? string.Empty;
			}
			internal set
			{
				this._updateMethod = value;
			}
		}

		/// <summary>Gets the first item in the <see cref="P:System.Web.UI.WebControls.FormView.DataKeyNames" /> array of the data-bound control if the data-bound control is a <see cref="T:System.Web.UI.WebControls.FormView" />, <see cref="T:System.Web.UI.WebControls.ListView" />, <see cref="T:System.Web.UI.WebControls.GridView" />, or <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <returns>The first item in the <see cref="P:System.Web.UI.WebControls.FormView.DataKeyNames" /> array of a <see cref="T:System.Web.UI.WebControls.FormView" />, <see cref="T:System.Web.UI.WebControls.ListView" />, <see cref="T:System.Web.UI.WebControls.GridView" />, or <see cref="T:System.Web.UI.WebControls.DetailsView" /> control, or an empty string for other data-bound controls.</returns>
		// Token: 0x1700109C RID: 4252
		// (get) Token: 0x060038B7 RID: 14519 RVA: 0x000B819B File Offset: 0x000B639B
		// (set) Token: 0x060038B8 RID: 14520 RVA: 0x000B81AC File Offset: 0x000B63AC
		public string DataKeyName
		{
			get
			{
				return this._dataKeyName ?? string.Empty;
			}
			internal set
			{
				if (this._dataKeyName != value)
				{
					this._dataKeyName = value;
					this.OnDataSourceViewChanged(EventArgs.Empty);
				}
			}
		}

		/// <summary>Occurs when data methods are being called.</summary>
		// Token: 0x140000BF RID: 191
		// (add) Token: 0x060038B9 RID: 14521 RVA: 0x000B81CE File Offset: 0x000B63CE
		// (remove) Token: 0x060038BA RID: 14522 RVA: 0x000B81E1 File Offset: 0x000B63E1
		public event CallingDataMethodsEventHandler CallingDataMethods
		{
			add
			{
				base.Events.AddHandler(ModelDataSourceView.EventCallingDataMethods, value);
			}
			remove
			{
				base.Events.RemoveHandler(ModelDataSourceView.EventCallingDataMethods, value);
			}
		}

		/// <summary>Updates the specified properties using the values provided in the parameters.</summary>
		/// <param name="modelTypeName">The model type name.</param>
		/// <param name="selectMethod">The select method name.</param>
		/// <param name="updateMethod">The update method name.</param>
		/// <param name="insertMethod">The update method name.</param>
		/// <param name="deleteMethod">The delete method name.</param>
		/// <param name="dataKeyName">The data key name.</param>
		// Token: 0x060038BB RID: 14523 RVA: 0x000B81F4 File Offset: 0x000B63F4
		public void UpdateProperties(string modelTypeName, string selectMethod, string updateMethod, string insertMethod, string deleteMethod, string dataKeyName)
		{
			this.ModelTypeName = modelTypeName;
			this.SelectMethod = selectMethod;
			this.UpdateMethod = updateMethod;
			this.InsertMethod = insertMethod;
			this.DeleteMethod = deleteMethod;
			this.DataKeyName = dataKeyName;
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.ModelDataSourceView.CallingDataMethods" /> event.</summary>
		/// <param name="e">The data for the <see cref="E:System.Web.UI.WebControls.ModelDataSourceView.CallingDataMethods" /> event.</param>
		// Token: 0x060038BC RID: 14524 RVA: 0x000B8224 File Offset: 0x000B6424
		protected virtual void OnCallingDataMethods(CallingDataMethodsEventArgs e)
		{
			CallingDataMethodsEventHandler callingDataMethodsEventHandler = base.Events[ModelDataSourceView.EventCallingDataMethods] as CallingDataMethodsEventHandler;
			if (callingDataMethodsEventHandler != null)
			{
				callingDataMethodsEventHandler(this._owner.DataControl, e);
			}
		}

		// Token: 0x060038BD RID: 14525 RVA: 0x000B825C File Offset: 0x000B645C
		private void OnPageLoadComplete(object sender, EventArgs e)
		{
			this.EvaluateSelectParameters();
		}

		// Token: 0x060038BE RID: 14526 RVA: 0x000B8264 File Offset: 0x000B6464
		private static bool IsAutoPagingRequired(MethodInfo selectMethod, bool isReturningQueryable, bool isAsyncSelect)
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			foreach (ParameterInfo parameterInfo in selectMethod.GetParameters())
			{
				string name = parameterInfo.Name;
				if (string.Equals("startRowIndex", name, StringComparison.OrdinalIgnoreCase))
				{
					if (parameterInfo.ParameterType.IsAssignableFrom(typeof(int)))
					{
						flag3 = true;
					}
				}
				else if (string.Equals("maximumRows", name, StringComparison.OrdinalIgnoreCase))
				{
					if (parameterInfo.ParameterType.IsAssignableFrom(typeof(int)))
					{
						flag = true;
					}
				}
				else if (string.Equals("totalRowCount", name, StringComparison.OrdinalIgnoreCase) && parameterInfo.IsOut && typeof(int).IsAssignableFrom(parameterInfo.ParameterType.GetElementType()))
				{
					flag2 = true;
				}
			}
			bool flag4;
			if (isAsyncSelect)
			{
				flag4 = flag && flag3;
			}
			else
			{
				flag4 = flag && flag3 && flag2;
			}
			if (isReturningQueryable || flag4)
			{
				return !flag4;
			}
			if (isAsyncSelect)
			{
				throw new InvalidOperationException(SR.GetString("ModelDataSourceView_InvalidAsyncPagingParameters"));
			}
			throw new InvalidOperationException(SR.GetString("ModelDataSourceView_InvalidPagingParameters"));
		}

		// Token: 0x060038BF RID: 14527 RVA: 0x000B8374 File Offset: 0x000B6574
		private static bool IsAutoSortingRequired(MethodInfo selectMethod, bool isReturningQueryable)
		{
			bool flag = false;
			foreach (ParameterInfo parameterInfo in selectMethod.GetParameters())
			{
				string name = parameterInfo.Name;
				if (string.Equals("sortByExpression", name, StringComparison.OrdinalIgnoreCase) && parameterInfo.ParameterType.IsAssignableFrom(typeof(string)))
				{
					flag = true;
				}
			}
			if (!isReturningQueryable && !flag)
			{
				throw new InvalidOperationException(SR.GetString("ModelDataSourceView_InvalidSortingParameters"));
			}
			return !flag;
		}

		// Token: 0x060038C0 RID: 14528 RVA: 0x000B83E8 File Offset: 0x000B65E8
		private object GetPropertyValueByName(object o, string name)
		{
			PropertyInfo property = o.GetType().GetProperty(name);
			return property.GetValue(o, null);
		}

		// Token: 0x060038C1 RID: 14529 RVA: 0x000B840C File Offset: 0x000B660C
		private void ValidateAsyncModelBindingRequirements()
		{
			if (!this._owner.DataControl.Page.IsAsync || SynchronizationContextUtil.CurrentMode == SynchronizationContextMode.Legacy)
			{
				throw new InvalidOperationException(SR.GetString("ModelDataSourceView_UseAsyncMethodMustBeUsingAsyncPage"));
			}
		}

		// Token: 0x060038C2 RID: 14530 RVA: 0x000B8440 File Offset: 0x000B6640
		private bool RequireAsyncModelBinding(string methodName, out ModelDataSourceMethod method)
		{
			if (!AppSettings.EnableAsyncModelBinding)
			{
				method = null;
				return false;
			}
			method = this.FindMethod(methodName);
			if (method == null)
			{
				return false;
			}
			MethodInfo methodInfo = method.MethodInfo;
			return typeof(Task).IsAssignableFrom(methodInfo.ReturnType);
		}

		/// <summary>Invokes the select method and gets the result.</summary>
		/// <param name="arguments">The select method arguments.</param>
		/// <returns>The result of the select method.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Web.UI.WebControls.ModelDataSourceView.SelectMethod" /> property is an empty string.</exception>
		// Token: 0x060038C3 RID: 14531 RVA: 0x000B8488 File Offset: 0x000B6688
		protected virtual object GetSelectMethodResult(DataSourceSelectArguments arguments)
		{
			if (this.SelectMethod.Length == 0)
			{
				throw new InvalidOperationException(SR.GetString("ModelDataSourceView_SelectNotSupported"));
			}
			DataSourceSelectResultProcessingOptions dataSourceSelectResultProcessingOptions = null;
			ModelDataSourceMethod modelDataSourceMethod = this.EvaluateSelectMethodParameters(arguments, out dataSourceSelectResultProcessingOptions);
			ModelDataMethodResult modelDataMethodResult = this.InvokeMethod(modelDataSourceMethod);
			return this.ProcessSelectMethodResult(arguments, dataSourceSelectResultProcessingOptions, modelDataMethodResult);
		}

		/// <summary>Evaluates the select method parameters and also determines the options for processing the select result, such as auto paging and sorting behavior.</summary>
		/// <param name="arguments">The <see cref="T:System.Web.UI.DataSourceSelectArguments" /> for the select operation.</param>
		/// <param name="selectResultProcessingOptions">The <see cref="T:System.Web.UI.WebControls.DataSourceSelectResultProcessingOptions" /> to use for processing the select result once the select operation is complete. These options are determined in this method and later used by the <see cref="M:System.Web.UI.WebControls.ModelDataSourceView.ProcessSelectMethodResult(System.Web.UI.DataSourceSelectArguments,System.Web.UI.WebControls.DataSourceSelectResultProcessingOptions,System.Web.UI.WebControls.ModelDataMethodResult)" /> method.</param>
		/// <returns>The information required to invoke the select method.</returns>
		// Token: 0x060038C4 RID: 14532 RVA: 0x000B84CF File Offset: 0x000B66CF
		protected virtual ModelDataSourceMethod EvaluateSelectMethodParameters(DataSourceSelectArguments arguments, out DataSourceSelectResultProcessingOptions selectResultProcessingOptions)
		{
			return this.EvaluateSelectMethodParameters(arguments, null, false, out selectResultProcessingOptions);
		}

		// Token: 0x060038C5 RID: 14533 RVA: 0x000B84DC File Offset: 0x000B66DC
		private ModelDataSourceMethod EvaluateSelectMethodParameters(DataSourceSelectArguments arguments, ModelDataSourceMethod method, bool isAsyncSelect, out DataSourceSelectResultProcessingOptions selectResultProcessingOptions)
		{
			IOrderedDictionary orderedDictionary = ModelDataSourceView.MergeSelectParameters(arguments);
			method = method ?? this.FindMethod(this.SelectMethod);
			Type type = method.MethodInfo.ReturnType;
			if (isAsyncSelect)
			{
				type = this.ExtractAsyncSelectReturnType(type);
			}
			Type type2 = this.ModelType;
			if (type2 == null)
			{
				foreach (Type type3 in type.GetGenericArguments())
				{
					if (typeof(IQueryable<>).MakeGenericType(new Type[] { type3 }).IsAssignableFrom(type))
					{
						type2 = type3;
					}
				}
			}
			Type type4 = ((type2 != null) ? typeof(IQueryable<>).MakeGenericType(new Type[] { type2 }) : null);
			bool flag = type4 != null && type4.IsAssignableFrom(type);
			if (isAsyncSelect && flag)
			{
				throw new InvalidOperationException(SR.GetString("ModelDataSourceView_InvalidAsyncSelectReturnType", new object[] { type2 }));
			}
			bool flag2 = false;
			bool flag3 = false;
			if (arguments.StartRowIndex >= 0 && arguments.MaximumRows > 0)
			{
				flag2 = ModelDataSourceView.IsAutoPagingRequired(method.MethodInfo, flag, isAsyncSelect);
				if (isAsyncSelect && typeof(SelectResult) != type)
				{
					throw new InvalidOperationException(SR.GetString("ModelDataSourceView_MustUseSelectResultAsReturnType"));
				}
			}
			if (!string.IsNullOrEmpty(arguments.SortExpression))
			{
				flag3 = ModelDataSourceView.IsAutoSortingRequired(method.MethodInfo, flag);
			}
			selectResultProcessingOptions = new DataSourceSelectResultProcessingOptions
			{
				ModelType = type2,
				AutoPage = flag2,
				AutoSort = flag3
			};
			this.EvaluateMethodParameters(DataSourceOperation.Select, method, orderedDictionary);
			return method;
		}

		// Token: 0x060038C6 RID: 14534 RVA: 0x000B8660 File Offset: 0x000B6860
		private Type ExtractAsyncSelectReturnType(Type t)
		{
			if (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(Task<>))
			{
				Type[] genericArguments = t.GetGenericArguments();
				if (genericArguments.Length == 1)
				{
					return genericArguments[0];
				}
			}
			throw new InvalidOperationException(SR.GetString("ModelDataSourceView_InvalidAsyncSelectReturnType", new object[] { this.ModelType }));
		}

		/// <summary>Performs operations on the select method result like auto paging and sorting if applicable.</summary>
		/// <param name="arguments">The <see cref="T:System.Web.UI.DataSourceSelectArguments" /> object for the select operation.</param>
		/// <param name="selectResultProcessingOptions">The <see cref="T:System.Web.UI.WebControls.DataSourceSelectResultProcessingOptions" /> object to use for processing the select result.These options are determined in an earlier call to <see cref="M:System.Web.UI.WebControls.ModelDataSourceView.EvaluateSelectMethodParameters(System.Web.UI.DataSourceSelectArguments,System.Web.UI.WebControls.DataSourceSelectResultProcessingOptions@)" />.</param>
		/// <param name="result">The result after operations like auto paging/sorting are done.</param>
		/// <returns>The select method result.</returns>
		// Token: 0x060038C7 RID: 14535 RVA: 0x000B86BC File Offset: 0x000B68BC
		protected virtual object ProcessSelectMethodResult(DataSourceSelectArguments arguments, DataSourceSelectResultProcessingOptions selectResultProcessingOptions, ModelDataMethodResult result)
		{
			if (result.ReturnValue == null)
			{
				return null;
			}
			bool autoPage = selectResultProcessingOptions.AutoPage;
			bool flag = selectResultProcessingOptions.AutoSort;
			Type modelType = selectResultProcessingOptions.ModelType;
			string text = arguments.SortExpression;
			if (autoPage)
			{
				MethodInfo methodInfo = typeof(QueryableHelpers).GetMethod("CountHelper").MakeGenericMethod(new Type[] { modelType });
				arguments.TotalRowCount = (int)methodInfo.Invoke(null, new object[] { result.ReturnValue });
				MethodInfo methodInfo2 = typeof(QueryableHelpers).GetMethod("IsOrderingMethodFound").MakeGenericMethod(new Type[] { modelType });
				if (!(bool)methodInfo2.Invoke(null, new object[] { result.ReturnValue }) && string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(this.DataKeyName))
				{
					flag = true;
					selectResultProcessingOptions.AutoSort = true;
					text = this.DataKeyName;
				}
			}
			else if (arguments.StartRowIndex >= 0 && arguments.MaximumRows > 0)
			{
				arguments.TotalRowCount = (int)result.OutputParameters["totalRowCount"];
			}
			if (autoPage || flag)
			{
				MethodInfo methodInfo3 = typeof(QueryableHelpers).GetMethod("SortandPageHelper").MakeGenericMethod(new Type[] { modelType });
				return methodInfo3.Invoke(null, new object[]
				{
					result.ReturnValue,
					autoPage ? new int?(arguments.StartRowIndex) : null,
					autoPage ? new int?(arguments.MaximumRows) : null,
					flag ? text : null
				});
			}
			return result.ReturnValue;
		}

		// Token: 0x060038C8 RID: 14536 RVA: 0x000B8874 File Offset: 0x000B6A74
		private static IOrderedDictionary MergeSelectParameters(DataSourceSelectArguments arguments)
		{
			bool flag = arguments.StartRowIndex >= 0 && arguments.MaximumRows > 0;
			bool flag2 = !string.IsNullOrEmpty(arguments.SortExpression);
			IOrderedDictionary orderedDictionary = new OrderedDictionary(StringComparer.OrdinalIgnoreCase);
			if (flag2)
			{
				orderedDictionary["sortByExpression"] = arguments.SortExpression;
			}
			if (flag)
			{
				IDictionary dictionary = new OrderedDictionary(StringComparer.OrdinalIgnoreCase);
				dictionary["maximumRows"] = arguments.MaximumRows;
				dictionary["startRowIndex"] = arguments.StartRowIndex;
				dictionary["totalRowCount"] = 0;
				ModelDataSourceView.MergeDictionaries(dictionary, orderedDictionary);
			}
			return orderedDictionary;
		}

		/// <summary>Returns the result of a Select operation after converting it to an <see cref="T:System.Collections.IEnumerable" /> collection if it is not already one.</summary>
		/// <param name="result">The result of a Select operation.</param>
		/// <returns>The result of a Select operation, converted to an <see cref="T:System.Collections.IEnumerable" /> collection if it was not originally one.</returns>
		/// <exception cref="T:System.InvalidOperationException">The return value is not the correct type.</exception>
		// Token: 0x060038C9 RID: 14537 RVA: 0x000B8918 File Offset: 0x000B6B18
		protected virtual IEnumerable CreateSelectResult(object result)
		{
			return this.CreateSelectResult(result, false);
		}

		// Token: 0x060038CA RID: 14538 RVA: 0x000B8924 File Offset: 0x000B6B24
		private IEnumerable CreateSelectResult(object result, bool isAsyncSelect)
		{
			if (result == null)
			{
				return null;
			}
			Type modelType = this.ModelType;
			Type type = ((modelType != null) ? typeof(IEnumerable<>).MakeGenericType(new Type[] { modelType }) : typeof(IEnumerable));
			if (type.IsInstanceOfType(result))
			{
				return (IEnumerable)result;
			}
			if (modelType == null || modelType.IsInstanceOfType(result))
			{
				return new object[] { result };
			}
			if (isAsyncSelect)
			{
				throw new InvalidOperationException(SR.GetString("ModelDataSourceView_InvalidAsyncSelectReturnType", new object[] { modelType }));
			}
			throw new InvalidOperationException(SR.GetString("ModelDataSourceView_InvalidSelectReturnType", new object[] { modelType }));
		}

		// Token: 0x060038CB RID: 14539 RVA: 0x000B89D0 File Offset: 0x000B6BD0
		private static bool IsCancellationRequired(MethodInfo method, out string parameterName)
		{
			parameterName = null;
			bool flag = false;
			ParameterInfo parameterInfo = method.GetParameters().LastOrDefault<ParameterInfo>();
			if (parameterInfo != null && parameterInfo.ParameterType == typeof(CancellationToken))
			{
				flag = true;
				parameterName = parameterInfo.Name;
			}
			return flag;
		}

		// Token: 0x060038CC RID: 14540 RVA: 0x000B8A14 File Offset: 0x000B6C14
		private void SetCancellationTokenIfRequired(ModelDataSourceMethod method, bool isAsyncMethod, CancellationToken? cancellationToken)
		{
			string text;
			if (isAsyncMethod && ModelDataSourceView.IsCancellationRequired(method.MethodInfo, out text))
			{
				if (cancellationToken == null)
				{
					throw new InvalidOperationException(SR.GetString("ModelDataSourceView_CancellationTokenIsNotSupported"));
				}
				method.Parameters[text] = cancellationToken;
			}
		}

		/// <summary>Invokes the delete method and gets the result.</summary>
		/// <param name="keys">The parameters to be used with the <see cref="P:System.Web.UI.WebControls.ModelDataSourceView.DeleteMethod" /> method. If there are no parameters associated with the method, pass <see langword="null" />.</param>
		/// <param name="oldValues">The values of the row to be deleted.</param>
		/// <returns>The result of the delete method.</returns>
		/// <exception cref="T:System.NotSupportedException">The <see cref="P:System.Web.UI.WebControls.ModelDataSourceView.CanDelete" /> property is <see langword="false" />.</exception>
		// Token: 0x060038CD RID: 14541 RVA: 0x000B8A60 File Offset: 0x000B6C60
		protected virtual object GetDeleteMethodResult(IDictionary keys, IDictionary oldValues)
		{
			return this.GetDeleteMethodResult(keys, oldValues, null, false, null);
		}

		// Token: 0x060038CE RID: 14542 RVA: 0x000B8A80 File Offset: 0x000B6C80
		private object GetDeleteMethodResult(IDictionary keys, IDictionary oldValues, ModelDataSourceMethod method, bool isAsyncMethod, CancellationToken? cancellationToken)
		{
			method = ((method == null) ? this.EvaluateDeleteMethodParameters(keys, oldValues) : this.EvaluateDeleteMethodParameters(keys, oldValues, method));
			this.SetCancellationTokenIfRequired(method, isAsyncMethod, cancellationToken);
			ModelDataMethodResult modelDataMethodResult = this.InvokeMethod(method, isAsyncMethod);
			return modelDataMethodResult.ReturnValue;
		}

		/// <summary>Invokes the Delete method and gets the result.</summary>
		/// <param name="keys">The keys.</param>
		/// <param name="oldValues">The old values.</param>
		/// <returns>The result of the delete method.</returns>
		// Token: 0x060038CF RID: 14543 RVA: 0x000B8AC0 File Offset: 0x000B6CC0
		protected virtual ModelDataSourceMethod EvaluateDeleteMethodParameters(IDictionary keys, IDictionary oldValues)
		{
			return this.EvaluateDeleteMethodParameters(keys, oldValues, null);
		}

		// Token: 0x060038D0 RID: 14544 RVA: 0x000B8ACC File Offset: 0x000B6CCC
		private ModelDataSourceMethod EvaluateDeleteMethodParameters(IDictionary keys, IDictionary oldValues, ModelDataSourceMethod method)
		{
			if (!this.CanDelete)
			{
				throw new NotSupportedException(SR.GetString("ModelDataSourceView_DeleteNotSupported"));
			}
			IDictionary dictionary = new OrderedDictionary(StringComparer.OrdinalIgnoreCase);
			ModelDataSourceView.MergeDictionaries(keys, dictionary);
			ModelDataSourceView.MergeDictionaries(oldValues, dictionary);
			method = method ?? this.FindMethod(this.DeleteMethod);
			this.EvaluateMethodParameters(DataSourceOperation.Delete, method, dictionary);
			return method;
		}

		/// <summary>Invokes the insert method and gets the result.</summary>
		/// <param name="values">The values to be inserted.</param>
		/// <returns>The result of the insert method.</returns>
		/// <exception cref="T:System.NotSupportedException">The <see cref="P:System.Web.UI.WebControls.ModelDataSourceView.CanInsert" /> property is <see langword="false" />.</exception>
		// Token: 0x060038D1 RID: 14545 RVA: 0x000B8B28 File Offset: 0x000B6D28
		protected virtual object GetInsertMethodResult(IDictionary values)
		{
			return this.GetInsertMethodResult(values, null, false, null);
		}

		// Token: 0x060038D2 RID: 14546 RVA: 0x000B8B48 File Offset: 0x000B6D48
		private object GetInsertMethodResult(IDictionary values, ModelDataSourceMethod method, bool isAsyncMethod, CancellationToken? cancellationToken)
		{
			method = ((method == null) ? this.EvaluateInsertMethodParameters(values) : this.EvaluateInsertMethodParameters(values, method));
			this.SetCancellationTokenIfRequired(method, isAsyncMethod, cancellationToken);
			ModelDataMethodResult modelDataMethodResult = this.InvokeMethod(method, isAsyncMethod);
			return modelDataMethodResult.ReturnValue;
		}

		/// <summary>Invokes the insert method.</summary>
		/// <param name="values">The values.</param>
		/// <returns>The result of the insert method.</returns>
		// Token: 0x060038D3 RID: 14547 RVA: 0x000B8B84 File Offset: 0x000B6D84
		protected virtual ModelDataSourceMethod EvaluateInsertMethodParameters(IDictionary values)
		{
			return this.EvaluateInsertMethodParameters(values, null);
		}

		// Token: 0x060038D4 RID: 14548 RVA: 0x000B8B90 File Offset: 0x000B6D90
		private ModelDataSourceMethod EvaluateInsertMethodParameters(IDictionary values, ModelDataSourceMethod method)
		{
			if (!this.CanInsert)
			{
				throw new NotSupportedException(SR.GetString("ModelDataSourceView_InsertNotSupported"));
			}
			IDictionary dictionary = new OrderedDictionary(StringComparer.OrdinalIgnoreCase);
			ModelDataSourceView.MergeDictionaries(values, dictionary);
			method = method ?? this.FindMethod(this.InsertMethod);
			this.EvaluateMethodParameters(DataSourceOperation.Insert, method, dictionary);
			return method;
		}

		/// <summary>Invokes the update method and gets the result.</summary>
		/// <param name="keys">The parameters to be used with the <see cref="P:System.Web.UI.WebControls.ModelDataSourceView.UpdateMethod" /> method. If there are no parameters associated with the method, pass <see langword="null" />.</param>
		/// <param name="values">The new values of the row to be updated.</param>
		/// <param name="oldValues">The old values of the row to be updated.</param>
		/// <returns>The result of the update method.</returns>
		/// <exception cref="T:System.NotSupportedException">The <see cref="P:System.Web.UI.WebControls.ModelDataSourceView.CanUpdate" /> property is <see langword="false" />.</exception>
		// Token: 0x060038D5 RID: 14549 RVA: 0x000B8BE4 File Offset: 0x000B6DE4
		protected virtual object GetUpdateMethodResult(IDictionary keys, IDictionary values, IDictionary oldValues)
		{
			return this.GetUpdateMethodResult(keys, values, oldValues, null, false, null);
		}

		// Token: 0x060038D6 RID: 14550 RVA: 0x000B8C08 File Offset: 0x000B6E08
		private object GetUpdateMethodResult(IDictionary keys, IDictionary values, IDictionary oldValues, ModelDataSourceMethod method, bool isAsyncMethod, CancellationToken? cancellationToken)
		{
			method = ((method == null) ? this.EvaluateUpdateMethodParameters(keys, values, oldValues) : this.EvaluateUpdateMethodParameters(keys, values, oldValues, method));
			this.SetCancellationTokenIfRequired(method, isAsyncMethod, cancellationToken);
			ModelDataMethodResult modelDataMethodResult = this.InvokeMethod(method, isAsyncMethod);
			return modelDataMethodResult.ReturnValue;
		}

		/// <summary>Invokes the Update method and gets the result.</summary>
		/// <param name="keys">The keys.</param>
		/// <param name="values">The values.</param>
		/// <param name="oldValues">The old values.</param>
		/// <returns>The result of the update method.</returns>
		// Token: 0x060038D7 RID: 14551 RVA: 0x000B8C4E File Offset: 0x000B6E4E
		protected virtual ModelDataSourceMethod EvaluateUpdateMethodParameters(IDictionary keys, IDictionary values, IDictionary oldValues)
		{
			return this.EvaluateUpdateMethodParameters(keys, values, oldValues, null);
		}

		// Token: 0x060038D8 RID: 14552 RVA: 0x000B8C5C File Offset: 0x000B6E5C
		private ModelDataSourceMethod EvaluateUpdateMethodParameters(IDictionary keys, IDictionary values, IDictionary oldValues, ModelDataSourceMethod method)
		{
			if (!this.CanUpdate)
			{
				throw new NotSupportedException(SR.GetString("ModelDataSourceView_UpdateNotSupported"));
			}
			IDictionary dictionary = new OrderedDictionary(StringComparer.OrdinalIgnoreCase);
			ModelDataSourceView.MergeDictionaries(oldValues, dictionary);
			ModelDataSourceView.MergeDictionaries(keys, dictionary);
			ModelDataSourceView.MergeDictionaries(values, dictionary);
			method = method ?? this.FindMethod(this.UpdateMethod);
			this.EvaluateMethodParameters(DataSourceOperation.Update, method, dictionary);
			return method;
		}

		// Token: 0x060038D9 RID: 14553 RVA: 0x000B8CC1 File Offset: 0x000B6EC1
		private static int GetIntegerReturnValue(object result)
		{
			if (!(result is int))
			{
				return -1;
			}
			return (int)result;
		}

		// Token: 0x1700109D RID: 4253
		// (get) Token: 0x060038DA RID: 14554 RVA: 0x000B8CD4 File Offset: 0x000B6ED4
		internal bool IsSelectMethodAsync
		{
			get
			{
				ModelDataSourceMethod modelDataSourceMethod;
				return this.RequireAsyncModelBinding(this.SelectMethod, out modelDataSourceMethod);
			}
		}

		/// <summary>Selects the method and gets the result.</summary>
		/// <param name="arguments">The select method arguments.</param>
		/// <param name="callback">The callback selected.</param>
		// Token: 0x060038DB RID: 14555 RVA: 0x000B8CF0 File Offset: 0x000B6EF0
		public override void Select(DataSourceSelectArguments arguments, DataSourceViewSelectCallback callback)
		{
			ModelDataSourceMethod modelDataSourceMethod;
			if (this.RequireAsyncModelBinding(this.SelectMethod, out modelDataSourceMethod))
			{
				this.SelectAsync(arguments, callback, modelDataSourceMethod);
				return;
			}
			base.Select(arguments, callback);
		}

		// Token: 0x060038DC RID: 14556 RVA: 0x000B8D20 File Offset: 0x000B6F20
		private void SelectAsync(DataSourceSelectArguments arguments, DataSourceViewSelectCallback callback, ModelDataSourceMethod method)
		{
			Func<object, Task> selectAsyncFunc = this.GetSelectAsyncFunc(arguments, callback, method);
			AspNetSynchronizationContext aspNetSynchronizationContext = this._owner.DataControl.Page.Context.SyncContext as AspNetSynchronizationContext;
			if (aspNetSynchronizationContext == null)
			{
				throw new InvalidOperationException(SR.GetString("ModelDataSourceView_UseAsyncMethodMustBeUsingAsyncPage"));
			}
			aspNetSynchronizationContext.PostAsync(selectAsyncFunc, null);
		}

		// Token: 0x060038DD RID: 14557 RVA: 0x000B8D74 File Offset: 0x000B6F74
		private Func<object, Task> GetSelectAsyncFunc(DataSourceSelectArguments arguments, DataSourceViewSelectCallback callback, ModelDataSourceMethod method)
		{
			ModelDataSourceView.<>c__DisplayClass86_0 CS$<>8__locals1 = new ModelDataSourceView.<>c__DisplayClass86_0();
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.arguments = arguments;
			CS$<>8__locals1.method = method;
			CS$<>8__locals1.callback = callback;
			return delegate(object _)
			{
				ModelDataSourceView.<>c__DisplayClass86_0.<<GetSelectAsyncFunc>b__0>d <<GetSelectAsyncFunc>b__0>d;
				<<GetSelectAsyncFunc>b__0>d.<>t__builder = AsyncTaskMethodBuilder.Create();
				<<GetSelectAsyncFunc>b__0>d.<>4__this = CS$<>8__locals1;
				<<GetSelectAsyncFunc>b__0>d.<>1__state = -1;
				<<GetSelectAsyncFunc>b__0>d.<>t__builder.Start<ModelDataSourceView.<>c__DisplayClass86_0.<<GetSelectAsyncFunc>b__0>d>(ref <<GetSelectAsyncFunc>b__0>d);
				return <<GetSelectAsyncFunc>b__0>d.<>t__builder.Task;
			};
		}

		/// <summary>Inserts a method and gets the result.</summary>
		/// <param name="values">The values to be inserted.</param>
		/// <param name="callback">The callback.</param>
		// Token: 0x060038DE RID: 14558 RVA: 0x000B8DB4 File Offset: 0x000B6FB4
		public override void Insert(IDictionary values, DataSourceViewOperationCallback callback)
		{
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			ModelDataSourceMethod method;
			if (this.RequireAsyncModelBinding(this.InsertMethod, out method))
			{
				this.ViewOperationAsync((CancellationToken cancellationToken) => (Task)this.GetInsertMethodResult(values, method, true, new CancellationToken?(cancellationToken)), callback);
				return;
			}
			base.Insert(values, callback);
		}

		/// <summary>Updates the specified methods using the values provided in the parameters.</summary>
		/// <param name="keys">The specified keys.</param>
		/// <param name="values">The values to be updated.</param>
		/// <param name="oldValues">The old values to be updated.</param>
		/// <param name="callback">The callback.</param>
		// Token: 0x060038DF RID: 14559 RVA: 0x000B8E18 File Offset: 0x000B7018
		public override void Update(IDictionary keys, IDictionary values, IDictionary oldValues, DataSourceViewOperationCallback callback)
		{
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			ModelDataSourceMethod method;
			if (this.RequireAsyncModelBinding(this.UpdateMethod, out method))
			{
				this.ViewOperationAsync((CancellationToken cancellationToken) => (Task)this.GetUpdateMethodResult(keys, values, oldValues, method, true, new CancellationToken?(cancellationToken)), callback);
				return;
			}
			base.Update(keys, values, oldValues, callback);
		}

		/// <summary>Deletes a method and gets the result.</summary>
		/// <param name="keys">The keys.</param>
		/// <param name="oldValues">The old values.</param>
		/// <param name="callback">The callback.</param>
		// Token: 0x060038E0 RID: 14560 RVA: 0x000B8E9C File Offset: 0x000B709C
		public override void Delete(IDictionary keys, IDictionary oldValues, DataSourceViewOperationCallback callback)
		{
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			ModelDataSourceMethod method;
			if (this.RequireAsyncModelBinding(this.DeleteMethod, out method))
			{
				this.ViewOperationAsync((CancellationToken cancellationToken) => (Task)this.GetDeleteMethodResult(keys, oldValues, method, true, new CancellationToken?(cancellationToken)), callback);
				return;
			}
			base.Delete(keys, oldValues, callback);
		}

		// Token: 0x060038E1 RID: 14561 RVA: 0x000B8F10 File Offset: 0x000B7110
		private void ViewOperationAsync(Func<CancellationToken, Task> asyncViewOperation, DataSourceViewOperationCallback callback)
		{
			ModelDataSourceView.<>c__DisplayClass90_0 CS$<>8__locals1 = new ModelDataSourceView.<>c__DisplayClass90_0();
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.asyncViewOperation = asyncViewOperation;
			CS$<>8__locals1.callback = callback;
			this.ValidateAsyncModelBindingRequirements();
			Func<object, Task> func = delegate(object _)
			{
				ModelDataSourceView.<>c__DisplayClass90_0.<<ViewOperationAsync>b__0>d <<ViewOperationAsync>b__0>d;
				<<ViewOperationAsync>b__0>d.<>t__builder = AsyncTaskMethodBuilder.Create();
				<<ViewOperationAsync>b__0>d.<>4__this = CS$<>8__locals1;
				<<ViewOperationAsync>b__0>d.<>1__state = -1;
				<<ViewOperationAsync>b__0>d.<>t__builder.Start<ModelDataSourceView.<>c__DisplayClass90_0.<<ViewOperationAsync>b__0>d>(ref <<ViewOperationAsync>b__0>d);
				return <<ViewOperationAsync>b__0>d.<>t__builder.Task;
			};
			AspNetSynchronizationContext aspNetSynchronizationContext = this._owner.DataControl.Page.Context.SyncContext as AspNetSynchronizationContext;
			if (aspNetSynchronizationContext == null)
			{
				throw new InvalidOperationException(SR.GetString("ModelDataSourceView_UseAsyncMethodMustBeUsingAsyncPage"));
			}
			aspNetSynchronizationContext.PostAsync(func, null);
		}

		/// <summary>Performs a delete operation using the <see cref="P:System.Web.UI.WebControls.ModelDataSourceView.DeleteMethod" /> method.</summary>
		/// <param name="keys">The parameters to be used with the <see cref="P:System.Web.UI.WebControls.ModelDataSourceView.DeleteMethod" /> method. If there are no parameters associated with the method, pass <see langword="null" />.</param>
		/// <param name="oldValues">The values of the row to be deleted.</param>
		/// <returns>The number of rows deleted; otherwise, -1, if the number is not known.</returns>
		// Token: 0x060038E2 RID: 14562 RVA: 0x000B8F88 File Offset: 0x000B7188
		protected override int ExecuteDelete(IDictionary keys, IDictionary oldValues)
		{
			object deleteMethodResult = this.GetDeleteMethodResult(keys, oldValues);
			this.OnDataSourceViewChanged(EventArgs.Empty);
			return ModelDataSourceView.GetIntegerReturnValue(deleteMethodResult);
		}

		/// <summary>Performs an insert operation using the <see cref="P:System.Web.UI.WebControls.ModelDataSourceView.InsertMethod" /> method.</summary>
		/// <param name="values">The values to be inserted.</param>
		/// <returns>The number of rows inserted; otherwise, -1, if the number is not known.</returns>
		// Token: 0x060038E3 RID: 14563 RVA: 0x000B8FB0 File Offset: 0x000B71B0
		protected override int ExecuteInsert(IDictionary values)
		{
			object insertMethodResult = this.GetInsertMethodResult(values);
			if (this._owner.DataControl.Page.ModelState.IsValid)
			{
				this.OnDataSourceViewChanged(EventArgs.Empty);
			}
			return ModelDataSourceView.GetIntegerReturnValue(insertMethodResult);
		}

		/// <summary>Performs a select operation using the <see cref="P:System.Web.UI.WebControls.ModelDataSourceView.SelectMethod" /> method.</summary>
		/// <param name="arguments">The select operation arguments.</param>
		/// <returns>The result of the select operation.</returns>
		// Token: 0x060038E4 RID: 14564 RVA: 0x000B8FF4 File Offset: 0x000B71F4
		protected internal override IEnumerable ExecuteSelect(DataSourceSelectArguments arguments)
		{
			object selectMethodResult = this.GetSelectMethodResult(arguments);
			return this.CreateSelectResult(selectMethodResult);
		}

		/// <summary>Performs an update operation using the <see cref="P:System.Web.UI.WebControls.ModelDataSourceView.UpdateMethod" /> method.</summary>
		/// <param name="keys">The parameters to be used with the <see cref="P:System.Web.UI.WebControls.ModelDataSourceView.UpdateMethod" /> method. If there are no parameters associated with the method, pass <see langword="null" />.</param>
		/// <param name="values">The new values of the row to be updated.</param>
		/// <param name="oldValues">The old values of the row to be updated.</param>
		/// <returns>The number of rows inserted; otherwise, -1, if the number is not known.</returns>
		// Token: 0x060038E5 RID: 14565 RVA: 0x000B9010 File Offset: 0x000B7210
		protected override int ExecuteUpdate(IDictionary keys, IDictionary values, IDictionary oldValues)
		{
			object updateMethodResult = this.GetUpdateMethodResult(keys, values, oldValues);
			if (this._owner.DataControl.Page.ModelState.IsValid)
			{
				this.OnDataSourceViewChanged(EventArgs.Empty);
			}
			return ModelDataSourceView.GetIntegerReturnValue(updateMethodResult);
		}

		// Token: 0x060038E6 RID: 14566 RVA: 0x000B9054 File Offset: 0x000B7254
		internal IEnumerable Select(DataSourceSelectArguments arguments)
		{
			return this.ExecuteSelect(arguments);
		}

		// Token: 0x060038E7 RID: 14567 RVA: 0x000B905D File Offset: 0x000B725D
		internal int Update(IDictionary keys, IDictionary values, IDictionary oldValues)
		{
			return this.ExecuteUpdate(keys, values, oldValues);
		}

		// Token: 0x060038E8 RID: 14568 RVA: 0x000B9068 File Offset: 0x000B7268
		internal Func<object, Task> SelectAsyncInternal(DataSourceSelectArguments arguments, DataSourceViewSelectCallback callback, ModelDataSourceMethod method)
		{
			return this.GetSelectAsyncFunc(arguments, callback, method);
		}

		// Token: 0x060038E9 RID: 14569 RVA: 0x000B9074 File Offset: 0x000B7274
		private void EvaluateSelectParameters()
		{
			if (!string.IsNullOrEmpty(this.SelectMethod))
			{
				ModelDataSourceMethod modelDataSourceMethod = this.FindMethod(this.SelectMethod);
				this.EvaluateMethodParameters(DataSourceOperation.Select, modelDataSourceMethod, null, true);
			}
		}

		/// <summary>Evaluates the method parameters for model binding, using the data source operation, the data source method object, and the control values.</summary>
		/// <param name="dataSourceOperation">The data source operation for which the parameters are being evaluated.</param>
		/// <param name="modelDataSourceMethod">The method object for which the parameters are being evaluated.</param>
		/// <param name="controlValues">The values from the data-bound control.</param>
		// Token: 0x060038EA RID: 14570 RVA: 0x000B90A5 File Offset: 0x000B72A5
		protected virtual void EvaluateMethodParameters(DataSourceOperation dataSourceOperation, ModelDataSourceMethod modelDataSourceMethod, IDictionary controlValues)
		{
			this.EvaluateMethodParameters(dataSourceOperation, modelDataSourceMethod, controlValues, false);
		}

		/// <summary>Evaluates the method parameters for model binding, using the data source operation, the data source method object, the control values, and a value that indicates whether this method is called in the page's <see cref="E:System.Web.UI.Page.LoadComplete" /> event handler.</summary>
		/// <param name="dataSourceOperation">The data source operation for which the parameters are being evaluated.</param>
		/// <param name="modelDataSourceMethod">The method object for which the parameters are being evaluated.</param>
		/// <param name="controlValues">The values from the data-bound control.</param>
		/// <param name="isPageLoadComplete">Set to <see langword="true" /> if this method is called in the page's <see cref="E:System.Web.UI.Page.LoadComplete" /> event handler, and if it is called to evaluate the select method parameters, and if custom value providers are being used. This makes it possible to identify changes in the custom value providers in order to mark the data-bound control for data binding if necessary.</param>
		// Token: 0x060038EB RID: 14571 RVA: 0x000B90B4 File Offset: 0x000B72B4
		protected virtual void EvaluateMethodParameters(DataSourceOperation dataSourceOperation, ModelDataSourceMethod modelDataSourceMethod, IDictionary controlValues, bool isPageLoadComplete)
		{
			MethodInfo methodInfo = modelDataSourceMethod.MethodInfo;
			IModelBinder defaultBinder = ModelBinders.Binders.DefaultBinder;
			IValueProvider valueProviderFromDictionary = ModelDataSourceView.GetValueProviderFromDictionary(controlValues);
			ModelBindingExecutionContext modelBindingExecutionContext = this._owner.DataControl.Page.ModelBindingExecutionContext;
			Control control = null;
			if (BinaryCompatibility.Current.TargetsAtLeastFramework46)
			{
				Control control2 = modelBindingExecutionContext.TryGetService<Control>();
				if (control2 != this._owner.DataControl)
				{
					control = control2;
				}
			}
			modelBindingExecutionContext.PublishService<Control>(this._owner.DataControl);
			if (dataSourceOperation != DataSourceOperation.Select)
			{
				this._owner.DataControl.Page.SetActiveValueProvider(valueProviderFromDictionary);
			}
			ParameterInfo[] parameters = methodInfo.GetParameters();
			ParameterInfo parameterInfo = null;
			if (parameters.Length != 0)
			{
				parameterInfo = parameters[parameters.Length - 1];
			}
			ParameterInfo[] array = parameters;
			int i = 0;
			while (i < array.Length)
			{
				ParameterInfo parameterInfo2 = array[i];
				object obj = null;
				string name = parameterInfo2.Name;
				if (parameterInfo2.ParameterType == typeof(ModelMethodContext))
				{
					obj = new ModelMethodContext(this._owner.DataControl.Page);
					goto IL_024A;
				}
				if (parameterInfo2.IsOut)
				{
					goto IL_024A;
				}
				bool flag;
				IValueProvider customValueProvider = this.GetCustomValueProvider(modelBindingExecutionContext, parameterInfo2, ref name, out flag);
				ModelStateDictionary modelStateDictionary = (isPageLoadComplete ? new ModelStateDictionary() : this._owner.DataControl.Page.ModelState);
				ModelBindingContext modelBindingContext = new ModelBindingContext
				{
					ModelBinderProviders = ModelBinderProviders.Providers,
					ModelMetadata = ModelMetadataProviders.Current.GetMetadataForType(null, parameterInfo2.ParameterType),
					ModelState = modelStateDictionary,
					ModelName = name,
					ValueProvider = customValueProvider,
					ValidateRequest = flag
				};
				if (dataSourceOperation == DataSourceOperation.Select && customValueProvider != null && parameterInfo2.ParameterType.IsSerializable)
				{
					if (!this.SelectParameters.ContainsKey(parameterInfo2.Name))
					{
						this.SelectParameters.Add(parameterInfo2.Name, new MethodParameterValue());
					}
					if (defaultBinder.BindModel(modelBindingExecutionContext, modelBindingContext))
					{
						obj = modelBindingContext.Model;
					}
					this.SelectParameters[parameterInfo2.Name].UpdateValue(obj);
				}
				else
				{
					if (isPageLoadComplete)
					{
						goto IL_025E;
					}
					if (customValueProvider == null)
					{
						modelBindingContext.ValueProvider = valueProviderFromDictionary;
					}
					if (defaultBinder.BindModel(modelBindingExecutionContext, modelBindingContext))
					{
						obj = modelBindingContext.Model;
					}
				}
				if (parameterInfo2 == parameterInfo && typeof(CancellationToken) == parameterInfo2.ParameterType && obj == null)
				{
					obj = CancellationToken.None;
				}
				if (!isPageLoadComplete)
				{
					this.ValidateParameterValue(parameterInfo2, obj, methodInfo);
					goto IL_024A;
				}
				goto IL_024A;
				IL_025E:
				i++;
				continue;
				IL_024A:
				modelDataSourceMethod.Parameters.Add(parameterInfo2.Name, obj);
				goto IL_025E;
			}
			if (control != null)
			{
				modelBindingExecutionContext.PublishService<Control>(control);
			}
		}

		// Token: 0x060038EC RID: 14572 RVA: 0x000B933C File Offset: 0x000B753C
		private static IValueProvider GetValueProviderFromDictionary(IDictionary controlValues)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			if (controlValues != null)
			{
				foreach (object obj in controlValues)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					dictionary.Add((string)dictionaryEntry.Key, dictionaryEntry.Value);
				}
			}
			return new DictionaryValueProvider<object>(dictionary, CultureInfo.CurrentCulture);
		}

		// Token: 0x060038ED RID: 14573 RVA: 0x000B93B8 File Offset: 0x000B75B8
		private IValueProvider GetCustomValueProvider(ModelBindingExecutionContext modelBindingExecutionContext, ParameterInfo parameterInfo, ref string modelName, out bool validateRequest)
		{
			validateRequest = true;
			object[] customAttributes = parameterInfo.GetCustomAttributes(typeof(IValueProviderSource), false);
			if (customAttributes.Count<object>() > 1)
			{
				throw new NotSupportedException(SR.GetString("ModelDataSourceView_MultipleValueProvidersNotSupported", new object[] { parameterInfo.Name }));
			}
			if (customAttributes.Count<object>() > 0)
			{
				IValueProviderSource valueProviderSource = (IValueProviderSource)customAttributes[0];
				if (valueProviderSource is IModelNameProvider)
				{
					string modelName2 = ((IModelNameProvider)valueProviderSource).GetModelName();
					if (!string.IsNullOrEmpty(modelName2))
					{
						modelName = modelName2;
					}
				}
				if (valueProviderSource is IUnvalidatedValueProviderSource)
				{
					validateRequest = ((IUnvalidatedValueProviderSource)valueProviderSource).ValidateInput;
				}
				return valueProviderSource.GetValueProvider(modelBindingExecutionContext);
			}
			return null;
		}

		/// <summary>Finds the method to be executed.</summary>
		/// <param name="methodName">The name of the method to be executed.</param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.ModelDataSourceMethod" /> object with the <see cref="P:System.Web.UI.WebControls.ModelDataSourceMethod.Instance" /> and <see cref="P:System.Web.UI.WebControls.ModelDataSourceMethod.MethodInfo" /> properties set. The <see cref="P:System.Web.UI.WebControls.ModelDataSourceMethod.Parameters" /> collection of the <see cref="T:System.Web.UI.WebControls.ModelDataSourceMethod" /> object is still empty when this method returns.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Web.UI.WebControls.CallingDataMethodsEventArgs.DataMethodsObject" /> property and the <see cref="P:System.Web.UI.WebControls.CallingDataMethodsEventArgs.DataMethodsType" /> property both have values, or the specified method was not found.</exception>
		// Token: 0x060038EE RID: 14574 RVA: 0x000B9454 File Offset: 0x000B7654
		protected virtual ModelDataSourceMethod FindMethod(string methodName)
		{
			CallingDataMethodsEventArgs e = new CallingDataMethodsEventArgs();
			this.OnCallingDataMethods(e);
			BindingFlags bindingFlags;
			object obj;
			Type type;
			if (e.DataMethodsType != null)
			{
				if (e.DataMethodsObject != null)
				{
					throw new InvalidOperationException(SR.GetString("ModelDataSourceView_MultipleModelMethodSources", new object[] { methodName }));
				}
				bindingFlags = BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy;
				obj = null;
				type = e.DataMethodsType;
			}
			else if (e.DataMethodsObject != null)
			{
				bindingFlags = BindingFlags.Instance | BindingFlags.Public;
				obj = e.DataMethodsObject;
				type = obj.GetType();
			}
			else
			{
				bindingFlags = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy;
				obj = this._owner.DataControl.TemplateControl;
				type = obj.GetType();
			}
			MethodInfo[] methods = type.GetMethods(bindingFlags);
			MethodInfo[] array = Array.FindAll<MethodInfo>(methods, (MethodInfo methodInfo) => methodInfo.Name.Equals(methodName, StringComparison.OrdinalIgnoreCase));
			if (array.Length != 1)
			{
				throw new InvalidOperationException(SR.GetString("ModelDataSourceView_DataMethodNotFound", new object[] { methodName, type }));
			}
			this.ValidateMethodIsCallable(array[0]);
			return new ModelDataSourceMethod(obj, array[0]);
		}

		// Token: 0x060038EF RID: 14575 RVA: 0x000B9558 File Offset: 0x000B7758
		private void ValidateMethodIsCallable(MethodInfo methodInfo)
		{
			if (methodInfo.ContainsGenericParameters)
			{
				throw new InvalidOperationException(SR.GetString("ModelDataSourceView_CannotCallOpenGenericMethods", new object[]
				{
					methodInfo,
					methodInfo.ReflectedType.FullName
				}));
			}
			ParameterInfo[] parameters = methodInfo.GetParameters();
			foreach (ParameterInfo parameterInfo in parameters)
			{
				if (parameterInfo.ParameterType.IsByRef && !parameterInfo.Name.Equals("totalRowCount", StringComparison.OrdinalIgnoreCase))
				{
					throw new InvalidOperationException(SR.GetString("ModelDataSourceView_CannotCallMethodsWithOutOrRefParameters", new object[]
					{
						methodInfo,
						methodInfo.ReflectedType.FullName,
						parameterInfo
					}));
				}
			}
		}

		// Token: 0x060038F0 RID: 14576 RVA: 0x000B95FC File Offset: 0x000B77FC
		private OrderedDictionary GetOutputParameters(ParameterInfo[] parameters, object[] values)
		{
			OrderedDictionary orderedDictionary = new OrderedDictionary(StringComparer.OrdinalIgnoreCase);
			for (int i = 0; i < parameters.Length; i++)
			{
				ParameterInfo parameterInfo = parameters[i];
				if (parameterInfo.ParameterType.IsByRef)
				{
					orderedDictionary[parameterInfo.Name] = values[i];
				}
			}
			return orderedDictionary;
		}

		/// <summary>Invokes a data method.</summary>
		/// <param name="method">An object that provides information about the method to be invoked.</param>
		/// <returns>The result of the data method.</returns>
		// Token: 0x060038F1 RID: 14577 RVA: 0x000B9643 File Offset: 0x000B7843
		protected virtual ModelDataMethodResult InvokeMethod(ModelDataSourceMethod method)
		{
			return this.InvokeMethod(method, false);
		}

		// Token: 0x060038F2 RID: 14578 RVA: 0x000B9650 File Offset: 0x000B7850
		private ModelDataMethodResult InvokeMethod(ModelDataSourceMethod method, bool isAsyncMethod)
		{
			object[] array = null;
			if (method.Parameters != null && method.Parameters.Count > 0)
			{
				array = new object[method.Parameters.Count];
				for (int i = 0; i < method.Parameters.Count; i++)
				{
					array[i] = method.Parameters[i];
				}
			}
			object obj = ModelDataSourceView._methodInvokerDispatcher(method.MethodInfo, method.Instance, array);
			OrderedDictionary outputParameters = this.GetOutputParameters(method.MethodInfo.GetParameters(), array);
			method.Instance = null;
			if (!isAsyncMethod)
			{
				this._owner.DataControl.Page.SetActiveValueProvider(null);
			}
			return new ModelDataMethodResult(obj, outputParameters);
		}

		/// <summary>Returns a value that indicates whether the control stores state in view state.</summary>
		/// <returns>
		///     <see langword="true" /> if the control stores state in view state; otherwise, <see langword="false" />.</returns>
		// Token: 0x060038F3 RID: 14579 RVA: 0x000B96FF File Offset: 0x000B78FF
		protected virtual bool IsTrackingViewState()
		{
			return this._tracking;
		}

		/// <summary>Restores previously saved view state for the data source view.</summary>
		/// <param name="savedState">The saved view state.</param>
		// Token: 0x060038F4 RID: 14580 RVA: 0x000B9707 File Offset: 0x000B7907
		protected virtual void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				((IStateManager)this.SelectParameters).LoadViewState(savedState);
			}
		}

		/// <summary>Saves the changes to the view state for the <see cref="T:System.Web.UI.WebControls.ModelDataSourceView" /> object since the time when the page was posted back to the server.</summary>
		/// <returns>The object that contains the changes to the <see cref="T:System.Web.UI.WebControls.ModelDataSourceView" /> view state; otherwise <see langword="null" /> if there is no view state associated with the object.</returns>
		// Token: 0x060038F5 RID: 14581 RVA: 0x000B9718 File Offset: 0x000B7918
		protected virtual object SaveViewState()
		{
			if (this._selectParameters == null)
			{
				return null;
			}
			return ((IStateManager)this._selectParameters).SaveViewState();
		}

		/// <summary>Causes the <see cref="T:System.Web.UI.WebControls.ModelDataSourceView" /> object to track changes to its view state so that the changes can be stored in the <see cref="P:System.Web.UI.Control.ViewState" /> object for the control and persisted across requests for the same page.</summary>
		// Token: 0x060038F6 RID: 14582 RVA: 0x000B972F File Offset: 0x000B792F
		protected virtual void TrackViewState()
		{
			this._tracking = true;
			if (this._selectParameters != null)
			{
				((IStateManager)this._selectParameters).TrackViewState();
			}
		}

		// Token: 0x060038F7 RID: 14583 RVA: 0x000B974C File Offset: 0x000B794C
		private void ValidateParameterValue(ParameterInfo parameterInfo, object value, MethodInfo methodInfo)
		{
			if (value == null && !TypeHelpers.TypeAllowsNullValue(parameterInfo.ParameterType))
			{
				string text = string.Format(CultureInfo.CurrentCulture, SR.GetString("ModelDataSourceView_ParameterCannotBeNull"), new object[] { parameterInfo.Name, parameterInfo.ParameterType, methodInfo, methodInfo.DeclaringType });
				throw new InvalidOperationException(text);
			}
			if (value != null && !parameterInfo.ParameterType.IsInstanceOfType(value))
			{
				string text2 = string.Format(CultureInfo.CurrentCulture, SR.GetString("ModelDataSourceView_ParameterValueHasWrongType"), new object[]
				{
					parameterInfo.Name,
					methodInfo,
					methodInfo.DeclaringType,
					value.GetType(),
					parameterInfo.ParameterType
				});
				throw new InvalidOperationException(text2);
			}
		}

		// Token: 0x060038F8 RID: 14584 RVA: 0x000B9808 File Offset: 0x000B7A08
		private static void MergeDictionaries(IDictionary source, IDictionary destination)
		{
			if (source != null)
			{
				foreach (object obj in source)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					object value = dictionaryEntry.Value;
					string text = (string)dictionaryEntry.Key;
					destination[text] = value;
				}
			}
		}

		// Token: 0x1700109E RID: 4254
		// (get) Token: 0x060038F9 RID: 14585 RVA: 0x000B9878 File Offset: 0x000B7A78
		private Type ModelType
		{
			get
			{
				string modelTypeName = this.ModelTypeName;
				if (string.IsNullOrEmpty(modelTypeName))
				{
					return null;
				}
				return BuildManager.GetType(modelTypeName, true, true);
			}
		}

		// Token: 0x1700109F RID: 4255
		// (get) Token: 0x060038FA RID: 14586 RVA: 0x000B98A0 File Offset: 0x000B7AA0
		private MethodParametersDictionary SelectParameters
		{
			get
			{
				if (this._selectParameters == null)
				{
					this._selectParameters = new MethodParametersDictionary();
					this._selectParameters.ParametersChanged += this.OnSelectParametersChanged;
					if (this._tracking)
					{
						((IStateManager)this._selectParameters).TrackViewState();
					}
				}
				return this._selectParameters;
			}
		}

		// Token: 0x060038FB RID: 14587 RVA: 0x000B98F0 File Offset: 0x000B7AF0
		private void OnSelectParametersChanged(object sender, EventArgs e)
		{
			this.OnDataSourceViewChanged(EventArgs.Empty);
		}

		/// <summary>Gets a value indicating whether a server control is tracking its view state changes.</summary>
		/// <returns>
		///     <see langword="true" />, if the data source view is marked saves its state; otherwise, <see langword="false" />.</returns>
		// Token: 0x170010A0 RID: 4256
		// (get) Token: 0x060038FC RID: 14588 RVA: 0x000B98FD File Offset: 0x000B7AFD
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this.IsTrackingViewState();
			}
		}

		/// <summary>Loads the server control’s previously saved view state to the control.</summary>
		/// <param name="savedState">The saved state to restore.</param>
		// Token: 0x060038FD RID: 14589 RVA: 0x000B9905 File Offset: 0x000B7B05
		void IStateManager.LoadViewState(object savedState)
		{
			this.LoadViewState(savedState);
		}

		/// <summary>Saves the changes to a server control’s view state to an Object.</summary>
		/// <returns>The object that contains the changes to the <see cref="T:System.Web.UI.WebControls.ModelDataSourceView" /> view state; otherwise, <see langword="null" />.</returns>
		// Token: 0x060038FE RID: 14590 RVA: 0x000B990E File Offset: 0x000B7B0E
		object IStateManager.SaveViewState()
		{
			return this.SaveViewState();
		}

		/// <summary>Instructs the server control to track changes to its view state.</summary>
		// Token: 0x060038FF RID: 14591 RVA: 0x000B9916 File Offset: 0x000B7B16
		void IStateManager.TrackViewState()
		{
			this.TrackViewState();
		}

		// Token: 0x0400228F RID: 8847
		private static readonly ModelDataSourceView.MethodInvokerDispatcher _methodInvokerDispatcher = ((MethodInfo methodInfo, object instance, object[] args) => methodInfo.Invoke(instance, args)).Compile();

		// Token: 0x04002290 RID: 8848
		private ModelDataSource _owner;

		// Token: 0x04002291 RID: 8849
		private MethodParametersDictionary _selectParameters;

		// Token: 0x04002292 RID: 8850
		private bool _tracking;

		// Token: 0x04002293 RID: 8851
		private string _modelTypeName;

		// Token: 0x04002294 RID: 8852
		private string _deleteMethod;

		// Token: 0x04002295 RID: 8853
		private string _insertMethod;

		// Token: 0x04002296 RID: 8854
		private string _selectMethod;

		// Token: 0x04002297 RID: 8855
		private string _updateMethod;

		// Token: 0x04002298 RID: 8856
		private string _dataKeyName;

		// Token: 0x04002299 RID: 8857
		private Task _viewOperationTask;

		// Token: 0x0400229A RID: 8858
		private const string TotalRowCountParameterName = "totalRowCount";

		// Token: 0x0400229B RID: 8859
		private const string MaximumRowsParameterName = "maximumRows";

		// Token: 0x0400229C RID: 8860
		private const string StartRowIndexParameterName = "startRowIndex";

		// Token: 0x0400229D RID: 8861
		private const string SortParameterName = "sortByExpression";

		// Token: 0x0400229E RID: 8862
		private static readonly object EventCallingDataMethods = new object();

		// Token: 0x020009AF RID: 2479
		// (Invoke) Token: 0x06006BE0 RID: 27616
		private delegate object MethodInvokerDispatcher(MethodInfo methodInfo, object instance, object[] args);
	}
}
