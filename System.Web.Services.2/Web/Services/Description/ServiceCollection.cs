using System;

namespace System.Web.Services.Description
{
	/// <summary>Represents a collection of instances of the <see cref="T:System.Web.Services.Description.Service" /> class. This class cannot be inherited.</summary>
	// Token: 0x0200006F RID: 111
	public sealed class ServiceCollection : ServiceDescriptionBaseCollection
	{
		// Token: 0x0600034A RID: 842 RVA: 0x0000B151 File Offset: 0x00009351
		internal ServiceCollection(ServiceDescription serviceDescription)
			: base(serviceDescription)
		{
		}

		/// <summary>Gets or sets the value of a <see cref="T:System.Web.Services.Description.Service" /> at the specified zero-based index.</summary>
		/// <param name="index">The zero-based index of the <see cref="T:System.Web.Services.Description.Service" /> to be modified or returned. </param>
		/// <returns>A <see langword="Service" />.</returns>
		// Token: 0x17000117 RID: 279
		public Service this[int index]
		{
			get
			{
				return (Service)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		/// <summary>Adds the specified <see cref="T:System.Web.Services.Description.Service" /> to the end of the <see cref="T:System.Web.Services.Description.ServiceCollection" />.</summary>
		/// <param name="service">The <see cref="T:System.Web.Services.Description.Service" /> instance to add to the collection. </param>
		/// <returns>The zero-based index where the <paramref name="service" /> parameter has been added.</returns>
		// Token: 0x0600034D RID: 845 RVA: 0x00006F45 File Offset: 0x00005145
		public int Add(Service service)
		{
			return base.List.Add(service);
		}

		/// <summary>Adds the specified <see cref="T:System.Web.Services.Description.Service" /> instance to the <see cref="T:System.Web.Services.Description.ServiceCollection" /> at the specified zero-based index.</summary>
		/// <param name="index">The zero-based index at which to insert the <paramref name="service" /> parameter. </param>
		/// <param name="service">The <see cref="T:System.Web.Services.Description.Service" /> to add to the collection. </param>
		/// <exception cref="T:System.IndexOutOfRangeException">The <paramref name="index" /> parameter is less than zero.- or - The <paramref name="index" /> parameter is greater than <see cref="P:System.Collections.CollectionBase.Count" />. </exception>
		// Token: 0x0600034E RID: 846 RVA: 0x00006F53 File Offset: 0x00005153
		public void Insert(int index, Service service)
		{
			base.List.Insert(index, service);
		}

		/// <summary>Searches for the specified <see cref="T:System.Web.Services.Description.Service" /> and returns the zero-based index of the first occurrence within the <see langword="ServiceCollection" />.</summary>
		/// <param name="service">The <see cref="T:System.Web.Services.Description.Service" /> for which to search in the collection. </param>
		/// <returns>A 32-bit signed integer.</returns>
		// Token: 0x0600034F RID: 847 RVA: 0x00006F62 File Offset: 0x00005162
		public int IndexOf(Service service)
		{
			return base.List.IndexOf(service);
		}

		/// <summary>Returns a value indicating whether the specified <see cref="T:System.Web.Services.Description.Service" /> instance is a member of the <see cref="T:System.Web.Services.Description.ServiceCollection" />.</summary>
		/// <param name="service">The <see cref="T:System.Web.Services.Description.Service" /> for which to check collection membership. </param>
		/// <returns>
		///     <see langword="true" /> if the <paramref name="service" /> parameter is a member of the <see cref="T:System.Web.Services.Description.ServiceCollection" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000350 RID: 848 RVA: 0x00006F70 File Offset: 0x00005170
		public bool Contains(Service service)
		{
			return base.List.Contains(service);
		}

		/// <summary>Removes the first occurrence of the specified <see cref="T:System.Web.Services.Description.Service" /> from the <see cref="T:System.Web.Services.Description.ServiceCollection" />.</summary>
		/// <param name="service">The <see cref="T:System.Web.Services.Description.Service" /> to remove from the collection. </param>
		// Token: 0x06000351 RID: 849 RVA: 0x00006F7E File Offset: 0x0000517E
		public void Remove(Service service)
		{
			base.List.Remove(service);
		}

		/// <summary>Copies the entire <see cref="T:System.Web.Services.Description.ServiceCollection" /> to a one-dimensional array of type <see cref="T:System.Web.Services.Description.Service" />, starting at the specified zero-based index of the target array.</summary>
		/// <param name="array">An array of type <see cref="T:System.Web.Services.Description.Service" /> serving as the destination for the copy action. </param>
		/// <param name="index">The zero-based index at which to start placing the copied collection. </param>
		// Token: 0x06000352 RID: 850 RVA: 0x00006F8C File Offset: 0x0000518C
		public void CopyTo(Service[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		/// <summary>Gets a <see cref="T:System.Web.Services.Description.Service" /> specified by its name.</summary>
		/// <param name="name">The name of the <see cref="T:System.Web.Services.Description.Service" /> returned. </param>
		/// <returns>A <see langword="Service" />.</returns>
		// Token: 0x17000118 RID: 280
		public Service this[string name]
		{
			get
			{
				return (Service)this.Table[name];
			}
		}

		// Token: 0x06000354 RID: 852 RVA: 0x0000B765 File Offset: 0x00009965
		protected override string GetKey(object value)
		{
			return ((Service)value).Name;
		}

		// Token: 0x06000355 RID: 853 RVA: 0x0000B772 File Offset: 0x00009972
		protected override void SetParent(object value, object parent)
		{
			((Service)value).SetParent((ServiceDescription)parent);
		}
	}
}
