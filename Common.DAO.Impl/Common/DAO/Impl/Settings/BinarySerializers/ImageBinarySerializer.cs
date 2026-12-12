using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using EncryptionClassLibrary;
using TechnoPro.Common.DAO.Impl.Settings.BinarySerializers.Adapters;
using TechnoPro.Common.Public.Entities.Settings;

namespace TechnoPro.Common.DAO.Impl.Settings.BinarySerializers
{
	// Token: 0x02000052 RID: 82
	internal class ImageBinarySerializer : ISettingBinarySerializer
	{
		// Token: 0x06000219 RID: 537 RVA: 0x000129BC File Offset: 0x00010BBC
		public object Deserialize(Setting setting, byte[] binaryValue, IEncryption encryption)
		{
			LookupSetting lookupSetting = new LookupSetting(setting);
			object obj;
			try
			{
				bool flag = binaryValue == null || binaryValue.IsEmptyArray(encryption);
				if (flag)
				{
					obj = (lookupSetting.HasDefaultValue ? lookupSetting.GetDefaultValue<Image>() : null);
				}
				else
				{
					MemoryStream memoryStream = new MemoryStream(binaryValue);
					obj = Image.FromStream(memoryStream);
				}
			}
			catch
			{
				obj = (lookupSetting.HasDefaultValue ? lookupSetting.GetDefaultValue<Image>() : null);
			}
			return obj;
		}

		// Token: 0x0600021A RID: 538 RVA: 0x00012A30 File Offset: 0x00010C30
		public byte[] Serialize(Setting setting, object value, IEncryption encryption)
		{
			LookupSetting lookupSetting = new LookupSetting(setting);
			byte[] array;
			try
			{
				bool flag = value == null || !(value is Image);
				if (flag)
				{
					Image defaultValue = lookupSetting.GetDefaultValue<Image>();
					array = ((defaultValue != null) ? ImageBinarySerializer.GetBytesFromImage(defaultValue) : string.Empty.StringToBytes(encryption));
				}
				else
				{
					array = ImageBinarySerializer.GetBytesFromImage((Image)value);
				}
			}
			catch
			{
				array = string.Empty.StringToBytes(encryption);
			}
			return array;
		}

		// Token: 0x0600021B RID: 539 RVA: 0x00012AB4 File Offset: 0x00010CB4
		private static byte[] GetBytesFromImage(Image img)
		{
			byte[] array2;
			try
			{
				MemoryStream memoryStream = new MemoryStream();
				img.Save(memoryStream, ImageFormat.Jpeg);
				byte[] array = memoryStream.ToArray();
				array2 = array;
			}
			catch
			{
				array2 = null;
			}
			return array2;
		}
	}
}
