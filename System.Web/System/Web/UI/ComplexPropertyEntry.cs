using System;

namespace System.Web.UI
{
	/// <summary>Serves as the property entry for read/write and read-only properties such as templates.</summary>
	// Token: 0x02000259 RID: 601
	public class ComplexPropertyEntry : BuilderPropertyEntry
	{
		// Token: 0x06001BA6 RID: 7078 RVA: 0x0005720A File Offset: 0x0005540A
		internal ComplexPropertyEntry()
		{
		}

		// Token: 0x06001BA7 RID: 7079 RVA: 0x00057212 File Offset: 0x00055412
		internal ComplexPropertyEntry(bool isCollectionItem)
		{
			this._isCollectionItem = isCollectionItem;
		}

		/// <summary>Gets a value indicating whether the property is a collection object.</summary>
		/// <returns>
		///     <see langword="true" /> if the property entry represents an item that contains a collection of values; otherwise, <see langword="false" />.</returns>
		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x06001BA8 RID: 7080 RVA: 0x00057221 File Offset: 0x00055421
		public bool IsCollectionItem
		{
			get
			{
				return this._isCollectionItem;
			}
		}

		/// <summary>Gets or sets a value indicating whether the item represented in the property entry contains a method for setting its value.</summary>
		/// <returns>
		///     <see langword="true" /> if the item represented by the property entry does not contain a set method; otherwise, <see langword="false" />.</returns>
		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x06001BA9 RID: 7081 RVA: 0x00057229 File Offset: 0x00055429
		// (set) Token: 0x06001BAA RID: 7082 RVA: 0x00057231 File Offset: 0x00055431
		public bool ReadOnly
		{
			get
			{
				return this._readOnly;
			}
			set
			{
				this._readOnly = value;
			}
		}

		// Token: 0x040018CB RID: 6347
		private bool _readOnly;

		// Token: 0x040018CC RID: 6348
		private bool _isCollectionItem;
	}
}
