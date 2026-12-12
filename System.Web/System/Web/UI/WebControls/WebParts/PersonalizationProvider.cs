using System;
using System.Collections;
using System.Collections.Specialized;
using System.Configuration.Provider;
using System.Security.Principal;
using System.Web.Configuration;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Implements the basic functionality for a personalization provider.</summary>
	// Token: 0x02000559 RID: 1369
	public abstract class PersonalizationProvider : ProviderBase
	{
		/// <summary>When overridden in a derived class, gets or sets the name of the application configured for the provider.</summary>
		/// <returns>The application configured for the personalization provider.</returns>
		// Token: 0x17001489 RID: 5257
		// (get) Token: 0x060045A4 RID: 17828
		// (set) Token: 0x060045A5 RID: 17829
		public abstract string ApplicationName { get; set; }

		/// <summary>Returns a list of <see cref="T:System.Web.UI.WebControls.WebParts.WebPartUserCapability" /> objects that represent the set of known capabilities used by the Web Parts control set.</summary>
		/// <returns>An <see cref="T:System.Collections.IList" /> that represents the set of known capabilities used by the Web Parts control set.</returns>
		// Token: 0x060045A6 RID: 17830 RVA: 0x000E5730 File Offset: 0x000E3930
		protected virtual IList CreateSupportedUserCapabilities()
		{
			return new ArrayList
			{
				WebPartPersonalization.EnterSharedScopeUserCapability,
				WebPartPersonalization.ModifyStateUserCapability
			};
		}

		/// <summary>Determines whether the initial personalization scope should be <see cref="F:System.Web.UI.WebControls.WebParts.PersonalizationScope.Shared" /> or <see cref="F:System.Web.UI.WebControls.WebParts.PersonalizationScope.User" /> scope.</summary>
		/// <param name="webPartManager">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> that manages the personalization information.</param>
		/// <param name="loadedState">The personalization state information.</param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationScope" /> indicating whether the current personalization scope is <see cref="F:System.Web.UI.WebControls.WebParts.PersonalizationScope.User" /> or <see cref="F:System.Web.UI.WebControls.WebParts.PersonalizationScope.Shared" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="webPartManager" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The page associated with <paramref name="webPartManager" /> is <see langword="null" />.</exception>
		// Token: 0x060045A7 RID: 17831 RVA: 0x000E575C File Offset: 0x000E395C
		public virtual PersonalizationScope DetermineInitialScope(WebPartManager webPartManager, PersonalizationState loadedState)
		{
			if (webPartManager == null)
			{
				throw new ArgumentNullException("webPartManager");
			}
			Page page = webPartManager.Page;
			if (page == null)
			{
				throw new ArgumentException(SR.GetString("PropertyCannotBeNull", new object[] { "Page" }), "webPartManager");
			}
			HttpRequest requestInternal = page.RequestInternal;
			if (requestInternal == null)
			{
				throw new ArgumentException(SR.GetString("PropertyCannotBeNull", new object[] { "Page.Request" }), "webPartManager");
			}
			PersonalizationScope personalizationScope = webPartManager.Personalization.InitialScope;
			IPrincipal principal = null;
			if (requestInternal.IsAuthenticated)
			{
				principal = page.User;
			}
			if (principal == null)
			{
				personalizationScope = PersonalizationScope.Shared;
			}
			else
			{
				if (page.IsPostBack)
				{
					string text = page.Request["__WPPS"];
					if (text == "s")
					{
						personalizationScope = PersonalizationScope.Shared;
					}
					else if (text == "u")
					{
						personalizationScope = PersonalizationScope.User;
					}
				}
				else if (page.PreviousPage != null && !page.PreviousPage.IsCrossPagePostBack)
				{
					WebPartManager currentWebPartManager = WebPartManager.GetCurrentWebPartManager(page.PreviousPage);
					if (currentWebPartManager != null)
					{
						personalizationScope = currentWebPartManager.Personalization.Scope;
					}
				}
				else if (page.IsExportingWebPart)
				{
					personalizationScope = (page.IsExportingWebPartShared ? PersonalizationScope.Shared : PersonalizationScope.User);
				}
				if (personalizationScope == PersonalizationScope.Shared && !webPartManager.Personalization.CanEnterSharedScope)
				{
					personalizationScope = PersonalizationScope.User;
				}
			}
			string text2 = ((personalizationScope == PersonalizationScope.Shared) ? "s" : "u");
			page.ClientScript.RegisterHiddenField("__WPPS", text2);
			return personalizationScope;
		}

		/// <summary>Returns a dictionary containing <see cref="T:System.Web.UI.WebControls.WebParts.WebPartUserCapability" /> instances that represent the personalization-related capabilities of the currently executing user account.</summary>
		/// <param name="webPartManager">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> managing the personalization information.</param>
		/// <returns>An <see cref="T:System.Collections.IDictionary" /> containing zero or more <see cref="T:System.Web.UI.WebControls.WebParts.WebPartUserCapability" /> instances if the user account is authenticated, or <see langword="null" /> if the executing user account is not authenticated.</returns>
		/// <exception cref="T:System.ArgumentException">The page associated with <paramref name="webPartManager" /> is <see langword="null" />.- or -The request associated with the page is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="webPartManager" /> is <see langword="null" />.</exception>
		// Token: 0x060045A8 RID: 17832 RVA: 0x000E58B8 File Offset: 0x000E3AB8
		public virtual IDictionary DetermineUserCapabilities(WebPartManager webPartManager)
		{
			if (webPartManager == null)
			{
				throw new ArgumentNullException("webPartManager");
			}
			Page page = webPartManager.Page;
			if (page == null)
			{
				throw new ArgumentException(SR.GetString("PropertyCannotBeNull", new object[] { "Page" }), "webPartManager");
			}
			HttpRequest requestInternal = page.RequestInternal;
			if (requestInternal == null)
			{
				throw new ArgumentException(SR.GetString("PropertyCannotBeNull", new object[] { "Page.Request" }), "webPartManager");
			}
			IPrincipal principal = null;
			if (requestInternal.IsAuthenticated)
			{
				principal = page.User;
			}
			if (principal != null)
			{
				if (this._supportedUserCapabilities == null)
				{
					this._supportedUserCapabilities = this.CreateSupportedUserCapabilities();
				}
				if (this._supportedUserCapabilities != null && this._supportedUserCapabilities.Count != 0)
				{
					WebPartsSection webParts = RuntimeConfig.GetConfig().WebParts;
					if (webParts != null)
					{
						WebPartsPersonalizationAuthorization authorization = webParts.Personalization.Authorization;
						if (authorization != null)
						{
							IDictionary dictionary = new HybridDictionary();
							foreach (object obj in this._supportedUserCapabilities)
							{
								WebPartUserCapability webPartUserCapability = (WebPartUserCapability)obj;
								if (authorization.IsUserAllowed(principal, webPartUserCapability.Name))
								{
									dictionary[webPartUserCapability] = webPartUserCapability;
								}
							}
							return dictionary;
						}
					}
				}
			}
			return new HybridDictionary();
		}

		/// <summary>When overridden in a derived class, returns a collection containing zero or more <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationStateInfo" />-derived objects based on scope and specific query parameters. </summary>
		/// <param name="scope">A <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationScope" /> with the personalization information to be queried. This value cannot be <see langword="null" />.</param>
		/// <param name="query">A <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationStateQuery" /> containing a query. This value can be <see langword="null" />.</param>
		/// <param name="pageIndex">The location where the query starts.</param>
		/// <param name="pageSize">The number of records to return.</param>
		/// <param name="totalRecords">The total number of records available.</param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationStateInfoCollection" /> containing zero or more <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationStateInfo" />-derived objects.</returns>
		// Token: 0x060045A9 RID: 17833
		public abstract PersonalizationStateInfoCollection FindState(PersonalizationScope scope, PersonalizationStateQuery query, int pageIndex, int pageSize, out int totalRecords);

		/// <summary>When overridden in a derived class, returns the number of rows in the underlying data store that exist within the specified scope.</summary>
		/// <param name="scope">A <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationScope" /> of the personalization information to be queried. This value cannot be <see langword="null" />.</param>
		/// <param name="query">A <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationStateQuery" /> containing a query. This value can be <see langword="null" />.</param>
		/// <returns>The number of rows in the underlying data store that exist for the specified <paramref name="scope" /> parameter.</returns>
		// Token: 0x060045AA RID: 17834
		public abstract int GetCountOfState(PersonalizationScope scope, PersonalizationStateQuery query);

		// Token: 0x060045AB RID: 17835 RVA: 0x000E5A0C File Offset: 0x000E3C0C
		private void GetParameters(WebPartManager webPartManager, out string path, out string userName)
		{
			if (webPartManager == null)
			{
				throw new ArgumentNullException("webPartManager");
			}
			Page page = webPartManager.Page;
			if (page == null)
			{
				throw new ArgumentException(SR.GetString("PropertyCannotBeNull", new object[] { "Page" }), "webPartManager");
			}
			HttpRequest requestInternal = page.RequestInternal;
			if (requestInternal == null)
			{
				throw new ArgumentException(SR.GetString("PropertyCannotBeNull", new object[] { "Page.Request" }), "webPartManager");
			}
			path = requestInternal.AppRelativeCurrentExecutionFilePath;
			userName = null;
			if (webPartManager.Personalization.Scope == PersonalizationScope.User && page.Request.IsAuthenticated)
			{
				userName = page.User.Identity.Name;
			}
		}

		/// <summary>When overridden in a derived class, loads raw personalization data from the underlying data store.</summary>
		/// <param name="webPartManager">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> managing the personalization data.</param>
		/// <param name="path">The path for personalization information to be used as the retrieval key.</param>
		/// <param name="userName">The user name for personalization information to be used as the retrieval key.</param>
		/// <param name="sharedDataBlob">The returned data for the <see cref="F:System.Web.UI.WebControls.WebParts.PersonalizationScope.Shared" /> scope.</param>
		/// <param name="userDataBlob">The returned data for the <see cref="F:System.Web.UI.WebControls.WebParts.PersonalizationScope.User" /> scope.</param>
		// Token: 0x060045AC RID: 17836
		protected abstract void LoadPersonalizationBlobs(WebPartManager webPartManager, string path, string userName, ref byte[] sharedDataBlob, ref byte[] userDataBlob);

		/// <summary>Loads the raw data from the underlying data store and converts that data into a <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationState" /> object.</summary>
		/// <param name="webPartManager">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> managing the personalization data.</param>
		/// <param name="ignoreCurrentUser">A <see cref="T:System.Boolean" /> indicating whether the user name should be passed to the personalization provider.</param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationState" /> containing personalization data.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="webPartManager" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The page associated with <paramref name="webPartManager" /> is <see langword="null" />.- or -The request associated with the page is <see langword="null" />.</exception>
		// Token: 0x060045AD RID: 17837 RVA: 0x000E5AB8 File Offset: 0x000E3CB8
		public virtual PersonalizationState LoadPersonalizationState(WebPartManager webPartManager, bool ignoreCurrentUser)
		{
			if (webPartManager == null)
			{
				throw new ArgumentNullException("webPartManager");
			}
			string text;
			string text2;
			this.GetParameters(webPartManager, out text, out text2);
			if (ignoreCurrentUser)
			{
				text2 = null;
			}
			byte[] array = null;
			byte[] array2 = null;
			this.LoadPersonalizationBlobs(webPartManager, text, text2, ref array, ref array2);
			BlobPersonalizationState blobPersonalizationState = new BlobPersonalizationState(webPartManager);
			blobPersonalizationState.LoadDataBlobs(array, array2);
			return blobPersonalizationState;
		}

		/// <summary>When overridden in a derived class, deletes raw personalization data from the underlying data store. </summary>
		/// <param name="webPartManager">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> managing the personalization data.</param>
		/// <param name="path">The path for personalization information to be used as the data store key.</param>
		/// <param name="userName">The user name for personalization information to be used as the data store key.</param>
		// Token: 0x060045AE RID: 17838
		protected abstract void ResetPersonalizationBlob(WebPartManager webPartManager, string path, string userName);

		/// <summary>Resets personalization data to the underlying data store.</summary>
		/// <param name="webPartManager">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> managing the personalization data.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="webPartManager" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="webPartManager" /> is not associated with a page.- or -The page is not associated with an in-progress <see cref="T:System.Web.HttpRequest" />.</exception>
		// Token: 0x060045AF RID: 17839 RVA: 0x000E5B08 File Offset: 0x000E3D08
		public virtual void ResetPersonalizationState(WebPartManager webPartManager)
		{
			if (webPartManager == null)
			{
				throw new ArgumentNullException("webPartManager");
			}
			string text;
			string text2;
			this.GetParameters(webPartManager, out text, out text2);
			this.ResetPersonalizationBlob(webPartManager, text, text2);
		}

		/// <summary>When overridden in a derived class, deletes personalization state from the underlying data store based on the specified parameters. </summary>
		/// <param name="scope">A <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationScope" /> of the personalization information to be reset. This value cannot be <see langword="null" />.</param>
		/// <param name="paths">The paths for personalization information to be deleted.</param>
		/// <param name="usernames">The user names for personalization information to be deleted.</param>
		/// <returns>The number of rows deleted.</returns>
		// Token: 0x060045B0 RID: 17840
		public abstract int ResetState(PersonalizationScope scope, string[] paths, string[] usernames);

		/// <summary>When overridden in a derived class, deletes Web Parts personalization data from the underlying data store based on the specified parameters. </summary>
		/// <param name="path">The path of the personalization data to be deleted. This value can be <see langword="null" /> but cannot be an empty string ("").</param>
		/// <param name="userInactiveSinceDate">The date indicating the last time a Web site user changed personalization data.</param>
		/// <returns>The number of rows deleted from the underlying data store.</returns>
		// Token: 0x060045B1 RID: 17841
		public abstract int ResetUserState(string path, DateTime userInactiveSinceDate);

		/// <summary>When overridden in a derived class, saves raw personalization data to the underlying data store. </summary>
		/// <param name="webPartManager">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> managing the personalization data.</param>
		/// <param name="path">The path for personalization information to be used as the data store key.</param>
		/// <param name="userName">The user name for personalization information to be used as the key.</param>
		/// <param name="dataBlob">The byte array of data to be saved.</param>
		// Token: 0x060045B2 RID: 17842
		protected abstract void SavePersonalizationBlob(WebPartManager webPartManager, string path, string userName, byte[] dataBlob);

		/// <summary>Saves personalization data to a data store.</summary>
		/// <param name="state">A <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationState" /> containing personalization data to be saved.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="state" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="state" /> object being saved has a different type from the <paramref name="state" /> object that was returned by the <see cref="M:System.Web.UI.WebControls.WebParts.PersonalizationProvider.LoadPersonalizationState(System.Web.UI.WebControls.WebParts.WebPartManager,System.Boolean)" /> method. </exception>
		// Token: 0x060045B3 RID: 17843 RVA: 0x000E5B38 File Offset: 0x000E3D38
		public virtual void SavePersonalizationState(PersonalizationState state)
		{
			if (state == null)
			{
				throw new ArgumentNullException("state");
			}
			BlobPersonalizationState blobPersonalizationState = state as BlobPersonalizationState;
			if (blobPersonalizationState == null)
			{
				throw new ArgumentException(SR.GetString("PersonalizationProvider_WrongType"), "state");
			}
			WebPartManager webPartManager = blobPersonalizationState.WebPartManager;
			string text;
			string text2;
			this.GetParameters(webPartManager, out text, out text2);
			byte[] array = null;
			bool flag = blobPersonalizationState.IsEmpty;
			if (!flag)
			{
				array = blobPersonalizationState.SaveDataBlob();
				flag = array == null || array.Length == 0;
			}
			if (flag)
			{
				this.ResetPersonalizationBlob(webPartManager, text, text2);
				return;
			}
			this.SavePersonalizationBlob(webPartManager, text, text2, array);
		}

		// Token: 0x04002672 RID: 9842
		private const string scopeFieldName = "__WPPS";

		// Token: 0x04002673 RID: 9843
		private const string sharedScopeFieldValue = "s";

		// Token: 0x04002674 RID: 9844
		private const string userScopeFieldValue = "u";

		// Token: 0x04002675 RID: 9845
		private ICollection _supportedUserCapabilities;
	}
}
