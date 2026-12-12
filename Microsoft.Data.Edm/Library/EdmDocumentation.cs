using System;

namespace Microsoft.Data.Edm.Library
{
	/// <summary>
	/// Represents an EDM documentation.
	/// </summary>
	// Token: 0x020001CC RID: 460
	public class EdmDocumentation : IEdmDocumentation
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.EdmDocumentation" /> class.
		/// </summary>
		/// <param name="summary">Summary of the documentation.</param>
		/// <param name="description">The documentation contents.</param>
		// Token: 0x06000ADF RID: 2783 RVA: 0x00020087 File Offset: 0x0001E287
		public EdmDocumentation(string summary, string description)
		{
			this.summary = summary;
			this.description = description;
		}

		/// <summary>
		/// Gets summary of this documentation.
		/// </summary>
		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x06000AE0 RID: 2784 RVA: 0x0002009D File Offset: 0x0001E29D
		public string Summary
		{
			get
			{
				return this.summary;
			}
		}

		/// <summary>
		/// Gets documentation.
		/// </summary>
		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x06000AE1 RID: 2785 RVA: 0x000200A5 File Offset: 0x0001E2A5
		public string Description
		{
			get
			{
				return this.description;
			}
		}

		// Token: 0x04000520 RID: 1312
		private readonly string summary;

		// Token: 0x04000521 RID: 1313
		private readonly string description;
	}
}
