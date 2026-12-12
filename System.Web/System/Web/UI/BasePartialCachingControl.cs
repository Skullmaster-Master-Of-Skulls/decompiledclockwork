using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Web.Caching;
using System.Web.Configuration;
using System.Web.UI.HtmlControls;
using System.Web.Util;

namespace System.Web.UI
{
	/// <summary>Provides the base functionality for the <see cref="T:System.Web.UI.StaticPartialCachingControl" /> and <see cref="T:System.Web.UI.PartialCachingControl" /> classes.</summary>
	// Token: 0x020002E9 RID: 745
	[ToolboxItem(false)]
	public abstract class BasePartialCachingControl : Control
	{
		// Token: 0x0600229D RID: 8861 RVA: 0x00070A14 File Offset: 0x0006EC14
		internal override void InitRecursive(Control namingContainer)
		{
			HashCodeCombiner hashCodeCombiner = new HashCodeCombiner();
			this._cacheKey = this.ComputeNonVaryCacheKey(hashCodeCombiner);
			this._nonVaryHashCode = hashCodeCombiner.CombinedHash;
			PartialCachingCacheEntry partialCachingCacheEntry = null;
			object fragment = OutputCache.GetFragment(this._cacheKey, this._provider);
			if (fragment != null)
			{
				ControlCachedVary controlCachedVary = fragment as ControlCachedVary;
				if (controlCachedVary != null)
				{
					string text = this.ComputeVaryCacheKey(hashCodeCombiner, controlCachedVary);
					partialCachingCacheEntry = (PartialCachingCacheEntry)OutputCache.GetFragment(text, this._provider);
					if (partialCachingCacheEntry != null && partialCachingCacheEntry._cachedVaryId != controlCachedVary.CachedVaryId)
					{
						partialCachingCacheEntry = null;
						OutputCache.RemoveFragment(text, this._provider);
					}
				}
				else
				{
					partialCachingCacheEntry = (PartialCachingCacheEntry)fragment;
				}
			}
			if (partialCachingCacheEntry == null)
			{
				this._cacheEntry = new PartialCachingCacheEntry();
				this._cachedCtrl = this.CreateCachedControl();
				this.Controls.Add(this._cachedCtrl);
				this.Page.PushCachingControl(this);
				base.InitRecursive(namingContainer);
				this.Page.PopCachingControl();
				return;
			}
			this._outputString = partialCachingCacheEntry.OutputString;
			this._cssStyleString = partialCachingCacheEntry.CssStyleString;
			if (partialCachingCacheEntry.RegisteredClientCalls != null)
			{
				foreach (object obj in partialCachingCacheEntry.RegisteredClientCalls)
				{
					RegisterCallData registerCallData = (RegisterCallData)obj;
					switch (registerCallData.Type)
					{
					case ClientAPIRegisterType.WebFormsScript:
						this.Page.RegisterWebFormsScript();
						break;
					case ClientAPIRegisterType.PostBackScript:
						this.Page.RegisterPostBackScript();
						break;
					case ClientAPIRegisterType.FocusScript:
						this.Page.RegisterFocusScript();
						break;
					case ClientAPIRegisterType.ClientScriptBlocks:
					case ClientAPIRegisterType.ClientScriptBlocksWithoutTags:
					case ClientAPIRegisterType.ClientStartupScripts:
					case ClientAPIRegisterType.ClientStartupScriptsWithoutTags:
						this.Page.ClientScript.RegisterScriptBlock(registerCallData.Key, registerCallData.StringParam2, registerCallData.Type);
						break;
					case ClientAPIRegisterType.OnSubmitStatement:
						this.Page.ClientScript.RegisterOnSubmitStatementInternal(registerCallData.Key, registerCallData.StringParam2);
						break;
					case ClientAPIRegisterType.ArrayDeclaration:
						this.Page.ClientScript.RegisterArrayDeclaration(registerCallData.StringParam1, registerCallData.StringParam2);
						break;
					case ClientAPIRegisterType.HiddenField:
						this.Page.ClientScript.RegisterHiddenField(registerCallData.StringParam1, registerCallData.StringParam2);
						break;
					case ClientAPIRegisterType.ExpandoAttribute:
						this.Page.ClientScript.RegisterExpandoAttribute(registerCallData.StringParam1, registerCallData.StringParam2, registerCallData.StringParam3, false);
						break;
					case ClientAPIRegisterType.EventValidation:
						if (this._registeredCallDataForEventValidation == null)
						{
							this._registeredCallDataForEventValidation = new ArrayList();
						}
						this._registeredCallDataForEventValidation.Add(registerCallData);
						break;
					}
				}
			}
			base.InitRecursive(namingContainer);
		}

