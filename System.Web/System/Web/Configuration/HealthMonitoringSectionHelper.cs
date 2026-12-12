using System;
using System.Collections;
using System.Collections.Specialized;
using System.Configuration;
using System.Security.Permissions;
using System.Web.Compilation;
using System.Web.Management;

namespace System.Web.Configuration
{
	// Token: 0x020006EE RID: 1774
	internal class HealthMonitoringSectionHelper
	{
		// Token: 0x0600552A RID: 21802 RVA: 0x001298C8 File Offset: 0x00127AC8
		internal static HealthMonitoringSectionHelper GetHelper()
		{
			if (HealthMonitoringSectionHelper.s_helper == null)
			{
				HealthMonitoringSectionHelper.s_helper = new HealthMonitoringSectionHelper();
			}
			return HealthMonitoringSectionHelper.s_helper;
		}

		// Token: 0x0600552B RID: 21803 RVA: 0x001298E0 File Offset: 0x00127AE0
		private HealthMonitoringSectionHelper()
		{
			try
			{
				this._section = RuntimeConfig.GetAppConfig().HealthMonitoring;
			}
			catch (Exception ex)
			{
				if (HttpRuntime.InitializationException == null)
				{
					HttpRuntime.InitializationException = ex;
				}
				this._section = RuntimeConfig.GetAppLKGConfig().HealthMonitoring;
				if (this._section == null)
				{
					throw;
				}
			}
			this._enabled = this._section.Enabled;
			if (!this._enabled)
			{
				return;
			}
			this.BasicSanityCheck();
			this._ruleInfos = new ArrayList();
			this._customEvaluatorInstances = new Hashtable();
			this._providerInstances = new HealthMonitoringSectionHelper.ProviderInstances(this._section);
			this._cachedMatchedRulesForCustomEvents = new Hashtable(new WebBaseEventKeyComparer());
			HealthMonitoringSectionHelper._cachedMatchedRules = new ArrayList[WebEventCodes.GetEventArrayDimensionSize(0), WebEventCodes.GetEventArrayDimensionSize(1)];
			this.BuildRuleInfos();
			this._providerInstances.CleanupUninitProviders();
		}

		// Token: 0x1700184B RID: 6219
		// (get) Token: 0x0600552C RID: 21804 RVA: 0x001299C0 File Offset: 0x00127BC0
		internal bool Enabled
		{
			get
			{
				return this._enabled;
			}
		}

		// Token: 0x1700184C RID: 6220
		// (get) Token: 0x0600552D RID: 21805 RVA: 0x001299C8 File Offset: 0x00127BC8
		internal HealthMonitoringSection HealthMonitoringSection
		{
			get
			{
				return this._section;
			}
		}

		// Token: 0x0600552E RID: 21806 RVA: 0x001299D0 File Offset: 0x00127BD0
		[FileIOPermission(SecurityAction.Assert, Unrestricted = true)]
		private void BasicSanityCheck()
		{
			foreach (object obj in this._section.Providers)
			{
				ProviderSettings providerSettings = (ProviderSettings)obj;
				Type type = ConfigUtil.GetType(providerSettings.Type, "type", providerSettings);
				HandlerBase.CheckAssignableType(providerSettings.ElementInformation.Properties["type"].Source, providerSettings.ElementInformation.Properties["type"].LineNumber, typeof(WebEventProvider), type);
			}
			foreach (object obj2 in this._section.EventMappings)
			{
				EventMappingSettings eventMappingSettings = (EventMappingSettings)obj2;
				Type type = ConfigUtil.GetType(eventMappingSettings.Type, "type", eventMappingSettings);
				if (eventMappingSettings.StartEventCode > eventMappingSettings.EndEventCode)
				{
					string text = "startEventCode";
					if (eventMappingSettings.ElementInformation.Properties[text].LineNumber == 0)
					{
						text = "endEventCode";
					}
					throw new ConfigurationErrorsException(SR.GetString("Event_name_invalid_code_range"), eventMappingSettings.ElementInformation.Properties[text].Source, eventMappingSettings.ElementInformation.Properties[text].LineNumber);
				}
				HandlerBase.CheckAssignableType(eventMappingSettings.ElementInformation.Properties["type"].Source, eventMappingSettings.ElementInformation.Properties["type"].LineNumber, typeof(WebBaseEvent), type);
				eventMappingSettings.RealType = type;
			}
			foreach (object obj3 in this._section.Rules)
			{
				RuleSettings ruleSettings = (RuleSettings)obj3;
				string provider = ruleSettings.Provider;
				if (!string.IsNullOrEmpty(provider) && this._section.Providers[provider] == null)
				{
					throw new ConfigurationErrorsException(SR.GetString("Health_mon_provider_not_found", new object[] { provider }), ruleSettings.ElementInformation.Properties["provider"].Source, ruleSettings.ElementInformation.Properties["provider"].LineNumber);
				}
				string profile = ruleSettings.Profile;
				if (!string.IsNullOrEmpty(profile) && this._section.Profiles[profile] == null)
				{
					throw new ConfigurationErrorsException(SR.GetString("Health_mon_profile_not_found", new object[] { profile }), ruleSettings.ElementInformation.Properties["profile"].Source, ruleSettings.ElementInformation.Properties["profile"].LineNumber);
				}
				if (this._section.EventMappings[ruleSettings.EventName] == null)
				{
					throw new ConfigurationErrorsException(SR.GetString("Event_name_not_found", new object[] { ruleSettings.EventName }), ruleSettings.ElementInformation.Properties["eventName"].Source, ruleSettings.ElementInformation.Properties["eventName"].LineNumber);
				}
			}
		}

