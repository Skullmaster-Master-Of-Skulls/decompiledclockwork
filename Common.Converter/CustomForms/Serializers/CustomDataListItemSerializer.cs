using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using TechnoPro.Common.Public.Adapters;
using TechnoPro.Common.Public.Entities.CustomForms.Data;
using TechnoPro.Common.Public.Entities.CustomForms.Data.DataHolders;
using TechnoPro.Common.Public.Entities.CustomForms.Field;

namespace TechnoPro.Common.Converter.CustomForms.Serializers
{
	// Token: 0x0200000B RID: 11
	public class CustomDataListItemSerializer : ICustomDataSerializer<CustomDataListItem>
	{
		// Token: 0x06000028 RID: 40 RVA: 0x00003254 File Offset: 0x00001454
		public CustomDataSerialized Serialize(CustomDataListItem dataObj)
		{
			bool flag = this.IsValueEmptyForStorage(dataObj);
			CustomDataSerialized customDataSerialized;
			if (flag)
			{
				customDataSerialized = null;
			}
			else
			{
				object[] array = new object[1];
				int num = 0;
				XName xname = eCustomDataPrimitiveType.ListItem.GetAttribute<CustomDataPrimitiveTypeAttribute>().XmlTag;
				object[] array2 = new object[2];
				array2[0] = new XAttribute("id", dataObj.DataInstanceId.ToString());
				int num2 = 1;
				XName xname2 = "liid";
				CustomListItem listItem = dataObj.ListItem;
				array2[num2] = new XAttribute(xname2, (listItem != null) ? listItem.ListItemId.ToString() : null);
				array[num] = new XElement(xname, array2);
				string text = new XDocument(array).ToString();
				eCustomDataPrimitiveType dataType = dataObj.DataType;
				Guid dataInstanceId = dataObj.DataInstanceId;
				string text2 = text;
				CustomListItem listItem2 = dataObj.ListItem;
				Guid? guid = ((listItem2 != null) ? new Guid?(listItem2.ListItemId) : null);
				object obj;
				if (dataObj.ListItem == null)
				{
					obj = null;
				}
				else
				{
					Dictionary<string, object> dictionary = (obj = new Dictionary<string, object>());
					string text3 = "itemcaption";
					CustomListItem listItem3 = dataObj.ListItem;
					dictionary.Add(text3, (listItem3 != null) ? listItem3.ItemCaption : null);
				}
				customDataSerialized = new CustomDataSerialized(dataType, dataInstanceId, text2, guid, obj);
			}
			return customDataSerialized;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00003364 File Offset: 0x00001564
		public CustomDataListItem DeSerialize(CustomDataSerialized serializedData)
		{
			XDocument xdocument = XDocument.Parse(serializedData.DataValueXml);
			XElement xelement = xdocument.Descendants(eCustomDataPrimitiveType.ListItem.GetAttribute<CustomDataPrimitiveTypeAttribute>().XmlTag).FirstOrDefault<XElement>();
			string text;
			if (xelement == null)
			{
				text = null;
			}
			else
			{
				XAttribute xattribute = xelement.Attributes("liid").FirstOrDefault<XAttribute>();
				text = ((xattribute != null) ? xattribute.Value : null);
			}
			string text2 = (text ?? "").Trim();
			string text3 = ((serializedData.ExtraValues != null && serializedData.ExtraValues.ContainsKey("itemcaption")) ? ((serializedData.ExtraValues["itemcaption"] as string) ?? "") : "");
			CustomDataListItem customDataListItem = new CustomDataListItem();
			string text4;
			if (xelement == null)
			{
				text4 = null;
			}
			else
			{
				XAttribute xattribute2 = xelement.Attributes("id").First<XAttribute>();
				text4 = ((xattribute2 != null) ? xattribute2.Value : null);
			}
			customDataListItem.DataInstanceId = new Guid(text4 ?? "");
			customDataListItem.DataType = eCustomDataPrimitiveType.ListItem;
			CustomListItem customListItem2;
			if (!string.IsNullOrEmpty(text2))
			{
				CustomListItem customListItem = new CustomListItem();
				customListItem.ListItemId = new Guid(text2);
				customListItem2 = customListItem;
				customListItem.ItemCaption = text3;
			}
			else
			{
				customListItem2 = null;
			}
			customDataListItem.ListItem = customListItem2;
			return customDataListItem;
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00003490 File Offset: 0x00001690
		public bool IsValueEmptyForStorage(CustomDataListItem dataObj)
		{
			Guid? guid;
			if (dataObj == null)
			{
				guid = null;
			}
			else
			{
				CustomListItem listItem = dataObj.ListItem;
				guid = ((listItem != null) ? new Guid?(listItem.ListItemId) : null);
			}
			Guid? guid2 = guid;
			return guid2 == null;
		}
	}
}
