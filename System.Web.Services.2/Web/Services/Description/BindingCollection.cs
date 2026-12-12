using System;

namespace System.Web.Services.Description
{
	/// <summary>Represents a collection of instances of the <see cref="T:System.Web.Services.Description.Binding" /> class supported by the XML Web service. This class cannot be inherited.</summary>
	// Token: 0x0200006E RID: 110
	public sealed class BindingCollection : ServiceDescriptionBaseCollection
	{
		// Token: 0x0600033E RID: 830 RVA: 0x0000B151 File Offset: 0x00009351
		internal BindingCollection(ServiceDescription serviceDescription)
			: base(serviceDescription)
		{
		}

		/// <summary>Gets or sets the value of a <see cref="T:System.Web.Services.Description.Binding" /> at the specified zero-based index.</summary>
		/// <param name="index">The zero-based index of the <see cref="T:System.Web.Services.Description.Binding" /> whose value is modified or returned. </param>
		/// <returns>A <see langword="Binding" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <paramref name="index" /> parameter is less than zero.- or - The <paramref name="index" /> parameter is greater than <see cref="P:System.Collections.CollectionBase.Count" />. </exception>
		// Token: 0x17000115 RID: 277
		public Binding this[int index]
		{
			get
			{
				return (Binding)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		/// <summary>Adds the specified <see cref="T:System.Web.Services.Description.Binding" /> to the end of the <see cref="T:System.Web.Services.Description.BindingCollection" />.</summary>
		/// <param name="binding">The <see cref="T:System.Web.Services.Description.Binding" /> to add to the collection. </param>
		/// <returns>The zero-based index where the <paramref name="binding" /> parameter has been added.</returns>
		// Token: 0x06000341 RID: 833 RVA: 0x00006F45 File Offset: 0x00005145
		public int Add(Binding binding)
		{
			return base.List.Add(binding);
		}

		/// <summary>Adds the specified <see cref="T:System.Web.Services.Description.Binding" /> to the <see cref="T:System.Web.Services.Description.BindingCollection" /> at the specified zero-based index.</summary>
		/// <param name="index">The zero-based index at which to insert the <paramref name="binding" /> parameter. </param>
		/// <param name="binding">The <see cref="T:System.Web.Services.Description.Binding" /> to be added to the collection. </param>
		// Token: 0x06000342 RID: 834 RVA: 0x00006F53 File Offset: 0x00005153
		public void Insert(int index, Binding binding)
		{
			base.List.Insert(index, binding);
		}

		/// <summary>Searches for the specified <see cref="T:System.Web.Services.Description.Binding" /> and returns the zero-based index of the first occurrence within the collection.</summary>
		/// <param name="binding">The <see cref="T:System.Web.Services.Description.Binding" /> for which to search in the collection. </param>
		/// <returns>A 32-bit signed integer.</returns>
		// Token: 0x06000343 RID: 835 RVA: 0x00006F62 File Offset: 0x00005162
		public int IndexOf(Binding binding)
		{
			return base.List.IndexOf(binding);
		}

		/// <summary>Returns a value indicating whether the specified <see cref="T:System.Web.Services.Description.Binding" /> is a member of the <see cref="T:System.Web.Services.Description.BindingCollection" />.</summary>
		/// <param name="binding">A <see cref="T:System.Web.Services.Description.Binding" /> for which to check collection membership. </param>
		/// <returns>
		///     <see langword="true" /> if the <paramref name="binding" /> parameter is a member of the <see cref="T:System.Web.Services.Description.BindingCollection" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000344 RID: 836 RVA: 0x00006F70 File Offset: 0x00005170
		public bool Contains(Binding binding)
		{
			return base.List.Contains(binding);
		}

		/// <summary>Removes the first occurrence of the specified <see cref="T:System.Web.Services.Description.Binding" /> from the <see cref="T:System.Web.Services.Description.BindingCollection" />.</summary>
		/// <param name="binding">The <see cref="T:System.Web.Services.Description.Binding" /> to remove from the collection. </param>
		// Token: 0x06000345 RID: 837 RVA: 0x00006F7E File Offset: 0x0000517E
		public void Remove(Binding binding)
		{
			base.List.Remove(binding);
		}

		/// <summary>Copies the entire <see cref="T:System.Web.Services.Description.BindingCollection" /> to a compatible one-dimensional array of type <see cref="T:System.Web.Services.Description.Binding" />, starting at the specified zero-based index of the target array.</summary>
		/// <param name="array">An array of type <see cref="T:System.Web.Services.Description.Binding" /> serving as the destination for the copy action. </param>
		/// <param name="index">The zero-based index at which to start placing the copied collection. </param>
		// Token: 0x06000346 RID: 838 RVA: 0x00006F8C File Offset: 0x0000518C
		public void CopyTo(Binding[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		/// <summary>Gets a <see cref="T:System.Web.Services.Description.Binding" /> specified by its name.</summary>
		/// <param name="name">The name of the <see cref="T:System.Web.Services.Description.Binding" /> returned. </param>
		/// <returns>A <see langword="Binding" />.</returns>
		// Token: 0x17000116 RID: 278
		public Binding this[string name]
		{
			get
			{
				return (Binding)this.Table[name];
			}
		}

		// Token: 0x06000348 RID: 840 RVA: 0x0000B71F File Offset: 0x0000991F
		protected override string GetKey(object value)
		{
			return ((Binding)value).Name;
		}

		// Token: 0x06000349 RID: 841 RVA: 0x0000B72C File Offset: 0x0000992C
		protected override void SetParent(object value, object parent)
		{
			((Binding)value).SetParent((ServiceDescription)parent);
		}
	}
}