		// Token: 0x0600552F RID: 21807 RVA: 0x00006164 File Offset: 0x00004364
		private void DisplayRuleInfo(HealthMonitoringSectionHelper.RuleInfo ruleInfo)
		{
		}

		// Token: 0x06005530 RID: 21808 RVA: 0x00129D80 File Offset: 0x00127F80
		private void BuildRuleInfos()
		{
			foreach (object obj in this._section.Rules)
			{
				RuleSettings ruleSettings = (RuleSettings)obj;
				HealthMonitoringSectionHelper.RuleInfo ruleInfo = this.CreateRuleInfo(ruleSettings);
				this.DisplayRuleInfo(ruleInfo);
				this._ruleInfos.Add(ruleInfo);
			}
			this._ruleInfos.Sort(HealthMonitoringSectionHelper.s_ruleInfoComparer);
		}

		// Token: 0x06005531 RID: 21809 RVA: 0x00129E04 File Offset: 0x00128004
		private HealthMonitoringSectionHelper.RuleInfo CreateRuleInfo(RuleSettings ruleSettings)
		{
			HealthMonitoringSectionHelper.RuleInfo ruleInfo = new HealthMonitoringSectionHelper.RuleInfo(ruleSettings, this._section);
			this.MergeValuesWithProfile(ruleInfo);
			this.InitReferencedProvider(ruleInfo);
			this.InitCustomEvaluator(ruleInfo);
			return ruleInfo;
		}

		// Token: 0x06005532 RID: 21810 RVA: 0x00129E34 File Offset: 0x00128034
		private void InitReferencedProvider(HealthMonitoringSectionHelper.RuleInfo ruleInfo)
		{
			string provider = ruleInfo._ruleSettings.Provider;
			if (string.IsNullOrEmpty(provider))
			{
				return;
			}
			WebEventProvider webEventProvider = this._providerInstances[provider];
			ruleInfo._referencedProvider = webEventProvider;
		}

