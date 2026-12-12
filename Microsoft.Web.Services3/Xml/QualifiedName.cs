using System;
using System.Globalization;
using System.Threading;
using System.Xml;

namespace Microsoft.Web.Services3.Xml
{
	// Token: 0x0200028A RID: 650
	public class QualifiedName : XmlQualifiedName
	{
		// Token: 0x060012EE RID: 4846 RVA: 0x00053534 File Offset: 0x00052534
		private static string[] GetQNameParts(string value)
		{
			if (value == null || value.Length == 0)
			{
				throw new ArgumentNullException("value");
			}
			string[] array;
			if (value.IndexOf(':') >= 0)
			{
				array = value.Split(new char[] { ':' });
				if (array.Length != 2 || array[0].Length == 0 || array[1].Length == 0)
				{
					throw new FormatException(SR.GetString("WSE901", new object[] { value }));
				}
			}
			else
			{
				array = new string[]
				{
					string.Empty,
					value
				};
			}
			return array;
		}

		// Token: 0x060012EF RID: 4847 RVA: 0x000535C0 File Offset: 0x000525C0
		public static QualifiedName FromString(string value, XmlNode context)
		{
			if (value == null || value.Length == 0)
			{
				throw new ArgumentNullException("value");
			}
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			string[] qnameParts = QualifiedName.GetQNameParts(value);
			string namespaceOfPrefix = context.GetNamespaceOfPrefix(qnameParts[0]);
			return new QualifiedName(qnameParts[0], qnameParts[1], namespaceOfPrefix);
		}

		// Token: 0x060012F0 RID: 4848 RVA: 0x00053610 File Offset: 0x00052610
		public static QualifiedName FromString(string value, XmlReader context)
		{
			if (value == null || value.Length == 0)
			{
				throw new ArgumentNullException("value");
			}
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			string[] qnameParts = QualifiedName.GetQNameParts(value);
			string text = context.LookupNamespace(qnameParts[0]);
			return new QualifiedName(qnameParts[0], qnameParts[1], text);
		}

		// Token: 0x060012F1 RID: 4849 RVA: 0x0005365E File Offset: 0x0005265E
		public static QualifiedName FromXmlAttribute(XmlAttribute attribute)
		{
			if (attribute == null)
			{
				throw new ArgumentNullException("attribute");
			}
			return QualifiedName.FromString(attribute.InnerText, attribute);
		}

		// Token: 0x060012F2 RID: 4850 RVA: 0x0005367C File Offset: 0x0005267C
		public static QualifiedName FromXmlElement(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			string nodeText = Utility.GetNodeText(element, true);
			return QualifiedName.FromString(nodeText, element);
		}

