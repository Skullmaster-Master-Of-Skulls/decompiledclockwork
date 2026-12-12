using System;
using System.Design;
using System.Drawing;
using System.Reflection;
using System.Web.UI.Design.Util;
using System.Web.UI.WebControls;
using System.Windows.Forms;

namespace System.Web.UI.Design.WebControls
{
	// Token: 0x02000485 RID: 1157
	internal sealed partial class ObjectDataSourceConfigureParametersPanel : WizardPanel
	{
		// Token: 0x060029F9 RID: 10745 RVA: 0x000E6AD9 File Offset: 0x000E5AD9
		public ObjectDataSourceConfigureParametersPanel(ObjectDataSourceDesigner objectDataSourceDesigner)
		{
			this._objectDataSourceDesigner = objectDataSourceDesigner;
			this._objectDataSource = (ObjectDataSource)this._objectDataSourceDesigner.Component;
			this.InitializeComponent();
			this.InitializeUI();
			this._parameterEditorUserControl.SetAllowCollectionChanges(false);
		}

		// Token: 0x060029FB RID: 10747 RVA: 0x000E6D88 File Offset: 0x000E5D88
		public void InitializeParameters(ParameterCollection selectParameters)
		{
			Parameter[] array = new Parameter[selectParameters.Count];
			selectParameters.CopyTo(array, 0);
			this._parameterEditorUserControl.AddParameters(array);
		}

		// Token: 0x060029FC RID: 10748 RVA: 0x000E6DB5 File Offset: 0x000E5DB5
		private void InitializeUI()
		{
			base.Caption = SR.GetString("ObjectDataSourceConfigureParametersPanel_PanelCaption");
			this._helpLabel.Text = SR.GetString("ObjectDataSourceConfigureParametersPanel_HelpLabel");
			this._signatureLabel.Text = SR.GetString("ObjectDataSource_General_MethodSignatureLabel");
		}

		// Token: 0x060029FD RID: 10749 RVA: 0x000E6DF4 File Offset: 0x000E5DF4
		protected internal override void OnComplete()
		{
			this._objectDataSource.SelectParameters.Clear();
			Parameter[] parameters = this._parameterEditorUserControl.GetParameters();
			foreach (Parameter parameter in parameters)
			{
				this._objectDataSource.SelectParameters.Add(parameter);
			}
		}

		// Token: 0x060029FE RID: 10750 RVA: 0x000E6E43 File Offset: 0x000E5E43
		public override bool OnNext()
		{
			return true;
		}

		// Token: 0x060029FF RID: 10751 RVA: 0x000E6E46 File Offset: 0x000E5E46
		private void OnParameterEditorUserControlParametersChanged(object sender, EventArgs e)
		{
			this.UpdateUI();
		}

		// Token: 0x06002A00 RID: 10752 RVA: 0x000E6E4E File Offset: 0x000E5E4E
		public override void OnPrevious()
		{
		}

		// Token: 0x06002A01 RID: 10753 RVA: 0x000E6E50 File Offset: 0x000E5E50
		protected override void OnVisibleChanged(EventArgs e)
		{
			base.OnVisibleChanged(e);
			if (base.Visible)
			{
				base.ParentWizard.NextButton.Enabled = false;
				this.UpdateUI();
			}
		}

		// Token: 0x06002A02 RID: 10754 RVA: 0x000E6E78 File Offset: 0x000E5E78
		public void ResetUI()
		{
			this._parameterEditorUserControl.ClearParameters();
		}

		// Token: 0x06002A03 RID: 10755 RVA: 0x000E6E88 File Offset: 0x000E5E88
		public void SetMethod(MethodInfo selectMethodInfo)
		{
			this._signatureTextBox.Text = ObjectDataSourceMethodEditor.GetMethodSignature(selectMethodInfo);
			Parameter[] array = ObjectDataSourceDesigner.MergeParameters(this._parameterEditorUserControl.GetParameters(), selectMethodInfo);
			this._parameterEditorUserControl.ClearParameters();
			this._parameterEditorUserControl.AddParameters(array);
		}

		// Token: 0x06002A04 RID: 10756 RVA: 0x000E6ECF File Offset: 0x000E5ECF
		private void UpdateUI()
		{
			base.ParentWizard.FinishButton.Enabled = this._parameterEditorUserControl.ParametersConfigured;
		}

		// Token: 0x04001CC6 RID: 7366
		private ObjectDataSourceDesigner _objectDataSourceDesigner;
	}
}
