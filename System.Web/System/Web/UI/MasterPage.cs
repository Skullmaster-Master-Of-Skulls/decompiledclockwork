using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Globalization;
using System.Web.Compilation;
using System.Web.Hosting;
using System.Web.Util;

namespace System.Web.UI
{
	/// <summary>Acts as a template and merging container for pages that are composed only of <see cref="T:System.Web.UI.WebControls.Content" /> controls and their respective child controls.</summary>
	// Token: 0x020002C4 RID: 708
	[Designer("Microsoft.VisualStudio.Web.WebForms.MasterPageWebFormDesigner, Microsoft.VisualStudio.Web, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(IRootDesigner))]
	[ControlBuilder(typeof(MasterPageControlBuilder))]
	[ParseChildren(false)]
	public class MasterPage : UserControl
	{
		/// <summary>Gets a list of content controls that are associated with the master page. </summary>
		/// <returns>An <see cref="T:System.Collections.IList" /> of content controls associated with the master page. </returns>
		// Token: 0x170008D6 RID: 2262
		// (get) Token: 0x06001FF4 RID: 8180 RVA: 0x000657C8 File Offset: 0x000639C8
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected internal IDictionary ContentTemplates
		{
			get
			{
				return this._contentTemplates;
			}
		}

		/// <summary>Gets a list of <see cref="T:System.Web.UI.WebControls.ContentPlaceHolder" /> controls that the master page uses to define different content regions.</summary>
		/// <returns>An <see cref="T:System.Collections.IList" /> of <see cref="T:System.Web.UI.WebControls.ContentPlaceHolder" /> controls that the master page uses as placeholders for <see cref="T:System.Web.UI.WebControls.Content" /> controls found in content pages.</returns>
		// Token: 0x170008D7 RID: 2263
		// (get) Token: 0x06001FF5 RID: 8181 RVA: 0x000657D0 File Offset: 0x000639D0
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected internal IList ContentPlaceHolders
		{
			get
			{
				if (this._contentPlaceHolders == null)
				{
					this._contentPlaceHolders = new ArrayList();
				}
				return this._contentPlaceHolders;
			}
		}

		/// <summary>Gets the parent master page of the current master in nested master pages scenarios.</summary>
		/// <returns>The master page that is the parent of the current master page; otherwise, <see langword="null" />, if the current master page has no parent.</returns>
		// Token: 0x170008D8 RID: 2264
		// (get) Token: 0x06001FF6 RID: 8182 RVA: 0x000657EB File Offset: 0x000639EB
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("MasterPage_MasterPage")]
		public MasterPage Master
		{
			get
			{
				if (this._master == null && !this._masterPageApplied)
				{
					this._master = MasterPage.CreateMaster(this, this.Context, this._masterPageFile, this._contentTemplateCollection);
				}
				return this._master;
			}
		}

		/// <summary>Gets or sets the name of the master page that contains the current content.</summary>
		/// <returns>The name of the master page that is the parent of the current master page; otherwise, <see langword="null" />, if the current master page has no parent.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Web.UI.MasterPage.MasterPageFile" /> property can only be set in or before the <see cref="E:System.Web.UI.Page.PreInit" /> event.</exception>
		// Token: 0x170008D9 RID: 2265
		// (get) Token: 0x06001FF7 RID: 8183 RVA: 0x00065821 File Offset: 0x00063A21
		// (set) Token: 0x06001FF8 RID: 8184 RVA: 0x00065830 File Offset: 0x00063A30
		[DefaultValue("")]
		[WebCategory("Behavior")]
		[WebSysDescription("MasterPage_MasterPageFile")]
		public string MasterPageFile
		{
			get
			{
				return VirtualPath.GetVirtualPathString(this._masterPageFile);
			}
			set
			{
				if (this._masterPageApplied)
				{
					throw new InvalidOperationException(SR.GetString("PropertySetBeforePageEvent", new object[] { "MasterPageFile", "Page_PreInit" }));
				}
				if (value != VirtualPath.GetVirtualPathString(this._masterPageFile))
				{
					this._masterPageFile = VirtualPath.CreateAllowNull(value);
					if (this._master != null && this.Controls.Contains(this._master))
					{
						this.Controls.Remove(this._master);
					}
					this._master = null;
				}
			}
		}

		/// <summary>Adds a <see cref="T:System.Web.UI.WebControls.Content" /> control to the <see cref="P:System.Web.UI.MasterPage.ContentTemplates" /> dictionary.</summary>
		/// <param name="templateName">A unique name for the <see cref="T:System.Web.UI.WebControls.Content" />.</param>
		/// <param name="template">The <see cref="T:System.Web.UI.WebControls.Content" />.</param>
		/// <exception cref="T:System.Web.HttpException">A <see cref="T:System.Web.UI.WebControls.Content" /> control with the same name already exists in the <see cref="P:System.Web.UI.MasterPage.ContentTemplates" /> dictionary.</exception>
		// Token: 0x06001FF9 RID: 8185 RVA: 0x000658C0 File Offset: 0x00063AC0
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected internal void AddContentTemplate(string templateName, ITemplate template)
		{
			if (this._contentTemplateCollection == null)
			{
				this._contentTemplateCollection = new Hashtable(10, StringComparer.OrdinalIgnoreCase);
			}
			try
			{
				this._contentTemplateCollection.Add(templateName, template);
			}
			catch (ArgumentException)
			{
				throw new HttpException(SR.GetString("MasterPage_Multiple_content", new object[] { templateName }));
			}
		}

		// Token: 0x06001FFA RID: 8186 RVA: 0x00065924 File Offset: 0x00063B24
		internal static MasterPage CreateMaster(TemplateControl owner, HttpContext context, VirtualPath masterPageFile, IDictionary contentTemplateCollection)
		{
			MasterPage masterPage = null;
			if (masterPageFile == null)
			{
				if (contentTemplateCollection != null && contentTemplateCollection.Count > 0)
				{
					throw new HttpException(SR.GetString("Content_only_allowed_in_content_page"));
				}
				return null;
			}
			else
			{
				VirtualPath virtualPath = VirtualPathProvider.CombineVirtualPathsInternal(owner.TemplateControlVirtualPath, masterPageFile);
				ITypedWebObjectFactory typedWebObjectFactory = (ITypedWebObjectFactory)BuildManager.GetVPathBuildResult(context, virtualPath);
				if (!typeof(MasterPage).IsAssignableFrom(typedWebObjectFactory.InstantiatedType))
				{
					throw new HttpException(SR.GetString("Invalid_master_base", new object[] { masterPageFile }));
				}
				masterPage = (MasterPage)typedWebObjectFactory.CreateInstance();
				masterPage.TemplateControlVirtualPath = virtualPath;
				if (owner.HasControls())
				{
					foreach (object obj in owner.Controls)
					{
						Control control = (Control)obj;
						LiteralControl literalControl = control as LiteralControl;
						if (literalControl == null || Util.FirstNonWhiteSpaceIndex(literalControl.Text) >= 0)
						{
							throw new HttpException(SR.GetString("Content_allowed_in_top_level_only"));
						}
					}
					owner.Controls.Clear();
				}
				if (owner.Controls.IsReadOnly)
				{
					throw new HttpException(SR.GetString("MasterPage_Cannot_ApplyTo_ReadOnly_Collection"));
				}
				if (contentTemplateCollection != null)
				{
					foreach (object obj2 in contentTemplateCollection.Keys)
					{
						string text = (string)obj2;
						if (!masterPage.ContentPlaceHolders.Contains(text.ToLower(CultureInfo.InvariantCulture)))
						{
							throw new HttpException(SR.GetString("MasterPage_doesnt_have_contentplaceholder", new object[] { text, masterPageFile }));
						}
					}
					masterPage._contentTemplates = contentTemplateCollection;
				}
				masterPage._ownerControl = owner;
				masterPage.InitializeAsUserControl(owner.Page);
				owner.Controls.Add(masterPage);
				return masterPage;
			}
		}

		// Token: 0x06001FFB RID: 8187 RVA: 0x00065B08 File Offset: 0x00063D08
		internal static void ApplyMasterRecursive(MasterPage master, IList appliedMasterFilePaths)
		{
			if (master.Master != null)
			{
				string text = master._masterPageFile.VirtualPathString.ToLower(CultureInfo.InvariantCulture);
				if (appliedMasterFilePaths.Contains(text))
				{
					throw new InvalidOperationException(SR.GetString("MasterPage_Circular_Master_Not_Allowed", new object[] { master._masterPageFile }));
				}
				appliedMasterFilePaths.Add(text);
				MasterPage.ApplyMasterRecursive(master.Master, appliedMasterFilePaths);
			}
			master._masterPageApplied = true;
		}

		/// <summary>Provides a method to set the current template control to a page that owns the master page.</summary>
		/// <param name="contentPlaceHolder">The control that represents the container of the content.</param>
		/// <param name="template">The <see cref="T:System.Web.UI.WebControls.Content" /> instance to use.</param>
		// Token: 0x06001FFC RID: 8188 RVA: 0x00065B78 File Offset: 0x00063D78
		public void InstantiateInContentPlaceHolder(Control contentPlaceHolder, ITemplate template)
		{
			HttpContext httpContext = HttpContext.Current;
			TemplateControl templateControl = httpContext.TemplateControl;
			httpContext.TemplateControl = this._ownerControl;
			try
			{
				template.InstantiateIn(contentPlaceHolder);
			}
			finally
			{
				httpContext.TemplateControl = templateControl;
			}
		}

		// Token: 0x04001ABE RID: 6846
		private VirtualPath _masterPageFile;

		// Token: 0x04001ABF RID: 6847
		private MasterPage _master;

		// Token: 0x04001AC0 RID: 6848
		private IDictionary _contentTemplates;

		// Token: 0x04001AC1 RID: 6849
		private IDictionary _contentTemplateCollection;

		// Token: 0x04001AC2 RID: 6850
		private IList _contentPlaceHolders;

		// Token: 0x04001AC3 RID: 6851
		private bool _masterPageApplied;

		// Token: 0x04001AC4 RID: 6852
		internal TemplateControl _ownerControl;
	}
}
