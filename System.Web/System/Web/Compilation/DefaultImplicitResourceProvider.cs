using System;
using System.Collections;
using System.Globalization;
using System.Resources;

namespace System.Web.Compilation
{
	// Token: 0x02000844 RID: 2116
	internal class DefaultImplicitResourceProvider : IImplicitResourceProvider
	{
		// Token: 0x06006499 RID: 25753 RVA: 0x001604EE File Offset: 0x0015E6EE
		internal DefaultImplicitResourceProvider(IResourceProvider resourceProvider)
		{
			this._resourceProvider = resourceProvider;
		}

		// Token: 0x0600649A RID: 25754 RVA: 0x00160500 File Offset: 0x0015E700
		public virtual object GetObject(ImplicitResourceKey entry, CultureInfo culture)
		{
			string text = DefaultImplicitResourceProvider.ConstructFullKey(entry);
			return this._resourceProvider.GetObject(text, culture);
		}

		// Token: 0x0600649B RID: 25755 RVA: 0x00160521 File Offset: 0x0015E721
		public virtual ICollection GetImplicitResourceKeys(string keyPrefix)
		{
			this.EnsureGetPageResources();
			if (this._implicitResources == null)
			{
				return null;
			}
			return (ICollection)this._implicitResources[keyPrefix];
		}

		// Token: 0x0600649C RID: 25756 RVA: 0x00160544 File Offset: 0x0015E744
		internal void EnsureGetPageResources()
		{
			if (this._attemptedGetPageResources)
			{
				return;
			}
			this._attemptedGetPageResources = true;
			IResourceReader resourceReader = this._resourceProvider.ResourceReader;
			if (resourceReader == null)
			{
				return;
			}
			this._implicitResources = new Hashtable(StringComparer.OrdinalIgnoreCase);
			foreach (object obj in resourceReader)
			{
				ImplicitResourceKey implicitResourceKey = DefaultImplicitResourceProvider.ParseFullKey((string)((DictionaryEntry)obj).Key);
				if (implicitResourceKey != null)
				{
					ArrayList arrayList = (ArrayList)this._implicitResources[implicitResourceKey.KeyPrefix];
					if (arrayList == null)
					{
						arrayList = new ArrayList();
						this._implicitResources[implicitResourceKey.KeyPrefix] = arrayList;
					}
					arrayList.Add(implicitResourceKey);
				}
			}
		}

		// Token: 0x0600649D RID: 25757 RVA: 0x00160618 File Offset: 0x0015E818
		private static ImplicitResourceKey ParseFullKey(string key)
		{
			string text = string.Empty;
			if (key.IndexOf(':') > 0)
			{
				string[] array = key.Split(new char[] { ':' });
				if (array.Length > 2)
				{
					return null;
				}
				text = array[0];
				key = array[1];
			}
			int num = key.IndexOf('.');
			if (num <= 0)
			{
				return null;
			}
			string text2 = key.Substring(0, num);
			string text3 = key.Substring(num + 1);
			return new ImplicitResourceKey
			{
				Filter = text,
				KeyPrefix = text2,
				Property = text3
			};
		}

		// Token: 0x0600649E RID: 25758 RVA: 0x001606A0 File Offset: 0x0015E8A0
		private static string ConstructFullKey(ImplicitResourceKey entry)
		{
			string text = entry.KeyPrefix + "." + entry.Property;
			if (entry.Filter.Length > 0)
			{
				text = entry.Filter + ":" + text;
			}
			return text;
		}

		// Token: 0x040033ED RID: 13293
		private IResourceProvider _resourceProvider;

		// Token: 0x040033EE RID: 13294
		private IDictionary _implicitResources;

		// Token: 0x040033EF RID: 13295
		private bool _attemptedGetPageResources;
	}
}
