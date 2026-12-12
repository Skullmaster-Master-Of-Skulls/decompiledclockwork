using System;
using System.Collections.Specialized;

namespace System.Web.Configuration
{
	/// <summary>Used internally at run time by the configuration system to contain the names of the available adapters used to render server controls on different browsers. </summary>
	// Token: 0x02000697 RID: 1687
	[Serializable]
	public class AdapterDictionary : OrderedDictionary
	{
		/// <summary>Used internally at run time by the configuration system to get or set a specified adapter name.</summary>
		/// <param name="key">Key of the specified adapter.</param>
		/// <returns>The name of the specified adapter.</returns>
		// Token: 0x17001746 RID: 5958
		public string this[string key]
		{
			get
			{
				return (string)base[key];
			}
			set
			{
				base[key] = value;
			}
		}
	}
}
