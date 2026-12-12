using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using EncryptionClassLibrary;
using UnivOleDb;

namespace ClockWorkAPI.DynamicDataItem
{
	// Token: 0x0200006F RID: 111
	public class DataItemPsList : List<DataItemPs>
	{
		// Token: 0x060005D1 RID: 1489 RVA: 0x0001E7D0 File Offset: 0x0001D7D0
		public DataItemPsList(int personId, int screenNum, UnivDataAdapter da, TripleDESEncryptionClass tripleDES)
		{
			this.personId = personId;
			this.screenNum = screenNum;
			string text = "SELECT    ad.dataid,ad.personid,ad.controlid,ad.controlcaption,ad.valtext\r\n            ,ad.valint,ad.valbytes,ad.valdate,ad.valimage\r\n            ,ad.setting1,ad.setting2,ad.setting3,ad.setting4,ad.defaultvalue\r\n            ,ad.controlcode,ad.valbytesisencrypted\r\n            ,dsc.ordernum\r\nFROM        perstudentdata2 ad LEFT JOIN dynamiccontrols dc ON dc.controlid=ad.controlid\r\n            LEFT JOIN dynamicscreencontrols dsc ON dsc.controlid=dc.controlid\r\nWHERE       ad.personid=@pid\r\n            AND dsc.screennum=@screennum\r\nORDER BY ordernum";
			da.SelectCommand.CommandText = text;
			da.SelectCommand.Parameters.Clear();
			da.SelectCommand.Parameters.Add("@pid", personId);
			da.SelectCommand.Parameters.Add("@screennum", screenNum);
			DataTable dataTable = new DataTable();
			da.Fill(dataTable);
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				int num = (int)dataRow["controlid"];
				string text2 = dataRow["controlcaption"].ToString();
				int num2 = (int)dataRow["dataid"];
				int num3 = (int)dataRow["controlcode"];
				bool flag = Convert.ToBoolean(dataRow["valbytesisencrypted"]);
				byte[] array = ((dataRow["valbytes"] == DBNull.Value) ? new byte[0] : ((byte[])dataRow["valbytes"]));
				byte[] array2 = ((dataRow["valimage"] == DBNull.Value) ? new byte[0] : ((byte[])dataRow["valimage"]));
				string text3 = dataRow["valtext"].ToString();
				DataItemPs dataItemPs = new DataItemPs(da, tripleDES, num2, num, text2, num3, text3, flag, array, array2);
				base.Add(dataItemPs);
			}
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x0001E9B8 File Offset: 0x0001D9B8
		public string GetSummaryHtml()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<ul>");
			foreach (DataItemPs dataItemPs in this)
			{
				stringBuilder.Append("<li>");
				stringBuilder.Append(dataItemPs.ToStringHtml());
				stringBuilder.Append("</li>");
			}
			stringBuilder.Append("</ul>");
			return stringBuilder.ToString();
		}

		// Token: 0x040002FB RID: 763
		private int personId;

		// Token: 0x040002FC RID: 764
		private int screenNum = 0;
	}
}
