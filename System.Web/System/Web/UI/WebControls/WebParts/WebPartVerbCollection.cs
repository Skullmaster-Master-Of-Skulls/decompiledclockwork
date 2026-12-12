using System;
using System.Collections;
using System.Collections.Specialized;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Represents a collection of custom Web Parts verbs. This class cannot be inherited. </summary>
	// Token: 0x020005B3 RID: 1459
	public sealed class WebPartVerbCollection : ReadOnlyCollectionBase
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerbCollection" /> class.</summary>
		// Token: 0x060049D8 RID: 18904 RVA: 0x000F4F89 File Offset: 0x000F3189
		public WebPartVerbCollection()
		{
			this.Initialize(null, null);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerbCollection" /> class using the specified collection.</summary>
		/// <param name="verbs">An object derived from <see cref="T:System.Collections.ICollection" /> that contains a set of Web Parts verbs.</param>
		// Token: 0x060049D9 RID: 18905 RVA: 0x000F4F99 File Offset: 0x000F3199
		public WebPartVerbCollection(ICollection verbs)
		{
			this.Initialize(null, verbs);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerbCollection" /> class using the specified collections.</summary>
		/// <param name="existingVerbs">An existing <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerbCollection" />.</param>
		/// <param name="verbs">An object derived from <see cref="T:System.Collections.ICollection" /> that contains a set of Web Parts verbs.</param>
		// Token: 0x060049DA RID: 18906 RVA: 0x000F4FA9 File Offset: 0x000F31A9
		public WebPartVerbCollection(WebPartVerbCollection existingVerbs, ICollection verbs)
		{
			this.Initialize(existingVerbs, verbs);
		}

		/// <summary>Gets a Web Parts verb from the collection at the specified index.</summary>
		/// <param name="index">The index value of the Web Parts verb to be retrieved.</param>
		/// <returns>A Web Parts verb from the collection.</returns>
		// Token: 0x170015AE RID: 5550
		public WebPartVerb this[int index]
		{
			get
			{
				return (WebPartVerb)base.InnerList[index];
			}
		}

		// Token: 0x170015AF RID: 5551
		internal WebPartVerb this[string id]
		{
			get
			{
				return (WebPartVerb)this._ids[id];
			}
		}

		// Token: 0x060049DD RID: 18909 RVA: 0x000DCC04 File Offset: 0x000DAE04
		internal int Add(WebPartVerb value)
		{
			return base.InnerList.Add(value);
		}

		/// <summary>Searches the Web Parts verb collection for the specified <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> object.</summary>
		/// <param name="value">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> to be found.</param>
		/// <returns>
		///     <see langword="true" /> if the collection contains the Web Parts verb; otherwise, <see langword="false" />.</returns>
		// Token: 0x060049DE RID: 18910 RVA: 0x00043A98 File Offset: 0x00041C98
		public bool Contains(WebPartVerb value)
		{
			return base.InnerList.Contains(value);
		}

		/// <summary>Copies elements of the collection to the specified array, starting at the specified index.</summary>
		/// <param name="array">The array that elements are to be copied to.</param>
		/// <param name="index">The index where copying should begin.</param>
		// Token: 0x060049DF RID: 18911 RVA: 0x000DCC12 File Offset: 0x000DAE12
		public void CopyTo(WebPartVerb[] array, int index)
		{
			base.InnerList.CopyTo(array, index);
		}

		/// <summary>Searches for the specified Web Parts verb and returns the zero-based index of the first occurrence within the entire collection.</summary>
		/// <param name="value">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> to be located.</param>
		/// <returns>The index of the Web Parts verb.</returns>
		// Token: 0x060049E0 RID: 18912 RVA: 0x00043A8A File Offset: 0x00041C8A
		public int IndexOf(WebPartVerb value)
		{
			return base.InnerList.IndexOf(value);
		}

		// Token: 0x060049E1 RID: 18913 RVA: 0x000F4FE0 File Offset: 0x000F31E0
		private void Initialize(WebPartVerbCollection existingVerbs, ICollection verbs)
		{
			int num = ((existingVerbs != null) ? existingVerbs.Count : 0) + ((verbs != null) ? verbs.Count : 0);
			this._ids = new HybridDictionary(num, true);
			if (existingVerbs != null)
			{
				foreach (object obj in existingVerbs)
				{
					WebPartVerb webPartVerb = (WebPartVerb)obj;
					if (this._ids.Contains(webPartVerb.ID))
					{
						throw new ArgumentException(SR.GetString("WebPart_Collection_DuplicateID", new object[] { "WebPartVerb", webPartVerb.ID }), "existingVerbs");
					}
					this._ids.Add(webPartVerb.ID, webPartVerb);
					base.InnerList.Add(webPartVerb);
				}
			}
			if (verbs != null)
			{
				foreach (object obj2 in verbs)
				{
					if (obj2 == null)
					{
						throw new ArgumentException(SR.GetString("Collection_CantAddNull"), "verbs");
					}
					WebPartVerb webPartVerb2 = obj2 as WebPartVerb;
					if (webPartVerb2 == null)
					{
						throw new ArgumentException(SR.GetString("Collection_InvalidType", new object[] { "WebPartVerb" }), "verbs");
					}
					if (this._ids.Contains(webPartVerb2.ID))
					{
						throw new ArgumentException(SR.GetString("WebPart_Collection_DuplicateID", new object[] { "WebPartVerb", webPartVerb2.ID }), "verbs");
					}
					this._ids.Add(webPartVerb2.ID, webPartVerb2);
					base.InnerList.Add(webPartVerb2);
				}
			}
		}

		// Token: 0x040027BA RID: 10170
		private HybridDictionary _ids;

		/// <summary>Specifies an empty collection that you can use instead of creating a new one. This static field is read-only.</summary>
		// Token: 0x040027BB RID: 10171
		public static readonly WebPartVerbCollection Empty = new WebPartVerbCollection();
	}
}
