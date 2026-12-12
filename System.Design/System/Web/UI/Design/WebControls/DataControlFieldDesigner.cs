using System;
using System.Web.UI.Design.Util;
using System.Web.UI.WebControls;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Provides design-time support in a visual designer for adding and editing data fields in a data-bound control, such as <see cref="T:System.Web.UI.WebControls.GridView" /> or <see cref="T:System.Web.UI.WebControls.DetailsView" />.</summary>
	// Token: 0x020000B4 RID: 180
	public abstract class DataControlFieldDesigner
	{
		/// <summary>When overridden in a derived class, gets the default text that is displayed for the data field in the fields editor.</summary>
		/// <returns>The default text that is displayed for the data field in the fields editor.</returns>
		// Token: 0x1700015F RID: 351
		// (get) Token: 0x0600059E RID: 1438
		public abstract string DefaultNodeText { get; }

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x0600059F RID: 1439 RVA: 0x0001C9C2 File Offset: 0x0001ABC2
		// (set) Token: 0x060005A0 RID: 1440 RVA: 0x0001C9CA File Offset: 0x0001ABCA
		internal DesignerForm DesignerForm
		{
			get
			{
				return this._designerForm;
			}
			set
			{
				this._designerForm = value;
			}
		}

		/// <summary>Gets the service provider implementation that is used by the fields editor.</summary>
		/// <returns>The service provider implementation, typically provided by the design host, which can be used to obtain additional design-time services.</returns>
		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060005A1 RID: 1441 RVA: 0x0001C9D3 File Offset: 0x0001ABD3
		protected IServiceProvider ServiceProvider
		{
			get
			{
				return this._designerForm.ServiceProvider;
			}
		}

		/// <summary>When overridden in a derived class, gets a value that indicates whether schema information is used to load the data fields.</summary>
		/// <returns>
		///   <see langword="true" /> if schema information is used to load the data fields; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060005A2 RID: 1442
		public abstract bool UsesSchema { get; }

		/// <summary>When overridden in a derived class, creates an empty field object.</summary>
		/// <returns>An empty field object.</returns>
		// Token: 0x060005A3 RID: 1443
		public abstract DataControlField CreateField();

		/// <summary>When overridden in a derived class, creates a new field object using the specified data field information.</summary>
		/// <param name="fieldSchema">Schema information that contains the structure of a data field.</param>
		/// <returns>A new field object.</returns>
		// Token: 0x060005A4 RID: 1444
		public abstract DataControlField CreateField(IDataSourceFieldSchema fieldSchema);

		/// <summary>When overridden in a derived class, creates a <see cref="T:System.Web.UI.WebControls.TemplateField" /> field for the specified data field.</summary>
		/// <param name="dataControlField">The data field.</param>
		/// <param name="dataBoundControl">The data-bound control that contains the data field.</param>
		/// <returns>The new template field.</returns>
		// Token: 0x060005A5 RID: 1445
		public abstract TemplateField CreateTemplateField(DataControlField dataControlField, DataBoundControl dataBoundControl);

		/// <summary>Gets an unique ID for a control that is created when a data field is converted into a <see cref="T:System.Web.UI.WebControls.TemplateField" />.</summary>
		/// <param name="controlType">The type of the control that will be created.</param>
		/// <param name="mode">The data entry mode for the control.</param>
		/// <returns>A unique ID for the control.</returns>
		// Token: 0x060005A6 RID: 1446 RVA: 0x0001C9E0 File Offset: 0x0001ABE0
		protected string GetNewDataSourceName(Type controlType, DataBoundControlMode mode)
		{
			DataControlFieldsEditor dataControlFieldsEditor = this.DesignerForm as DataControlFieldsEditor;
			if (dataControlFieldsEditor != null)
			{
				return dataControlFieldsEditor.GetNewDataSourceName(controlType, mode);
			}
			return string.Empty;
		}

		/// <summary>When overridden in a derived class, gets the name that is displayed for the data field in the fields editor.</summary>
		/// <param name="dataControlField">The data field.</param>
		/// <returns>The name that is displayed for the data field in the fields editor.</returns>
		// Token: 0x060005A7 RID: 1447
		public abstract string GetNodeText(DataControlField dataControlField);

		/// <summary>Gets the service object of the specified type.</summary>
		/// <param name="serviceType">The type of service object to get.</param>
		/// <returns>The service object of the specified type.</returns>
		// Token: 0x060005A8 RID: 1448 RVA: 0x0001CA0A File Offset: 0x0001AC0A
		protected object GetService(Type serviceType)
		{
			if (this.ServiceProvider != null)
			{
				return this.ServiceProvider.GetService(serviceType);
			}
			return null;
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.ITemplate" /> object that contains the template markup for the specified data-bound control.</summary>
		/// <param name="control">The data-bound control.</param>
		/// <param name="templateContent">The template markup.</param>
		/// <returns>An object that contains the template markup for the specified data-bound control.</returns>
		// Token: 0x060005A9 RID: 1449 RVA: 0x0001CA22 File Offset: 0x0001AC22
		protected ITemplate GetTemplate(DataBoundControl control, string templateContent)
		{
			return DataControlFieldHelper.GetTemplate(control, templateContent);
		}

		/// <summary>Gets a <see cref="T:System.Web.UI.WebControls.TemplateField" /> object for the specified data field.</summary>
		/// <param name="dataControlField">The data field.</param>
		/// <param name="dataBoundControl">The data-bound control that contains the data field.</param>
		/// <returns>The new template field.</returns>
		// Token: 0x060005AA RID: 1450 RVA: 0x0001CA2B File Offset: 0x0001AC2B
		protected TemplateField GetTemplateField(DataControlField dataControlField, DataBoundControl dataBoundControl)
		{
			return DataControlFieldHelper.GetTemplateField(dataControlField, dataBoundControl);
		}

		/// <summary>When overridden in a derived class, gets a value that indicates whether the data field is enabled in the fields editor.</summary>
		/// <param name="parent">The data-bound control that contains the data field.</param>
		/// <returns>A value that indicates whether the data field is enabled in the fields editor.</returns>
		// Token: 0x060005AB RID: 1451
		public abstract bool IsEnabled(DataBoundControl parent);

		// Token: 0x040002F1 RID: 753
		private DesignerForm _designerForm;
	}
}
