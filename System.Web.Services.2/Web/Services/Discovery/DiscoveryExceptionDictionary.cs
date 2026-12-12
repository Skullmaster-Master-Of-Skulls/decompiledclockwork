using System;
using System.Collections;

namespace System.Web.Services.Discovery
{
	/// <summary>Collects exceptions that occurred during XML Web services discovery. This class cannot be inherited.</summary>
	// Token: 0x020000B3 RID: 179
	public sealed class DiscoveryExceptionDictionary : DictionaryBase
	{
		/// <summary>Gets or sets the <see cref="T:System.Exception" /> that occurred while discovering the specified URL from the <see cref="T:System.Web.Services.Discovery.DiscoveryExceptionDictionary" />.</summary>
		/// <param name="url">The URL of the discovery document that caused an exception to be thrown during XML Web services discovery. </param>
		/// <returns>An <see cref="T:System.Exception" /> that was thrown discovering <paramref name="url" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="url" /> is <see langword="null" />. </exception>
		// Token: 0x170001AC RID: 428
		public Exception this[string url]
		{
			get
			{
				return (Exception)base.Dictionary[url];
			}
			set
			{
				base.Dictionary[url] = value;
			}
		}

		/// <summary>Gets a <see cref="T:System.Collections.ICollection" /> object with all the keys in the <see cref="T:System.Web.Services.Discovery.DiscoveryExceptionDictionary" />.</summary>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> containing the keys of the <see cref="T:System.Web.Services.Discovery.DiscoveryExceptionDictionary" />.</returns>
		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000655 RID: 1621 RVA: 0x0003261F File Offset: 0x0003081F
		public ICollection Keys
		{
			get
			{
				return base.Dictionary.Keys;
			}
		}

		/// <summary>Gets a <see cref="T:System.Collections.ICollection" /> object containing all the values in the <see cref="T:System.Web.Services.Discovery.DiscoveryExceptionDictionary" />.</summary>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> containing the values in the <see cref="T:System.Web.Services.Discovery.DiscoveryExceptionDictionary" />.</returns>
		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000656 RID: 1622 RVA: 0x0003262C File Offset: 0x0003082C
		public ICollection Values
		{
			get
			{
				return base.Dictionary.Values;
			}
		}

		/// <summary>Adds an <see cref="T:System.Exception" /> with a key of <paramref name="url" /> to the <see cref="T:System.Web.Services.Discovery.DiscoveryExceptionDictionary" />.</summary>
		/// <param name="url">The URL that caused an exception during XML Web services discovery. </param>
		/// <param name="value">The <see cref="T:System.Exception" /> that occurred during XML Web services discovery. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="url" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.ArgumentException">An entry with a key of <paramref name="url" /> already exists in the <see cref="T:System.Web.Services.Discovery.DiscoveryExceptionDictionary" />. </exception>
		// Token: 0x06000657 RID: 1623 RVA: 0x00032639 File Offset: 0x00030839
		public void Add(string url, Exception value)
		{
			base.Dictionary.Add(url, value);
		}

		/// <summary>Determines whether the <see cref="T:System.Web.Services.Discovery.DiscoveryExceptionDictionary" /> contains an <see cref="T:System.Exception" /> with the specified URL.</summary>
		/// <param name="url">The URL of the <see cref="T:System.Exception" /> to locate within the <see cref="T:System.Web.Services.Discovery.DiscoveryExceptionDictionary" />. </param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.Services.Discovery.DiscoveryExceptionDictionary" /> contains an <see cref="T:System.Exception" /> with the specified URL; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="url" /> is <see langword="null" />. </exception>
		// Token: 0x06000658 RID: 1624 RVA: 0x00032648 File Offset: 0x00030848
		public bool Contains(string url)
		{
			return base.Dictionary.Contains(url);
		}

		/// <summary>Removes an <see cref="T:System.Exception" /> with the specified URL from the <see cref="T:System.Web.Services.Discovery.DiscoveryExceptionDictionary" />.</summary>
		/// <param name="url">The URL of the <see cref="T:System.Exception" /> to remove from the <see cref="T:System.Web.Services.Discovery.DiscoveryExceptionDictionary" />. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="url" /> is <see langword="null" />. </exception>
		// Token: 0x06000659 RID: 1625 RVA: 0x00032656 File Offset: 0x00030856
		public void Remove(string url)
		{
			base.Dictionary.Remove(url);
		}
	}
}
