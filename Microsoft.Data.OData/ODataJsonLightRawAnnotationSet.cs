using System;
using System.Collections.Generic;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Class representing a property's raw annotations in the JSON Light format.
	/// </summary>
	// Token: 0x020000FF RID: 255
	internal sealed class ODataJsonLightRawAnnotationSet
	{
		/// <summary>
		/// The (instance and property) annotations included in this annotation group.
		/// </summary>
		/// <remarks>The keys in the dictionary are the names of the annotations, the values are their values.</remarks>
		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x060006D4 RID: 1748 RVA: 0x00018267 File Offset: 0x00016467
		// (set) Token: 0x060006D5 RID: 1749 RVA: 0x0001826F File Offset: 0x0001646F
		public IDictionary<string, string> Annotations
		{
			get
			{
				return this.annotations;
			}
			set
			{
				this.annotations = value;
			}
		}

		/// <summary>The (instance and property) annotations included in this annotation group.</summary>
		// Token: 0x040002A2 RID: 674
		private IDictionary<string, string> annotations;
	}
}