		// Token: 0x06005533 RID: 21811 RVA: 0x00129E6C File Offset: 0x0012806C
		private void MergeValuesWithProfile(HealthMonitoringSectionHelper.RuleInfo ruleInfo)
		{
			ProfileSettings profileSettings = null;
			if (ruleInfo._ruleSettings.ElementInformation.Properties["profile"].ValueOrigin != PropertyValueOrigin.Default)
			{
				profileSettings = this._section.Profiles[ruleInfo._ruleSettings.Profile];
			}
			if (profileSettings != null && ruleInfo._ruleSettings.ElementInformation.Properties["minInstances"].ValueOrigin == PropertyValueOrigin.Default)
			{
				ruleInfo._minInstances = profileSettings.MinInstances;
			}
			else
			{
				ruleInfo._minInstances = ruleInfo._ruleSettings.MinInstances;
			}
			if (profileSettings != null && ruleInfo._ruleSettings.ElementInformation.Properties["maxLimit"].ValueOrigin == PropertyValueOrigin.Default)
			{
				ruleInfo._maxLimit = profileSettings.MaxLimit;
			}
			else
			{
				ruleInfo._maxLimit = ruleInfo._ruleSettings.MaxLimit;
			}
			if (profileSettings != null && ruleInfo._ruleSettings.ElementInformation.Properties["minInterval"].ValueOrigin == PropertyValueOrigin.Default)
			{
				ruleInfo._minInterval = profileSettings.MinInterval;
			}
			else
			{
				ruleInfo._minInterval = ruleInfo._ruleSettings.MinInterval;
			}
			if (profileSettings != null && ruleInfo._ruleSettings.ElementInformation.Properties["custom"].ValueOrigin == PropertyValueOrigin.Default)
			{
				ruleInfo._customEvaluator = profileSettings.Custom;
				ruleInfo._customEvaluatorConfig = profileSettings;
				return;
			}
			ruleInfo._customEvaluator = ruleInfo._ruleSettings.Custom;
			ruleInfo._customEvaluatorConfig = ruleInfo._ruleSettings;
		}

		// Token: 0x06005534 RID: 21812 RVA: 0x00129FD8 File Offset: 0x001281D8
		private void InitCustomEvaluator(HealthMonitoringSectionHelper.RuleInfo ruleInfo)
		{
			string customEvaluator = ruleInfo._customEvaluator;
			if (customEvaluator == null || customEvaluator.Trim().Length == 0)
			{
				ruleInfo._customEvaluatorType = null;
				return;
			}
			ruleInfo._customEvaluatorType = ConfigUtil.GetType(ruleInfo._customEvaluator, "custom", ruleInfo._customEvaluatorConfig);
			HandlerBase.CheckAssignableType(ruleInfo._customEvaluatorConfig.ElementInformation.Properties["custom"].Source, ruleInfo._customEvaluatorConfig.ElementInformation.Properties["custom"].LineNumber, typeof(IWebEventCustomEvaluator), ruleInfo._customEvaluatorType);
			if (this._customEvaluatorInstances[ruleInfo._customEvaluatorType] == null)
			{
				this._customEvaluatorInstances[ruleInfo._customEvaluatorType] = HttpRuntime.CreatePublicInstanceByWebObjectActivator(ruleInfo._customEvaluatorType);
			}
		}

		// Token: 0x06005535 RID: 21813 RVA: 0x0012A0A4 File Offset: 0x001282A4
		internal ArrayList FindFiringRuleInfos(Type eventType, int eventCode)
		{
			bool flag = eventCode < 100000;
			CustomWebEventKey customWebEventKey = null;
			int num = 0;
			int num2 = 0;
			ArrayList arrayList;
			if (flag)
			{
				WebEventCodes.GetEventArrayIndexsFromEventCode(eventCode, out num, out num2);
				arrayList = HealthMonitoringSectionHelper._cachedMatchedRules[num, num2];
			}
			else
			{
				customWebEventKey = new CustomWebEventKey(eventType, eventCode);
				arrayList = (ArrayList)this._cachedMatchedRulesForCustomEvents[customWebEventKey];
			}
			if (arrayList != null)
			{
				return arrayList;
			}
			object obj;
			if (flag)
			{
				obj = HealthMonitoringSectionHelper._cachedMatchedRules;
			}
			else
			{
				obj = this._cachedMatchedRulesForCustomEvents;
			}
			object obj2 = obj;
			ArrayList arrayList2;
			lock (obj2)
			{
				if (flag)
				{
					arrayList = HealthMonitoringSectionHelper._cachedMatchedRules[num, num2];
				}
				else
				{
					arrayList = (ArrayList)this._cachedMatchedRulesForCustomEvents[customWebEventKey];
				}
				if (arrayList != null)
				{
					arrayList2 = arrayList;
				}
				else
				{
					ArrayList arrayList3 = new ArrayList();
					for (int i = this._ruleInfos.Count - 1; i >= 0; i--)
					{
						HealthMonitoringSectionHelper.RuleInfo ruleInfo = (HealthMonitoringSectionHelper.RuleInfo)this._ruleInfos[i];
						if (ruleInfo.Match(eventType, eventCode))
						{
							arrayList3.Add(new HealthMonitoringSectionHelper.FiringRuleInfo(ruleInfo));
						}
					}
					int count = arrayList3.Count;
					for (int j = 0; j < count; j++)
					{
						HealthMonitoringSectionHelper.FiringRuleInfo firingRuleInfo = (HealthMonitoringSectionHelper.FiringRuleInfo)arrayList3[j];
						if (firingRuleInfo._ruleInfo._referencedProvider != null)
						{
							for (int k = j + 1; k < count; k++)
							{
								HealthMonitoringSectionHelper.FiringRuleInfo firingRuleInfo2 = (HealthMonitoringSectionHelper.FiringRuleInfo)arrayList3[k];
								if (firingRuleInfo2._ruleInfo._referencedProvider != null && firingRuleInfo2._indexOfFirstRuleInfoWithSameProvider == -1 && firingRuleInfo._ruleInfo._referencedProvider == firingRuleInfo2._ruleInfo._referencedProvider)
								{
									if (firingRuleInfo._indexOfFirstRuleInfoWithSameProvider == -1)
									{
										firingRuleInfo._indexOfFirstRuleInfoWithSameProvider = j;
									}
									firingRuleInfo2._indexOfFirstRuleInfoWithSameProvider = j;
								}
							}
						}
					}
					if (flag)
					{
						HealthMonitoringSectionHelper._cachedMatchedRules[num, num2] = arrayList3;
					}
					else
					{
						this._cachedMatchedRulesForCustomEvents[customWebEventKey] = arrayList3;
					}
					arrayList2 = arrayList3;
				}
			}
			return arrayList2;
		}

