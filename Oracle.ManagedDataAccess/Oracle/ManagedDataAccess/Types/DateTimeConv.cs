using System;
using Oracle.ManagedDataAccess.Client;
using OracleInternal.Common;

namespace Oracle.ManagedDataAccess.Types
{
	// Token: 0x02000240 RID: 576
	internal static class DateTimeConv
	{
		// Token: 0x060014E3 RID: 5347 RVA: 0x000E1784 File Offset: 0x000DF984
		internal static DateTime GetDateTime(byte[] byteRep, OracleDbType oraType, int offset = 0, int length = -1)
		{
			if (ProviderConfig.m_bTraceLevelPrivate)
			{
				Trace.Write(OracleTraceLevel.Private, OracleTraceTag.Entry, new string[0]);
			}
			DateTime dateTime;
			try
			{
				if (oraType != OracleDbType.Date && oraType != OracleDbType.TimeStamp && oraType != OracleDbType.TimeStampLTZ && oraType != OracleDbType.TimeStampTZ)
				{
					throw new OracleTypeException(ResourceStringConstants.INT_ERR, new object[0]);
				}
				dateTime = DateTimeConv.ToDateTime(byteRep, oraType != OracleDbType.TimeStampTZ, offset, length);
			}
			catch (Exception ex)
			{
				OracleException.HandleError(OracleTraceLevel.Private, OracleTraceTag.Error, ex, null);
				throw;
			}
			finally
			{
				if (ProviderConfig.m_bTraceLevelPrivate)
				{
					Trace.Write(OracleTraceLevel.Private, OracleTraceTag.Exit, new string[0]);
				}
			}
			return dateTime;
		}

		// Token: 0x060014E4 RID: 5348 RVA: 0x000E1828 File Offset: 0x000DFA28
		internal static DateTime GetDateTime(byte[] byteRep, OraType oraType, int offset = 0, int length = -1)
		{
			if (ProviderConfig.m_bTraceLevelPrivate)
			{
				Trace.Write(OracleTraceLevel.Private, OracleTraceTag.Entry, new string[0]);
			}
			DateTime dateTime;
			try
			{
				if (oraType != OraType.ORA_DATE && oraType != OraType.ORA_TIMESTAMP && oraType != OraType.ORA_TIMESTAMP_DTY && oraType != OraType.ORA_TIMESTAMP_LTZ && oraType != OraType.ORA_TIMESTAMP_LTZ_DTY && oraType != OraType.ORA_TIMESTAMP_TZ && oraType != OraType.ORA_TIMESTAMP_TZ_DTY)
				{
					throw new OracleTypeException(ResourceStringConstants.INT_ERR, new object[0]);
				}
				dateTime = DateTimeConv.ToDateTime(byteRep, oraType != OraType.ORA_TIMESTAMP_TZ && oraType != OraType.ORA_TIMESTAMP_TZ_DTY, offset, length);
			}
			catch (Exception ex)
			{
				OracleException.HandleError(OracleTraceLevel.Private, OracleTraceTag.Error, ex, null);
				throw;
			}
			finally
			{
				if (ProviderConfig.m_bTraceLevelPrivate)
				{
					Trace.Write(OracleTraceLevel.Private, OracleTraceTag.Exit, new string[0]);
				}
			}
			return dateTime;
		}

