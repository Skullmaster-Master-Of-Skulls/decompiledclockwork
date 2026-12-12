using System;

namespace System.Web.Services.Description
{
	/// <summary>Represents a collection of instances of the <see cref="T:System.Web.Services.Description.MessagePart" /> class. This class cannot be inherited.</summary>
	// Token: 0x02000070 RID: 112
	public sealed class MessagePartCollection : ServiceDescriptionBaseCollection
	{
		// Token: 0x06000356 RID: 854 RVA: 0x0000B151 File Offset: 0x00009351
		internal MessagePartCollection(Message message)
			: base(message)
		{
		}

		/// <summary>Gets or sets the value of a <see cref="T:System.Web.Services.Description.MessagePart" /> at the specified zero-based index.</summary>
		/// <param name="index">The zero-based index of the <see cref="T:System.Web.Services.Description.MessagePart" /> whose value is modified or returned. </param>
		/// <returns>A <see langword="MessagePart" />.</returns>
		// Token: 0x17000119 RID: 281
		public MessagePart this[int index]
		{
			get
			{
				return (MessagePart)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		/// <summary>Adds the specified <see cref="T:System.Web.Services.Description.MessagePart" /> to the end of the <see cref="T:System.Web.Services.Description.MessagePartCollection" />.</summary>
		/// <param name="messagePart">The <see cref="T:System.Web.Services.Description.MessagePart" /> to add to the collection. </param>
		/// <returns>The zero-based index where the <paramref name="messagePart" /> parameter has been added.</returns>
		// Token: 0x06000359 RID: 857 RVA: 0x00006F45 File Offset: 0x00005145
		public int Add(MessagePart messagePart)
		{
			return base.List.Add(messagePart);
		}

		/// <summary>Adds the specified <see cref="T:System.Web.Services.Description.MessagePart" /> to the <see cref="T:System.Web.Services.Description.MessagePartCollection" /> at the specified zero-based index.</summary>
		/// <param name="index">The zero-based index at which to insert the <paramref name="messagePart" /> parameter. </param>
		/// <param name="messagePart">The <see cref="T:System.Web.Services.Description.MessagePart" /> to add to the collection. </param>
		// Token: 0x0600035A RID: 858 RVA: 0x00006F53 File Offset: 0x00005153
		public void Insert(int index, MessagePart messagePart)
		{
			base.List.Insert(index, messagePart);
		}

		/// <summary>Searches for the specified <see cref="T:System.Web.Services.Description.MessagePart" /> and returns the zero-based index of the first occurrence within the collection.</summary>
		/// <param name="messagePart">The <see cref="T:System.Web.Services.Description.MessagePart" /> for which to search in the collection. </param>
		/// <returns>A 32-bit signed integer.</returns>
		// Token: 0x0600035B RID: 859 RVA: 0x00006F62 File Offset: 0x00005162
		public int IndexOf(MessagePart messagePart)
		{
			return base.List.IndexOf(messagePart);
		}

		/// <summary>Returns a value indicating whether the specified <see cref="T:System.Web.Services.Description.MessagePart" /> is a member of the <see langword="MessagePartCollection" />.</summary>
		/// <param name="messagePart">The <see cref="T:System.Web.Services.Description.MessagePart" /> for which to check collection membership. </param>
		/// <returns>
		///     <see langword="true" /> if the <paramref name="messagePart" /> parameter is a member of the <see cref="T:System.Web.Services.Description.MessagePartCollection" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600035C RID: 860 RVA: 0x00006F70 File Offset: 0x00005170
		public bool Contains(MessagePart messagePart)
		{
			return base.List.Contains(messagePart);
		}

		/// <summary>Removes the first occurrence of the specified <see cref="T:System.Web.Services.Description.MessagePart" /> from the <see cref="T:System.Web.Services.Description.MessagePartCollection" />.</summary>
		/// <param name="messagePart">The <see cref="T:System.Web.Services.Description.MessagePart" /> to remove from the collection. </param>
		// Token: 0x0600035D RID: 861 RVA: 0x00006F7E File Offset: 0x0000517E
		public void Remove(MessagePart messagePart)
		{
			base.List.Remove(messagePart);
		}

		/// <summary>Copies the entire <see cref="T:System.Web.Services.Description.MessagePartCollection" /> to a compatible one-dimensional array of type <see cref="T:System.Web.Services.Description.MessagePart" />, starting at the specified zero-based index of the target array.</summary>
		/// <param name="array">An array of type <see cref="T:System.Web.Services.Description.MessagePart" /> serving as the destination of the copy action. </param>
		/// <param name="index">The zero-based index at which to start placing the copied collection. </param>
		// Token: 0x0600035E RID: 862 RVA: 0x00006F8C File Offset: 0x0000518C
		public void CopyTo(MessagePart[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		/// <summary>Gets a <see cref="T:System.Web.Services.Description.MessagePart" /> specified by its name.</summary>
		/// <param name="name">The name of the <see cref="T:System.Web.Services.Description.MessagePart" /> returned. </param>
		/// <returns>A <see langword="MessagePart" />.</returns>
		// Token: 0x1700011A RID: 282
		public MessagePart this[string name]
		{
			get
			{
				return (MessagePart)this.Table[name];
			}
		}

		// Token: 0x06000360 RID: 864 RVA: 0x0000B7AB File Offset: 0x000099AB
		protected override string GetKey(object value)
		{
			return ((MessagePart)value).Name;
		}

		// Token: 0x06000361 RID: 865 RVA: 0x0000B7B8 File Offset: 0x000099B8
		protected override void SetParent(object value, object parent)
		{
			((MessagePart)value).SetParent((Message)parent);
		}
	}
}
