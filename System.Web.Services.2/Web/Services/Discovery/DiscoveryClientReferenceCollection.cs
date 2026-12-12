using System;
using System.Collections;

namespace System.Web.Services.Discovery
{
	/// <summary>Represents a collection of <see cref="T:System.Web.Services.Discovery.DiscoveryReference" /> objects. This class cannot be inherited.</summary>
	// Token: 0x020000AB RID: 171
	public sealed class DiscoveryClientReferenceCollection : DictionaryBase
	{
		/// <summary>Gets or sets a <see cref="T:System.Web.Services.Discovery.DiscoveryReference" /> object from the <see cref="T:System.Web.Services.Discovery.DiscoveryClientReferenceCollection" /> with the specified URL.</summary>
		/// <param name="url">The URL for the <see cref="T:System.Web.Services.Discovery.DiscoveryReference" /> to get or set from the <see cref="T:System.Web.Services.Discovery.DiscoveryClientReferenceCollection" />. </param>
		/// <returns>An <see langword="DiscoveryReference" /> representing a reference to a discovery document.</returns>
		// Token: 0x170001A2 RID: 418
		public DiscoveryReference this[string url]
		{
			get
			{
				return (DiscoveryReference)base.Dictionary[url];
			}
			set
			{
				base.Dictionary[url] = value;
			}
		}

		/// <summary>Gets an <see cref="T:System.Collections.ICollection" /> object with all the keys in the <see cref="T:System.Web.Services.Discovery.DiscoveryClientReferenceCollection" />.</summary>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> containing the keys of the <see cref="T:System.Web.Services.Discovery.DiscoveryClientReferenceCollection" />.</returns>
		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000618 RID: 1560 RVA: 0x0003261F File Offset: 0x0003081F
		public ICollection Keys
		{
			get
			{
				return base.Dictionary.Keys;
			}
		}

		/// <summary>Gets an <see cref="T:System.Collections.ICollection" /> object with all the values in the <see cref="T:System.Web.Services.Discovery.DiscoveryClientReferenceCollection" />.</summary>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> containing the values in the <see cref="T:System.Web.Services.Discovery.DiscoveryClientReferenceCollection" />.</returns>
		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000619 RID: 1561 RVA: 0x0003262C File Offset: 0x0003082C
		public ICollection Values
		{
			get
			{
				return base.Dictionary.Values;
			}
		}

		/// <summary>Adds a <see cref="T:System.Web.Services.Discovery.DiscoveryReference" /> to the <see cref="T:System.Web.Services.Discovery.DiscoveryClientReferenceCollection" />.</summary>
		/// <param name="value">The <see cref="T:System.Web.Services.Discovery.DiscoveryReference" /> to add to the <see cref="T:System.Web.Services.Discovery.DiscoveryClientReferenceCollection" />. </param>
		// Token: 0x0600061A RID: 1562 RVA: 0x000335B3 File Offset: 0x000317B3
		public void Add(DiscoveryReference value)
		{
			this.Add(value.Url, value);
		}

		/// <summary>Adds a <see cref="T:System.Web.Services.Discovery.DiscoveryReference" /> with the specified URL and value to the <see cref="T:System.Web.Services.Discovery.DiscoveryClientReferenceCollection" />.</summary>
		/// <param name="url">The URL for the reference to add to the <see cref="T:System.Web.Services.Discovery.DiscoveryClientReferenceCollection" />. </param>
		/// <param name="value">The <see cref="T:System.Web.Services.Discovery.DiscoveryReference" /> to add to the <see cref="T:System.Web.Services.Discovery.DiscoveryClientReferenceCollection" />. </param>
		// Token: 0x0600061B RID: 1563 RVA: 0x00032639 File Offset: 0x00030839
		public void Add(string url, DiscoveryReference value)
		{
			base.Dictionary.Add(url, value);
		}

		/// <summary>Determines if the <see cref="T:System.Web.Services.Discovery.DiscoveryClientReferenceCollection" /> contains a <see cref="T:System.Web.Services.Discovery.DiscoveryReference" /> with the specified URL.</summary>
		/// <param name="url">The URL for the <see cref="T:System.Web.Services.Discovery.DiscoveryReference" /> to locate within the <see cref="T:System.Web.Services.Discovery.DiscoveryClientReferenceCollection" />. </param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.Services.Discovery.DiscoveryClientReferenceCollection" /> contains a <see cref="T:System.Web.Services.Discovery.DiscoveryReference" /> with the specified URL; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600061C RID: 1564 RVA: 0x00032648 File Offset: 0x00030848
		public bool Contains(string url)
		{
			return base.Dictionary.Contains(url);
		}

		/// <summary>Removes a <see cref="T:System.Web.Services.Discovery.DiscoveryReference" /> with the specified URL from the <see cref="T:System.Web.Services.Discovery.DiscoveryClientReferenceCollection" />.</summary>
		/// <param name="url">A string that represents the URL for the object to remove from the <see cref="T:System.Web.Services.Discovery.DiscoveryClientReferenceCollection" />. </param>
		// Token: 0x0600061D RID: 1565 RVA: 0x00032656 File Offset: 0x00030856
		public void Remove(string url)
		{
			base.Dictionary.Remove(url);
		}
	}
}
