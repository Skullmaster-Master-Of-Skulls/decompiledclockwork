using System;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// Atom metadata description for a category.
	/// </summary>
	// Token: 0x02000280 RID: 640
	public sealed class AtomCategoryMetadata : ODataAnnotatable
	{
		/// <summary>Initializes a new instance of the <see cref="T:Microsoft.Data.OData.Atom.AtomCategoryMetadata" /> class.</summary>
		// Token: 0x06001548 RID: 5448 RVA: 0x0004E639 File Offset: 0x0004C839
		public AtomCategoryMetadata()
		{
		}

		/// <summary>
		/// Copy constructor.
		/// </summary>
		/// <param name="other">The <see cref="T:Microsoft.Data.OData.Atom.AtomCategoryMetadata" /> instance to copy the values from; can be null.</param>
		// Token: 0x06001549 RID: 5449 RVA: 0x0004E641 File Offset: 0x0004C841
		internal AtomCategoryMetadata(AtomCategoryMetadata other)
		{
			if (other == null)
			{
				return;
			}
			this.Term = other.Term;
			this.Scheme = other.Scheme;
			this.Label = other.Label;
		}

		/// <summary>Gets or sets the string value identifying the category.</summary>
		/// <returns>The string value identifying the category.</returns>
		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x0600154A RID: 5450 RVA: 0x0004E671 File Offset: 0x0004C871
		// (set) Token: 0x0600154B RID: 5451 RVA: 0x0004E679 File Offset: 0x0004C879
		public string Term { get; set; }

		/// <summary>Gets or sets the URI that indicates the scheme of the category.</summary>
		/// <returns>The URI that indicates the scheme of the category.</returns>
		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x0600154C RID: 5452 RVA: 0x0004E682 File Offset: 0x0004C882
		// (set) Token: 0x0600154D RID: 5453 RVA: 0x0004E68A File Offset: 0x0004C88A
		public string Scheme { get; set; }

		/// <summary>Gets or sets a human-readable label for display in user interfaces.</summary>
		/// <returns>A human-readable label.</returns>
		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x0600154E RID: 5454 RVA: 0x0004E693 File Offset: 0x0004C893
		// (set) Token: 0x0600154F RID: 5455 RVA: 0x0004E69B File Offset: 0x0004C89B
		public string Label { get; set; }
	}
}
