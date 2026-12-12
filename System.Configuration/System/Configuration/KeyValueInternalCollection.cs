using System;
using System.Collections.Specialized;

namespace System.Configuration
{
	// Token: 0x0200006A RID: 106
	internal class KeyValueInternalCollection : NameValueCollection
	{
		// Token: 0x06000404 RID: 1028 RVA: 0x000143C0 File Offset: 0x000125C0
		public KeyValueInternalCollection(AppSettingsSection root)
		{
			this._root = root;
			foreach (object obj in this._root.Settings)
			{
				KeyValueConfigurationElement keyValueConfigurationElement = (KeyValueConfigurationElement)obj;
				base.Add(keyValueConfigurationElement.Key, keyValueConfigurationElement.Value);
			}
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x00014438 File Offset: 0x00012638
		public override void Add(string key, string value)
		{
			this._root.Settings.Add(new KeyValueConfigurationElement(key, value));
			base.Add(key, value);
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x00014459 File Offset: 0x00012659
		public override void Clear()
		{
			this._root.Settings.Clear();
			base.Clear();
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x00014471 File Offset: 0x00012671
		public override void Remove(string key)
		{
			this._root.Settings.Remove(key);
			base.Remove(key);
		}

		// Token: 0x04000293 RID: 659
		private AppSettingsSection _root;
	}
}