		// Token: 0x0600229E RID: 8862 RVA: 0x00070CCC File Offset: 0x0006EECC
		internal override void LoadRecursive()
		{
			if (this._outputString != null)
			{
				base.LoadRecursive();
				return;
			}
			this.Page.PushCachingControl(this);
			base.LoadRecursive();
			this.Page.PopCachingControl();
		}

		// Token: 0x0600229F RID: 8863 RVA: 0x00070CFC File Offset: 0x0006EEFC
		internal override void PreRenderRecursiveInternal()
		{
			if (this._outputString != null)
			{
				base.PreRenderRecursiveInternal();
				if (this._cssStyleString != null && this.Page.Header != null)
				{
					this.Page.Header.RegisterCssStyleString(this._cssStyleString);
				}
				return;
			}
			this.Page.PushCachingControl(this);
			base.PreRenderRecursiveInternal();
			this.Page.PopCachingControl();
		}

		/// <summary>Releases all resources used by the <see cref="T:System.Web.UI.BasePartialCachingControl" /> class. </summary>
		// Token: 0x060022A0 RID: 8864 RVA: 0x00070D60 File Offset: 0x0006EF60
		public override void Dispose()
		{
			if (this._cacheDependency != null)
			{
				this._cacheDependency.Dispose();
				this._cacheDependency = null;
			}
			base.Dispose();
		}

		// Token: 0x060022A1 RID: 8865
		internal abstract Control CreateCachedControl();

