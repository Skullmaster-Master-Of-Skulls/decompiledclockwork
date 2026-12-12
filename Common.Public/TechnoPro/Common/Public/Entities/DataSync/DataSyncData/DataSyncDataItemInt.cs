using System;

namespace TechnoPro.Common.Public.Entities.DataSync.DataSyncData
{
	// Token: 0x020003EB RID: 1003
	public class DataSyncDataItemInt : DataSyncDataItemBase
	{
		// Token: 0x06001ED4 RID: 7892 RVA: 0x00022403 File Offset: 0x00020603
		public DataSyncDataItemInt()
		{
		}

		// Token: 0x06001ED5 RID: 7893 RVA: 0x000224BE File Offset: 0x000206BE
		public DataSyncDataItemInt(int? num)
		{
			base.DataValue = num;
		}

		// Token: 0x17000CC0 RID: 3264
		// (get) Token: 0x06001ED6 RID: 7894 RVA: 0x000224D8 File Offset: 0x000206D8
		public int? Num
		{
			get
			{
				bool flag = base.DataValue == null;
				int? num;
				if (flag)
				{
					num = null;
				}
				else
				{
					bool flag2 = base.DataValue is int;
					if (flag2)
					{
						num = new int?((int)base.DataValue);
					}
					else
					{
						string text = base.DataValue.ToString().Trim();
						bool flag3 = text.Length < 1;
						if (flag3)
						{
							num = null;
						}
						else
						{
							int num2;
							bool flag4 = int.TryParse(text, out num2);
							if (flag4)
							{
								num = new int?(num2);
							}
							else
							{
								double num3;
								bool flag5 = !double.TryParse(text, out num3);
								if (flag5)
								{
									num = null;
								}
								else
								{
									num = new int?((int)num3);
								}
							}
						}
					}
				}
				return num;
			}
		}

		// Token: 0x17000CC1 RID: 3265
		// (get) Token: 0x06001ED7 RID: 7895 RVA: 0x000225A0 File Offset: 0x000207A0
		public override bool HasValue
		{
			get
			{
				return this.Num != null;
			}
		}

		// Token: 0x06001ED8 RID: 7896 RVA: 0x000225BC File Offset: 0x000207BC
		public override bool Equals(DataSyncDataItemBase item)
		{
			bool flag = !base.CheckEqualsShallow(item);
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				DataSyncDataItemInt dataSyncDataItemInt = item.ConvertTo<DataSyncDataItemInt>();
				int? num = this.Num;
				int? num2 = dataSyncDataItemInt.Num;
				bool flag3 = num == null && num2 == null;
				if (flag3)
				{
					flag2 = true;
				}
				else
				{
					bool flag4 = num == null || num2 == null;
					flag2 = !flag4 && num.Value == num2.Value;
				}
			}
			return flag2;
		}
	}
}
