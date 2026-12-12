using System;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace TechnoPro.Common.Public.Adapters
{
	// Token: 0x020005F1 RID: 1521
	public static class SerializableAdapter
	{
		// Token: 0x060030DB RID: 12507 RVA: 0x00043020 File Offset: 0x00041220
		public static string Serialize<T>(this T value) where T : class
		{
			bool flag = value == null;
			string text;
			if (flag)
			{
				text = null;
			}
			else
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
				XmlWriterSettings xmlWriterSettings = new XmlWriterSettings
				{
					Encoding = new UnicodeEncoding(false, false),
					Indent = false,
					OmitXmlDeclaration = false
				};
				using (StringWriter stringWriter = new StringWriter())
				{
					using (XmlWriter xmlWriter = XmlWriter.Create(stringWriter, xmlWriterSettings))
					{
						xmlSerializer.Serialize(xmlWriter, value);
					}
					text = stringWriter.ToString();
				}
			}
			return text;
		}

		// Token: 0x060030DC RID: 12508 RVA: 0x000430DC File Offset: 0x000412DC
		public static T Deserialize<T>(this string xml)
		{
			bool flag = string.IsNullOrEmpty(xml);
			T t;
			if (flag)
			{
				t = default(T);
			}
			else
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
				XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
				using (StringReader stringReader = new StringReader(xml))
				{
					using (XmlReader xmlReader = XmlReader.Create(stringReader, xmlReaderSettings))
					{
						t = (T)((object)xmlSerializer.Deserialize(xmlReader));
					}
				}
			}
			return t;
		}
	}
}