		// Token: 0x060014E5 RID: 5349 RVA: 0x000E18FC File Offset: 0x000DFAFC
		internal static DateTime ToDateTime(byte[] byteRep, bool isNotTimeStampTZ, int offset, int length)
		{
			if (ProviderConfig.m_bTraceLevelPrivate)
			{
				Trace.Write(OracleTraceLevel.Private, OracleTraceTag.Entry, new string[0]);
			}
			DateTime dateTime3;
			try
			{
				if (length == -1 && byteRep != null)
				{
					length = byteRep.Length - offset;
				}
				int num = (int)((byteRep[offset] - 100) * 100 + (byteRep[1 + offset] - 100));
				int num2 = (int)(byteRep[2 + offset] & byte.MaxValue);
				int num3 = (int)(byteRep[3 + offset] & byte.MaxValue);
				int num4 = (int)((byteRep[4 + offset] & byte.MaxValue) - 1);
				int num5 = (int)((byteRep[5 + offset] & byte.MaxValue) - 1);
				int num6 = (int)((byteRep[6 + offset] & byte.MaxValue) - 1);
				DateTime dateTime;
				if (isNotTimeStampTZ)
				{
					int num7 = 0;
					int num8 = 0;
					if (length > 7)
					{
						num8 = (int)byteRep[7 + offset] << 24;
						num8 |= (int)byteRep[8 + offset] << 16;
						num8 |= (int)byteRep[9 + offset] << 8;
						num8 |= (int)(byteRep[10 + offset] & byte.MaxValue);
						num7 = num8 / 1000000;
						num8 %= 1000000;
					}
					dateTime = new DateTime(num, num2, num3, num4, num5, num6, num7);
					if (num8 > 0)
					{
						dateTime = dateTime.AddTicks((long)(num8 / 100));
					}
				}
				else
				{
					bool flag = true;
					DateTime? dateTime2 = null;
					if (num >= 1800)
					{
						dateTime2 = new DateTime?(new DateTime(num, num2, num3, num4, num5, num6));
					}
					int num9;
					int num10;
					int num11;
					bool flag2;
					TimeStamp.GetTimeZoneOffsetInfo(dateTime2, byteRep, out num9, out num10, out num11, out flag2, false, offset, length);
					int num12 = 1;
					if (num < 0)
					{
						num12 = -1;
					}
					if (num9 < 0 || num10 < 0)
					{
						flag = false;
					}
					num5 += num10;
					num4 += num9;
					if (!flag)
					{
						if (num5 < 0)
						{
							num5 += 60;
							num4--;
						}
						if (num4 < 0)
						{
							num4 += 24;
							num3--;
						}
						if (num3 < 1)
						{
							num3 += DateTime.DaysInMonth((num == 0) ? 4 : (num * num12), (num2 - 1 == 0) ? 12 : (num2 - 1));
							num2--;
						}
						if (num2 < 1)
						{
							num2 += 12;
							num--;
						}
						if (num < -4712)
						{
							throw new OverflowException();
						}
					}
					else
					{
						if (num5 > 59)
						{
							num5 -= 60;
							num4++;
						}
						if (num4 > 23)
						{
							num4 -= 24;
							num3++;
						}
						if (num3 > DateTime.DaysInMonth((num == 0) ? 4 : (num * num12), num2))
						{
							num3 -= DateTime.DaysInMonth((num == 0) ? 4 : (num * num12), num2);
							num2++;
						}
						if (num2 > 12)
						{
							num2 -= 12;
							num++;
						}
					}
					int num13 = 0;
					int num14 = 0;
					if (length > 7)
					{
						num14 = (int)byteRep[7 + offset] << 24;
						num14 |= (int)byteRep[8 + offset] << 16;
						num14 |= (int)byteRep[9 + offset] << 8;
						num14 |= (int)(byteRep[10 + offset] & byte.MaxValue);
						num13 = num14 / 1000000;
						num14 %= 1000000;
					}
					dateTime = new DateTime(num, num2, num3, num4, num5, num6, num13);
					if (num14 > 0)
					{
						dateTime = dateTime.AddTicks((long)(num14 / 100));
					}
				}
				dateTime3 = dateTime;
			}
			catch (Exception ex)
			{
				OracleException.HandleError(OracleTraceLevel.Private, OracleTraceTag.Error, ex, null);
				throw;
			}
			finally
			{
				if (ProviderConfig.m_bTraceLevelPrivate)
				{
					Trace.Write(OracleTraceLevel.Private, OracleTraceTag.Exit, new string[0]);
				}
			}
			return dateTime3;
		}
	}
}
