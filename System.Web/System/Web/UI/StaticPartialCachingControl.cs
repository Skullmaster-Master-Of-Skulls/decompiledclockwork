using System;

namespace System.Web.UI
{
	/// <summary>Represents an instance of the <see cref="T:System.Web.UI.UserControl" /> class that is specified for output caching and included declaratively in a page or another user control.</summary>
	// Token: 0x020002EA RID: 746
	public class StaticPartialCachingControl : BasePartialCachingControl
	{
		/// <summary>Creates the <see cref="T:System.Web.UI.StaticPartialCachingControl" /> object to contain the cached server control content.</summary>
		/// <param name="ctrlID">The identifier assigned to the server control by ASP.NET. </param>
		/// <param name="guid">The globally unique identifier passed from the server control. </param>
		/// <param name="duration">The length of time the server control is to remain in the cache. </param>
		/// <param name="varyByParams">A string of the query string or form POST parameters by which to vary the user control in the cache. </param>
		/// <param name="varyByControls">A string of the server control properties by which to vary the user control in the cache. </param>
		/// <param name="varyByCustom">A user-defined string that contains custom output-cache parameter values.</param>
		/// <param name="buildMethod">A delegate that calls the method to build the <see cref="T:System.Web.UI.StaticPartialCachingControl" />. </param>
		// Token: 0x060022BE RID: 8894 RVA: 0x00071598 File Offset: 0x0006F798
		public StaticPartialCachingControl(string ctrlID, string guid, int duration, string varyByParams, string varyByControls, string varyByCustom, BuildMethod buildMethod)
			: this(ctrlID, guid, duration, varyByParams, varyByControls, varyByCustom, null, buildMethod, null)
		{
		}

