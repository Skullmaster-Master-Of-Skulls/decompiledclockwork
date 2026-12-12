using System;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Defines a common set of properties for the several display modes that a Web Parts page can enter.</summary>
	// Token: 0x02000592 RID: 1426
	public abstract class WebPartDisplayMode
	{
		/// <summary>Initializes a value for the name of the display mode.</summary>
		/// <param name="name">The name of the display mode.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="name" /> parameter is <see langword="null" />.</exception>
		// Token: 0x060047F9 RID: 18425 RVA: 0x000EC90C File Offset: 0x000EAB0C
		protected WebPartDisplayMode(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			this._name = name;
		}

		/// <summary>Gets a value that determines whether users can change the layout of a Web Parts page when the page is in a certain display mode.</summary>
		/// <returns>
		///     <see langword="true" /> if users can change the page layout; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17001547 RID: 5447
		// (get) Token: 0x060047FA RID: 18426 RVA: 0x00007722 File Offset: 0x00005922
		public virtual bool AllowPageDesign
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value that indicates whether a certain display mode is associated with a class that derives from the <see cref="T:System.Web.UI.WebControls.WebParts.ToolZone" /> class.</summary>
		/// <returns>
		///     <see langword="true" /> if the display mode is associated with a <see cref="T:System.Web.UI.WebControls.WebParts.ToolZone" /> class; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17001548 RID: 5448
		// (get) Token: 0x060047FB RID: 18427 RVA: 0x00007722 File Offset: 0x00005922
		public virtual bool AssociatedWithToolZone
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets the name of a display mode.</summary>
		/// <returns>A string that contains the name of a display mode. </returns>
		// Token: 0x17001549 RID: 5449
		// (get) Token: 0x060047FC RID: 18428 RVA: 0x000EC92E File Offset: 0x000EAB2E
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		/// <summary>Gets a value that indicates whether a particular display mode requires personalization to be enabled.</summary>
		/// <returns>A Boolean value that indicates whether personalization is required. The default is <see langword="false" />.</returns>
		// Token: 0x1700154A RID: 5450
		// (get) Token: 0x060047FD RID: 18429 RVA: 0x00007722 File Offset: 0x00005922
		public virtual bool RequiresPersonalization
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value that indicates whether controls that have their <see cref="P:System.Web.UI.WebControls.WebParts.WebPart.Hidden" /> property set to <see langword="true" /> should be displayed.</summary>
		/// <returns>A Boolean value that indicates whether hidden controls should be displayed. The default is <see langword="false" />.</returns>
		// Token: 0x1700154B RID: 5451
		// (get) Token: 0x060047FE RID: 18430 RVA: 0x00007722 File Offset: 0x00005922
		public virtual bool ShowHiddenWebParts
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value that indicates whether users can personalize a page while the page is in a certain display mode.</summary>
		/// <param name="webPartManager">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" />  control instance on the current page.</param>
		/// <returns>
		///     <see langword="true" /> if users can personalize a page; otherwise, <see langword="false" />. The default is <see langword="true" />. However, when <see cref="P:System.Web.UI.WebControls.WebParts.WebPartDisplayMode.RequiresPersonalization" /> is set to <see langword="true" />, and personalization is disabled on the page, the default will be <see langword="false" />.</returns>
		// Token: 0x060047FF RID: 18431 RVA: 0x000EC936 File Offset: 0x000EAB36
		public virtual bool IsEnabled(WebPartManager webPartManager)
		{
			return !this.RequiresPersonalization || webPartManager.Personalization.IsModifiable;
		}

		// Token: 0x04002719 RID: 10009
		private string _name;
	}
}
