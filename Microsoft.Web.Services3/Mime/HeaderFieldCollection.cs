using System;
using System.Collections;

namespace Microsoft.Web.Services3.Mime
{
	// Token: 0x020000E0 RID: 224
	internal class HeaderFieldCollection : ICollection, IEnumerable
	{
		// Token: 0x1700018E RID: 398
		// (get) Token: 0x0600071A RID: 1818 RVA: 0x0001EF3B File Offset: 0x0001DF3B
		// (set) Token: 0x0600071B RID: 1819 RVA: 0x0001EF52 File Offset: 0x0001DF52
		public HeaderField ContentDescription
		{
			get
			{
				return this.fields["content-description"] as HeaderField;
			}
			set
			{
				if (value != null && value.Name != "content-description")
				{
					throw new ArgumentException(SR.GetString("WSE2188"), "value");
				}
				this["content-description"] = value;
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x0600071C RID: 1820 RVA: 0x0001EF8A File Offset: 0x0001DF8A
		// (set) Token: 0x0600071D RID: 1821 RVA: 0x0001EFA1 File Offset: 0x0001DFA1
		public HeaderField ContentDisposition
		{
			get
			{
				return this.fields["content-disposition"] as HeaderField;
			}
			set
			{
				if (value != null && value.Name != "content-disposition")
				{
					throw new ArgumentException(SR.GetString("WSE2188"), "value");
				}
				this["content-disposition"] = value;
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x0600071E RID: 1822 RVA: 0x0001EFD9 File Offset: 0x0001DFD9
		// (set) Token: 0x0600071F RID: 1823 RVA: 0x0001EFF0 File Offset: 0x0001DFF0
		public HeaderField ContentTransferEncoding
		{
			get
			{
				return this.fields["content-transfer-encoding"] as HeaderField;
			}
			set
			{
				if (value != null && value.Name != "content-transfer-encoding")
				{
					throw new ArgumentException(SR.GetString("WSE2188"), "value");
				}
				this["content-transfer-encoding"] = value;
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000720 RID: 1824 RVA: 0x0001F028 File Offset: 0x0001E028
		// (set) Token: 0x06000721 RID: 1825 RVA: 0x0001F03F File Offset: 0x0001E03F
		public HeaderField ContentID
		{
			get
			{
				return this.fields["content-id"] as HeaderField;
			}
			set
			{
				if (value != null && value.Name != "content-id")
				{
					throw new ArgumentException(SR.GetString("WSE2188"), "value");
				}
				this["content-id"] = value;
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000722 RID: 1826 RVA: 0x0001F077 File Offset: 0x0001E077
		// (set) Token: 0x06000723 RID: 1827 RVA: 0x0001F08E File Offset: 0x0001E08E
		public HeaderField ContentType
		{
			get
			{
				return this.fields["content-type"] as HeaderField;
			}
			set
			{
				if (value != null && value.Name != "content-type")
				{
					throw new ArgumentException(SR.GetString("WSE2188"), "value");
				}
				this["content-type"] = value;
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000724 RID: 1828 RVA: 0x0001F0C6 File Offset: 0x0001E0C6
		// (set) Token: 0x06000725 RID: 1829 RVA: 0x0001F0DD File Offset: 0x0001E0DD
		public HeaderField MimeVersion
		{
			get
			{
				return this.fields["mime-version"] as HeaderField;
			}
			set
			{
				if (value != null && value.Name != "mime-version")
				{
					throw new ArgumentException(SR.GetString("WSE2188"), "value");
				}
				this["mime-version"] = value;
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000726 RID: 1830 RVA: 0x0001F115 File Offset: 0x0001E115
		public int Count
		{
			get
			{
				return this.fields.Count + this.extra;
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000727 RID: 1831 RVA: 0x0001F129 File Offset: 0x0001E129
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000728 RID: 1832 RVA: 0x0001F12C File Offset: 0x0001E12C
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x0001F12F File Offset: 0x0001E12F
		public IEnumerator GetEnumerator()
		{
			return new HeaderFieldCollection.HeaderFieldEnumerator(this);
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x0001F138 File Offset: 0x0001E138
		public void CopyTo(Array array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (index < 0 || index >= array.Length)
			{
				throw new ArgumentOutOfRangeException("index", SR.GetString("WSE2194"));
			}
			if (array.Length - index < this.Count)
			{
				throw new ArgumentException(SR.GetString("WSE2193"), "array");
			}
			foreach (object obj in this)
			{
				array.SetValue(obj, index++);
			}
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x0001F1E4 File Offset: 0x0001E1E4
		public void Clear()
		{
			this.fields.Clear();
			this.extra = 0;
			this.version++;
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x0001F208 File Offset: 0x0001E208
		public void Add(string name, string value)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			bool flag = false;
			if (name != null && (name == "content-type" || name == "content-disposition" || name == "content-transfer-encoding" || name == "content-id" || name == "mime-version"))
			{
				flag = true;
			}
			HeaderField headerField = new HeaderField(name, value);
			this.Add(headerField, flag);
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x0001F28B File Offset: 0x0001E28B
		public void Add(HeaderField field)
		{
			if (field == null)
			{
				throw new ArgumentNullException("field");
			}
			this.Add(field, HeaderFieldCollection.IsSingleton(field.Name));
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x0001F2B0 File Offset: 0x0001E2B0
		private static bool IsSingleton(string name)
		{
			switch (name)
			{
			case "content-type":
			case "content-disposition":
			case "content-transfer-encoding":
			case "content-description":
			case "content-id":
			case "sender":
			case "to":
			case "from":
			case "cc":
			case "bcc":
			case "reply-to":
			case "message-id":
			case "in-reply-to":
			case "references":
			case "date":
			case "mime-version":
			case "subject":
				return true;
			}
			return false;
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x0001F414 File Offset: 0x0001E414
		private void Add(HeaderField field, bool singleton)
		{
			if (!singleton)
			{
				ArrayList arrayList = this.fields[field.Name] as ArrayList;
				if (arrayList == null)
				{
					arrayList = (this.fields[field.Name] = new ArrayList());
				}
				arrayList.Add(field);
				if (arrayList.Count > 1)
				{
					this.extra++;
				}
				this.version++;
				return;
			}
			if (this.fields[field.Name] == null)
			{
				this.fields[field.Name] = field;
				this.version++;
				return;
			}
			throw new InvalidOperationException(SR.GetString("WSE2187"));
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x0001F4C8 File Offset: 0x0001E4C8
		public void Remove(string name)
		{
			object obj = this.fields[name];
			if (obj == null)
			{
				return;
			}
			ArrayList arrayList = obj as ArrayList;
			if (arrayList != null)
			{
				this.extra -= arrayList.Count - 1;
			}
			this.fields.Remove(name);
			this.version++;
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x0001F520 File Offset: 0x0001E520
		public void Remove(HeaderField field)
		{
			if (HeaderFieldCollection.IsSingleton(field.Name))
			{
				this.Remove(field.Name);
			}
			else
			{
				ArrayList arrayList = this.fields[field.Name] as ArrayList;
				if (arrayList != null && arrayList.Contains(field))
				{
					arrayList.Remove(field);
					if (arrayList.Count > 0)
					{
						this.extra--;
					}
					else
					{
						this.fields[field.Name] = null;
					}
				}
			}
			this.version++;
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x0001F5AB File Offset: 0x0001E5AB
		public bool Contains(string name)
		{
			return this.fields.Contains(name);
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x0001F5BC File Offset: 0x0001E5BC
		public bool Contains(HeaderField field)
		{
			if (HeaderFieldCollection.IsSingleton(field.Name))
			{
				this.Contains(field.Name);
			}
			else
			{
				ArrayList arrayList = this.fields[field.Name] as ArrayList;
				if (arrayList != null)
				{
					return arrayList.Contains(field);
				}
			}
			return false;
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x0001F608 File Offset: 0x0001E608
		public HeaderField Find(string name)
		{
			if (HeaderFieldCollection.IsSingleton(name))
			{
				return (HeaderField)this.fields[name];
			}
			ArrayList arrayList = this.fields[name] as ArrayList;
			if (arrayList != null)
			{
				return (HeaderField)arrayList[0];
			}
			return null;
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x0001F654 File Offset: 0x0001E654
		public HeaderField[] FindMultiple(string name)
		{
			if (HeaderFieldCollection.IsSingleton(name))
			{
				HeaderField headerField = (HeaderField)this.fields[name];
				if (headerField != null)
				{
					return new HeaderField[] { headerField };
				}
			}
			else
			{
				ArrayList arrayList = this.fields[name] as ArrayList;
				if (arrayList != null)
				{
					return (HeaderField[])arrayList.ToArray(typeof(HeaderField));
				}
			}
			return new HeaderField[0];
		}

		// Token: 0x17000197 RID: 407
		public HeaderField this[string name]
		{
			get
			{
				if (!HeaderFieldCollection.IsSingleton(name))
				{
					throw new InvalidOperationException(SR.GetString("WSE2195"));
				}
				return (HeaderField)this.fields[name];
			}
			set
			{
				if (!HeaderFieldCollection.IsSingleton(name))
				{
					throw new InvalidOperationException(SR.GetString("WSE2195"));
				}
				if (value == null)
				{
					this.fields.Remove(name);
				}
				else
				{
					this.fields[name] = value;
				}
				this.version++;
			}
		}

		// Token: 0x04000591 RID: 1425
		private Hashtable fields = new Hashtable();

		// Token: 0x04000592 RID: 1426
		private int extra;

		// Token: 0x04000593 RID: 1427
		private int version;

		// Token: 0x020000E1 RID: 225
		public class Constants
		{
			// Token: 0x04000594 RID: 1428
			public const string BCC = "bcc";

			// Token: 0x04000595 RID: 1429
			public const string CC = "cc";

			// Token: 0x04000596 RID: 1430
			public const string ContentDisposition = "content-disposition";

			// Token: 0x04000597 RID: 1431
			public const string ContentTransferEncoding = "content-transfer-encoding";

			// Token: 0x04000598 RID: 1432
			public const string ContentID = "content-id";

			// Token: 0x04000599 RID: 1433
			public const string ContentType = "content-type";

			// Token: 0x0400059A RID: 1434
			public const string ContentDescription = "content-description";

			// Token: 0x0400059B RID: 1435
			public const string From = "from";

			// Token: 0x0400059C RID: 1436
			public const string MimeVersion = "mime-version";

			// Token: 0x0400059D RID: 1437
			public const string MessageID = "message-id";

			// Token: 0x0400059E RID: 1438
			public const string References = "references";

			// Token: 0x0400059F RID: 1439
			public const string ReplyTo = "reply-to";

			// Token: 0x040005A0 RID: 1440
			public const string Date = "date";

			// Token: 0x040005A1 RID: 1441
			public const string InReplyTo = "in-reply-to";

			// Token: 0x040005A2 RID: 1442
			public const string Keywords = "keywords";

			// Token: 0x040005A3 RID: 1443
			public const string Comments = "comments";

			// Token: 0x040005A4 RID: 1444
			public const string Sender = "sender";

			// Token: 0x040005A5 RID: 1445
			public const string Subject = "subject";

			// Token: 0x040005A6 RID: 1446
			public const string ResentFrom = "resent-from";

			// Token: 0x040005A7 RID: 1447
			public const string ResentTo = "resent-to";

			// Token: 0x040005A8 RID: 1448
			public const string ResentBCC = "resent-bcc";

			// Token: 0x040005A9 RID: 1449
			public const string ResentCC = "resent-cc";

			// Token: 0x040005AA RID: 1450
			public const string ResentMessageID = "resent-message-id";

			// Token: 0x040005AB RID: 1451
			public const string ResentDate = "resent-date";

			// Token: 0x040005AC RID: 1452
			public const string ResentSender = "resent-sender";

			// Token: 0x040005AD RID: 1453
			public const string To = "to";
		}

		// Token: 0x020000E2 RID: 226
		private class HeaderFieldEnumerator : IEnumerator
		{
			// Token: 0x06000739 RID: 1849 RVA: 0x0001F741 File Offset: 0x0001E741
			public HeaderFieldEnumerator(HeaderFieldCollection parent)
			{
				this.parent = parent;
				this.version = parent.version;
				this.Reset();
			}

			// Token: 0x0600073A RID: 1850 RVA: 0x0001F769 File Offset: 0x0001E769
			public void Reset()
			{
				this.index = -1;
				this.enumerator = this.parent.fields.Values.GetEnumerator();
			}

			// Token: 0x17000198 RID: 408
			// (get) Token: 0x0600073B RID: 1851 RVA: 0x0001F790 File Offset: 0x0001E790
			public object Current
			{
				get
				{
					if (this.version != this.parent.version)
					{
						throw new InvalidOperationException(SR.GetString("WSE2198"));
					}
					if (this.index >= 0)
					{
						return this.list[this.index];
					}
					return this.field;
				}
			}

			// Token: 0x0600073C RID: 1852 RVA: 0x0001F7E4 File Offset: 0x0001E7E4
			public bool MoveNext()
			{
				if (this.index == -1 || ++this.index >= this.list.Count)
				{
					if (!this.enumerator.MoveNext())
					{
						return false;
					}
					this.list = this.enumerator.Current as ArrayList;
					if (this.list != null)
					{
						this.index = 0;
					}
					else
					{
						this.index = -1;
						this.field = (HeaderField)this.enumerator.Current;
					}
				}
				return true;
			}

			// Token: 0x040005AE RID: 1454
			private HeaderFieldCollection parent;

			// Token: 0x040005AF RID: 1455
			private int index = -1;

			// Token: 0x040005B0 RID: 1456
			private int version;

			// Token: 0x040005B1 RID: 1457
			private IEnumerator enumerator;

			// Token: 0x040005B2 RID: 1458
			private HeaderField field;

			// Token: 0x040005B3 RID: 1459
			private ArrayList list;
		}
	}
}
