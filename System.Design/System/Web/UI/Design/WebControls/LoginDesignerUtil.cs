using System;
using System.Collections;
using System.ComponentModel.Design;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Web.UI.WebControls;

namespace System.Web.UI.Design.WebControls
{
	// Token: 0x020000DF RID: 223
	internal static class LoginDesignerUtil
	{
		// Token: 0x02000408 RID: 1032
		internal abstract class GenericConvertToTemplateHelper<ControlType, ControlDesignerType> where ControlType : WebControl, IControlDesignerAccessor where ControlDesignerType : ControlDesigner
		{
			// Token: 0x060027C8 RID: 10184 RVA: 0x000F426C File Offset: 0x000F246C
			public GenericConvertToTemplateHelper(ControlDesignerType designer, IDesignerHost designerHost)
			{
				this._designer = designer;
				this._designerHost = designerHost;
			}

			// Token: 0x1700084D RID: 2125
			// (get) Token: 0x060027C9 RID: 10185 RVA: 0x000F4282 File Offset: 0x000F2482
			protected ControlDesignerType Designer
			{
				get
				{
					return this._designer;
				}
			}

			// Token: 0x1700084E RID: 2126
			// (get) Token: 0x060027CA RID: 10186 RVA: 0x000F428A File Offset: 0x000F248A
			private ControlType ViewControl
			{
				get
				{
					return (ControlType)((object)this.Designer.ViewControl);
				}
			}

			// Token: 0x1700084F RID: 2127
			// (get) Token: 0x060027CB RID: 10187
			protected abstract string[] PersistedControlIDs { get; }

			// Token: 0x17000850 RID: 2128
			// (get) Token: 0x060027CC RID: 10188
			protected abstract string[] PersistedIfNotVisibleControlIDs { get; }

			// Token: 0x060027CD RID: 10189
			protected abstract Control GetDefaultTemplateContents();

			// Token: 0x060027CE RID: 10190
			protected abstract Style GetFailureTextStyle(ControlType control);

			// Token: 0x060027CF RID: 10191
			protected abstract ITemplate GetTemplate(ControlType control);

			// Token: 0x060027D0 RID: 10192 RVA: 0x000F42A4 File Offset: 0x000F24A4
			private void ConvertPersistedControlsToLiteralControls(Control defaultTemplateContents)
			{
				foreach (string text in this.PersistedControlIDs)
				{
					Control control = defaultTemplateContents.FindControl(text);
					if (control != null)
					{
						if (Array.IndexOf<string>(this.PersistedIfNotVisibleControlIDs, text) >= 0)
						{
							control.Visible = true;
							control.Parent.Visible = true;
							control.Parent.Parent.Visible = true;
						}
						if (control.Visible)
						{
							string text2 = ControlPersister.PersistControl(control, this._designerHost);
							LiteralControl literalControl = new LiteralControl(text2);
							ControlCollection controls = control.Parent.Controls;
							int num = controls.IndexOf(control);
							controls.Remove(control);
							controls.AddAt(num, literalControl);
						}
					}
				}
			}

			// Token: 0x060027D1 RID: 10193 RVA: 0x000F4358 File Offset: 0x000F2558
			public ITemplate ConvertToTemplate()
			{
				ITemplate template = this.GetTemplate(this.ViewControl);
				ITemplate template2;
				if (template != null)
				{
					template2 = template;
				}
				else
				{
					this._designer.ViewControlCreated = false;
					Hashtable hashtable = new Hashtable(1);
					hashtable.Add("ConvertToTemplate", true);
					this.ViewControl.SetDesignModeState(hashtable);
					this._designer.GetDesignTimeHtml();
					Control defaultTemplateContents = this.GetDefaultTemplateContents();
					this.SetFailureTextStyle(defaultTemplateContents);
					this.ConvertPersistedControlsToLiteralControls(defaultTemplateContents);
					StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
					HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
					defaultTemplateContents.RenderControl(htmlTextWriter);
					template2 = ControlParser.ParseTemplate(this._designerHost, stringWriter.ToString());
					Hashtable hashtable2 = new Hashtable(1);
					hashtable2.Add("ConvertToTemplate", false);
					this.ViewControl.SetDesignModeState(hashtable2);
				}
				return template2;
			}

			// Token: 0x060027D2 RID: 10194 RVA: 0x000F443C File Offset: 0x000F263C
			private void SetFailureTextStyle(Control defaultTemplateContents)
			{
				Control control = defaultTemplateContents.FindControl("FailureText");
				if (control != null)
				{
					TableCell tableCell = (TableCell)control.Parent;
					tableCell.ForeColor = Color.Red;
					tableCell.ApplyStyle(this.GetFailureTextStyle(this.ViewControl));
					control.EnableViewState = false;
				}
			}

			// Token: 0x04001C6F RID: 7279
			private const string _failureTextID = "FailureText";

			// Token: 0x04001C70 RID: 7280
			private ControlDesignerType _designer;

			// Token: 0x04001C71 RID: 7281
			private IDesignerHost _designerHost;
		}
	}
}
