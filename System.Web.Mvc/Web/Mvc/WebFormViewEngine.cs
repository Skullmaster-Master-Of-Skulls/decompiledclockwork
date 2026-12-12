using System;

namespace System.Web.Mvc
{
	/// <summary>Represents a view engine that is used to render a Web Forms page to the response.</summary>
	// Token: 0x020001F6 RID: 502
	public class WebFormViewEngine : BuildManagerViewEngine
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.WebFormViewEngine" /> class.</summary>
		// Token: 0x06000F4A RID: 3914 RVA: 0x00028147 File Offset: 0x00026347
		public WebFormViewEngine()
			: this(null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.WebFormViewEngine" /> class using the specified view page activator.</summary>
		/// <param name="viewPageActivator">An instance of a class that implements the <see cref="T:System.Web.Mvc.IViewPageActivator" /> interface.</param>
		// Token: 0x06000F4B RID: 3915 RVA: 0x00028150 File Offset: 0x00026350
		public WebFormViewEngine(IViewPageActivator viewPageActivator)
			: base(viewPageActivator)
		{
			base.MasterLocationFormats = new string[] { "~/Views/{1}/{0}.master", "~/Views/Shared/{0}.master" };
			base.AreaMasterLocationFormats = new string[] { "~/Areas/{2}/Views/{1}/{0}.master", "~/Areas/{2}/Views/Shared/{0}.master" };
			base.ViewLocationFormats = new string[] { "~/Views/{1}/{0}.aspx", "~/Views/{1}/{0}.ascx", "~/Views/Shared/{0}.aspx", "~/Views/Shared/{0}.ascx" };
			base.AreaViewLocationFormats = new string[] { "~/Areas/{2}/Views/{1}/{0}.aspx", "~/Areas/{2}/Views/{1}/{0}.ascx", "~/Areas/{2}/Views/Shared/{0}.aspx", "~/Areas/{2}/Views/Shared/{0}.ascx" };
			base.PartialViewLocationFormats = base.ViewLocationFormats;
			base.AreaPartialViewLocationFormats = base.AreaViewLocationFormats;
			base.FileExtensions = new string[] { "aspx", "ascx", "master" };
		}

		/// <summary>Creates the specified partial view by using the specified controller context.</summary>
		/// <returns>The partial view.</returns>
		/// <param name="controllerContext">The controller context.</param>
		/// <param name="partialPath">The partial path.</param>
		// Token: 0x06000F4C RID: 3916 RVA: 0x0002823F File Offset: 0x0002643F
		protected override IView CreatePartialView(ControllerContext controllerContext, string partialPath)
		{
			return new WebFormView(controllerContext, partialPath, null, base.ViewPageActivator);
		}

		/// <summary>Creates the specified view by using the specified controller context and the paths of the view and master view.</summary>
		/// <returns>The view.</returns>
		/// <param name="controllerContext">The controller context.</param>
		/// <param name="viewPath">The view path.</param>
		/// <param name="masterPath">The master-view path.</param>
		// Token: 0x06000F4D RID: 3917 RVA: 0x0002824F File Offset: 0x0002644F
		protected override IView CreateView(ControllerContext controllerContext, string viewPath, string masterPath)
		{
			return new WebFormView(controllerContext, viewPath, masterPath, base.ViewPageActivator);
		}
	}
}
