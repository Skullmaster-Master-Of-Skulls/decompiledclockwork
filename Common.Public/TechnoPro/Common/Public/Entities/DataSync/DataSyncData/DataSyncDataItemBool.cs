using System;

namespace TechnoPro.Common.Public.Entities.DataSync.DataSyncData
{
	// Token: 0x020003EC RID: 1004
	public class DataSyncDataItemBool : DataSyncDataItemBase
	{
		// Token: 0x06001ED9 RID: 7897 RVA: 0x00022403 File Offset: 0x00020603
		public DataSyncDataItemBool()
		{
		}

		// Token: 0x06001EDA RID: 7898 RVA: 0x0002264A File Offset: 0x0002084A
		public DataSyncDataItemBool(bool? b)
		{
			base.DataValue = b;
		}

		// Token: 0x17000CC2 RID: 3266
		// (get) Token: 0x06001EDB RID: 7899 RVA: 0x00022664 File Offset: 0x00020864
		public bool? Checked
		{
			get
			{
				bool flag = base.DataValue == null;
				bool? flag2;
				if (flag)
				{
					flag2 = null;
				}
				else
				{
					bool flag3 = base.DataValue is bool?;
					if (flag3)
					{
						flag2 = (bool?)base.DataValue;
					}
					else
					{
						bool flag4 = base.DataValue is bool;
						if (flag4)
						{
							flag2 = new bool?((bool)base.DataValue);
						}
						else
						{
							string text = base.DataValue.ToString().Trim();
							bool flag5 = text.Length < 1;
							if (flag5)
							{
								flag2 = null;
							}
							else
							{
								bool flag7;
								bool flag6 = bool.TryParse(text, out flag7);
								if (flag6)
								{
									flag2 = new bool?(flag7);
								}
								else
								{
									bool flag8 = "1trueyes".IndexOf(text.ToLower()) >= 0;
									if (flag8)
									{
										flag2 = new bool?(true);
									}
									else
									{
										bool flag9 = "0falseno".IndexOf(text.ToLower()) >= 0;
										if (flag9)
										{
											flag2 = new bool?(false);
										}
										else
										{
											flag2 = null;
										}
									}
								}
							}
						}
					}
				}
				return flag2;
			}
		}

		// Token: 0x17000CC3 RID: 3267
		// (get) Token: 0x06001EDC RID: 7900 RVA: 0x00022780 File Offset: 0x00020980
		public override bool HasValue
		{
			get
			{
				return this.Checked != null;
			}
		}

		// Token: 0x06001EDD RID: 7901 RVA: 0x0002279C File Offset: 0x0002099C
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
				DataSyncDataItemBool dataSyncDataItemBool = item.ConvertTo<DataSyncDataItemBool>();
				bool? @checked = this.Checked;
				bool? checked2 = dataSyncDataItemBool.Checked;
				bool flag3 = @checked == null && checked2 == null;
				if (flag3)
				{
					flag2 = true;
				}
				else
				{
					bool flag4 = @checked == null || checked2 == null;
					flag2 = !flag4 && @checked.Value == checked2.Value;
				}
			}
			return flag2;
		}
	}
}
