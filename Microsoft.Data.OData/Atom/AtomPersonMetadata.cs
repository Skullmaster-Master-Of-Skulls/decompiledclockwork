using System;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// Atom metadata description for a person.
	/// </summary>
	// Token: 0x02000281 RID: 641
	public sealed class AtomPersonMetadata : ODataAnnotatable
	{
		/// <summary>Gets or sets the name of the person (required).</summary>
		/// <returns>The name of the person (required).</returns>
		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x06001550 RID: 5456 RVA: 0x0004E6A4 File Offset: 0x0004C8A4
		// (set) Token: 0x06001551 RID: 5457 RVA: 0x0004E6AC File Offset: 0x0004C8AC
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

		/// <summary>Gets or sets an IRI associated with the person.</summary>
		/// <returns>An IRI associated with the person.</returns>
		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x06001552 RID: 5458 RVA: 0x0004E6B5 File Offset: 0x0004C8B5
		// (set) Token: 0x06001553 RID: 5459 RVA: 0x0004E6BD File Offset: 0x0004C8BD
		public Uri Uri { get; set; }

		/// <summary>Gets or sets an email address associated with the person.</summary>
		/// <returns>An email address associated with the person.</returns>
		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x06001554 RID: 5460 RVA: 0x0004E6C6 File Offset: 0x0004C8C6
		// (set) Token: 0x06001555 RID: 5461 RVA: 0x0004E6CE File Offset: 0x0004C8CE
		public string Email
		{
			get
			{
				return this.email;
			}
			set
			{
				this.email = value;
			}
		}

		/// <summary>The URI value comming from EPM.</summary>
		/// <remarks>In WCF DS when mapping a property through EPM to person/uri element we convert the value of the property to string
		/// and then set the syndication APIs Uri property which is also of type string. Syndication API doesn't do any validation on the value
		/// and just writes it out. So it's risky to try to convert the string to a Uri instance due to the unknown validation the Uri class
		/// might be doing. Instead we use internal property to set from EPM.</remarks>
		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x06001556 RID: 5462 RVA: 0x0004E6D7 File Offset: 0x0004C8D7
		// (set) Token: 0x06001557 RID: 5463 RVA: 0x0004E6DF File Offset: 0x0004C8DF
		internal string UriFromEpm
		{
			get
			{
				return this.uriFromEpm;
			}
			set
			{
				this.uriFromEpm = value;
			}
		}

		/// <summary> Converts a string to an <see cref="T:Microsoft.Data.OData.Atom.AtomPersonMetadata" /> instance. </summary>
		/// <returns>The <see cref="T:Microsoft.Data.OData.Atom.AtomPersonMetadata" /> instance created for name.</returns>
		/// <param name="name">The name used in the person metadata.</param>
		// Token: 0x06001558 RID: 5464 RVA: 0x0004E6E8 File Offset: 0x0004C8E8
		public static AtomPersonMetadata ToAtomPersonMetadata(string name)
		{
			return new AtomPersonMetadata
			{
				Name = name
			};
		}

		/// <summary>
		/// Implicit conversion from string to <see cref="T:Microsoft.Data.OData.Atom.AtomPersonMetadata" />.
		/// </summary>
		/// <param name="name">The <see cref="T:System.String" /> to convert to an <see cref="T:Microsoft.Data.OData.Atom.AtomPersonMetadata" />.</param>
		/// <returns>The <see cref="T:Microsoft.Data.OData.Atom.AtomPersonMetadata" /> result.</returns>
		// Token: 0x06001559 RID: 5465 RVA: 0x0004E703 File Offset: 0x0004C903
		public static implicit operator AtomPersonMetadata(string name)
		{
			return AtomPersonMetadata.ToAtomPersonMetadata(name);
		}

		/// <summary>The name of the person.</summary>
		// Token: 0x040007C5 RID: 1989
		private string name;

		/// <summary>The email of the person.</summary>
		// Token: 0x040007C6 RID: 1990
		private string email;

		/// <summary>The URI value comming from EPM.</summary>
		/// <remarks>In WCF DS when mapping a property through EPM to person/uri element we convert the value of the property to string
		/// and then set the syndication APIs Uri property which is also of type string. Syndication API doesn't do any validation on the value
		/// and just writes it out. So it's risky to try to convert the string to a Uri instance due to the unknown validation the Uri class
		/// might be doing. Instead we use internal property to set from EPM.</remarks>
		// Token: 0x040007C7 RID: 1991
		private string uriFromEpm;
	}
}
