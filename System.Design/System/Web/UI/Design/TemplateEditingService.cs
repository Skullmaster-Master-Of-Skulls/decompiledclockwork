using System;
using System.ComponentModel.Design;
using System.Design;
using System.Security.Permissions;
using System.Web.UI.WebControls;

namespace System.Web.UI.Design
{
	/// <summary>Provides services for editing control templates at design time. This class cannot be inherited.</summary>
	// Token: 0x0200006F RID: 111
	[Obsolete("Use of this type is not recommended because template editing is handled in ControlDesigner. To support template editing expose template data in the TemplateGroups property and call SetViewFlags(ViewFlags.TemplateEditing, true). http://go.microsoft.com/fwlink/?linkid=14202")]
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public sealed class TemplateEditingService : ITemplateEditingService, IDisposable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Design.TemplateEditingService" /> class with the specified designer host.</summary>
		/// <param name="designerHost">An <see cref="T:System.ComponentModel.Design.IDesignerHost" /> implementation, used to access components at design time.</param>
		// Token: 0x06000373 RID: 883 RVA: 0x00011AF7 File Offset: 0x0000FCF7
		public TemplateEditingService(IDesignerHost designerHost)
		{
			if (designerHost == null)
			{
				throw new ArgumentNullException("designerHost");
			}
			this.designerHost = designerHost;
		}

		/// <summary>Gets a value that indicates whether the service supports nested template editing.</summary>
		/// <returns>
		///   <see langword="true" /> if the service supports nested template editing; otherwise, <see langword="false" />.</returns>
		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000374 RID: 884 RVA: 0x0000445B File Offset: 0x0000265B
		public bool SupportsNestedTemplateEditing
		{
			get
			{
				return false;
			}
		}

		/// <summary>Creates a new template editing frame for the specified templated control designer, using the specified name and templates.</summary>
		/// <param name="designer">The <see cref="T:System.Web.UI.Design.TemplatedControlDesigner" /> that will use the template editing frame.</param>
		/// <param name="frameName">The name of the editing frame that will be displayed on the frame. Typically, this is the same as the <see cref="P:System.ComponentModel.Design.DesignerVerb.Text" /> used as the menu text for the <see cref="T:System.Web.UI.Design.TemplateEditingVerb" /> that is invoked to create the frame.</param>
		/// <param name="templateNames">An array of names for the templates that the template editing frame will contain.</param>
		/// <returns>The new <see cref="T:System.Web.UI.Design.ITemplateEditingFrame" />.</returns>
		// Token: 0x06000375 RID: 885 RVA: 0x00011B14 File Offset: 0x0000FD14
		public ITemplateEditingFrame CreateFrame(TemplatedControlDesigner designer, string frameName, string[] templateNames)
		{
			return this.CreateFrame(designer, frameName, templateNames, null, null);
		}

		/// <summary>Creates a new template editing frame for the specified <see cref="T:System.Web.UI.Design.TemplatedControlDesigner" /> object, using the specified name, template names, control style, and template styles.</summary>
		/// <param name="designer">The <see cref="T:System.Web.UI.Design.TemplatedControlDesigner" /> that will use the template editing frame.</param>
		/// <param name="frameName">The name of the editing frame that will be displayed on the frame. Typically, this is the same as the <see cref="P:System.ComponentModel.Design.DesignerVerb.Text" /> used as the menu text for the <see cref="T:System.Web.UI.Design.TemplateEditingVerb" /> that is invoked to create the frame.</param>
		/// <param name="templateNames">An array of names for the templates that the template editing frame will contain.</param>
		/// <param name="controlStyle">The control <see cref="T:System.Web.UI.WebControls.Style" /> for the editing frame.</param>
		/// <param name="templateStyles">An array of type <see cref="T:System.Web.UI.WebControls.Style" /> that represents the template styles for the editing frame.</param>
		/// <returns>The new <see cref="T:System.Web.UI.Design.ITemplateEditingFrame" />.</returns>
		// Token: 0x06000376 RID: 886 RVA: 0x00011B24 File Offset: 0x0000FD24
		public ITemplateEditingFrame CreateFrame(TemplatedControlDesigner designer, string frameName, string[] templateNames, Style controlStyle, Style[] templateStyles)
		{
			if (designer == null)
			{
				throw new ArgumentNullException("designer");
			}
			if (frameName == null || frameName.Length == 0)
			{
				throw new ArgumentNullException("frameName");
			}
			if (templateNames == null || templateNames.Length == 0)
			{
				throw new ArgumentException("templateNames");
			}
			if (templateStyles != null && templateStyles.Length != templateNames.Length)
			{
				throw new ArgumentException("templateStyles");
			}
			frameName = this.CreateFrameName(frameName);
			return new TemplateEditingFrame(designer, frameName, templateNames, controlStyle, templateStyles);
		}

		// Token: 0x06000377 RID: 887 RVA: 0x00011B94 File Offset: 0x0000FD94
		private string CreateFrameName(string frameName)
		{
			int num = frameName.IndexOf('&');
			if (num < 0)
			{
				return frameName;
			}
			if (num == 0)
			{
				return frameName.Substring(num + 1);
			}
			return frameName.Substring(0, num) + frameName.Substring(num + 1);
		}

		/// <summary>Releases all resources that are used by the <see cref="T:System.Web.UI.Design.TemplateEditingService" /> object.</summary>
		// Token: 0x06000378 RID: 888 RVA: 0x00011BD3 File Offset: 0x0000FDD3
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000379 RID: 889 RVA: 0x00011BE4 File Offset: 0x0000FDE4
		~TemplateEditingService()
		{
			this.Dispose(false);
		}

		// Token: 0x0600037A RID: 890 RVA: 0x00011C14 File Offset: 0x0000FE14
		private void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.designerHost = null;
			}
		}

		/// <summary>Gets the name of the parent template.</summary>
		/// <param name="control">The <see cref="T:System.Web.UI.Control" /> for which to get the name of the parent template.</param>
		/// <returns>The name of the parent template.</returns>
		// Token: 0x0600037B RID: 891 RVA: 0x00011C20 File Offset: 0x0000FE20
		public string GetContainingTemplateName(Control control)
		{
			string text = string.Empty;
			HtmlControlDesigner htmlControlDesigner = (HtmlControlDesigner)this.designerHost.GetDesigner(control);
			if (htmlControlDesigner != null)
			{
				IHtmlControlDesignerBehavior behaviorInternal = htmlControlDesigner.BehaviorInternal;
				NativeMethods.IHTMLElement ihtmlelement = (NativeMethods.IHTMLElement)behaviorInternal.DesignTimeElement;
				if (ihtmlelement != null)
				{
					object[] array = new object[1];
					NativeMethods.IHTMLElement parentElement;
					for (NativeMethods.IHTMLElement ihtmlelement2 = ihtmlelement.GetParentElement(); ihtmlelement2 != null; ihtmlelement2 = parentElement)
					{
						ihtmlelement2.GetAttribute("templatename", 0, array);
						if (array[0] != null && array[0].GetType() == typeof(string))
						{
							text = array[0].ToString();
							break;
						}
						parentElement = ihtmlelement2.GetParentElement();
					}
				}
			}
			return text;
		}

		// Token: 0x0400018B RID: 395
		private IDesignerHost designerHost;
	}
}
