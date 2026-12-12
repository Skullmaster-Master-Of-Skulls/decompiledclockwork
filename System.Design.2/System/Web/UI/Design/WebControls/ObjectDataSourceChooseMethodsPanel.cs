using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Design;
using System.Drawing;
using System.Reflection;
using System.Web.UI.Design.Util;
using System.Web.UI.WebControls;
using System.Windows.Forms;

namespace System.Web.UI.Design.WebControls
{
	// Token: 0x02000482 RID: 1154
	internal sealed partial class ObjectDataSourceChooseMethodsPanel : WizardPanel
	{
		// Token: 0x060029D2 RID: 10706 RVA: 0x000E54E7 File Offset: 0x000E44E7
		public ObjectDataSourceChooseMethodsPanel(ObjectDataSourceDesigner objectDataSourceDesigner)
		{
			this._objectDataSourceDesigner = objectDataSourceDesigner;
			this.InitializeComponent();
			this.InitializeUI();
			this._objectDataSource = (ObjectDataSource)this._objectDataSourceDesigner.Component;
		}

		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x060029D3 RID: 10707 RVA: 0x000E5518 File Offset: 0x000E4518
		private Type DeleteMethodDataObjectType
		{
			get
			{
				return this._deleteObjectDataSourceMethodEditor.DataObjectType;
			}
		}

		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x060029D4 RID: 10708 RVA: 0x000E5525 File Offset: 0x000E4525
		private MethodInfo DeleteMethodInfo
		{
			get
			{
				return this._deleteObjectDataSourceMethodEditor.MethodInfo;
			}
		}

		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x060029D5 RID: 10709 RVA: 0x000E5532 File Offset: 0x000E4532
		private Type InsertMethodDataObjectType
		{
			get
			{
				return this._insertObjectDataSourceMethodEditor.DataObjectType;
			}
		}

		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x060029D6 RID: 10710 RVA: 0x000E553F File Offset: 0x000E453F
		private MethodInfo InsertMethodInfo
		{
			get
			{
				return this._insertObjectDataSourceMethodEditor.MethodInfo;
			}
		}

		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x060029D7 RID: 10711 RVA: 0x000E554C File Offset: 0x000E454C
		private MethodInfo SelectMethodInfo
		{
			get
			{
				return this._selectObjectDataSourceMethodEditor.MethodInfo;
			}
		}

		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x060029D8 RID: 10712 RVA: 0x000E5559 File Offset: 0x000E4559
		private Type UpdateMethodDataObjectType
		{
			get
			{
				return this._updateObjectDataSourceMethodEditor.DataObjectType;
			}
		}

		// Token: 0x170007CC RID: 1996
		// (get) Token: 0x060029D9 RID: 10713 RVA: 0x000E5566 File Offset: 0x000E4566
		private MethodInfo UpdateMethodInfo
		{
			get
			{
				return this._updateObjectDataSourceMethodEditor.MethodInfo;
			}
		}

		// Token: 0x060029DB RID: 10715 RVA: 0x000E5A19 File Offset: 0x000E4A19
		private void InitializeUI()
		{
			base.Caption = SR.GetString("ObjectDataSourceChooseMethodsPanel_PanelCaption");
		}

