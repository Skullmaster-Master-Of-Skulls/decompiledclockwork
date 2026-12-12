using System;

namespace System.Web.Services.Description
{
	/// <summary>Represents a collection of <see cref="T:System.Web.Services.Description.OperationInput" /> and <see cref="T:System.Web.Services.Description.OperationOutput" /> messages related to an XML Web service. This class cannot be inherited.</summary>
	// Token: 0x02000069 RID: 105
	public sealed class OperationMessageCollection : ServiceDescriptionBaseCollection
	{
		// Token: 0x06000300 RID: 768 RVA: 0x0000B151 File Offset: 0x00009351
		internal OperationMessageCollection(Operation operation)
			: base(operation)
		{
		}

		/// <summary>Gets or sets the value of an <see cref="T:System.Web.Services.Description.OperationMessage" /> at the specified zero-based index.</summary>
		/// <param name="index">The zero-based index of the <see cref="T:System.Web.Services.Description.OperationMessage" /> whose value is modified or returned.</param>
		/// <returns>An <see langword="OperationMessage" /> at the specified zero-based index.</returns>
		// Token: 0x1700010A RID: 266
		public OperationMessage this[int index]
		{
			get
			{
				return (OperationMessage)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		/// <summary>Adds the specified <see cref="T:System.Web.Services.Description.OperationMessage" /> to the end of the <see cref="T:System.Web.Services.Description.OperationMessageCollection" />.</summary>
		/// <param name="operationMessage">The <see cref="T:System.Web.Services.Description.OperationMessage" /> to add to the collection.</param>
		/// <returns>The zero-based index where the <paramref name="operationMessage" /> parameter has been added.</returns>
		// Token: 0x06000303 RID: 771 RVA: 0x00006F45 File Offset: 0x00005145
		public int Add(OperationMessage operationMessage)
		{
			return base.List.Add(operationMessage);
		}

		/// <summary>Adds the specified <see cref="T:System.Web.Services.Description.OperationMessage" /> to the <see cref="T:System.Web.Services.Description.OperationMessageCollection" /> at the specified zero-based index.</summary>
		/// <param name="index">The zero-based index at which to insert the <paramref name="operationMessage" /> parameter.</param>
		/// <param name="operationMessage">The <see cref="T:System.Web.Services.Description.OperationMessage" /> to add to the collection.</param>
		// Token: 0x06000304 RID: 772 RVA: 0x00006F53 File Offset: 0x00005153
		public void Insert(int index, OperationMessage operationMessage)
		{
			base.List.Insert(index, operationMessage);
		}

		/// <summary>Searches for the specified <see cref="T:System.Web.Services.Description.OperationMessage" /> and returns the zero-based index of the first occurrence within the collection.</summary>
		/// <param name="operationMessage">The <see cref="T:System.Web.Services.Description.OperationMessage" /> for which to search in the collection.</param>
		/// <returns>The zero-based index of the specified operation message, or -1 if the element was not found in the collection.</returns>
		// Token: 0x06000305 RID: 773 RVA: 0x00006F62 File Offset: 0x00005162
		public int IndexOf(OperationMessage operationMessage)
		{
			return base.List.IndexOf(operationMessage);
		}

		/// <summary>Determines whether the specified <see cref="T:System.Web.Services.Description.OperationMessage" /> is a member of the <see cref="T:System.Web.Services.Description.OperationMessageCollection" />.</summary>
		/// <param name="operationMessage">The <see cref="T:System.Web.Services.Description.OperationMessage" /> for which to check collection membership.</param>
		/// <returns>
		///     <see langword="true" /> if the <paramref name="operationMessage" /> parameter is a member of the <see cref="T:System.Web.Services.Description.OperationMessageCollection" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000306 RID: 774 RVA: 0x00006F70 File Offset: 0x00005170
		public bool Contains(OperationMessage operationMessage)
		{
			return base.List.Contains(operationMessage);
		}

		/// <summary>Removes the first occurrence of the specified <see cref="T:System.Web.Services.Description.OperationMessage" /> from the <see cref="T:System.Web.Services.Description.OperationMessageCollection" />.</summary>
		/// <param name="operationMessage">The <see cref="T:System.Web.Services.Description.OperationMessage" /> to remove from the collection.</param>
		// Token: 0x06000307 RID: 775 RVA: 0x00006F7E File Offset: 0x0000517E
		public void Remove(OperationMessage operationMessage)
		{
			base.List.Remove(operationMessage);
		}

		/// <summary>Copies the entire <see cref="T:System.Web.Services.Description.OperationMessageCollection" /> to a compatible one-dimensional array of type <see cref="T:System.Web.Services.Description.OperationMessage" />, starting at the specified zero-based index of the target array.</summary>
		/// <param name="array">An array of type <see cref="T:System.Web.Services.Description.OperationMessage" /> serving as the destination for the copy action.</param>
		/// <param name="index">The zero-based index at which to start placing the copied collection.</param>
		// Token: 0x06000308 RID: 776 RVA: 0x00006F8C File Offset: 0x0000518C
		public void CopyTo(OperationMessage[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		/// <summary>Gets the first occurrence of an <see cref="T:System.Web.Services.Description.OperationInput" /> within the collection.</summary>
		/// <returns>An <see cref="T:System.Web.Services.Description.OperationInput" /> within the collection.</returns>
		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000309 RID: 777 RVA: 0x0000B46C File Offset: 0x0000966C
		public OperationInput Input
		{
			get
			{
				for (int i = 0; i < base.List.Count; i++)
				{
					OperationInput operationInput = base.List[i] as OperationInput;
					if (operationInput != null)
					{
						return operationInput;
					}
				}
				return null;
			}
		}

		/// <summary>Gets the first occurrence of an <see cref="T:System.Web.Services.Description.OperationOutput" /> within the collection.</summary>
		/// <returns>An <see cref="T:System.Web.Services.Description.OperationOutput" /> within the collection.</returns>
		// Token: 0x1700010C RID: 268
		// (get) Token: 0x0600030A RID: 778 RVA: 0x0000B4A8 File Offset: 0x000096A8
		public OperationOutput Output
		{
			get
			{
				for (int i = 0; i < base.List.Count; i++)
				{
					OperationOutput operationOutput = base.List[i] as OperationOutput;
					if (operationOutput != null)
					{
						return operationOutput;
					}
				}
				return null;
			}
		}

		/// <summary>Gets the type of transmission supported by the <see cref="T:System.Web.Services.Description.OperationMessageCollection" />.</summary>
		/// <returns>One of the <see cref="T:System.Web.Services.Description.OperationFlow" /> values. The default is <see langword="SolicitResponse" />.</returns>
		// Token: 0x1700010D RID: 269
		// (get) Token: 0x0600030B RID: 779 RVA: 0x0000B4E4 File Offset: 0x000096E4
		public OperationFlow Flow
		{
			get
			{
				if (base.List.Count == 0)
				{
					return OperationFlow.None;
				}
				if (base.List.Count == 1)
				{
					if (base.List[0] is OperationInput)
					{
						return OperationFlow.OneWay;
					}
					return OperationFlow.Notification;
				}
				else
				{
					if (base.List[0] is OperationInput)
					{
						return OperationFlow.RequestResponse;
					}
					return OperationFlow.SolicitResponse;
				}
			}
		}

		// Token: 0x0600030C RID: 780 RVA: 0x0000B53B File Offset: 0x0000973B
		protected override void SetParent(object value, object parent)
		{
			((OperationMessage)value).SetParent((Operation)parent);
		}

		// Token: 0x0600030D RID: 781 RVA: 0x0000B550 File Offset: 0x00009750
		protected override void OnInsert(int index, object value)
		{
			if (base.Count > 1 || (base.Count == 1 && value.GetType() == base.List[0].GetType()))
			{
				throw new InvalidOperationException(Res.GetString("WebDescriptionTooManyMessages"));
			}
			base.OnInsert(index, value);
		}

		// Token: 0x0600030E RID: 782 RVA: 0x0000B5A5 File Offset: 0x000097A5
		protected override void OnSet(int index, object oldValue, object newValue)
		{
			if (oldValue.GetType() != newValue.GetType())
			{
				throw new InvalidOperationException(Res.GetString("WebDescriptionTooManyMessages"));
			}
			base.OnSet(index, oldValue, newValue);
		}

		// Token: 0x0600030F RID: 783 RVA: 0x0000B5D3 File Offset: 0x000097D3
		protected override void OnValidate(object value)
		{
			if (!(value is OperationInput) && !(value is OperationOutput))
			{
				throw new ArgumentException(Res.GetString("OnlyOperationInputOrOperationOutputTypes"), "value");
			}
			base.OnValidate(value);
		}
	}
}
