using System;

namespace System.Web.Services.Description
{
	/// <summary>Provides a collection of instances of the <see cref="T:System.Web.Services.Description.Import" /> class representing documents to be imported into the XML Web service. This class cannot be inherited.</summary>
	// Token: 0x0200006A RID: 106
	public sealed class ImportCollection : ServiceDescriptionBaseCollection
	{
		// Token: 0x06000310 RID: 784 RVA: 0x0000B151 File Offset: 0x00009351
		internal ImportCollection(ServiceDescription serviceDescription)
			: base(serviceDescription)
		{
		}

		/// <summary>Gets or sets the value of an <see cref="T:System.Web.Services.Description.Import" /> at the specified zero-based index.</summary>
		/// <param name="index">The zero-based index of the <see cref="T:System.Web.Services.Description.Import" /> whose value is modified or returned. </param>
		/// <returns>An <see langword="Import" />.</returns>
		// Token: 0x1700010E RID: 270
		public Import this[int index]
		{
			get
			{
				return (Import)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		/// <summary>Adds the specified <see cref="T:System.Web.Services.Description.Import" /> to the end of the <see cref="T:System.Web.Services.Description.ImportCollection" />.</summary>
		/// <param name="import">The <see cref="T:System.Web.Services.Description.Import" /> to add to the collection. </param>
		/// <returns>The zero-based index where the <paramref name="import" /> parameter has been added.</returns>
		// Token: 0x06000313 RID: 787 RVA: 0x00006F45 File Offset: 0x00005145
		public int Add(Import import)
		{
			return base.List.Add(import);
		}

		/// <summary>Adds the specified <see cref="T:System.Web.Services.Description.Import" /> instance to the <see cref="T:System.Web.Services.Description.ImportCollection" /> at the specified zero-based index.</summary>
		/// <param name="index">The zero-based index at which to insert the <paramref name="import" /> parameter. </param>
		/// <param name="import">The <see cref="T:System.Web.Services.Description.Import" /> to add to the collection. </param>
		/// <exception cref="T:System.IndexOutOfRangeException">The <paramref name="index" /> parameter is less than zero.- or - The <paramref name="index" /> parameter is greater than <see cref="P:System.Collections.CollectionBase.Count" />. </exception>
		// Token: 0x06000314 RID: 788 RVA: 0x00006F53 File Offset: 0x00005153
		public void Insert(int index, Import import)
		{
			base.List.Insert(index, import);
		}

		/// <summary>Searches for the specified <see cref="T:System.Web.Services.Description.Import" /> and returns the zero-based index of the first occurrence within the collection.</summary>
		/// <param name="import">The <see cref="T:System.Web.Services.Description.Import" /> for which to search in the collection. </param>
		/// <returns>A 32-bit signed integer.</returns>
		// Token: 0x06000315 RID: 789 RVA: 0x00006F62 File Offset: 0x00005162
		public int IndexOf(Import import)
		{
			return base.List.IndexOf(import);
		}

		/// <summary>Returns a value indicating whether the specified <see cref="T:System.Web.Services.Description.Import" /> is a member of the <see cref="T:System.Web.Services.Description.ImportCollection" />.</summary>
		/// <param name="import">The <see cref="T:System.Web.Services.Description.Import" /> for which to check collection membership. </param>
		/// <returns>
		///     <see langword="true" /> if the <paramref name="import" /> parameter is a member of the <see cref="T:System.Web.Services.Description.ImportCollection" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000316 RID: 790 RVA: 0x00006F70 File Offset: 0x00005170
		public bool Contains(Import import)
		{
			return base.List.Contains(import);
		}

		/// <summary>Removes the first occurrence of the specified <see cref="T:System.Web.Services.Description.Import" /> from the <see cref="T:System.Web.Services.Description.ImportCollection" />.</summary>
		/// <param name="import">The <see cref="T:System.Web.Services.Description.Import" /> to remove from the collection. </param>
		// Token: 0x06000317 RID: 791 RVA: 0x00006F7E File Offset: 0x0000517E
		public void Remove(Import import)
		{
			base.List.Remove(import);
		}

		/// <summary>Copies the entire <see cref="T:System.Web.Services.Description.ImportCollection" /> to a compatible one-dimensional array of type <see cref="T:System.Web.Services.Description.Import" />, starting at the specified zero-based index of the target array.</summary>
		/// <param name="array">An array of type <see cref="T:System.Web.Services.Description.Import" /> serving as the destination of the copy action. </param>
		/// <param name="index">The zero-based index at which to start placing the copied collection. </param>
		// Token: 0x06000318 RID: 792 RVA: 0x00006F8C File Offset: 0x0000518C
		public void CopyTo(Import[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x06000319 RID: 793 RVA: 0x0000B614 File Offset: 0x00009814
		protected override void SetParent(object value, object parent)
		{
			((Import)value).SetParent((ServiceDescription)parent);
		}
	}
}
