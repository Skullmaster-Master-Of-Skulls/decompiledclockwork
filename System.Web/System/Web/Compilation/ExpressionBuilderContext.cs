using System;
using System.Web.UI;

namespace System.Web.Compilation
{
	/// <summary>Provides the context for an <see cref="T:System.Web.Compilation.ExpressionBuilder" /> object.</summary>
	// Token: 0x0200083A RID: 2106
	public sealed class ExpressionBuilderContext
	{
		// Token: 0x0600647D RID: 25725 RVA: 0x00160348 File Offset: 0x0015E548
		internal ExpressionBuilderContext(VirtualPath virtualPath)
		{
			this._virtualPath = virtualPath;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Compilation.ExpressionBuilderContext" /> class using the specified virtual path.</summary>
		/// <param name="virtualPath">The virtual path of the file associated with the specified <see cref="T:System.Web.Compilation.ExpressionBuilder" />.</param>
		// Token: 0x0600647E RID: 25726 RVA: 0x00160357 File Offset: 0x0015E557
		public ExpressionBuilderContext(string virtualPath)
		{
			this._virtualPath = global::System.Web.VirtualPath.Create(virtualPath);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Compilation.ExpressionBuilderContext" /> class using the specified template control.</summary>
		/// <param name="templateControl">The <see cref="T:System.Web.UI.TemplateControl" /> to use with the specified <see cref="T:System.Web.Compilation.ExpressionBuilder" />.</param>
		// Token: 0x0600647F RID: 25727 RVA: 0x0016036B File Offset: 0x0015E56B
		public ExpressionBuilderContext(TemplateControl templateControl)
		{
			this._templateControl = templateControl;
		}

		/// <summary>Provides an <see cref="T:System.Web.Compilation.ExpressionBuilder" /> object with a reference to a <see cref="T:System.Web.UI.TemplateControl" /> object.</summary>
		/// <returns>The <see cref="T:System.Web.UI.TemplateControl" /> that contains this expression.</returns>
		// Token: 0x17001C4E RID: 7246
		// (get) Token: 0x06006480 RID: 25728 RVA: 0x0016037A File Offset: 0x0015E57A
		public TemplateControl TemplateControl
		{
			get
			{
				return this._templateControl;
			}
		}

		/// <summary>Returns a virtual path to the file associated with the <see cref="T:System.Web.Compilation.ExpressionBuilderContext" /> object.</summary>
		/// <returns>The virtual path of the file associated with the <see cref="T:System.Web.Compilation.ExpressionBuilderContext" />.</returns>
		// Token: 0x17001C4F RID: 7247
		// (get) Token: 0x06006481 RID: 25729 RVA: 0x00160382 File Offset: 0x0015E582
		public string VirtualPath
		{
			get
			{
				if (this._virtualPath == null && this._templateControl != null)
				{
					return this._templateControl.AppRelativeVirtualPath;
				}
				return global::System.Web.VirtualPath.GetVirtualPathString(this._virtualPath);
			}
		}

		// Token: 0x17001C50 RID: 7248
		// (get) Token: 0x06006482 RID: 25730 RVA: 0x001603B1 File Offset: 0x0015E5B1
		internal VirtualPath VirtualPathObject
		{
			get
			{
				if (this._virtualPath == null && this._templateControl != null)
				{
					return this._templateControl.VirtualPath;
				}
				return this._virtualPath;
			}
		}

		// Token: 0x040033DF RID: 13279
		private TemplateControl _templateControl;

		// Token: 0x040033E0 RID: 13280
		private VirtualPath _virtualPath;
	}
}
