using System;
using System.Linq;
using System.Xml.Linq;
using TechnoPro.Common.Public.Adapters;
using TechnoPro.Common.Public.Entities.CustomForms.Data;
using TechnoPro.Common.Public.Entities.CustomForms.Data.DataHolders;

namespace TechnoPro.Common.Converter.CustomForms.Serializers
{
	// Token: 0x0200000C RID: 12
	public class CustomDataStringSerializer : ICustomDataSerializer<CustomDataString>
	{
		// Token: 0x0600002C RID: 44 RVA: 0x000034DC File Offset: 0x000016DC
		public CustomDataSerialized Serialize(CustomDataString dataObj)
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
					new XElement(eCustomDataPrimitiveType.String.GetAttribute<CustomDataPrimitiveTypeAttribute>().XmlTag, new object[]
					{
						new XAttribute("id", dataObj.DataInstanceId.ToString()),
						new XAttribute("val", dataObj.Value ?? ""),
						new XAttribute("type", ((int)dataObj.TextType).ToString())
					})
				}).ToString();
				customDataSerialized = new CustomDataSerialized(dataObj.DataType, dataObj.DataInstanceId, text, null, null);
			}
			return customDataSerialized;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x000035BC File Offset: 0x000017BC
		public CustomDataString DeSerialize(CustomDataSerialized serializedData)
		{
			XDocument xdocument = XDocument.Parse(serializedData.DataValueXml);
			XElement xelement = xdocument.Descendants(eCustomDataPrimitiveType.String.GetAttribute<CustomDataPrimitiveTypeAttribute>().XmlTag).FirstOrDefault<XElement>();
			string text;
			if (xelement == null)
			{
				text = null;
			}
			else
			{
				XAttribute xattribute = xelement.Attributes("type").FirstOrDefault<XAttribute>();
				text = ((xattribute != null) ? xattribute.Value : null);
			}
			string text2 = (text ?? "").Trim();
			int num;
			eCustomDataStringTextType eCustomDataStringTextType = (eCustomDataStringTextType)((int.TryParse(text2, out num) && Enum.IsDefined(typeof(eCustomDataStringTextType), num)) ? num : 0);
			CustomDataString customDataString = new CustomDataString();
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
			customDataString.DataInstanceId = new Guid(text3 ?? "");
			customDataString.DataType = eCustomDataPrimitiveType.String;
			string text4;
			if (xelement == null)
			{
				text4 = null;
			}
			else
			{
				XAttribute xattribute3 = xelement.Attributes("val").First<XAttribute>();
				text4 = ((xattribute3 != null) ? xattribute3.Value : null);
			}
			customDataString.Value = (text4 ?? "").Trim();
			customDataString.TextType = eCustomDataStringTextType;
			return customDataString;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000036E8 File Offset: 0x000018E8
		public bool IsValueEmptyForStorage(CustomDataString dataObj)
		{
			bool flag = (((dataObj != null) ? dataObj.Value : null) ?? "").Length < 1;
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				eCustomDataStringTextType textType = dataObj.TextType;
				eCustomDataStringTextType eCustomDataStringTextType = textType;
				if (eCustomDataStringTextType != eCustomDataStringTextType.Rtf)
				{
				}
				flag2 = false;
			}
			return flag2;
		}
	}
}
