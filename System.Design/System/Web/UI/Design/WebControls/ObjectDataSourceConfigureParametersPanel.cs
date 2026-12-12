using System;
using System.Design;
using System.Drawing;
using System.Reflection;
using System.Web.UI.Design.Util;
using System.Web.UI.WebControls;
using System.Windows.Forms;

namespace System.Web.UI.Design.WebControls
{
	// Token: 0x020000EE RID: 238
	internal sealed partial class ObjectDataSourceConfigureParametersPanel : WizardPanel
	{
		// Token: 0x06000831 RID: 2097 RVA: 0x0002E198 File Offset: 0x0002C398
		public ObjectDataSourceConfigureParametersPanel(ObjectDataSourceDesigner objectDataSourceDesigner)
		{
			this._objectDataSourceDesigner = objectDataSourceDesigner;
			this._objectDataSource = (ObjectDataSource)this._objectDataSourceDesigner.Component;
			this.InitializeComponent();
			this.InitializeUI();
			this._parameterEditorUserControl.SetAllowCollectionChanges(false);
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x0002E448 File Offset: 0x0002C648
		public void InitializeParameters(ParameterCollection selectParameters)
		{
			Parameter[] array = new Parameter[selectParameters.Count];
			selectParameters.CopyTo(array, 0);
			this._parameterEditorUserControl.AddParameters(array);
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x0002E475 File Offset: 0x0002C675
		private void InitializeUI()
		{
			base.Caption = SR.GetString("ObjectDataSourceConfigureParametersPanel_PanelCaption");
			this._helpLabel.Text = SR.GetString("ObjectDataSourceConfigureParametersPanel_HelpLabel");
			this._signatureLabel.Text = SR.GetString("ObjectDataSource_General_MethodSignatureLabel");
		}

		// Token: 0x06000835 RID: 2101 RVA: 0x0002E4B4 File Offset: 0x0002C6B4
		protected internal override void OnComplete()
		{
			this._objectDataSource.SelectParameters.Clear();
			Parameter[] parameters = this._parameterEditorUserControl.GetParameters();
			foreach (Parameter parameter in parameters)
			{
				this._objectDataSource.SelectParameters.Add(parameter);
			}
		}

		// Token: 0x06000836 RID: 2102 RVA: 0x00003B0F File Offset: 0x00001D0F
		public override bool OnNext()
		{
			return true;
		}

		// Token: 0x06000837 RID: 2103 RVA: 0x0002E503 File Offset: 0x0002C703
		private void OnParameterEditorUserControlParametersChanged(object sender, EventArgs e)
		{
			this.UpdateUI();
		}

		// Token: 0x06000838 RID: 2104 RVA: 0x00003937 File Offset: 0x00001B37
		public override void OnPrevious()
		{
		}

		// Token: 0x06000839 RID: 2105 RVA: 0x0002E50B File Offset: 0x0002C70B
		protected override void OnVisibleChanged(EventArgs e)
		{
			base.OnVisibleChanged(e);
			if (base.Visible)
			{
				base.ParentWizard.NextButton.Enabled = false;
				this.UpdateUI();
			}
		}

		// Token: 0x0600083A RID: 2106 RVA: 0x0002E533 File Offset: 0x0002C733
		public void ResetUI()
		{
			this._parameterEditorUserControl.ClearParameters();
		}

		// Token: 0x0600083B RID: 2107 RVA: 0x0002E540 File Offset: 0x0002C740
		public void SetMethod(MethodInfo selectMethodInfo)
		{
			this._signatureTextBox.Text = ObjectDataSourceMethodEditor.GetMethodSignature(selectMethodInfo);
			Parameter[] array = ObjectDataSourceDesigner.MergeParameters(this._parameterEditorUserControl.GetParameters(), selectMethodInfo);
			this._parameterEditorUserControl.ClearParameters();
			this._parameterEditorUserControl.AddParameters(array);
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x0002E587 File Offset: 0x0002C787
		private void UpdateUI()
		{
			base.ParentWizard.FinishButton.Enabled = this._parameterEditorUserControl.ParametersConfigured;
		}

		// Token: 0x040004DD RID: 1245
		private ObjectDataSourceDesigner _objectDataSourceDesigner;
	}
}
