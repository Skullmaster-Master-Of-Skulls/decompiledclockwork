using System;
using System.Text;

namespace Telerik.Web.UI.ExcelBiff
{
	/// <summary>
	/// NAME: Defined Name (18h)
	/// The NAME record describes a defined name in the workbook.
	/// The NAME record stores two types of names: global names and local names. 
	/// A global name is defined for an entire workbook, and a local name is 
	/// defined on a single sheet. For example, MyName is a global name, whereas 
	/// Sheet1!MyName is a local name.
	/// </summary>
	// Token: 0x02000AC0 RID: 2752
	internal sealed class Name : BaseBiffRecord, IRecord
	{
		// Token: 0x0600683B RID: 26683 RVA: 0x001864D8 File Offset: 0x001846D8
		public Name(string nameValue, ushort externSheetIndex, ushort row, ushort col)
			: base(24)
		{
			this.cch = (byte)nameValue.Length;
			this.cce = 7;
			this.unicodeByte = 1;
			UnicodeEncoding unicodeEncoding = new UnicodeEncoding();
			this.rgch = unicodeEncoding.GetBytes(nameValue);
			this.rgce = new byte[7];
			this.rgce[0] = 58;
			int num = 1;
			byte[] array = BitConverter.GetBytes(externSheetIndex);
			array.CopyTo(this.rgce, num);
			num += array.Length;
			array = BitConverter.GetBytes(row);
			array.CopyTo(this.rgce, num);
			num += array.Length;
			array = BitConverter.GetBytes(col);
			array.CopyTo(this.rgce, num);
			base.Length = (ushort)(22 + this.rgch.Length);
		}

		// Token: 0x0600683C RID: 26684 RVA: 0x00186590 File Offset: 0x00184790
		public Name(ushort externSheetIndex, ushort sheetIndex, ushort firstRow, ushort lastRow)
			: base(24)
		{
			this.grbit = 32;
			this.cch = 1;
			this.cce = 11;
			this.itab = sheetIndex;
			this.unicodeByte = 0;
			this.rgch = new byte[] { 7 };
			this.rgce = new byte[11];
			this.rgce[0] = 59;
			int num = 1;
			byte[] array = BitConverter.GetBytes(externSheetIndex);
			array.CopyTo(this.rgce, num);
			num += array.Length;
			array = BitConverter.GetBytes(firstRow);
			array.CopyTo(this.rgce, num);
			num += array.Length;
			array = BitConverter.GetBytes(lastRow);
			array.CopyTo(this.rgce, num);
			num += array.Length;
			ushort num2 = 0;
			array = BitConverter.GetBytes(num2);
			array.CopyTo(this.rgce, num);
			num += array.Length;
			num2 = 255;
			array = BitConverter.GetBytes(num2);
			array.CopyTo(this.rgce, num);
			base.Length = 27;
		}

		// Token: 0x0600683D RID: 26685 RVA: 0x00186684 File Offset: 0x00184884
		public byte[] GetData()
		{
			int num;
			byte[] data = base.GetData(out num);
			byte[] array = BitConverter.GetBytes(this.grbit);
			array.CopyTo(data, num);
			num += array.Length;
			data[num] = this.chKey;
			num++;
			data[num] = this.cch;
			num++;
			array = BitConverter.GetBytes(this.cce);
			array.CopyTo(data, num);
			num += array.Length;
			array = BitConverter.GetBytes(this.ixals);
			array.CopyTo(data, num);
			num += array.Length;
			array = BitConverter.GetBytes(this.itab);
			array.CopyTo(data, num);
			num += array.Length;
			data[num] = this.cchCustMenu;
			num++;
			data[num] = this.cchDescription;
			num++;
			data[num] = this.lcchHelpTopic;
			num++;
			data[num] = this.cchStatusText;
			num++;
			data[num] = this.unicodeByte;
			num++;
			this.rgch.CopyTo(data, num);
			num += this.rgch.Length;
			this.rgce.CopyTo(data, num);
			return data;
		}

