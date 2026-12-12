using System;
using System.ComponentModel;
using System.Security.Permissions;

namespace System.Web.UI.WebControls
{
	/// <summary>Specifies a section on an output-cached Web page that is exempt from caching. At this location, dynamic content is retrieved and substituted for the <see cref="T:System.Web.UI.WebControls.Substitution" /> control.</summary>
	// Token: 0x020004E0 RID: 1248
	[DefaultProperty("MethodName")]
	[Designer("System.Web.UI.Design.WebControls.SubstitutionDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ParseChildren(true)]
	[PersistChildren(false)]
	public class Substitution : Control
	{
		/// <summary>Gets or sets the name of the callback method to invoke when the <see cref="T:System.Web.UI.WebControls.Substitution" /> control executes.</summary>
		/// <returns>A string that represents the name of the method to invoke when the <see cref="T:System.Web.UI.WebControls.Substitution" /> control executes.</returns>
		// Token: 0x1700122B RID: 4651
		// (get) Token: 0x06003E5C RID: 15964 RVA: 0x000C8F38 File Offset: 0x000C7138
		// (set) Token: 0x06003E5D RID: 15965 RVA: 0x000C8F65 File Offset: 0x000C7165
		[DefaultValue("")]
		[WebCategory("Behavior")]
		[WebSysDescription("Substitution_MethodNameDescr")]
		public virtual string MethodName
		{
			get
			{
				string text = this.ViewState["MethodName"] as string;
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["MethodName"] = value;
			}
		}

		/// <summary>Returns an <see cref="T:System.Web.UI.EmptyControlCollection" /> object, indicating that the <see cref="T:System.Web.UI.WebControls.Substitution" /> control does not support child controls.</summary>
		/// <returns>An <see cref="T:System.Web.UI.EmptyControlCollection" />, indicating that the control does not support child controls.</returns>
		// Token: 0x06003E5E RID: 15966 RVA: 0x0006080F File Offset: 0x0005EA0F
		protected override ControlCollection CreateControlCollection()
		{
			return new EmptyControlCollection(this);
		}

		// Token: 0x06003E5F RID: 15967 RVA: 0x000C8F78 File Offset: 0x000C7178
		[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
		private HttpResponseSubstitutionCallback GetDelegate(Type targetType, string methodName)
		{
			return (HttpResponseSubstitutionCallback)Delegate.CreateDelegate(typeof(HttpResponseSubstitutionCallback), targetType, methodName);
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.PreRender" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object that contains the event data. </param>
		/// <exception cref="T:System.Web.HttpException">The parent control or master page is cached.</exception>
		// Token: 0x06003E60 RID: 15968 RVA: 0x000C8F90 File Offset: 0x000C7190
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			for (Control control = this.Parent; control != null; control = control.Parent)
			{
				if (control is BasePartialCachingControl)
				{
					throw new HttpException(SR.GetString("Substitution_CannotBeInCachedControl"));
				}
			}
		}

		/// <summary>Sends server control content to a provided <see cref="T:System.Web.UI.HtmlTextWriter" /> object, which writes the content to be rendered on the clien</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> object that receives the server control content.</param>
		// Token: 0x06003E61 RID: 15969 RVA: 0x000C8FCF File Offset: 0x000C71CF
		protected internal override void Render(HtmlTextWriter writer)
		{
			this.RenderMarkup(writer);
		}

		// Token: 0x06003E62 RID: 15970 RVA: 0x000C8FD8 File Offset: 0x000C71D8
		internal void RenderMarkup(HtmlTextWriter writer)
		{
			if (this.MethodName.Length == 0)
			{
				return;
			}
			TemplateControl templateControl = base.TemplateControl;
			if (templateControl == null)
			{
				return;
			}
			HttpResponseSubstitutionCallback httpResponseSubstitutionCallback = null;
			try
			{
				httpResponseSubstitutionCallback = this.GetDelegate(templateControl.GetType(), this.MethodName);
			}
			catch
			{
			}
			if (httpResponseSubstitutionCallback == null)
			{
				throw new HttpException(SR.GetString("Substitution_BadMethodName", new object[] { this.MethodName }));
			}
			this.Page.Response.WriteSubstitution(httpResponseSubstitutionCallback);
		}
	}
}
