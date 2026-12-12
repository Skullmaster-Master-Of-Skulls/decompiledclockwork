using System;
using System.Reflection;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Web.Services3.Security;

namespace Microsoft.Web.Services3.Xml
{
	// Token: 0x0200028E RID: 654
	public sealed class XmlSerializerCache
	{
		// Token: 0x0600130A RID: 4874 RVA: 0x00053E97 File Offset: 0x00052E97
		private XmlSerializerCache()
		{
		}

		// Token: 0x0600130B RID: 4875 RVA: 0x00053EA0 File Offset: 0x00052EA0
		public static XmlSerializer GetXmlSerializer(Type type, string defaultNamespace)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			XmlSerializer xmlSerializer;
			lock (XmlSerializerCache.table.SyncRoot)
			{
				string text;
				if (defaultNamespace == null || defaultNamespace.Length == 0)
				{
					text = type.FullName + "#";
				}
				else
				{
					text = type.FullName + "#" + defaultNamespace;
				}
				object obj = XmlSerializerCache.table[text];
				if (obj == null)
				{
					obj = new XmlSerializer(type, defaultNamespace);
					XmlSerializerCache.table.Add(text, obj);
				}
				xmlSerializer = obj as XmlSerializer;
			}
			return xmlSerializer;
		}

		// Token: 0x0600130C RID: 4876 RVA: 0x00053F44 File Offset: 0x00052F44
		public static ConstructorInfo GetXmlElementConstructor(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			ConstructorInfo constructorInfo;
			lock (XmlSerializerCache.table.SyncRoot)
			{
				string text = type.FullName + "#";
				object obj = XmlSerializerCache.table[text];
				if (obj == null)
				{
					obj = type.GetConstructor(BindingFlags.Instance | BindingFlags.Public, null, new Type[] { typeof(XmlElement) }, null);
					if (obj != null)
					{
						XmlSerializerCache.table.Add(text, obj);
					}
				}
				constructorInfo = obj as ConstructorInfo;
			}
			return constructorInfo;
		}

		// Token: 0x04000B41 RID: 2881
		private static MRUHashtable table = new MRUHashtable(2048);
	}
}