		// Token: 0x060012F3 RID: 4851 RVA: 0x000536A8 File Offset: 0x000526A8
		private static string GetNextPrefix()
		{
			return "prefix" + Interlocked.Increment(ref QualifiedName.prefixIndex).ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x060012F4 RID: 4852 RVA: 0x000536D6 File Offset: 0x000526D6
		public QualifiedName(string name, string ns)
			: base(name, ns)
		{
			this._prefix = string.Empty;
		}

		// Token: 0x060012F5 RID: 4853 RVA: 0x000536EB File Offset: 0x000526EB
		public QualifiedName(string prefix, string name, string ns)
			: base(name, ns)
		{
			if (prefix == null)
			{
				throw new ArgumentNullException("prefix");
			}
			this._prefix = prefix;
		}

		// Token: 0x060012F6 RID: 4854 RVA: 0x0005370A File Offset: 0x0005270A
		private static string GetName(XmlQualifiedName qname)
		{
			if (qname == null)
			{
				throw new ArgumentNullException("qname");
			}
			return qname.Name;
		}

		// Token: 0x060012F7 RID: 4855 RVA: 0x00053726 File Offset: 0x00052726
		private static string GetNamespace(XmlQualifiedName qname)
		{
			if (qname == null)
			{
				throw new ArgumentNullException("qname");
			}
			return qname.Namespace;
		}

		// Token: 0x060012F8 RID: 4856 RVA: 0x00053742 File Offset: 0x00052742
		public QualifiedName(XmlQualifiedName qname)
			: base(QualifiedName.GetName(qname), QualifiedName.GetNamespace(qname))
		{
			this._prefix = string.Empty;
		}

		// Token: 0x060012F9 RID: 4857 RVA: 0x00053761 File Offset: 0x00052761
		public QualifiedName(string prefix, XmlQualifiedName qname)
			: base(QualifiedName.GetName(qname), QualifiedName.GetNamespace(qname))
		{
			this._prefix = prefix;
		}

		// Token: 0x060012FA RID: 4858 RVA: 0x0005377C File Offset: 0x0005277C
		public void GetInnerXml(XmlDocument document, XmlAttribute attribute)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			if (attribute == null)
			{
				throw new ArgumentNullException("attribute");
			}
			if (attribute.OwnerElement == null)
			{
				throw new ArgumentException(SR.GetString("WSE2100"));
			}
			if (base.Namespace.Length == 0)
			{
				attribute.InnerText = base.Name;
				return;
			}
			string empty = string.Empty;
			if (this.ResolvePrefix(attribute.OwnerElement, ref empty))
			{
				XmlAttribute xmlAttribute = document.CreateAttribute("xmlns", empty, "http://www.w3.org/2000/xmlns/");
				xmlAttribute.InnerText = base.Namespace;
				attribute.OwnerElement.Attributes.Append(xmlAttribute);
			}
			attribute.InnerText = empty + ":" + base.Name;
		}

		// Token: 0x060012FB RID: 4859 RVA: 0x00053834 File Offset: 0x00052834
		public void GetInnerXml(XmlDocument document, XmlElement element)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (base.Namespace.Length == 0)
			{
				element.InnerText = base.Name;
				return;
			}
			string empty = string.Empty;
			if (this.ResolvePrefix(element, ref empty))
			{
				XmlAttribute xmlAttribute = document.CreateAttribute("xmlns", empty, "http://www.w3.org/2000/xmlns/");
				xmlAttribute.InnerText = base.Namespace;
				element.Attributes.Append(xmlAttribute);
			}
			element.InnerText = empty + ":" + base.Name;
		}

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x060012FC RID: 4860 RVA: 0x000538CA File Offset: 0x000528CA
		public string Prefix
		{
			get
			{
				return this._prefix;
			}
		}

		// Token: 0x060012FD RID: 4861 RVA: 0x000538D4 File Offset: 0x000528D4
		private bool ResolvePrefix(XmlNode target, ref string resolvedPrefix)
		{
			if (this.Prefix.Length != 0)
			{
				string namespaceOfPrefix = target.GetNamespaceOfPrefix(this.Prefix);
				if (namespaceOfPrefix.Length == 0)
				{
					resolvedPrefix = this.Prefix;
					return true;
				}
				if (namespaceOfPrefix != base.Namespace)
				{
					resolvedPrefix = QualifiedName.GetNextPrefix();
					return true;
				}
				resolvedPrefix = this.Prefix;
				return false;
			}
			else
			{
				string prefixOfNamespace = target.GetPrefixOfNamespace(base.Namespace);
				if (prefixOfNamespace.Length == 0)
				{
					resolvedPrefix = QualifiedName.GetNextPrefix();
					return true;
				}
				resolvedPrefix = prefixOfNamespace;
				return false;
			}
		}

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x060012FE RID: 4862 RVA: 0x00053950 File Offset: 0x00052950
		public string Value
		{
			get
			{
				return this._prefix + ":" + base.Name;
			}
		}

		// Token: 0x04000B39 RID: 2873
		private static int prefixIndex = -1;

		// Token: 0x04000B3A RID: 2874
		private string _prefix;
	}
}