		// Token: 0x04002CA3 RID: 11427
		private static HealthMonitoringSectionHelper s_helper;

		// Token: 0x04002CA4 RID: 11428
		private static RuleInfoComparer s_ruleInfoComparer = new RuleInfoComparer();

		// Token: 0x04002CA5 RID: 11429
		private HealthMonitoringSection _section;

		// Token: 0x04002CA6 RID: 11430
		internal HealthMonitoringSectionHelper.ProviderInstances _providerInstances;

		// Token: 0x04002CA7 RID: 11431
		internal Hashtable _customEvaluatorInstances;

		// Token: 0x04002CA8 RID: 11432
		internal ArrayList _ruleInfos;

		// Token: 0x04002CA9 RID: 11433
		private bool _enabled;

		// Token: 0x04002CAA RID: 11434
		private static ArrayList[,] _cachedMatchedRules;

		// Token: 0x04002CAB RID: 11435
		private Hashtable _cachedMatchedRulesForCustomEvents;

		// Token: 0x02000A3F RID: 2623
		internal class RuleInfo
		{
			// Token: 0x06006E81 RID: 28289 RVA: 0x001898A0 File Offset: 0x00187AA0
			internal RuleInfo(RuleSettings ruleSettings, HealthMonitoringSection section)
			{
				this._eventMappingSettings = section.EventMappings[ruleSettings.EventName];
				this._ruleSettings = ruleSettings;
				this._ruleFiringRecord = new RuleFiringRecord(this);
			}

			// Token: 0x06006E82 RID: 28290 RVA: 0x001898D4 File Offset: 0x00187AD4
			internal bool Match(Type eventType, int eventCode)
			{
				return (eventType.Equals(this._eventMappingSettings.RealType) || eventType.IsSubclassOf(this._eventMappingSettings.RealType)) && this._eventMappingSettings.StartEventCode <= eventCode && eventCode <= this._eventMappingSettings.EndEventCode;
			}

			// Token: 0x04003AF8 RID: 15096
			internal string _customEvaluator;

			// Token: 0x04003AF9 RID: 15097
			internal ConfigurationElement _customEvaluatorConfig;

			// Token: 0x04003AFA RID: 15098
			internal int _minInstances;

			// Token: 0x04003AFB RID: 15099
			internal int _maxLimit;

			// Token: 0x04003AFC RID: 15100
			internal TimeSpan _minInterval;

			// Token: 0x04003AFD RID: 15101
			internal RuleSettings _ruleSettings;

			// Token: 0x04003AFE RID: 15102
			internal WebEventProvider _referencedProvider;

			// Token: 0x04003AFF RID: 15103
			internal Type _customEvaluatorType;

