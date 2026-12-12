using System;
using System.Linq;
using System.Xml.Linq;
using TechnoPro.Common.Public.Adapters;
using TechnoPro.Common.Public.Entities.CustomForms.Data;
using TechnoPro.Common.Public.Entities.CustomForms.Data.DataHolders;

namespace TechnoPro.Common.Converter.CustomForms.Serializers
{
	// Token: 0x0200000A RID: 10
	public class CustomDataIntSerializer : ICustomDataSerializer<CustomDataInt>
	{
		// Token: 0x06000024 RID: 36 RVA: 0x00003080 File Offset: 0x00001280
		public CustomDataSerialized Serialize(CustomDataInt dataObj)
		{
			bool flag = this.IsValueEmptyForStorage(dataObj);
			CustomDataSerialized customDataSerialized;
			if (flag)
			{
				customDataSerialized = null;
			}
			else
			{
				string text = new XDocument(new object[]
				{
					new XElement(eCustomDataPrimitiveType.Int.GetAttribute<CustomDataPrimitiveTypeAttribute>().XmlTag, new object[]
					{
						new XAttribute("id", dataObj.DataInstanceId.ToString()),
						new XAttribute("val", dataObj.Value.ToString())
					})
				}).ToString();
				customDataSerialized = new CustomDataSerialized(dataObj.DataType, dataObj.DataInstanceId, text, null, null);
			}
			return customDataSerialized;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x0000313C File Offset: 0x0000133C
		public CustomDataInt DeSerialize(CustomDataSerialized serializedData)
		{
			XDocument xdocument = XDocument.Parse(serializedData.DataValueXml);
			XElement xelement = xdocument.Descendants(eCustomDataPrimitiveType.Int.GetAttribute<CustomDataPrimitiveTypeAttribute>().XmlTag).FirstOrDefault<XElement>();
			string text;
			if (xelement == null)
			{
				text = null;
			}
			else
			{
				XAttribute xattribute = xelement.Attributes("val").First<XAttribute>();
				text = ((xattribute != null) ? xattribute.Value : null);
			}
			string text2 = (text ?? "").Trim();
			int num;
			bool flag = !int.TryParse(text2, out num);
			CustomDataInt customDataInt;
			if (flag)
			{
				customDataInt = null;
			}
			else
			{
				CustomDataInt customDataInt2 = new CustomDataInt();
				string text3;
				if (xelement == null)
				{
					text3 = null;
				}
				else
				{
					XAttribute xattribute2 = xelement.Attributes("id").First<XAttribute>();
					text3 = ((xattribute2 != null) ? xattribute2.Value : null);
				}
				customDataInt2.DataInstanceId = new Guid(text3 ?? "");
				customDataInt2.DataType = eCustomDataPrimitiveType.Int;
				customDataInt2.Value = num;
				customDataInt = customDataInt2;
			}
			return customDataInt;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x0000321C File Offset: 0x0000141C
		public bool IsValueEmptyForStorage(CustomDataInt dataObj)
		{
			int? num = ((dataObj != null) ? new int?(dataObj.Value) : null);
			return num == null;
		}
	}
}
