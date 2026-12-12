using System;
using System.Collections;

namespace System.Xml.Serialization
{
	// Token: 0x02000166 RID: 358
	internal class NameTable : INameScope
	{
		// Token: 0x06001821 RID: 6177 RVA: 0x00069450 File Offset: 0x00067650
		internal void Add(XmlQualifiedName qname, object value)
		{
			this.Add(qname.Name, qname.Namespace, value);
		}

		// Token: 0x06001822 RID: 6178 RVA: 0x00069468 File Offset: 0x00067668
		internal void Add(string name, string ns, object value)
		{
			NameKey nameKey = new NameKey(name, ns);
			this.table.Add(nameKey, value);
		}

		// Token: 0x1700052F RID: 1327
		internal object this[XmlQualifiedName qname]
		{
			get
			{
				return this.table[new NameKey(qname.Name, qname.Namespace)];
			}
			set
			{
				this.table[new NameKey(qname.Name, qname.Namespace)] = value;
			}
		}

		// Token: 0x17000530 RID: 1328
		internal object this[string name, string ns]
		{
			get
			{
				return this.table[new NameKey(name, ns)];
			}
			set
			{
				this.table[new NameKey(name, ns)] = value;
			}
		}

		// Token: 0x17000531 RID: 1329
		object INameScope.this[string name, string ns]
		{
			get
			{
				return this.table[new NameKey(name, ns)];
			}
			set
			{
				this.table[new NameKey(name, ns)] = value;
			}
		}

		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x06001829 RID: 6185 RVA: 0x00069519 File Offset: 0x00067719
		internal ICollection Values
		{
			get
			{
				return this.table.Values;
			}
		}

		// Token: 0x0600182A RID: 6186 RVA: 0x00069528 File Offset: 0x00067728
		internal Array ToArray(Type type)
		{
			Array array = Array.CreateInstance(type, this.table.Count);
			this.table.Values.CopyTo(array, 0);
			return array;
		}

		// Token: 0x04000B2F RID: 2863
		private Hashtable table = new Hashtable();
	}
}
