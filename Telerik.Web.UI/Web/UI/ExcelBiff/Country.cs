using System;
using System.Text;

namespace Telerik.Web.UI.ExcelBiff
{
	/// <summary>
	/// COUNTRY: Default Country and WIN.INI Country (8Ch)
	/// This record contains localization information.
	/// </summary>
	// Token: 0x02000A7C RID: 2684
	internal sealed class Country : BaseBiffRecord, IRecord
	{
		// Token: 0x0600675B RID: 26459 RVA: 0x00182597 File Offset: 0x00180797
		public Country()
			: base(140)
		{
			base.Length = 4;
			this.iCountryDef = 1;
			this.iCountryWinIni = 1;
		}

		// Token: 0x0600675C RID: 26460 RVA: 0x001825BC File Offset: 0x001807BC
		public byte[] GetData()
		{
			int num;
			byte[] data = base.GetData(out num);
			byte[] array = BitConverter.GetBytes(this.iCountryDef);
			array.CopyTo(data, num);
			num += array.Length;
			array = BitConverter.GetBytes(this.iCountryWinIni);
			array.CopyTo(data, num);
			return data;
		}

		// Token: 0x0600675D RID: 26461 RVA: 0x00182604 File Offset: 0x00180804
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[COUNTRY]");
			stringBuilder.Append(base.ToString());
			stringBuilder.AppendFormat("iCountryDef={0};", this.iCountryDef);
			stringBuilder.AppendFormat("iCountryWinIni={0};", this.iCountryWinIni);
			stringBuilder.Append("[/COUNTRY]");
			return stringBuilder.ToString();
		}

		// Token: 0x04001A13 RID: 6675
		private const ushort type = 140;

		// Token: 0x04001A14 RID: 6676
		private const ushort length = 4;

		/// <summary>
		/// Default country index.
		/// The default country index, iCountryDef, is determined by the 
		/// localized version of Microsoft Excel that created the BIFF file. 
		/// For example, all BIFF files created by the U.S. version of 
		/// Microsoft Excel have iCountryDef = 1.
		/// </summary>
		// Token: 0x04001A15 RID: 6677
		private ushort iCountryDef;

		/// <summary>
		/// Country index from the Win.ini file.
		/// If Microsoft Excel for Windows created the BIFF file, 
		/// iCountryWinIni is equal to the index that corresponds to the 
		/// country setting in the Win.ini file.
		/// </summary>
		// Token: 0x04001A16 RID: 6678
		private ushort iCountryWinIni;
	}
}
