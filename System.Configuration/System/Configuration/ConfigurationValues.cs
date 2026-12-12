using System;
using System.Collections;
using System.Collections.Specialized;

namespace System.Configuration
{
	// Token: 0x02000041 RID: 65
	internal class ConfigurationValues : NameObjectCollectionBase
	{
		// Token: 0x060002DC RID: 732 RVA: 0x0001211A File Offset: 0x0001031A
		internal ConfigurationValues()
			: base(StringComparer.Ordinal)
		{
		}

		// Token: 0x060002DD RID: 733 RVA: 0x00012128 File Offset: 0x00010328
		internal void AssociateContext(BaseConfigurationRecord configRecord)
		{
			this._configRecord = configRecord;
			foreach (object obj in this.ConfigurationElements)
			{
				ConfigurationElement configurationElement = (ConfigurationElement)obj;
				configurationElement.AssociateContext(this._configRecord);
			}
		}

		// Token: 0x060002DE RID: 734 RVA: 0x00012190 File Offset: 0x00010390
		internal bool Contains(string key)
		{
			return base.BaseGet(key) != null;
		}

		// Token: 0x060002DF RID: 735 RVA: 0x00011A51 File Offset: 0x0000FC51
		internal string GetKey(int index)
		{
			return base.BaseGetKey(index);
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x0001219C File Offset: 0x0001039C
		internal ConfigurationValue GetConfigValue(string key)
		{
			return (ConfigurationValue)base.BaseGet(key);
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x000121AA File Offset: 0x000103AA
		internal ConfigurationValue GetConfigValue(int index)
		{
			return (ConfigurationValue)base.BaseGet(index);
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x000121B8 File Offset: 0x000103B8
		internal PropertySourceInfo GetSourceInfo(string key)
		{
			ConfigurationValue configValue = this.GetConfigValue(key);
			if (configValue != null)
			{
				return configValue.SourceInfo;
			}
			return null;
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x000121D8 File Offset: 0x000103D8
		internal void ChangeSourceInfo(string key, PropertySourceInfo sourceInfo)
		{
			ConfigurationValue configValue = this.GetConfigValue(key);
			if (configValue != null)
			{
				configValue.SourceInfo = sourceInfo;
			}
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x000121F8 File Offset: 0x000103F8
		private ConfigurationValue CreateConfigValue(object value, ConfigurationValueFlags valueFlags, PropertySourceInfo sourceInfo)
		{
			if (value != null)
			{
				if (value is ConfigurationElement)
				{
					this._containsElement = true;
					((ConfigurationElement)value).AssociateContext(this._configRecord);
				}
				else if (value is InvalidPropValue)
				{
					this._containsInvalidValue = true;
				}
			}
			return new ConfigurationValue(value, valueFlags, sourceInfo);
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x00012248 File Offset: 0x00010448
		internal void SetValue(string key, object value, ConfigurationValueFlags valueFlags, PropertySourceInfo sourceInfo)
		{
			ConfigurationValue configurationValue = this.CreateConfigValue(value, valueFlags, sourceInfo);
			base.BaseSet(key, configurationValue);
		}

		// Token: 0x170000C9 RID: 201
		internal object this[string key]
		{
			get
			{
				ConfigurationValue configValue = this.GetConfigValue(key);
				if (configValue != null)
				{
					return configValue.Value;
				}
				return null;
			}
			set
			{
				this.SetValue(key, value, ConfigurationValueFlags.Modified, null);
			}
		}

		// Token: 0x170000CA RID: 202
		internal object this[int index]
		{
			get
			{
				ConfigurationValue configValue = this.GetConfigValue(index);
				if (configValue != null)
				{
					return configValue.Value;
				}
				return null;
			}
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x000122B4 File Offset: 0x000104B4
		internal void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060002EA RID: 746 RVA: 0x00010184 File Offset: 0x0000E384
		internal object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x060002EB RID: 747 RVA: 0x000122BC File Offset: 0x000104BC
		internal ConfigurationValueFlags RetrieveFlags(string key)
		{
			ConfigurationValue configurationValue = (ConfigurationValue)base.BaseGet(key);
			if (configurationValue != null)
			{
				return configurationValue.ValueFlags;
			}
			return ConfigurationValueFlags.Default;
		}

		// Token: 0x060002EC RID: 748 RVA: 0x000122E4 File Offset: 0x000104E4
		internal bool IsModified(string key)
		{
			ConfigurationValue configurationValue = (ConfigurationValue)base.BaseGet(key);
			return configurationValue != null && (configurationValue.ValueFlags & ConfigurationValueFlags.Modified) > ConfigurationValueFlags.Default;
		}

		// Token: 0x060002ED RID: 749 RVA: 0x00012310 File Offset: 0x00010510
		internal bool IsInherited(string key)
		{
			ConfigurationValue configurationValue = (ConfigurationValue)base.BaseGet(key);
			return configurationValue != null && (configurationValue.ValueFlags & ConfigurationValueFlags.Inherited) > ConfigurationValueFlags.Default;
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060002EE RID: 750 RVA: 0x0001233A File Offset: 0x0001053A
		internal IEnumerable ConfigurationElements
		{
			get
			{
				if (this._containsElement)
				{
					return new ConfigurationValues.ConfigurationElementsCollection(this);
				}
				return ConfigurationValues.EmptyCollectionInstance;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060002EF RID: 751 RVA: 0x00012352 File Offset: 0x00010552
		internal IEnumerable InvalidValues
		{
			get
			{
				if (this._containsInvalidValue)
				{
					return new ConfigurationValues.InvalidValuesCollection(this);
				}
				return ConfigurationValues.EmptyCollectionInstance;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060002F0 RID: 752 RVA: 0x0001236A File Offset: 0x0001056A
		private static IEnumerable EmptyCollectionInstance
		{
			get
			{
				if (ConfigurationValues.s_emptyCollection == null)
				{
					ConfigurationValues.s_emptyCollection = new ConfigurationValues.EmptyCollection();
				}
				return ConfigurationValues.s_emptyCollection;
			}
		}

		// Token: 0x04000223 RID: 547
		private BaseConfigurationRecord _configRecord;

		// Token: 0x04000224 RID: 548
		private volatile bool _containsElement;

		// Token: 0x04000225 RID: 549
		private volatile bool _containsInvalidValue;

		// Token: 0x04000226 RID: 550
		private static volatile IEnumerable s_emptyCollection;

		// Token: 0x020000D1 RID: 209
		private class EmptyCollection : IEnumerable
		{
			// Token: 0x060007F0 RID: 2032 RVA: 0x00020C29 File Offset: 0x0001EE29
			internal EmptyCollection()
			{
				this._emptyEnumerator = new ConfigurationValues.EmptyCollection.EmptyCollectionEnumerator();
			}

			// Token: 0x060007F1 RID: 2033 RVA: 0x00020C3C File Offset: 0x0001EE3C
			IEnumerator IEnumerable.GetEnumerator()
			{
				return this._emptyEnumerator;
			}

			// Token: 0x0400049D RID: 1181
			private IEnumerator _emptyEnumerator;

			// Token: 0x020000DD RID: 221
			private class EmptyCollectionEnumerator : IEnumerator
			{
				// Token: 0x06000806 RID: 2054 RVA: 0x0000871D File Offset: 0x0000691D
				bool IEnumerator.MoveNext()
				{
					return false;
				}

				// Token: 0x17000251 RID: 593
				// (get) Token: 0x06000807 RID: 2055 RVA: 0x0000888E File Offset: 0x00006A8E
				object IEnumerator.Current
				{
					get
					{
						return null;
					}
				}

				// Token: 0x06000808 RID: 2056 RVA: 0x00005E40 File Offset: 0x00004040
				void IEnumerator.Reset()
				{
				}
			}
		}

		// Token: 0x020000D2 RID: 210
		private class ConfigurationElementsCollection : IEnumerable
		{
			// Token: 0x060007F2 RID: 2034 RVA: 0x00020C44 File Offset: 0x0001EE44
			internal ConfigurationElementsCollection(ConfigurationValues values)
			{
				this._values = values;
			}

			// Token: 0x060007F3 RID: 2035 RVA: 0x00020C53 File Offset: 0x0001EE53
			IEnumerator IEnumerable.GetEnumerator()
			{
				if (this._values._containsElement)
				{
					int num;
					for (int index = 0; index < this._values.Count; index = num + 1)
					{
						object obj = this._values[index];
						if (obj is ConfigurationElement)
						{
							yield return obj;
						}
						num = index;
					}
				}
				yield break;
			}

			// Token: 0x0400049E RID: 1182
			private ConfigurationValues _values;
		}

		// Token: 0x020000D3 RID: 211
		private class InvalidValuesCollection : IEnumerable
		{
			// Token: 0x060007F4 RID: 2036 RVA: 0x00020C62 File Offset: 0x0001EE62
			internal InvalidValuesCollection(ConfigurationValues values)
			{
				this._values = values;
			}

			// Token: 0x060007F5 RID: 2037 RVA: 0x00020C71 File Offset: 0x0001EE71
			IEnumerator IEnumerable.GetEnumerator()
			{
				if (this._values._containsInvalidValue)
				{
					int num;
					for (int index = 0; index < this._values.Count; index = num + 1)
					{
						object obj = this._values[index];
						if (obj is InvalidPropValue)
						{
							yield return obj;
						}
						num = index;
					}
				}
				yield break;
			}

			// Token: 0x0400049F RID: 1183
			private ConfigurationValues _values;
		}
	}
}