			// Token: 0x04003B00 RID: 15104
			internal EventMappingSettings _eventMappingSettings;

			// Token: 0x04003B01 RID: 15105
			internal RuleFiringRecord _ruleFiringRecord;
		}

		// Token: 0x02000A40 RID: 2624
		internal class FiringRuleInfo
		{
			// Token: 0x06006E83 RID: 28291 RVA: 0x00189928 File Offset: 0x00187B28
			internal FiringRuleInfo(HealthMonitoringSectionHelper.RuleInfo ruleInfo)
			{
				this._ruleInfo = ruleInfo;
				this._indexOfFirstRuleInfoWithSameProvider = -1;
			}

			// Token: 0x04003B02 RID: 15106
			internal HealthMonitoringSectionHelper.RuleInfo _ruleInfo;

			// Token: 0x04003B03 RID: 15107
			internal int _indexOfFirstRuleInfoWithSameProvider;
		}

		// Token: 0x02000A41 RID: 2625
		internal class ProviderInstances
		{
			// Token: 0x06006E84 RID: 28292 RVA: 0x00189940 File Offset: 0x00187B40
			[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
			internal ProviderInstances(HealthMonitoringSection section)
			{
				this._instances = CollectionsUtil.CreateCaseInsensitiveHashtable(section.Providers.Count);
				foreach (object obj in section.Providers)
				{
					ProviderSettings providerSettings = (ProviderSettings)obj;
					this._instances.Add(providerSettings.Name, providerSettings);
				}
			}

			// Token: 0x06006E85 RID: 28293 RVA: 0x001899C4 File Offset: 0x00187BC4
			private WebEventProvider GetProviderInstance(string providerName)
			{
				object obj = this._instances[providerName];
				if (obj == null)
				{
					return null;
				}
				ProviderSettings providerSettings = obj as ProviderSettings;
				WebEventProvider webEventProvider;
				if (providerSettings != null)
				{
					string type = providerSettings.Type;
					Type type2 = BuildManager.GetType(type, false);
					if (typeof(IInternalWebEventProvider).IsAssignableFrom(type2))
					{
						webEventProvider = (WebEventProvider)HttpRuntime.CreateNonPublicInstance(type2);
					}
					else
					{
						webEventProvider = (WebEventProvider)HttpRuntime.CreatePublicInstanceByWebObjectActivator(type2);
					}
					using (new ProcessImpersonationContext())
					{
						try
						{
							webEventProvider.Initialize(providerSettings.Name, providerSettings.Parameters);
						}
						catch (ConfigurationErrorsException)
						{
							throw;
						}
						catch (ConfigurationException ex)
						{
							throw new ConfigurationErrorsException(ex.Message, providerSettings.ElementInformation.Properties["type"].Source, providerSettings.ElementInformation.Properties["type"].LineNumber);
						}
						catch
						{
							throw;
						}
					}
					this._instances[providerName] = webEventProvider;
				}
				else
				{
					webEventProvider = obj as WebEventProvider;
				}
				return webEventProvider;
			}

			// Token: 0x17001E3B RID: 7739
			internal WebEventProvider this[string name]
			{
				get
				{
					return this.GetProviderInstance(name);
				}
			}

			// Token: 0x06006E87 RID: 28295 RVA: 0x00189AF4 File Offset: 0x00187CF4
			internal void CleanupUninitProviders()
			{
				ArrayList arrayList = new ArrayList();
				foreach (object obj in this._instances)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					if (dictionaryEntry.Value is ProviderSettings)
					{
						arrayList.Add(dictionaryEntry.Key);
					}
				}
				foreach (object obj2 in arrayList)
				{
					this._instances.Remove(obj2);
				}
			}

			// Token: 0x06006E88 RID: 28296 RVA: 0x00189BB4 File Offset: 0x00187DB4
			internal bool ContainsKey(string name)
			{
				return this._instances.ContainsKey(name);
			}

			// Token: 0x06006E89 RID: 28297 RVA: 0x00189BC2 File Offset: 0x00187DC2
			public IDictionaryEnumerator GetEnumerator()
			{
				return this._instances.GetEnumerator();
			}

			// Token: 0x04003B04 RID: 15108
			internal Hashtable _instances;
		}
	}
}
