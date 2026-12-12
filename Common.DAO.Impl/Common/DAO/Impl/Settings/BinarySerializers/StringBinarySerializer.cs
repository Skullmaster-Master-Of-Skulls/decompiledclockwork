using System;
using System.Linq;
using EncryptionClassLibrary;
using TechnoPro.Common.DAO.Impl.Settings.BinarySerializers.Adapters;
using TechnoPro.Common.Public.Entities.Settings;

namespace TechnoPro.Common.DAO.Impl.Settings.BinarySerializers
{
	// Token: 0x02000051 RID: 81
	internal class StringBinarySerializer : ISettingBinarySerializer
	{
		// Token: 0x06000216 RID: 534 RVA: 0x00012844 File Offset: 0x00010A44
		public object Deserialize(Setting setting, byte[] binaryValue, IEncryption encryption)
		{
			LookupSetting lookupSetting = new LookupSetting(setting);
			object obj;
			try
			{
				bool flag = binaryValue == null;
				if (flag)
				{
					obj = (lookupSetting.HasDefaultValue ? lookupSetting.GetDefaultValue<string>() : string.Empty);
				}
				else
				{
					obj = binaryValue.BytesToString(encryption);
				}
			}
			catch
			{
				obj = (lookupSetting.HasDefaultValue ? lookupSetting.GetDefaultValue<string>() : string.Empty);
			}
			return obj;
		}

		// Token: 0x06000217 RID: 535 RVA: 0x000128B0 File Offset: 0x00010AB0
		public byte[] Serialize(Setting setting, object value, IEncryption encryption)
		{
			LookupSetting lookupSetting = new LookupSetting(setting);
			byte[] array;
			try
			{
				object obj = value;
				bool flag = obj != null;
				if (flag)
				{
					bool flag2 = obj is int;
					if (flag2)
					{
						obj = ((int)obj).ToString();
					}
					else
					{
						bool flag3 = obj is int[];
						if (flag3)
						{
							obj = string.Join(",", ((int[])obj).Select<int, string>((int g) => g.ToString()).ToArray<string>());
						}
					}
				}
				bool flag4 = !(obj is string);
				if (flag4)
				{
					array = (lookupSetting.HasDefaultValue ? lookupSetting.GetDefaultValue<string>().StringToBytes(encryption) : string.Empty.StringToBytes(encryption));
				}
				else
				{
					array = ((string)obj).StringToBytes(encryption);
				}
			}
			catch
			{
				array = (lookupSetting.HasDefaultValue ? lookupSetting.GetDefaultValue<string>().StringToBytes(encryption) : string.Empty.StringToBytes(encryption));
			}
			return array;
		}
	}
}