		/// <summary>Creates the <see cref="T:System.Web.UI.StaticPartialCachingControl" /> object to contain the cached server control content.</summary>
		/// <param name="ctrlID">The identifier assigned to the server control by ASP.NET. </param>
		/// <param name="guid">The globally unique identifier passed from the server control. </param>
		/// <param name="duration">The length of time the server control is to remain in the cache. </param>
		/// <param name="varyByParams">A string of the query string or form POST parameters by which to vary the user control in the cache. </param>
		/// <param name="varyByControls">A string of the server control properties by which to vary the user control in the cache. </param>
		/// <param name="varyByCustom">A user-defined string that contains custom output-cache parameter values.</param>
		/// <param name="sqlDependency">A semicolon-delimited string that specifies which databases and tables to use for the Microsoft SQL Server cache dependency.</param>
		/// <param name="buildMethod">A delegate that calls the method to build the <see cref="T:System.Web.UI.StaticPartialCachingControl" />. </param>
		// Token: 0x060022BF RID: 8895 RVA: 0x000715B8 File Offset: 0x0006F7B8
		public StaticPartialCachingControl(string ctrlID, string guid, int duration, string varyByParams, string varyByControls, string varyByCustom, string sqlDependency, BuildMethod buildMethod)
			: this(ctrlID, guid, duration, varyByParams, varyByControls, varyByCustom, sqlDependency, buildMethod, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.StaticPartialCachingControl" /> class for a control that is defined in an .ascx file.</summary>
		/// <param name="ctrlID">The ID that is assigned to the control by ASP.NET.</param>
		/// <param name="guid">The globally unique identifier (GUID) for the cached control. </param>
		/// <param name="duration">The length of time that the control's output is cached.</param>
		/// <param name="varyByParams">A string of the query string or form POST parameters by which to vary the user control in the cache.</param>
		/// <param name="varyByControls">A string that lists the server-control properties by which to vary the user control in the cache.</param>
		/// <param name="varyByCustom">A user-defined string that contains custom output-cache parameter values.</param>
		/// <param name="sqlDependency">A semicolon-delimited string that specifies which databases and tables to use for the Microsoft SQL Server cache dependency.</param>
		/// <param name="buildMethod">A delegate that calls the method that builds the control. </param>
		/// <param name="providerName">The name of the provider that is used to store the output-cached control. </param>
		// Token: 0x060022C0 RID: 8896 RVA: 0x000715DC File Offset: 0x0006F7DC
		public StaticPartialCachingControl(string ctrlID, string guid, int duration, string varyByParams, string varyByControls, string varyByCustom, string sqlDependency, BuildMethod buildMethod, string providerName)
		{
			this._ctrlID = ctrlID;
			base.Duration = new TimeSpan(0, 0, duration);
			base.SetVaryByParamsCollectionFromString(varyByParams);
			if (varyByControls != null)
			{
				this._varyByControlsCollection = varyByControls.Split(new char[] { ';' });
			}
			this._varyByCustom = varyByCustom;
			this._guid = guid;
			this._buildMethod = buildMethod;
			this._sqlDependency = sqlDependency;
			this._provider = providerName;
		}

		// Token: 0x060022C1 RID: 8897 RVA: 0x0007164F File Offset: 0x0006F84F
		internal override Control CreateCachedControl()
		{
			return this._buildMethod();
		}

		/// <summary>Builds a <see cref="T:System.Web.UI.StaticPartialCachingControl" /> object with the parameters specified in the user control (.ascx file) and adds it as a parsed sub-object to the containing server control.</summary>
		/// <param name="parent">The server control to contain the <see cref="T:System.Web.UI.StaticPartialCachingControl" /> instance. </param>
		/// <param name="ctrlID">The identifier assigned to the control by ASP.NET. </param>
		/// <param name="guid">The globally unique identifier for the cached control. </param>
		/// <param name="duration">The length of time the control's output is cached. </param>
		/// <param name="varyByParams">A string of the query string or form POST parameters by which to vary the server control in the cache. </param>
		/// <param name="varyByControls">A string that lists the server-control properties by which to vary the user control in the cache.</param>
		/// <param name="varyByCustom">A user-defined string that contains custom output-cache parameter values.</param>
		/// <param name="buildMethod">A delegate that calls the method to build the control. </param>
		// Token: 0x060022C2 RID: 8898 RVA: 0x0007165C File Offset: 0x0006F85C
		public static void BuildCachedControl(Control parent, string ctrlID, string guid, int duration, string varyByParams, string varyByControls, string varyByCustom, BuildMethod buildMethod)
		{
			StaticPartialCachingControl.BuildCachedControl(parent, ctrlID, guid, duration, varyByParams, varyByControls, varyByCustom, null, buildMethod, null);
		}

		/// <summary>Builds a <see cref="T:System.Web.UI.StaticPartialCachingControl" /> object with the parameters specified in the user control (.ascx file) and adds it as a parsed sub-object to the containing server control.</summary>
		/// <param name="parent">The server control to contain the <see cref="T:System.Web.UI.StaticPartialCachingControl" /> instance. </param>
		/// <param name="ctrlID">The identifier assigned to the control by ASP.NET. </param>
		/// <param name="guid">The globally unique identifier for the cached control. </param>
		/// <param name="duration">The length of time the control's output is cached. </param>
		/// <param name="varyByParams">A string of the query string or form POST parameters by which to vary the server control in the cache. </param>
		/// <param name="varyByControls">A string that lists the server-control properties by which to vary the user control in the cache.</param>
		/// <param name="varyByCustom">A user-defined string that contains custom output-cache parameter values.</param>
		/// <param name="sqlDependency">A semicolon-delimited string that specifies which databases and tables to use for the Microsoft SQL Server cache dependency.</param>
		/// <param name="buildMethod">A delegate that calls the method to build the control.</param>
		// Token: 0x060022C3 RID: 8899 RVA: 0x0007167C File Offset: 0x0006F87C
		public static void BuildCachedControl(Control parent, string ctrlID, string guid, int duration, string varyByParams, string varyByControls, string varyByCustom, string sqlDependency, BuildMethod buildMethod)
		{
			StaticPartialCachingControl.BuildCachedControl(parent, ctrlID, guid, duration, varyByParams, varyByControls, varyByCustom, sqlDependency, buildMethod, null);
		}

		/// <summary>Builds a new instance of the <see cref="T:System.Web.UI.StaticPartialCachingControl" /> class, for a control that is defined in an .ascx file.</summary>
		/// <param name="parent">The server control that is used as the container for the <see cref="T:System.Web.UI.StaticPartialCachingControl" /> instance.</param>
		/// <param name="ctrlID">The ID that is assigned to the control by ASP.NET.</param>
		/// <param name="guid">The globally unique identifier (GUID) for the cached control. </param>
		/// <param name="duration">The length of time that the control's output is cached.  </param>
		/// <param name="varyByParams">A string of the query string or form POST parameters by which to vary the user control in the cache.  </param>
		/// <param name="varyByControls">A string that lists the server-control properties by which to vary the user control in the cache. </param>
		/// <param name="varyByCustom">A user-defined string that contains custom output-cache parameter values.</param>
		/// <param name="sqlDependency">A semicolon-delimited string that specifies which databases and tables to use for the Microsoft SQL Server cache dependency.</param>
		/// <param name="buildMethod">A delegate that calls the method that builds the control. </param>
		/// <param name="providerName">The name of the provider that is used to store the output-cached control.  </param>
		// Token: 0x060022C4 RID: 8900 RVA: 0x000716A0 File Offset: 0x0006F8A0
		public static void BuildCachedControl(Control parent, string ctrlID, string guid, int duration, string varyByParams, string varyByControls, string varyByCustom, string sqlDependency, BuildMethod buildMethod, string providerName)
		{
			StaticPartialCachingControl staticPartialCachingControl = new StaticPartialCachingControl(ctrlID, guid, duration, varyByParams, varyByControls, varyByCustom, sqlDependency, buildMethod, providerName);
			((IParserAccessor)parent).AddParsedSubObject(staticPartialCachingControl);
		}

		// Token: 0x04001C6B RID: 7275
		private BuildMethod _buildMethod;
	}
}