		/// <summary>Gets or sets an instance of the <see cref="T:System.Web.Caching.CacheDependency" /> class associated with the cached user control output.</summary>
		/// <returns>The <see cref="T:System.Web.Caching.CacheDependency" /> associated with the server control.</returns>
		// Token: 0x170009B6 RID: 2486
		// (get) Token: 0x060022A2 RID: 8866 RVA: 0x00070D82 File Offset: 0x0006EF82
		// (set) Token: 0x060022A3 RID: 8867 RVA: 0x00070D8A File Offset: 0x0006EF8A
		public CacheDependency Dependency
		{
			get
			{
				return this._cacheDependency;
			}
			set
			{
				this._cacheDependency = value;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.ControlCachePolicy" /> object that is associated with the wrapped user control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ControlCachePolicy" /> that stores output caching-related properties of the wrapped user control.</returns>
		// Token: 0x170009B7 RID: 2487
		// (get) Token: 0x060022A4 RID: 8868 RVA: 0x00070D93 File Offset: 0x0006EF93
		public ControlCachePolicy CachePolicy
		{
			get
			{
				if (this._cachePolicy == null)
				{
					this._cachePolicy = new ControlCachePolicy(this);
				}
				return this._cachePolicy;
			}
		}

		// Token: 0x170009B8 RID: 2488
		// (get) Token: 0x060022A5 RID: 8869 RVA: 0x00070DAF File Offset: 0x0006EFAF
		internal HttpCacheVaryByParams VaryByParams
		{
			get
			{
				if (this._varyByParamsCollection == null)
				{
					this._varyByParamsCollection = new HttpCacheVaryByParams();
					this._varyByParamsCollection.IgnoreParams = true;
				}
				return this._varyByParamsCollection;
			}
		}

		// Token: 0x170009B9 RID: 2489
		// (get) Token: 0x060022A6 RID: 8870 RVA: 0x00070DD6 File Offset: 0x0006EFD6
		// (set) Token: 0x060022A7 RID: 8871 RVA: 0x00070DF6 File Offset: 0x0006EFF6
		internal string VaryByControl
		{
			get
			{
				if (this._varyByControlsCollection == null)
				{
					return string.Empty;
				}
				return string.Join(";", this._varyByControlsCollection);
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					this._varyByControlsCollection = null;
					return;
				}
				this._varyByControlsCollection = value.Split(new char[] { ';' });
			}
		}

		// Token: 0x170009BA RID: 2490
		// (get) Token: 0x060022A8 RID: 8872 RVA: 0x00070E1F File Offset: 0x0006F01F
		// (set) Token: 0x060022A9 RID: 8873 RVA: 0x00070E4C File Offset: 0x0006F04C
		internal TimeSpan Duration
		{
			get
			{
				if (this._utcExpirationTime == DateTime.MaxValue)
				{
					return TimeSpan.MaxValue;
				}
				return this._utcExpirationTime - DateTime.UtcNow;
			}
			set
			{
				if (value == TimeSpan.MaxValue)
				{
					this._utcExpirationTime = DateTime.MaxValue;
					return;
				}
				this._utcExpirationTime = DateTime.UtcNow.Add(value);
			}
		}

		// Token: 0x060022AA RID: 8874 RVA: 0x00070E88 File Offset: 0x0006F088
		private void RegisterValidationEvents()
		{
			if (this._registeredCallDataForEventValidation != null)
			{
				foreach (object obj in this._registeredCallDataForEventValidation)
				{
					RegisterCallData registerCallData = (RegisterCallData)obj;
					this.Page.ClientScript.RegisterForEventValidation(registerCallData.StringParam1, registerCallData.StringParam2);
				}
			}
		}

		// Token: 0x060022AB RID: 8875 RVA: 0x00070F00 File Offset: 0x0006F100
		internal void RegisterStyleInfo(SelectorStyleInfo selectorInfo)
		{
			if (this._registeredStyleInfo == null)
			{
				this._registeredStyleInfo = new ArrayList();
			}
			this._registeredStyleInfo.Add(selectorInfo);
		}

		/// <summary>Outputs the user control's content to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> output stream.</summary>
		/// <param name="output">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that writes the cached control to the page.</param>
		// Token: 0x060022AC RID: 8876 RVA: 0x00070F24 File Offset: 0x0006F124
		protected internal override void Render(HtmlTextWriter output)
		{
			CacheDependency cacheDependency = null;
			if (this._outputString != null)
			{
				output.Write(this._outputString);
				this.RegisterValidationEvents();
				return;
			}
			if (this._cachingDisabled || !RuntimeConfig.GetAppConfig().OutputCache.EnableFragmentCache)
			{
				this._cachedCtrl.RenderControl(output);
				return;
			}
			if (this._sqlDependency != null)
			{
				cacheDependency = SqlCacheDependency.CreateOutputCacheDependency(this._sqlDependency);
			}
			this._cacheEntry.CssStyleString = this.GetCssStyleRenderString(output.GetType());
			StringWriter stringWriter = new StringWriter();
			HtmlTextWriter htmlTextWriter = Page.CreateHtmlTextWriterFromType(stringWriter, output.GetType());
			TextWriter textWriter = this.Context.Response.SwitchWriter(stringWriter);
			try
			{
				this.Page.PushCachingControl(this);
				this._cachedCtrl.RenderControl(htmlTextWriter);
				this.Page.PopCachingControl();
			}
			finally
			{
				this.Context.Response.SwitchWriter(textWriter);
			}
			this._cacheEntry.OutputString = stringWriter.ToString();
			output.Write(this._cacheEntry.OutputString);
			CacheDependency cacheDependency2 = this._cacheDependency;
			if (cacheDependency != null)
			{
				if (cacheDependency2 == null)
				{
					cacheDependency2 = cacheDependency;
				}
				else
				{
					AggregateCacheDependency aggregateCacheDependency = new AggregateCacheDependency();
					aggregateCacheDependency.Add(new CacheDependency[] { cacheDependency2 });
					aggregateCacheDependency.Add(new CacheDependency[] { cacheDependency });
					cacheDependency2 = aggregateCacheDependency;
				}
			}
			ControlCachedVary controlCachedVary = null;
			string text;
			if (this._varyByParamsCollection == null && this._varyByControlsCollection == null && this._varyByCustom == null)
			{
				text = this._cacheKey;
			}
			else
			{
				string[] array = null;
				if (this._varyByParamsCollection != null)
				{
					array = this._varyByParamsCollection.GetParams();
				}
				controlCachedVary = new ControlCachedVary(array, this._varyByControlsCollection, this._varyByCustom);
				HashCodeCombiner hashCodeCombiner = new HashCodeCombiner(this._nonVaryHashCode);
				text = this.ComputeVaryCacheKey(hashCodeCombiner, controlCachedVary);
			}
			DateTime dateTime;
			TimeSpan timeSpan;
			if (this._useSlidingExpiration)
			{
				dateTime = Cache.NoAbsoluteExpiration;
				timeSpan = this._utcExpirationTime - DateTime.UtcNow;
			}
			else
			{
				dateTime = this._utcExpirationTime;
				timeSpan = Cache.NoSlidingExpiration;
			}
			try
			{
				OutputCache.InsertFragment(this._cacheKey, controlCachedVary, text, this._cacheEntry, cacheDependency2, dateTime, timeSpan, this._provider);
			}
			catch
			{
				if (cacheDependency2 != null)
				{
					cacheDependency2.Dispose();
				}
				throw;
			}
		}

		// Token: 0x060022AD RID: 8877 RVA: 0x00071148 File Offset: 0x0006F348
		private string ComputeNonVaryCacheKey(HashCodeCombiner combinedHashCode)
		{
			combinedHashCode.AddObject(this._guid);
			HttpBrowserCapabilities browser = this.Context.Request.Browser;
			if (browser != null)
			{
				combinedHashCode.AddObject(browser.TagWriter);
			}
			return "l" + combinedHashCode.CombinedHashString;
		}

		// Token: 0x060022AE RID: 8878 RVA: 0x00071194 File Offset: 0x0006F394
		private string ComputeVaryCacheKey(HashCodeCombiner combinedHashCode, ControlCachedVary cachedVary)
		{
			combinedHashCode.AddInt(1);
			HttpRequest request = this.Page.Request;
			NameValueCollection nameValueCollection;
			if (request != null && request.HttpVerb == HttpVerb.POST)
			{
				nameValueCollection = new NameValueCollection(request.QueryString);
				nameValueCollection.Add(request.Form);
			}
			else
			{
				nameValueCollection = this.Page.RequestValueCollection;
				if (nameValueCollection == null)
				{
					nameValueCollection = this.Page.GetCollectionBasedOnMethod(true);
				}
			}
			if (cachedVary._varyByParams != null)
			{
				ICollection collection;
				if (cachedVary._varyByParams.Length == 1 && cachedVary._varyByParams[0] == "*")
				{
					collection = nameValueCollection;
				}
				else
				{
					collection = cachedVary._varyByParams;
				}
				foreach (object obj in collection)
				{
					string text = (string)obj;
					combinedHashCode.AddCaseInsensitiveString(text);
					string text2 = nameValueCollection[text];
					if (text2 != null)
					{
						combinedHashCode.AddObject(text2);
					}
				}
			}
			if (cachedVary._varyByControls != null)
			{
				string text3;
				if (this.NamingContainer == this.Page)
				{
					text3 = string.Empty;
				}
				else
				{
					text3 = this.NamingContainer.UniqueID;
					text3 += base.IdSeparator.ToString();
				}
				text3 = text3 + this._ctrlID + base.IdSeparator.ToString();
				foreach (string text4 in cachedVary._varyByControls)
				{
					string text5 = text3 + text4.Trim();
					combinedHashCode.AddCaseInsensitiveString(text5);
					string text6 = nameValueCollection[text5];
					if (text6 != null)
					{
						combinedHashCode.AddObject(nameValueCollection[text5]);
					}
				}
			}
			if (cachedVary._varyByCustom != null)
			{
				string varyByCustomString = this.Context.ApplicationInstance.GetVaryByCustomString(this.Context, cachedVary._varyByCustom);
				if (varyByCustomString != null)
				{
					combinedHashCode.AddObject(varyByCustomString);
				}
			}
			return "l" + combinedHashCode.CombinedHashString;
		}

		// Token: 0x060022AF RID: 8879 RVA: 0x00071388 File Offset: 0x0006F588
		private string GetCssStyleRenderString(Type htmlTextWriterType)
		{
			if (this._registeredStyleInfo == null)
			{
				return null;
			}
			StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
			HtmlTextWriter htmlTextWriter = Page.CreateHtmlTextWriterFromType(stringWriter, htmlTextWriterType);
			CssTextWriter cssTextWriter = new CssTextWriter(htmlTextWriter);
			foreach (object obj in this._registeredStyleInfo)
			{
				SelectorStyleInfo selectorStyleInfo = (SelectorStyleInfo)obj;
				HtmlHead.RenderCssRule(cssTextWriter, selectorStyleInfo.selector, selectorStyleInfo.style, selectorStyleInfo.urlResolver);
			}
			return stringWriter.ToString();
		}

		// Token: 0x060022B0 RID: 8880 RVA: 0x00071424 File Offset: 0x0006F624
		internal void SetVaryByParamsCollectionFromString(string varyByParams)
		{
			if (varyByParams == null)
			{
				return;
			}
			string[] array = varyByParams.Split(new char[] { ';' });
			this._varyByParamsCollection = new HttpCacheVaryByParams();
			this._varyByParamsCollection.SetParams(array);
		}

		// Token: 0x060022B1 RID: 8881 RVA: 0x0007145E File Offset: 0x0006F65E
		internal void RegisterPostBackScript()
		{
			this.RegisterClientCall(ClientAPIRegisterType.PostBackScript, string.Empty, null);
		}

		// Token: 0x060022B2 RID: 8882 RVA: 0x0007146D File Offset: 0x0006F66D
		internal void RegisterFocusScript()
		{
			this.RegisterClientCall(ClientAPIRegisterType.FocusScript, string.Empty, null);
		}

		// Token: 0x060022B3 RID: 8883 RVA: 0x0007147C File Offset: 0x0006F67C
		internal void RegisterWebFormsScript()
		{
			this.RegisterClientCall(ClientAPIRegisterType.WebFormsScript, string.Empty, null);
		}

		// Token: 0x060022B4 RID: 8884 RVA: 0x0007148C File Offset: 0x0006F68C
		private void RegisterClientCall(ClientAPIRegisterType type, ScriptKey scriptKey, string stringParam2)
		{
			RegisterCallData registerCallData = new RegisterCallData();
			registerCallData.Type = type;
			registerCallData.Key = scriptKey;
			registerCallData.StringParam2 = stringParam2;
			if (this._cacheEntry.RegisteredClientCalls == null)
			{
				this._cacheEntry.RegisteredClientCalls = new ArrayList();
			}
			this._cacheEntry.RegisteredClientCalls.Add(registerCallData);
		}

		// Token: 0x060022B5 RID: 8885 RVA: 0x000714E3 File Offset: 0x0006F6E3
		private void RegisterClientCall(ClientAPIRegisterType type, string stringParam1, string stringParam2)
		{
			this.RegisterClientCall(type, stringParam1, stringParam2, null);
		}

		// Token: 0x060022B6 RID: 8886 RVA: 0x000714F0 File Offset: 0x0006F6F0
		private void RegisterClientCall(ClientAPIRegisterType type, string stringParam1, string stringParam2, string stringParam3)
		{
			RegisterCallData registerCallData = new RegisterCallData();
			registerCallData.Type = type;
			registerCallData.StringParam1 = stringParam1;
			registerCallData.StringParam2 = stringParam2;
			registerCallData.StringParam3 = stringParam3;
			if (this._cacheEntry.RegisteredClientCalls == null)
			{
				this._cacheEntry.RegisteredClientCalls = new ArrayList();
			}
			this._cacheEntry.RegisteredClientCalls.Add(registerCallData);
		}

		// Token: 0x060022B7 RID: 8887 RVA: 0x0007154F File Offset: 0x0006F74F
		internal void RegisterScriptBlock(ClientAPIRegisterType type, ScriptKey key, string script)
		{
			this.RegisterClientCall(type, key, script);
		}

		// Token: 0x060022B8 RID: 8888 RVA: 0x0007155A File Offset: 0x0006F75A
		internal void RegisterOnSubmitStatement(ScriptKey key, string script)
		{
			this.RegisterClientCall(ClientAPIRegisterType.OnSubmitStatement, key, script);
		}

		// Token: 0x060022B9 RID: 8889 RVA: 0x00071565 File Offset: 0x0006F765
		internal void RegisterArrayDeclaration(string arrayName, string arrayValue)
		{
			this.RegisterClientCall(ClientAPIRegisterType.ArrayDeclaration, arrayName, arrayValue);
		}

		// Token: 0x060022BA RID: 8890 RVA: 0x00071570 File Offset: 0x0006F770
		internal void RegisterHiddenField(string hiddenFieldName, string hiddenFieldInitialValue)
		{
			this.RegisterClientCall(ClientAPIRegisterType.HiddenField, hiddenFieldName, hiddenFieldInitialValue);
		}

		// Token: 0x060022BB RID: 8891 RVA: 0x0007157C File Offset: 0x0006F77C
		internal void RegisterExpandoAttribute(string controlID, string attributeName, string attributeValue)
		{
			this.RegisterClientCall(ClientAPIRegisterType.ExpandoAttribute, controlID, attributeName, attributeValue);
		}

		// Token: 0x060022BC RID: 8892 RVA: 0x00071589 File Offset: 0x0006F789
		internal void RegisterForEventValidation(string uniqueID, string argument)
		{
			this.RegisterClientCall(ClientAPIRegisterType.EventValidation, uniqueID, argument);
		}

		// Token: 0x04001C55 RID: 7253
		internal Control _cachedCtrl;

		// Token: 0x04001C56 RID: 7254
		private long _nonVaryHashCode;

		// Token: 0x04001C57 RID: 7255
		internal string _ctrlID;

		// Token: 0x04001C58 RID: 7256
		internal string _guid;

		// Token: 0x04001C59 RID: 7257
		internal DateTime _utcExpirationTime;

		// Token: 0x04001C5A RID: 7258
		internal bool _useSlidingExpiration;

		// Token: 0x04001C5B RID: 7259
		internal HttpCacheVaryByParams _varyByParamsCollection;

		// Token: 0x04001C5C RID: 7260
		internal string[] _varyByControlsCollection;

		// Token: 0x04001C5D RID: 7261
		internal string _varyByCustom;

		// Token: 0x04001C5E RID: 7262
		internal string _sqlDependency;

		// Token: 0x04001C5F RID: 7263
		internal string _provider;

		// Token: 0x04001C60 RID: 7264
		internal bool _cachingDisabled;

		// Token: 0x04001C61 RID: 7265
		private string _outputString;

		// Token: 0x04001C62 RID: 7266
		private string _cssStyleString;

		// Token: 0x04001C63 RID: 7267
		private string _cacheKey;

		// Token: 0x04001C64 RID: 7268
		private CacheDependency _cacheDependency;

		// Token: 0x04001C65 RID: 7269
		private PartialCachingCacheEntry _cacheEntry;

		// Token: 0x04001C66 RID: 7270
		private ControlCachePolicy _cachePolicy;

		// Token: 0x04001C67 RID: 7271
		private ArrayList _registeredCallDataForEventValidation;

		// Token: 0x04001C68 RID: 7272
		private ArrayList _registeredStyleInfo;

		// Token: 0x04001C69 RID: 7273
		internal const char varySeparator = ';';

		// Token: 0x04001C6A RID: 7274
		internal const string varySeparatorString = ";";
	}
}
