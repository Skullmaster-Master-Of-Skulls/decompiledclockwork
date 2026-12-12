using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Abstract class for all facets that are used when simple types are derived by restriction.</summary>
	// Token: 0x02000287 RID: 647
	public abstract class XmlSchemaFacet : XmlSchemaAnnotated
	{
		/// <summary>Gets or sets the <see langword="value" /> attribute of the facet.</summary>
		/// <returns>The value attribute.</returns>
		// Token: 0x170008D3 RID: 2259
		// (get) Token: 0x060026CB RID: 9931 RVA: 0x000CF181 File Offset: 0x000CD381
		// (set) Token: 0x060026CC RID: 9932 RVA: 0x000CF189 File Offset: 0x000CD389
		[XmlAttribute("value")]
		public string Value
		{
			get
			{
				return this.value;
			}
			set
			{
				this.value = value;
			}
		}

		/// <summary>Gets or sets information that indicates that this facet is fixed.</summary>
		/// <returns>If <see langword="true" />, value is fixed; otherwise, <see langword="false" />. The default is <see langword="false" />.Optional.</returns>
		// Token: 0x170008D4 RID: 2260
		// (get) Token: 0x060026CD RID: 9933 RVA: 0x000CF192 File Offset: 0x000CD392
		// (set) Token: 0x060026CE RID: 9934 RVA: 0x000CF19A File Offset: 0x000CD39A
		[XmlAttribute("fixed")]
		[DefaultValue(false)]
		public virtual bool IsFixed
		{
			get
			{
				return this.isFixed;
			}
			set
			{
				if (!(this is XmlSchemaEnumerationFacet) && !(this is XmlSchemaPatternFacet))
				{
					this.isFixed = value;
				}
			}
		}

		// Token: 0x170008D5 RID: 2261
		// (get) Token: 0x060026CF RID: 9935 RVA: 0x000CF1B3 File Offset: 0x000CD3B3
		// (set) Token: 0x060026D0 RID: 9936 RVA: 0x000CF1BB File Offset: 0x000CD3BB
		internal FacetType FacetType
		{
			get
			{
				return this.facetType;
			}
			set
			{
				this.facetType = value;
			}
		}

		// Token: 0x040010F8 RID: 4344
		private string value;

		// Token: 0x040010F9 RID: 4345
		private bool isFixed;

		// Token: 0x040010FA RID: 4346
		private FacetType facetType;
	}
}
