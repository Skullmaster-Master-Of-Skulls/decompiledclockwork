using System;
using System.Collections;
using System.Threading;

namespace System.Web.Services.Description
{
	/// <summary>Forms the basis for the strongly typed collections that are members of the <see cref="N:System.Web.Services.Description" /> namespace.</summary>
	// Token: 0x02000075 RID: 117
	public abstract class ServiceDescriptionBaseCollection : CollectionBase
	{
		// Token: 0x0600038E RID: 910 RVA: 0x0000B8A3 File Offset: 0x00009AA3
		internal ServiceDescriptionBaseCollection(object parent)
		{
			this.parent = parent;
		}

		/// <summary>Gets an interface that implements the association of the keys and values in the <see cref="T:System.Web.Services.Description.ServiceDescriptionBaseCollection" />.</summary>
		/// <returns>An interface that implements the association of the keys and values in the <see cref="T:System.Web.Services.Description.ServiceDescriptionBaseCollection" />.</returns>
		// Token: 0x17000121 RID: 289
		// (get) Token: 0x0600038F RID: 911 RVA: 0x0000B8B2 File Offset: 0x00009AB2
		protected virtual IDictionary Table
		{
			get
			{
				if (this.table == null)
				{
					this.table = new Hashtable();
				}
				return this.table;
			}
		}

		/// <summary>Returns the name of the key associated with the value passed by reference.</summary>
		/// <param name="value">An object for which to return the name of the key. </param>
		/// <returns>A null reference.</returns>
		// Token: 0x06000390 RID: 912 RVA: 0x00002BE8 File Offset: 0x00000DE8
		protected virtual string GetKey(object value)
		{
			return null;
		}

		/// <summary>Sets the parent object of the <see cref="T:System.Web.Services.Description.ServiceDescriptionBaseCollection" /> instance.</summary>
		/// <param name="value">The object for which to set the parent object. </param>
		/// <param name="parent">The object to set as the parent. </param>
		// Token: 0x06000391 RID: 913 RVA: 0x0000722D File Offset: 0x0000542D
		protected virtual void SetParent(object value, object parent)
		{
		}

		/// <summary>Performs additional custom processes after inserting a new element into the <see cref="T:System.Web.Services.Description.ServiceDescriptionBaseCollection" />.</summary>
		/// <param name="index">The zero-based index at which to insert the <paramref name="value" /> parameter. </param>
		/// <param name="value">The element to insert into the collection. </param>
		// Token: 0x06000392 RID: 914 RVA: 0x0000B8CD File Offset: 0x00009ACD
		protected override void OnInsertComplete(int index, object value)
		{
			this.AddValue(value);
		}

		/// <summary>Removes an element from the <see cref="T:System.Web.Services.Description.ServiceDescriptionBaseCollection" />.</summary>
		/// <param name="index">The zero-based index of the <paramref name="value" /> parameter to be removed. </param>
		/// <param name="value">The element to remove from the collection. </param>
		// Token: 0x06000393 RID: 915 RVA: 0x0000B8D6 File Offset: 0x00009AD6
		protected override void OnRemove(int index, object value)
		{
			this.RemoveValue(value);
		}

		/// <summary>Clears the contents of the <see cref="T:System.Web.Services.Description.ServiceDescriptionBaseCollection" /> instance.</summary>
		// Token: 0x06000394 RID: 916 RVA: 0x0000B8E0 File Offset: 0x00009AE0
		protected override void OnClear()
		{
			for (int i = 0; i < base.List.Count; i++)
			{
				this.RemoveValue(base.List[i]);
			}
		}

		/// <summary>Replaces one value with another within the <see cref="T:System.Web.Services.Description.ServiceDescriptionBaseCollection" />.</summary>
		/// <param name="index">The zero-based index where the <paramref name="oldValue" /> parameter can be found. </param>
		/// <param name="oldValue">The object to replace with the <paramref name="newValue" /> parameter. </param>
		/// <param name="newValue">The object that replaces the <paramref name="oldValue" /> parameter. </param>
		// Token: 0x06000395 RID: 917 RVA: 0x0000B915 File Offset: 0x00009B15
		protected override void OnSet(int index, object oldValue, object newValue)
		{
			this.RemoveValue(oldValue);
			this.AddValue(newValue);
		}

		// Token: 0x06000396 RID: 918 RVA: 0x0000B928 File Offset: 0x00009B28
		private void AddValue(object value)
		{
			string key = this.GetKey(value);
			if (key != null)
			{
				try
				{
					this.Table.Add(key, value);
				}
				catch (Exception ex)
				{
					if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
					{
						throw;
					}
					if (this.Table[key] != null)
					{
						throw new ArgumentException(ServiceDescriptionBaseCollection.GetDuplicateMessage(value.GetType(), key), ex.InnerException);
					}
					throw ex;
				}
			}
			this.SetParent(value, this.parent);
		}

		// Token: 0x06000397 RID: 919 RVA: 0x0000B9B0 File Offset: 0x00009BB0
		private void RemoveValue(object value)
		{
			string key = this.GetKey(value);
			if (key != null)
			{
				this.Table.Remove(key);
			}
			this.SetParent(value, null);
		}

		// Token: 0x06000398 RID: 920 RVA: 0x0000B9DC File Offset: 0x00009BDC
		private static string GetDuplicateMessage(Type type, string elemName)
		{
			string text;
			if (type == typeof(ServiceDescriptionFormatExtension))
			{
				text = Res.GetString("WebDuplicateFormatExtension", new object[] { elemName });
			}
			else if (type == typeof(OperationMessage))
			{
				text = Res.GetString("WebDuplicateOperationMessage", new object[] { elemName });
			}
			else if (type == typeof(Import))
			{
				text = Res.GetString("WebDuplicateImport", new object[] { elemName });
			}
			else if (type == typeof(Message))
			{
				text = Res.GetString("WebDuplicateMessage", new object[] { elemName });
			}
			else if (type == typeof(Port))
			{
				text = Res.GetString("WebDuplicatePort", new object[] { elemName });
			}
			else if (type == typeof(PortType))
			{
				text = Res.GetString("WebDuplicatePortType", new object[] { elemName });
			}
			else if (type == typeof(Binding))
			{
				text = Res.GetString("WebDuplicateBinding", new object[] { elemName });
			}
			else if (type == typeof(Service))
			{
				text = Res.GetString("WebDuplicateService", new object[] { elemName });
			}
			else if (type == typeof(MessagePart))
			{
				text = Res.GetString("WebDuplicateMessagePart", new object[] { elemName });
			}
			else if (type == typeof(OperationBinding))
			{
				text = Res.GetString("WebDuplicateOperationBinding", new object[] { elemName });
			}
			else if (type == typeof(FaultBinding))
			{
				text = Res.GetString("WebDuplicateFaultBinding", new object[] { elemName });
			}
			else if (type == typeof(Operation))
			{
				text = Res.GetString("WebDuplicateOperation", new object[] { elemName });
			}
			else if (type == typeof(OperationFault))
			{
				text = Res.GetString("WebDuplicateOperationFault", new object[] { elemName });
			}
			else
			{
				text = Res.GetString("WebDuplicateUnknownElement", new object[] { type, elemName });
			}
			return text;
		}

		// Token: 0x040002EF RID: 751
		private Hashtable table;

		// Token: 0x040002F0 RID: 752
		private object parent;
	}
}