		// Token: 0x060029DC RID: 10716 RVA: 0x000E5A2C File Offset: 0x000E4A2C
		protected internal override void OnComplete()
		{
			MethodInfo methodInfo = this.DeleteMethodInfo;
			string text = ((methodInfo == null) ? string.Empty : methodInfo.Name);
			if (this._objectDataSource.DeleteMethod != text)
			{
				PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(this._objectDataSource)["DeleteMethod"];
				propertyDescriptor.ResetValue(this._objectDataSource);
				propertyDescriptor.SetValue(this._objectDataSource, text);
			}
			methodInfo = this.InsertMethodInfo;
			text = ((methodInfo == null) ? string.Empty : methodInfo.Name);
			if (this._objectDataSource.InsertMethod != text)
			{
				PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(this._objectDataSource)["InsertMethod"];
				propertyDescriptor.ResetValue(this._objectDataSource);
				propertyDescriptor.SetValue(this._objectDataSource, text);
			}
			methodInfo = this.SelectMethodInfo;
			text = ((methodInfo == null) ? string.Empty : methodInfo.Name);
			if (this._objectDataSource.SelectMethod != text)
			{
				PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(this._objectDataSource)["SelectMethod"];
				propertyDescriptor.ResetValue(this._objectDataSource);
				propertyDescriptor.SetValue(this._objectDataSource, text);
			}
			methodInfo = this.UpdateMethodInfo;
			text = ((methodInfo == null) ? string.Empty : methodInfo.Name);
			if (this._objectDataSource.UpdateMethod != text)
			{
				PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(this._objectDataSource)["UpdateMethod"];
				propertyDescriptor.ResetValue(this._objectDataSource);
				propertyDescriptor.SetValue(this._objectDataSource, text);
			}
			this._objectDataSource.SelectParameters.Clear();
			methodInfo = this.SelectMethodInfo;
			try
			{
				IDataSourceSchema dataSourceSchema = new TypeSchema(methodInfo.ReturnType);
				if (dataSourceSchema != null)
				{
					IDataSourceViewSchema[] views = dataSourceSchema.GetViews();
					if (views != null && views.Length > 0)
					{
						views[0].GetFields();
					}
				}
			}
			catch (Exception)
			{
			}
			ObjectDataSourceDesigner.MergeParameters(this._objectDataSource.DeleteParameters, this.DeleteMethodInfo, this.DeleteMethodDataObjectType);
			ObjectDataSourceDesigner.MergeParameters(this._objectDataSource.InsertParameters, this.InsertMethodInfo, this.InsertMethodDataObjectType);
			ObjectDataSourceDesigner.MergeParameters(this._objectDataSource.UpdateParameters, this.UpdateMethodInfo, this.UpdateMethodDataObjectType);
			string text2 = string.Empty;
			if (this.DeleteMethodDataObjectType != null)
			{
				text2 = this.DeleteMethodDataObjectType.FullName;
			}
			else if (this.InsertMethodDataObjectType != null)
			{
				text2 = this.InsertMethodDataObjectType.FullName;
			}
			else if (this.UpdateMethodDataObjectType != null)
			{
				text2 = this.UpdateMethodDataObjectType.FullName;
			}
			if (this._objectDataSource.DataObjectTypeName != text2)
			{
				PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(this._objectDataSource)["DataObjectTypeName"];
				propertyDescriptor.ResetValue(this._objectDataSource);
				propertyDescriptor.SetValue(this._objectDataSource, text2);
			}
			if (methodInfo != null)
			{
				this._objectDataSourceDesigner.RefreshSchema(methodInfo.ReflectedType, methodInfo.Name, methodInfo.ReturnType, true);
			}
		}

		// Token: 0x060029DD RID: 10717 RVA: 0x000E5CFC File Offset: 0x000E4CFC
		public override bool OnNext()
		{
			List<Type> list = new List<Type>();
			Type deleteMethodDataObjectType = this.DeleteMethodDataObjectType;
			if (deleteMethodDataObjectType != null)
			{
				list.Add(deleteMethodDataObjectType);
			}
			Type insertMethodDataObjectType = this.InsertMethodDataObjectType;
			if (insertMethodDataObjectType != null)
			{
				list.Add(insertMethodDataObjectType);
			}
			Type updateMethodDataObjectType = this.UpdateMethodDataObjectType;
			if (updateMethodDataObjectType != null)
			{
				list.Add(updateMethodDataObjectType);
			}
			if (list.Count > 1)
			{
				Type type = list[0];
				for (int i = 1; i < list.Count; i++)
				{
					if (type != list[i])
					{
						UIServiceHelper.ShowError(base.ServiceProvider, SR.GetString("ObjectDataSourceChooseMethodsPanel_IncompatibleDataObjectTypes"));
						return false;
					}
				}
			}
			MethodInfo selectMethodInfo = this.SelectMethodInfo;
			if (selectMethodInfo == null)
			{
				return false;
			}
			ParameterInfo[] parameters = selectMethodInfo.GetParameters();
			if (parameters.Length <= 0)
			{
				return true;
			}
			ObjectDataSourceConfigureParametersPanel objectDataSourceConfigureParametersPanel = base.NextPanel as ObjectDataSourceConfigureParametersPanel;
			if (objectDataSourceConfigureParametersPanel == null)
			{
				objectDataSourceConfigureParametersPanel = ((ObjectDataSourceWizardForm)base.ParentWizard).GetParametersPanel();
				base.NextPanel = objectDataSourceConfigureParametersPanel;
				objectDataSourceConfigureParametersPanel.InitializeParameters(this._objectDataSource.SelectParameters);
			}
			objectDataSourceConfigureParametersPanel.SetMethod(this.SelectMethodInfo);
			return true;
		}

