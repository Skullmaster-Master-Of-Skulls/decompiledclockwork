using System;

namespace System.Web.Services.Description
{
	/// <summary>Represents a collection of instances of the <see cref="T:System.Web.Services.Description.OperationFault" /> class. This class cannot be inherited.</summary>
	// Token: 0x02000074 RID: 116
	public sealed class OperationFaultCollection : ServiceDescriptionBaseCollection
	{
		// Token: 0x06000382 RID: 898 RVA: 0x0000B151 File Offset: 0x00009351
		internal OperationFaultCollection(Operation operation)
			: base(operation)
		{
		}

		/// <summary>Gets or sets the value of an <see cref="T:System.Web.Services.Description.OperationFault" /> at the specified zero-based index.</summary>
		/// <param name="index">The zero-based index of the <see cref="T:System.Web.Services.Description.OperationFault" /> whose value is modified or returned. </param>
		/// <returns>An <see langword="OperationFault" />.</returns>
		// Token: 0x1700011F RID: 287
		public OperationFault this[int index]
		{
			get
			{
				return (OperationFault)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		/// <summary>Adds the specified <see cref="T:System.Web.Services.Description.OperationFault" /> to the end of the <see cref="T:System.Web.Services.Description.OperationFaultCollection" />.</summary>
		/// <param name="operationFaultMessage">The <see cref="T:System.Web.Services.Description.OperationFault" /> to add to the collection. </param>
		/// <returns>The zero-based index where the <paramref name="operationFaultMessage" /> parameter has been added.</returns>
		// Token: 0x06000385 RID: 901 RVA: 0x00006F45 File Offset: 0x00005145
		public int Add(OperationFault operationFaultMessage)
		{
			return base.List.Add(operationFaultMessage);
		}

		/// <summary>Adds the specified <see cref="T:System.Web.Services.Description.OperationFault" /> to the <see cref="T:System.Web.Services.Description.OperationFaultCollection" /> at the specified zero-based index.</summary>
		/// <param name="index">The zero-based index at which to insert the <paramref name="operationFaultMessage" /> parameter. </param>
		/// <param name="operationFaultMessage">The <see cref="T:System.Web.Services.Description.OperationFault" /> to add to the collection. </param>
		// Token: 0x06000386 RID: 902 RVA: 0x00006F53 File Offset: 0x00005153
		public void Insert(int index, OperationFault operationFaultMessage)
		{
			base.List.Insert(index, operationFaultMessage);
		}

		/// <summary>Searches for the specified <see cref="T:System.Web.Services.Description.OperationFault" /> and returns the zero-based index of the first occurrence within the collection.</summary>
		/// <param name="operationFaultMessage">The <see cref="T:System.Web.Services.Description.OperationFault" /> for which to search in the collection. </param>
		/// <returns>A 32-bit signed integer.</returns>
		// Token: 0x06000387 RID: 903 RVA: 0x00006F62 File Offset: 0x00005162
		public int IndexOf(OperationFault operationFaultMessage)
		{
			return base.List.IndexOf(operationFaultMessage);
		}

		/// <summary>Returns a value indicating whether the specified <see cref="T:System.Web.Services.Description.OperationFault" /> is a member of the <see cref="T:System.Web.Services.Description.OperationFaultCollection" />.</summary>
		/// <param name="operationFaultMessage">The <see cref="T:System.Web.Services.Description.OperationFault" /> for which to check collection membership. </param>
		/// <returns>
		///     <see langword="true" /> if the <paramref name="operationFaultMessage" /> parameter is a member of the <see cref="T:System.Web.Services.Description.OperationFaultCollection" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000388 RID: 904 RVA: 0x00006F70 File Offset: 0x00005170
		public bool Contains(OperationFault operationFaultMessage)
		{
			return base.List.Contains(operationFaultMessage);
		}

		/// <summary>Removes the first occurrence of the specified <see cref="T:System.Web.Services.Description.OperationFault" /> from the <see cref="T:System.Web.Services.Description.OperationFaultCollection" />.</summary>
		/// <param name="operationFaultMessage">The <see cref="T:System.Web.Services.Description.OperationFault" /> to remove from the collection. </param>
		// Token: 0x06000389 RID: 905 RVA: 0x00006F7E File Offset: 0x0000517E
		public void Remove(OperationFault operationFaultMessage)
		{
			base.List.Remove(operationFaultMessage);
		}

		/// <summary>Copies the entire <see cref="T:System.Web.Services.Description.OperationFaultCollection" /> to a compatible one-dimensional array of type <see cref="T:System.Web.Services.Description.OperationFault" />, starting at the specified zero-based index of the target array.</summary>
		/// <param name="array">An array of type <see cref="T:System.Web.Services.Description.OperationFault" /> serving as the destination of the copy action. </param>
		/// <param name="index">The zero-based index at which to start placing the copied collection. </param>
		// Token: 0x0600038A RID: 906 RVA: 0x00006F8C File Offset: 0x0000518C
		public void CopyTo(OperationFault[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		/// <summary>Gets an <see cref="T:System.Web.Services.Description.OperationFault" /> by its name.</summary>
		/// <param name="name">The name of the <see cref="T:System.Web.Services.Description.OperationFault" /> returned. </param>
		/// <returns>An <see langword="OperationFault" />.</returns>
		// Token: 0x17000120 RID: 288
		public OperationFault this[string name]
		{
			get
			{
				return (OperationFault)this.Table[name];
			}
		}

		// Token: 0x0600038C RID: 908 RVA: 0x0000B883 File Offset: 0x00009A83
		protected override string GetKey(object value)
		{
			return ((OperationFault)value).Name;
		}

		// Token: 0x0600038D RID: 909 RVA: 0x0000B890 File Offset: 0x00009A90
		protected override void SetParent(object value, object parent)
		{
			((OperationFault)value).SetParent((Operation)parent);
		}
	}
}
