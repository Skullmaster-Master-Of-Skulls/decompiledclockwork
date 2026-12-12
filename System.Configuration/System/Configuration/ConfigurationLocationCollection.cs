using System;
using System.Collections;

namespace System.Configuration
{
	/// <summary>Contains a collection of <see cref="T:System.Configuration.ConfigurationLocationCollection" /> objects.</summary>
	// Token: 0x0200002B RID: 43
	public class ConfigurationLocationCollection : ReadOnlyCollectionBase
	{
		// Token: 0x0600020F RID: 527 RVA: 0x0000F9F1 File Offset: 0x0000DBF1
		internal ConfigurationLocationCollection(ICollection col)
		{
			base.InnerList.AddRange(col);
		}

		/// <summary>Gets the <see cref="T:System.Configuration.ConfigurationLocationCollection" /> object at the specified index.</summary>
		/// <param name="index">The index location of the <see cref="T:System.Configuration.ConfigurationLocationCollection" /> to return.</param>
		/// <returns>The <see cref="T:System.Configuration.ConfigurationLocationCollection" /> at the specified index.</returns>
		// Token: 0x17000087 RID: 135
		public ConfigurationLocation this[int index]
		{
			get
			{
				return (ConfigurationLocation)base.InnerList[index];
			}
		}
	}
}
