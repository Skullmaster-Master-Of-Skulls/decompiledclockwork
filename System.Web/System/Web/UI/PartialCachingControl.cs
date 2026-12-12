using System;
using System.Web.Util;

namespace System.Web.UI
{
	/// <summary>Created when a user control (.ascx file) is specified for output caching, using either the  page directive or the <see cref="T:System.Web.UI.PartialCachingAttribute" /> attribute, and the user control is inserted into a page's control hierarchy by dynamically loading the user control with the <see cref="M:System.Web.UI.TemplateControl.LoadControl(System.String)" /> method.</summary>
	// Token: 0x020002EB RID: 747
	public class PartialCachingControl : BasePartialCachingControl
	{
		/// <summary>Gets a reference to the user control that is cached.</summary>
		/// <returns>The user control that is cached.</returns>
		// Token: 0x170009BB RID: 2491
		// (get) Token: 0x060022C5 RID: 8901 RVA: 0x000716C9 File Offset: 0x0006F8C9
		public Control CachedControl
		{
			get
			{
				return this._cachedCtrl;
			}
		}

		// Token: 0x060022C6 RID: 8902 RVA: 0x000716D4 File Offset: 0x0006F8D4
		internal PartialCachingControl(IWebObjectFactory objectFactory, Type createCachedControlType, PartialCachingAttribute cacheAttrib, string cacheKey, object[] args)
		{
			string text = cacheAttrib.ProviderName;
			this._ctrlID = cacheKey;
			base.Duration = new TimeSpan(0, 0, cacheAttrib.Duration);
			base.SetVaryByParamsCollectionFromString(cacheAttrib.VaryByParams);
			if (cacheAttrib.VaryByControls != null)
			{
				this._varyByControlsCollection = cacheAttrib.VaryByControls.Split(new char[] { ';' });
			}
			this._varyByCustom = cacheAttrib.VaryByCustom;
			this._sqlDependency = cacheAttrib.SqlDependency;
			if (text == "AspNetInternalProvider")
			{
				text = null;
			}
			this._provider = text;
			this._guid = cacheKey;
			this._objectFactory = objectFactory;
			this._createCachedControlType = createCachedControlType;
			this._args = args;
		}

		// Token: 0x060022C7 RID: 8903 RVA: 0x00071788 File Offset: 0x0006F988
		internal override Control CreateCachedControl()
		{
			Control control;
			if (this._objectFactory != null)
			{
				control = (Control)this._objectFactory.CreateInstance();
			}
			else
			{
				control = (Control)HttpRuntime.CreatePublicInstance(this._createCachedControlType, this._args);
			}
			UserControl userControl = control as UserControl;
			if (userControl != null)
			{
				userControl.InitializeAsUserControl(this.Page);
			}
			control.ID = this._ctrlID;
			return control;
		}

		// Token: 0x04001C6C RID: 7276
		private IWebObjectFactory _objectFactory;

		// Token: 0x04001C6D RID: 7277
		private Type _createCachedControlType;

		// Token: 0x04001C6E RID: 7278
		private object[] _args;
	}
}
