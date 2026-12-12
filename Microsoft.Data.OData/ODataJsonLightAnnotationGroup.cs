using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Class representing an annotation group in the JSON Light format.
	/// </summary>
	// Token: 0x02000162 RID: 354
	[DebuggerDisplay("{Name}")]
	internal sealed class ODataJsonLightAnnotationGroup
	{
		/// <summary>
		/// The name of the annotation group.
		/// </summary>
		/// <remarks>The name has to be unique across the whole JSON Light payload.</remarks>
		// Token: 0x17000250 RID: 592
		// (get) Token: 0x060009B3 RID: 2483 RVA: 0x0001EAA4 File Offset: 0x0001CCA4
		// (set) Token: 0x060009B4 RID: 2484 RVA: 0x0001EAAC File Offset: 0x0001CCAC
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		/// <summary>
		/// The (instance and property) annotations included in this annotation group.
		/// </summary>
		/// <remarks>The keys in the dictionary are the names of the annotations, the values are their values.</remarks>
		// Token: 0x17000251 RID: 593
		// (get) Token: 0x060009B5 RID: 2485 RVA: 0x0001EAB5 File Offset: 0x0001CCB5
		// (set) Token: 0x060009B6 RID: 2486 RVA: 0x0001EABD File Offset: 0x0001CCBD
		public IDictionary<string, object> Annotations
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

		/// <summary>The name of the annotation group.</summary>
		// Token: 0x04000397 RID: 919
		private string name;

		/// <summary>The (instance and property) annotations included in this annotation group.</summary>
		// Token: 0x04000398 RID: 920
		private IDictionary<string, object> annotations;
	}
}
