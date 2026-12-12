using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using TechnoPro.Common.Public.Adapters;
using TechnoPro.Common.Public.Entities.CustomForms.Data;
using TechnoPro.Common.Public.Entities.CustomForms.Data.DataHolders;

namespace TechnoPro.Common.Converter.CustomForms.Serializers
{
	// Token: 0x02000009 RID: 9
	public class CustomDataFileSerializer : ICustomDataSerializer<CustomDataFile>
	{
		// Token: 0x06000020 RID: 32 RVA: 0x00002DAC File Offset: 0x00000FAC
		public CustomDataSerialized Serialize(CustomDataFile dataObj)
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
					new XElement(eCustomDataPrimitiveType.File.GetAttribute<CustomDataPrimitiveTypeAttribute>().XmlTag, new object[]
					{
						new XAttribute("id", dataObj.DataInstanceId.ToString()),
						new XAttribute("fid", dataObj.FileId.ToString())
					})
				}).ToString();
				eCustomDataPrimitiveType dataType = dataObj.DataType;
				Guid dataInstanceId = dataObj.DataInstanceId;
				string text2 = text;
				Guid? fileId = dataObj.FileId;
				IDictionary<string, object> dictionary;
				if (dataObj.FileId == null)
				{
					dictionary = null;
				}
				else
				{
					Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
					dictionary2.Add("fn", dataObj.Filename);
					dictionary = dictionary2;
					dictionary2.Add("fs", dataObj.FileSize.ToString());
				}
				customDataSerialized = new CustomDataSerialized(dataType, dataInstanceId, text2, fileId, dictionary);
			}
			return customDataSerialized;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002EB0 File Offset: 0x000010B0
		public CustomDataFile DeSerialize(CustomDataSerialized serializedData)
		{
			XDocument xdocument = XDocument.Parse(serializedData.DataValueXml);
			XElement xelement = xdocument.Descendants(eCustomDataPrimitiveType.File.GetAttribute<CustomDataPrimitiveTypeAttribute>().XmlTag).FirstOrDefault<XElement>();
			string text;
			if (xelement == null)
			{
				text = null;
			}
			else
			{
				XAttribute xattribute = xelement.Attributes("fid").First<XAttribute>();
				text = ((xattribute != null) ? xattribute.Value : null);
			}
			string text2 = (text ?? "").Trim();
			string text3 = ((serializedData.ExtraValues != null && serializedData.ExtraValues.ContainsKey("fn")) ? ((serializedData.ExtraValues["fn"] as string) ?? "") : "");
			string text4 = ((serializedData.ExtraValues != null && serializedData.ExtraValues.ContainsKey("fs")) ? ((serializedData.ExtraValues["fs"] as string) ?? "") : "");
			long num;
			bool flag = text4.Length < 1 || !long.TryParse(text4, out num);
			if (flag)
			{
				num = 0L;
			}
			CustomDataFile customDataFile = new CustomDataFile();
			string text5;
			if (xelement == null)
			{
				text5 = null;
			}
			else
			{
				XAttribute xattribute2 = xelement.Attributes("id").First<XAttribute>();
				text5 = ((xattribute2 != null) ? xattribute2.Value : null);
			}
			customDataFile.DataInstanceId = new Guid(text5 ?? "");
			customDataFile.DataType = eCustomDataPrimitiveType.File;
			customDataFile.FileId = (string.IsNullOrEmpty(text2) ? null : new Guid?(new Guid(text2)));
			customDataFile.Filename = text3;
			customDataFile.FileSize = num;
			return customDataFile;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x0000304C File Offset: 0x0000124C
		public bool IsValueEmptyForStorage(CustomDataFile dataObj)
		{
			Guid? guid = ((dataObj != null) ? dataObj.FileId : null);
			return guid == null;
		}
	}
}
