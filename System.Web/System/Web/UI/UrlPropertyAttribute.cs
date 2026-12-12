using System;

namespace System.Web.UI
{
	/// <summary>Defines the attribute that controls use to identify string properties containing URL values. This class cannot be inherited.</summary>
	// Token: 0x0200031C RID: 796
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class UrlPropertyAttribute : Attribute
	{
		/// <summary>Initializes a new default instance of the <see cref="T:System.Web.UI.UrlPropertyAttribute" /> class.</summary>
		// Token: 0x0600250B RID: 9483 RVA: 0x0007A42E File Offset: 0x0007862E
		public UrlPropertyAttribute()
			: this("*.*")
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.UrlPropertyAttribute" /> class, setting the <see cref="P:System.Web.UI.UrlPropertyAttribute.Filter" /> property to the specified string.</summary>
		/// <param name="filter">A file filter associated with the URL-specific property.</param>
		// Token: 0x0600250C RID: 9484 RVA: 0x0007A43B File Offset: 0x0007863B
		public UrlPropertyAttribute(string filter)
		{
			if (filter == null)
			{
				this._filter = "*.*";
				return;
			}
			this._filter = filter;
		}

		/// <summary>Gets a file filter associated with the URL-specific property. </summary>
		/// <returns>A file filter associated with the URL-specific property. The default is "*.*".</returns>
		// Token: 0x17000A50 RID: 2640
		// (get) Token: 0x0600250D RID: 9485 RVA: 0x0007A459 File Offset: 0x00078659
		public string Filter
		{
			get
			{
				return this._filter;
			}
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x0600250E RID: 9486 RVA: 0x0007A461 File Offset: 0x00078661
		public override int GetHashCode()
		{
			return this.Filter.GetHashCode();
		}

		/// <summary>Returns a value that indicates whether this instance is equal to a specified object.</summary>
		/// <param name="obj">An <see cref="T:System.Object" /> to compare with this instance or a null reference (<see langword="Nothing" /> in Visual Basic).</param>
		/// <returns>
		///     <see langword="true" /> if <paramref name="obj" /> equals the type and value of this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600250F RID: 9487 RVA: 0x0007A470 File Offset: 0x00078670
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			UrlPropertyAttribute urlPropertyAttribute = obj as UrlPropertyAttribute;
			return urlPropertyAttribute != null && this.Filter.Equals(urlPropertyAttribute.Filter);
		}

		// Token: 0x04001D69 RID: 7529
		private string _filter;
	}
}