		// Token: 0x0600683E RID: 26686 RVA: 0x00186784 File Offset: 0x00184984
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[NAME]");
			stringBuilder.Append(base.ToString());
			stringBuilder.AppendFormat("grbit=0x{0:x4};", this.grbit);
			stringBuilder.AppendFormat("chKey={0};", this.chKey);
			stringBuilder.AppendFormat("cch={0};", this.cch);
			stringBuilder.AppendFormat("cce={0};", this.cce);
			stringBuilder.AppendFormat("ixals={0};", this.ixals);
			stringBuilder.AppendFormat("itab={0};", this.itab);
			stringBuilder.AppendFormat("cchCustMenu=0x{0:x2};", this.cchCustMenu);
			stringBuilder.AppendFormat("cchDescription=0x{0:x2};", this.cchDescription);
			stringBuilder.AppendFormat("lcchHelpTopic=0x{0:x2};", this.lcchHelpTopic);
			stringBuilder.AppendFormat("cchStatusText=0x{0:x2};", this.cchStatusText);
			stringBuilder.AppendFormat("unicodeByte=0x{0:x2};", this.unicodeByte);
			stringBuilder.AppendFormat("rgch.Length={0};", this.rgch.Length);
			stringBuilder.AppendFormat("rgce.Length={0};", this.rgce.Length);
			stringBuilder.Append("[/NAME]");
			return stringBuilder.ToString();
		}

		// Token: 0x04001B61 RID: 7009
		private const ushort type = 24;

		// Token: 0x04001B62 RID: 7010
		private const ushort descriptionLength = 7;

		// Token: 0x04001B63 RID: 7011
		private const ushort builtInDescriptionLength = 11;

		// Token: 0x04001B64 RID: 7012
		private const byte ptgRef3D = 58;

		// Token: 0x04001B65 RID: 7013
		private const byte ptgArea3D = 59;

		/// <summary>
		/// Option flags
		/// </summary>
		// Token: 0x04001B66 RID: 7014
		private ushort grbit;

		/// <summary>
		/// Keyboard shortcut
		/// </summary>
		// Token: 0x04001B67 RID: 7015
		private byte chKey;

		/// <summary>
		/// Length of the name text
		/// </summary>
		// Token: 0x04001B68 RID: 7016
		private byte cch;

		/// <summary>
		/// Length of the name definition
		/// </summary>
		// Token: 0x04001B69 RID: 7017
		private ushort cce;

		/// <summary>
		/// Index to the sheet that contains this name, if the name is a local 
		/// name. The ixals field in the NAME record will be nonzero for local 
		/// names and will index the list of EXTERNSHEET records for the sheets 
		/// in the workbook. The following field, itab, is equal to ixals.
		/// </summary>
		// Token: 0x04001B6A RID: 7018
		private ushort ixals;

		/// <summary>
		/// This field is equal to ixals.
		/// </summary>
		// Token: 0x04001B6B RID: 7019
		private ushort itab;

		/// <summary>
		/// Length of the custom menu text
		/// </summary>
		// Token: 0x04001B6C RID: 7020
		private byte cchCustMenu;

		/// <summary>
		/// Length of the description text
		/// </summary>
		// Token: 0x04001B6D RID: 7021
		private byte cchDescription;

		/// <summary>
		/// Length of the help topic text
		/// </summary>
		// Token: 0x04001B6E RID: 7022
		private byte lcchHelpTopic;

		/// <summary>
		/// Length of the status bar text
		/// </summary>
		// Token: 0x04001B6F RID: 7023
		private byte cchStatusText;

		/// <summary>
		/// Unicode Flag
		/// 0 = Compressed
		/// 1 = Uncompressed
		/// </summary>
		// Token: 0x04001B70 RID: 7024
		private byte unicodeByte;

		/// <summary>
		/// Name text
		/// </summary>
		// Token: 0x04001B71 RID: 7025
		private byte[] rgch;

		/// <summary>
		/// Name definition
		/// </summary>
		// Token: 0x04001B72 RID: 7026
		private byte[] rgce;
	}
}
