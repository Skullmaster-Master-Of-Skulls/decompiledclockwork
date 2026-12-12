using System;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// Atom metadata description for a link.
	/// </summary>
	// Token: 0x0200027F RID: 639
	public sealed class AtomLinkMetadata : ODataAnnotatable
	{
		/// <summary>Initializes a new instance of the <see cref="T:Microsoft.Data.OData.Atom.AtomLinkMetadata" /> class.</summary>
		// Token: 0x0600153A RID: 5434 RVA: 0x0004E55F File Offset: 0x0004C75F
		public AtomLinkMetadata()
		{
		}

		/// <summary>
		/// Copy constructor.
		/// </summary>
		/// <param name="other">The <see cref="T:Microsoft.Data.OData.Atom.AtomLinkMetadata" /> instance to copy the values from; can be null.</param>
		// Token: 0x0600153B RID: 5435 RVA: 0x0004E568 File Offset: 0x0004C768
		internal AtomLinkMetadata(AtomLinkMetadata other)
		{
			if (other == null)
			{
				return;
			}
			this.Relation = other.Relation;
			this.Href = other.Href;
			this.HrefLang = other.HrefLang;
			this.Title = other.Title;
			this.MediaType = other.MediaType;
			this.Length = other.Length;
			this.hrefFromEpm = other.hrefFromEpm;
		}

		/// <summary>Gets or sets the URI of the link.</summary>
		/// <returns>The URI of the link.</returns>
		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x0600153C RID: 5436 RVA: 0x0004E5D3 File Offset: 0x0004C7D3
		// (set) Token: 0x0600153D RID: 5437 RVA: 0x0004E5DB File Offset: 0x0004C7DB
		public Uri Href { get; set; }

		/// <summary>Gets or sets the link's relation type.</summary>
		/// <returns>The link’s relation type.</returns>
		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x0600153E RID: 5438 RVA: 0x0004E5E4 File Offset: 0x0004C7E4
		// (set) Token: 0x0600153F RID: 5439 RVA: 0x0004E5EC File Offset: 0x0004C7EC
		public string Relation { get; set; }

		/// <summary>Gets or sets the media type of the data returned by the link.</summary>
		/// <returns>The media type of the data returned by the link.</returns>
		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x06001540 RID: 5440 RVA: 0x0004E5F5 File Offset: 0x0004C7F5
		// (set) Token: 0x06001541 RID: 5441 RVA: 0x0004E5FD File Offset: 0x0004C7FD
		public string MediaType { get; set; }

		/// <summary>Gets or sets the language tag (for example, en-US) of the resource pointed to by the link.</summary>
		/// <returns>The language tag of the resource pointed to by the link.</returns>
		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x06001542 RID: 5442 RVA: 0x0004E606 File Offset: 0x0004C806
		// (set) Token: 0x06001543 RID: 5443 RVA: 0x0004E60E File Offset: 0x0004C80E
		public string HrefLang { get; set; }

		/// <summary>Gets or sets a human-readable description of the link.</summary>
		/// <returns>A human-readable description of the link.</returns>
		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x06001544 RID: 5444 RVA: 0x0004E617 File Offset: 0x0004C817
		// (set) Token: 0x06001545 RID: 5445 RVA: 0x0004E61F File Offset: 0x0004C81F
		public string Title { get; set; }

		/// <summary>Gets or sets a hint at the length of the content returned from the link.</summary>
		/// <returns>A hint at the length of the content returned from the link.</returns>
		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x06001546 RID: 5446 RVA: 0x0004E628 File Offset: 0x0004C828
		// (set) Token: 0x06001547 RID: 5447 RVA: 0x0004E630 File Offset: 0x0004C830
		public int? Length { get; set; }

		/// <summary>The IRI value coming from EPM.</summary>
		/// <remarks>We use AtomLinkMetadata class to hold navigation links, association links etc. 
		/// They convert Href property to string based on baseURI and whether Href is absolute or not.
		/// Also we do not want to rely on validation done by Uri class, so we are holding EPM values 
		/// mapped to link/@href on a separate field.
		/// </remarks>
		// Token: 0x040007BB RID: 1979
		private string hrefFromEpm;
	}
}
