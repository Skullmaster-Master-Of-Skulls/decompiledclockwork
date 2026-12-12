using System;
using System.Collections.Generic;

namespace System.Web.Optimization
{
	/// <summary>Encapsulates a named set of files with relative orderings, for example jquery or modernizer.</summary>
	// Token: 0x0200000C RID: 12
	public class BundleFileSetOrdering
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Optimization.BundleFileSetOrdering" /> class.</summary>
		/// <param name="name">The name used to help identify the file ordering.</param>
		// Token: 0x06000077 RID: 119 RVA: 0x0000366E File Offset: 0x0000186E
		public BundleFileSetOrdering(string name)
		{
			this.Name = name;
			this.Files = new List<string>();
		}

		/// <summary> Gets or sets the name used to help identify the file ordering, for example, jquery. </summary>
		/// <returns>The name used to help identify the file ordering.</returns>
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000078 RID: 120 RVA: 0x00003688 File Offset: 0x00001888
		// (set) Token: 0x06000079 RID: 121 RVA: 0x00003690 File Offset: 0x00001890
		public string Name { get; private set; }

		/// <summary>Gets or sets the ordered list of file name patterns (allows one prefix/suffix wildcard '*') that determines the relative ordering of these files in the bundle. For example, ["z.js", "b*", "*a", "a.js"].</summary>
		/// <returns>The ordered list of file name patterns that determines the relative ordering of these files in the bundle.</returns>
		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600007A RID: 122 RVA: 0x00003699 File Offset: 0x00001899
		// (set) Token: 0x0600007B RID: 123 RVA: 0x000036A1 File Offset: 0x000018A1
		public IList<string> Files { get; private set; }
	}
}
