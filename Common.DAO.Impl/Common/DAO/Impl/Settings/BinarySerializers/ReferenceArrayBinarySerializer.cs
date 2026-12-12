using System;
using System.Text;
using EncryptionClassLibrary;
using TechnoPro.Common.DAO.Impl.Settings.BinarySerializers.Adapters;
using TechnoPro.Common.Public.Entities.Settings;

namespace TechnoPro.Common.DAO.Impl.Settings.BinarySerializers
{
	// Token: 0x02000053 RID: 83
	internal class ReferenceArrayBinarySerializer : ISettingBinarySerializer
	{
		// Token: 0x0600021D RID: 541 RVA: 0x00012AF8 File Offset: 0x00010CF8
		public object Deserialize(Setting setting, byte[] binaryValue, IEncryption encryption)
		{
			LookupSetting lookupSetting = new LookupSetting(setting);
			object obj;
			try
			{
				bool flag = binaryValue == null || binaryValue.IsEmptyArray(encryption);
				if (flag)
				{
					obj = (lookupSetting.HasDefaultValue ? lookupSetting.GetDefaultValue<int[]>() : null);
				}
				else
				{
					string text = binaryValue.BytesToString(encryption);
					string[] array = text.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
					int[] array2 = new int[array.Length];
					for (int i = 0; i < array2.Length; i++)
					{
						array2[i] = int.Parse(array[i].Trim());
					}
					obj = array2;
				}
			}
			catch
			{
				obj = (lookupSetting.HasDefaultValue ? lookupSetting.GetDefaultValue<int[]>() : null);
			}
			return obj;
		}

		// Token: 0x0600021E RID: 542 RVA: 0x00012BB8 File Offset: 0x00010DB8
		public byte[] Serialize(Setting setting, object value, IEncryption encryption)
		{
			LookupSetting lookupSetting = new LookupSetting(setting);
			byte[] array;
			try
			{
				bool flag = value == null || !(value is int[]);
				if (flag)
				{
					array = (lookupSetting.HasDefaultValue ? lookupSetting.GetDefaultValue<int[]>().ToString().StringToBytes(encryption) : string.Empty.StringToBytes(encryption));
				}
				else
				{
					int[] array2 = (int[])value;
					bool flag2 = array2.Length != 0;
					if (flag2)
					{
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.Append(array2[0]);
						for (int i = 1; i < array2.Length; i++)
						{
							stringBuilder.Append(", ");
							stringBuilder.Append(array2[i]);
						}
						array = stringBuilder.ToString().StringToBytes(encryption);
					}
					else
					{
						array = string.Empty.StringToBytes(encryption);
					}
				}
			}
			catch
			{
				array = (lookupSetting.HasDefaultValue ? lookupSetting.GetDefaultValue<int[]>().ToString().StringToBytes(encryption) : string.Empty.StringToBytes(encryption));
			}
			return array;
		}
	}
}