		// Token: 0x060029DE RID: 10718 RVA: 0x000E5DFD File Offset: 0x000E4DFD
		public override void OnPrevious()
		{
		}

		// Token: 0x060029DF RID: 10719 RVA: 0x000E5DFF File Offset: 0x000E4DFF
		private void OnSelectMethodChanged(object sender, EventArgs e)
		{
			this.UpdateEnabledState();
		}

		// Token: 0x060029E0 RID: 10720 RVA: 0x000E5E07 File Offset: 0x000E4E07
		protected override void OnVisibleChanged(EventArgs e)
		{
			base.OnVisibleChanged(e);
			if (base.Visible)
			{
				this.UpdateEnabledState();
			}
		}

		// Token: 0x060029E1 RID: 10721 RVA: 0x000E5E20 File Offset: 0x000E4E20
		private static MethodInfo[] GetMethods(Type type)
		{
			MethodInfo[] methods = type.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy);
			List<MethodInfo> list = new List<MethodInfo>();
			foreach (MethodInfo methodInfo in methods)
			{
				if (((methodInfo.GetBaseDefinition().DeclaringType != typeof(object)) & !methodInfo.IsSpecialName) && !methodInfo.IsAbstract)
				{
					list.Add(methodInfo);
				}
			}
			return list.ToArray();
		}

		// Token: 0x060029E2 RID: 10722 RVA: 0x000E5E90 File Offset: 0x000E4E90
		public void SetType(Type type)
		{
			Cursor cursor = Cursor.Current;
			try
			{
				Cursor.Current = Cursors.WaitCursor;
				MethodInfo[] methods = ObjectDataSourceChooseMethodsPanel.GetMethods(type);
				this._methodsTabControl.SelectedIndex = 0;
				Type type2 = ObjectDataSourceDesigner.GetType(base.ServiceProvider, this._objectDataSource.DataObjectTypeName, true);
				this._selectObjectDataSourceMethodEditor.SetMethodInformation(methods, this._objectDataSource.SelectMethod, this._objectDataSource.SelectParameters, DataObjectMethodType.Select, type2);
				this._insertObjectDataSourceMethodEditor.SetMethodInformation(methods, this._objectDataSource.InsertMethod, this._objectDataSource.InsertParameters, DataObjectMethodType.Insert, type2);
				this._updateObjectDataSourceMethodEditor.SetMethodInformation(methods, this._objectDataSource.UpdateMethod, this._objectDataSource.UpdateParameters, DataObjectMethodType.Update, type2);
				this._deleteObjectDataSourceMethodEditor.SetMethodInformation(methods, this._objectDataSource.DeleteMethod, this._objectDataSource.DeleteParameters, DataObjectMethodType.Delete, type2);
			}
			finally
			{
				Cursor.Current = cursor;
			}
			this.UpdateEnabledState();
		}

		// Token: 0x060029E3 RID: 10723 RVA: 0x000E5F88 File Offset: 0x000E4F88
		private void UpdateEnabledState()
		{
			MethodInfo selectMethodInfo = this.SelectMethodInfo;
			if (selectMethodInfo != null)
			{
				ParameterInfo[] parameters = selectMethodInfo.GetParameters();
				bool flag = parameters.Length > 0;
				base.ParentWizard.NextButton.Enabled = flag;
				base.ParentWizard.FinishButton.Enabled = !flag;
				return;
			}
			base.ParentWizard.NextButton.Enabled = false;
			base.ParentWizard.FinishButton.Enabled = false;
		}

		// Token: 0x04001CAF RID: 7343
		private ObjectDataSource _objectDataSource;

		// Token: 0x04001CB0 RID: 7344
		private ObjectDataSourceDesigner _objectDataSourceDesigner;
	}
}
