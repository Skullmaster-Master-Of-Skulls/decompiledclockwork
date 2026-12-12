using System;
using System.Data.Common;
using System.Diagnostics;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace System.Data.SqlTypes
{
	/// <summary>Represents a numeric value between - 10^38 +1 and 10^38 - 1, with fixed precision and scale.</summary>
	// Token: 0x0200015A RID: 346
	[XmlSchemaProvider("GetXsdType")]
	[Serializable]
	public struct SqlDecimal : INullable, IComparable, IXmlSerializable
	{
		// Token: 0x060014C7 RID: 5319 RVA: 0x0009EB74 File Offset: 0x0009DF74
		private byte CalculatePrecision()
		{
			int num;
			uint[] array;
			uint num2;
			if (this.m_data4 != 0U)
			{
				num = 33;
				array = SqlDecimal.DecimalHelpersHiHi;
				num2 = this.m_data4;
			}
			else if (this.m_data3 != 0U)
			{
				num = 24;
				array = SqlDecimal.DecimalHelpersHi;
				num2 = this.m_data3;
			}
			else if (this.m_data2 != 0U)
			{
				num = 15;
				array = SqlDecimal.DecimalHelpersMid;
				num2 = this.m_data2;
			}
			else
			{
				num = 5;
				array = SqlDecimal.DecimalHelpersLo;
				num2 = this.m_data1;
			}
			if (num2 < array[num])
			{
				num -= 2;
				if (num2 < array[num])
				{
					num -= 2;
					if (num2 < array[num])
					{
						num--;
					}
					else
					{
						num++;
					}
				}
				else
				{
					num++;
				}
			}
			else
			{
				num += 2;
				if (num2 < array[num])
				{
					num--;
				}
				else
				{
					num++;
				}
			}
			if (num2 >= array[num])
			{
				num++;
				if (num == 37 && num2 >= array[num])
				{
					num++;
				}
			}
			byte b = (byte)(num + 1);
			if (b > 1 && this.VerifyPrecision(b - 1))
			{
				b -= 1;
			}
			return Math.Max(b, this.m_bScale);
		}

		// Token: 0x060014C8 RID: 5320 RVA: 0x0009EC60 File Offset: 0x0009E060
		private bool VerifyPrecision(byte precision)
		{
			int num = (int)(checked(precision - 1));
			if (this.m_data4 < SqlDecimal.DecimalHelpersHiHi[num])
			{
				return true;
			}
			if (this.m_data4 == SqlDecimal.DecimalHelpersHiHi[num])
			{
				if (this.m_data3 < SqlDecimal.DecimalHelpersHi[num])
				{
					return true;
				}
				if (this.m_data3 == SqlDecimal.DecimalHelpersHi[num])
				{
					if (this.m_data2 < SqlDecimal.DecimalHelpersMid[num])
					{
						return true;
					}
					if (this.m_data2 == SqlDecimal.DecimalHelpersMid[num] && this.m_data1 < SqlDecimal.DecimalHelpersLo[num])
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060014C9 RID: 5321 RVA: 0x0009ECE4 File Offset: 0x0009E0E4
		private SqlDecimal(bool fNull)
		{
			this.m_bLen = (this.m_bPrec = (this.m_bScale = 0));
			this.m_bStatus = 0;
			this.m_data1 = (this.m_data2 = (this.m_data3 = (this.m_data4 = 0U)));
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure using the supplied <see cref="T:System.Decimal" /> value.</summary>
		/// <param name="value">The <see cref="T:System.Decimal" /> value to be stored as a <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		// Token: 0x060014CA RID: 5322 RVA: 0x0009ED34 File Offset: 0x0009E134
		public SqlDecimal(decimal value)
		{
			this.m_bStatus = 1;
			int[] bits = decimal.GetBits(value);
			uint num = (uint)bits[3];
			this.m_data1 = (uint)bits[0];
			this.m_data2 = (uint)bits[1];
			this.m_data3 = (uint)bits[2];
			this.m_data4 = 0U;
			this.m_bStatus |= (((num & 2147483648U) == 2147483648U) ? 2 : 0);
			if (this.m_data3 != 0U)
			{
				this.m_bLen = 3;
			}
			else if (this.m_data2 != 0U)
			{
				this.m_bLen = 2;
			}
			else
			{
				this.m_bLen = 1;
			}
			this.m_bScale = (byte)((int)(num & 16711680U) >> 16);
			this.m_bPrec = 0;
			this.m_bPrec = this.CalculatePrecision();
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure using the supplied integer value.</summary>
		/// <param name="value">The supplied integer value which will the used as the value of the new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		// Token: 0x060014CB RID: 5323 RVA: 0x0009EDE4 File Offset: 0x0009E1E4
		public SqlDecimal(int value)
		{
			this.m_bStatus = 1;
			uint num = (uint)value;
			if (value < 0)
			{
				this.m_bStatus |= 2;
				if (value != -2147483648)
				{
					num = (uint)(-(uint)value);
				}
			}
			this.m_data1 = num;
			this.m_data2 = (this.m_data3 = (this.m_data4 = 0U));
			this.m_bLen = 1;
			this.m_bPrec = SqlDecimal.BGetPrecUI4(this.m_data1);
			this.m_bScale = 0;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure using the supplied long integer value.</summary>
		/// <param name="value">The supplied long integer value which will the used as the value of the new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		// Token: 0x060014CC RID: 5324 RVA: 0x0009EE58 File Offset: 0x0009E258
		public SqlDecimal(long value)
		{
			this.m_bStatus = 1;
			ulong num = (ulong)value;
			if (value < 0L)
			{
				this.m_bStatus |= 2;
				if (value != -9223372036854775808L)
				{
					num = (ulong)(-(ulong)value);
				}
			}
			this.m_data1 = (uint)num;
			this.m_data2 = (uint)(num >> 32);
			this.m_data3 = (this.m_data4 = 0U);
			this.m_bLen = ((this.m_data2 == 0U) ? 1 : 2);
			this.m_bPrec = SqlDecimal.BGetPrecUI8(num);
			this.m_bScale = 0;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure using the supplied parameters.</summary>
		/// <param name="bPrecision">The maximum number of digits that can be used to represent the <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> property of the new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <param name="bScale">The number of decimal places to which the <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> property will be resolved for the new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <param name="fPositive">A Boolean value that indicates whether the new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure represents a positive or negative number.</param>
		/// <param name="bits">The 128-bit unsigned integer that provides the value of the new <see cref="T:System.Data.SqlTypes.SqlDecimal" />.</param>
		// Token: 0x060014CD RID: 5325 RVA: 0x0009EEDC File Offset: 0x0009E2DC
		public SqlDecimal(byte bPrecision, byte bScale, bool fPositive, int[] bits)
		{
			SqlDecimal.CheckValidPrecScale(bPrecision, bScale);
			if (bits == null)
			{
				throw new ArgumentNullException("bits");
			}
			if (bits.Length != 4)
			{
				throw new ArgumentException(SQLResource.InvalidArraySizeMessage, "bits");
			}
			this.m_bPrec = bPrecision;
			this.m_bScale = bScale;
			this.m_data1 = (uint)bits[0];
			this.m_data2 = (uint)bits[1];
			this.m_data3 = (uint)bits[2];
			this.m_data4 = (uint)bits[3];
			this.m_bLen = 1;
			for (int i = 3; i >= 0; i--)
			{
				if (bits[i] != 0)
				{
					this.m_bLen = (byte)(i + 1);
					break;
				}
			}
			this.m_bStatus = 1;
			if (!fPositive)
			{
				this.m_bStatus |= 2;
			}
			if (this.FZero())
			{
				this.SetPositive();
			}
			if (bPrecision < this.CalculatePrecision())
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure using the supplied parameters.</summary>
		/// <param name="bPrecision">The maximum number of digits that can be used to represent the <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> property of the new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <param name="bScale">The number of decimal places to which the <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> property will be resolved for the new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <param name="fPositive">A Boolean value that indicates whether the new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure represents a positive or negative number.</param>
		/// <param name="data1">An 32-bit unsigned integer which will be combined with data2, data3, and data4 to make up the 128-bit unsigned integer that represents the new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structures value.</param>
		/// <param name="data2">An 32-bit unsigned integer which will be combined with data1, data3, and data4 to make up the 128-bit unsigned integer that represents the new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structures value.</param>
		/// <param name="data3">An 32-bit unsigned integer which will be combined with data1, data2, and data4 to make up the 128-bit unsigned integer that represents the new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structures value.</param>
		/// <param name="data4">An 32-bit unsigned integer which will be combined with data1, data2, and data3 to make up the 128-bit unsigned integer that represents the new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structures value.</param>
		// Token: 0x060014CE RID: 5326 RVA: 0x0009EFAC File Offset: 0x0009E3AC
		public SqlDecimal(byte bPrecision, byte bScale, bool fPositive, int data1, int data2, int data3, int data4)
		{
			SqlDecimal.CheckValidPrecScale(bPrecision, bScale);
			this.m_bPrec = bPrecision;
			this.m_bScale = bScale;
			this.m_data1 = (uint)data1;
			this.m_data2 = (uint)data2;
			this.m_data3 = (uint)data3;
			this.m_data4 = (uint)data4;
			this.m_bLen = 1;
			if (data4 == 0)
			{
				if (data3 == 0)
				{
					if (data2 == 0)
					{
						this.m_bLen = 1;
					}
					else
					{
						this.m_bLen = 2;
					}
				}
				else
				{
					this.m_bLen = 3;
				}
			}
			else
			{
				this.m_bLen = 4;
			}
			this.m_bStatus = 1;
			if (!fPositive)
			{
				this.m_bStatus |= 2;
			}
			if (this.FZero())
			{
				this.SetPositive();
			}
			if (bPrecision < this.CalculatePrecision())
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure using the supplied double parameter.</summary>
		/// <param name="dVal">A double, representing the value for the new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		// Token: 0x060014CF RID: 5327 RVA: 0x0009F060 File Offset: 0x0009E460
		public SqlDecimal(double dVal)
		{
			this = new SqlDecimal(false);
			this.m_bStatus = 1;
			if (dVal < 0.0)
			{
				dVal = -dVal;
				this.m_bStatus |= 2;
			}
			if (dVal >= 1E+38)
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			double num = Math.Floor(dVal);
			double num2 = dVal - num;
			this.m_bPrec = 38;
			this.m_bLen = 1;
			if (num > 0.0)
			{
				dVal = Math.Floor(num / 4294967296.0);
				this.m_data1 = (uint)(num - dVal * 4294967296.0);
				num = dVal;
				if (num > 0.0)
				{
					dVal = Math.Floor(num / 4294967296.0);
					this.m_data2 = (uint)(num - dVal * 4294967296.0);
					num = dVal;
					this.m_bLen += 1;
					if (num > 0.0)
					{
						dVal = Math.Floor(num / 4294967296.0);
						this.m_data3 = (uint)(num - dVal * 4294967296.0);
						num = dVal;
						this.m_bLen += 1;
						if (num > 0.0)
						{
							dVal = Math.Floor(num / 4294967296.0);
							this.m_data4 = (uint)(num - dVal * 4294967296.0);
							this.m_bLen += 1;
						}
					}
				}
			}
			uint num3 = (uint)(this.FZero() ? 0 : this.CalculatePrecision());
			if (num3 > 17U)
			{
				uint num4 = num3 - 17U;
				uint num5;
				do
				{
					num5 = this.DivByULong(10U);
					num4 -= 1U;
				}
				while (num4 > 0U);
				num4 = num3 - 17U;
				if (num5 >= 5U)
				{
					this.AddULong(1U);
					num3 = (uint)this.CalculatePrecision() + num4;
				}
				do
				{
					this.MultByULong(10U);
					num4 -= 1U;
				}
				while (num4 > 0U);
			}
			this.m_bScale = (byte)((num3 < 17U) ? (17U - num3) : 0U);
			this.m_bPrec = (byte)(num3 + (uint)this.m_bScale);
			if (this.m_bScale > 0)
			{
				num3 = (uint)this.m_bScale;
				do
				{
					uint num6 = ((num3 >= 9U) ? 9U : num3);
					num2 *= SqlDecimal.x_rgulShiftBase[(int)(num6 - 1U)];
					num3 -= num6;
					this.MultByULong(SqlDecimal.x_rgulShiftBase[(int)(num6 - 1U)]);
					this.AddULong((uint)num2);
					num2 -= Math.Floor(num2);
				}
				while (num3 > 0U);
			}
			if (num2 >= 0.5)
			{
				this.AddULong(1U);
			}
			if (this.FZero())
			{
				this.SetPositive();
			}
		}

		// Token: 0x060014D0 RID: 5328 RVA: 0x0009F2C4 File Offset: 0x0009E6C4
		private SqlDecimal(uint[] rglData, byte bLen, byte bPrec, byte bScale, bool fPositive)
		{
			SqlDecimal.CheckValidPrecScale(bPrec, bScale);
			this.m_bLen = bLen;
			this.m_bPrec = bPrec;
			this.m_bScale = bScale;
			this.m_data1 = rglData[0];
			this.m_data2 = rglData[1];
			this.m_data3 = rglData[2];
			this.m_data4 = rglData[3];
			this.m_bStatus = 1;
			if (!fPositive)
			{
				this.m_bStatus |= 2;
			}
			if (this.FZero())
			{
				this.SetPositive();
			}
		}

		/// <summary>Indicates whether this <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure is null.</summary>
		/// <returns>
		///   <see langword="true" /> if this <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure is null. Otherwise, <see langword="false" />.</returns>
		// Token: 0x17000315 RID: 789
		// (get) Token: 0x060014D1 RID: 5329 RVA: 0x0009F33C File Offset: 0x0009E73C
		public bool IsNull
		{
			get
			{
				return (this.m_bStatus & 1) == 0;
			}
		}

		/// <summary>Gets the value of the <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure. This property is read-only.</summary>
		/// <returns>A number in the range -79,228,162,514,264,337,593,543,950,335 through 79,228,162,514,162,514,264,337,593,543,950,335.</returns>
		// Token: 0x17000316 RID: 790
		// (get) Token: 0x060014D2 RID: 5330 RVA: 0x0009F354 File Offset: 0x0009E754
		public decimal Value
		{
			get
			{
				return this.ToDecimal();
			}
		}

		/// <summary>Indicates whether the <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> of this <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure is greater than zero.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> is assigned to null. Otherwise, <see langword="false" />.</returns>
		// Token: 0x17000317 RID: 791
		// (get) Token: 0x060014D3 RID: 5331 RVA: 0x0009F368 File Offset: 0x0009E768
		public bool IsPositive
		{
			get
			{
				if (this.IsNull)
				{
					throw new SqlNullValueException();
				}
				return (this.m_bStatus & 2) == 0;
			}
		}

		// Token: 0x060014D4 RID: 5332 RVA: 0x0009F390 File Offset: 0x0009E790
		private void SetPositive()
		{
			this.m_bStatus &= 253;
		}

		// Token: 0x060014D5 RID: 5333 RVA: 0x0009F3B0 File Offset: 0x0009E7B0
		private void SetSignBit(bool fPositive)
		{
			this.m_bStatus = (fPositive ? (this.m_bStatus & 253) : (this.m_bStatus | 2));
		}

		/// <summary>Gets the maximum number of digits used to represent the <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> property.</summary>
		/// <returns>The maximum number of digits used to represent the <see langword="Value" /> of this <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</returns>
		// Token: 0x17000318 RID: 792
		// (get) Token: 0x060014D6 RID: 5334 RVA: 0x0009F3E0 File Offset: 0x0009E7E0
		public byte Precision
		{
			get
			{
				if (this.IsNull)
				{
					throw new SqlNullValueException();
				}
				return this.m_bPrec;
			}
		}

		/// <summary>Gets the number of decimal places to which <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> is resolved.</summary>
		/// <returns>The number of decimal places to which the <see langword="Value" /> property is resolved.</returns>
		// Token: 0x17000319 RID: 793
		// (get) Token: 0x060014D7 RID: 5335 RVA: 0x0009F404 File Offset: 0x0009E804
		public byte Scale
		{
			get
			{
				if (this.IsNull)
				{
					throw new SqlNullValueException();
				}
				return this.m_bScale;
			}
		}

		/// <summary>Gets the binary representation of this <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure as an array of integers.</summary>
		/// <returns>An array of integers that contains the binary representation of this <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</returns>
		// Token: 0x1700031A RID: 794
		// (get) Token: 0x060014D8 RID: 5336 RVA: 0x0009F428 File Offset: 0x0009E828
		public int[] Data
		{
			get
			{
				if (this.IsNull)
				{
					throw new SqlNullValueException();
				}
				return new int[]
				{
					(int)this.m_data1,
					(int)this.m_data2,
					(int)this.m_data3,
					(int)this.m_data4
				};
			}
		}

		/// <summary>Gets the binary representation of the value of this <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure as an array of bytes.</summary>
		/// <returns>An array of bytes that contains the binary representation of the <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure's value.</returns>
		// Token: 0x1700031B RID: 795
		// (get) Token: 0x060014D9 RID: 5337 RVA: 0x0009F470 File Offset: 0x0009E870
		public byte[] BinData
		{
			get
			{
				if (this.IsNull)
				{
					throw new SqlNullValueException();
				}
				int num = (int)this.m_data1;
				int num2 = (int)this.m_data2;
				int num3 = (int)this.m_data3;
				int num4 = (int)this.m_data4;
				byte[] array = new byte[16];
				array[0] = (byte)(num & 255);
				num >>= 8;
				array[1] = (byte)(num & 255);
				num >>= 8;
				array[2] = (byte)(num & 255);
				num >>= 8;
				array[3] = (byte)(num & 255);
				array[4] = (byte)(num2 & 255);
				num2 >>= 8;
				array[5] = (byte)(num2 & 255);
				num2 >>= 8;
				array[6] = (byte)(num2 & 255);
				num2 >>= 8;
				array[7] = (byte)(num2 & 255);
				array[8] = (byte)(num3 & 255);
				num3 >>= 8;
				array[9] = (byte)(num3 & 255);
				num3 >>= 8;
				array[10] = (byte)(num3 & 255);
				num3 >>= 8;
				array[11] = (byte)(num3 & 255);
				array[12] = (byte)(num4 & 255);
				num4 >>= 8;
				array[13] = (byte)(num4 & 255);
				num4 >>= 8;
				array[14] = (byte)(num4 & 255);
				num4 >>= 8;
				array[15] = (byte)(num4 & 255);
				return array;
			}
		}

		/// <summary>Converts this <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure to <see cref="T:System.String" />.</summary>
		/// <returns>A new <see cref="T:System.String" /> object that contains the string representation of the <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure's <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> property.</returns>
		// Token: 0x060014DA RID: 5338 RVA: 0x0009F5A4 File Offset: 0x0009E9A4
		public override string ToString()
		{
			if (this.IsNull)
			{
				return SQLResource.NullString;
			}
			uint[] array = new uint[] { this.m_data1, this.m_data2, this.m_data3, this.m_data4 };
			int bLen = (int)this.m_bLen;
			char[] array2 = new char[39];
			int i = 0;
			while (bLen > 1 || array[0] != 0U)
			{
				uint num;
				SqlDecimal.MpDiv1(array, ref bLen, 10U, out num);
				array2[i++] = SqlDecimal.ChFromDigit(num);
			}
			while (i <= (int)this.m_bScale)
			{
				array2[i++] = SqlDecimal.ChFromDigit(0U);
			}
			int num2 = 0;
			int num3 = 0;
			if (this.m_bScale > 0)
			{
				num2 = 1;
			}
			char[] array3;
			if (this.IsPositive)
			{
				array3 = new char[num2 + i];
			}
			else
			{
				array3 = new char[num2 + i + 1];
				array3[num3++] = '-';
			}
			while (i > 0)
			{
				if (i-- == (int)this.m_bScale)
				{
					array3[num3++] = '.';
				}
				array3[num3++] = array2[i];
			}
			return new string(array3);
		}

		/// <summary>Converts the <see cref="T:System.String" /> representation of a number to its <see cref="T:System.Data.SqlTypes.SqlDecimal" /> equivalent.</summary>
		/// <param name="s">The <see langword="String" /> to be parsed.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> equivalent to the value that is contained in the specified <see cref="T:System.String" />.</returns>
		// Token: 0x060014DB RID: 5339 RVA: 0x0009F6A4 File Offset: 0x0009EAA4
		public static SqlDecimal Parse(string s)
		{
			if (s == null)
			{
				throw new ArgumentNullException("s");
			}
			if (s == SQLResource.NullString)
			{
				return SqlDecimal.Null;
			}
			SqlDecimal @null = SqlDecimal.Null;
			char[] array = s.ToCharArray();
			int num = array.Length;
			int num2 = -1;
			int num3 = 0;
			@null.m_bPrec = 1;
			@null.m_bScale = 0;
			@null.SetToZero();
			while (num != 0 && array[num - 1] == ' ')
			{
				num--;
			}
			if (num == 0)
			{
				throw new FormatException(SQLResource.FormatMessage);
			}
			while (array[num3] == ' ')
			{
				num3++;
				num--;
			}
			if (array[num3] == '-')
			{
				@null.SetSignBit(false);
				num3++;
				num--;
			}
			else
			{
				@null.SetSignBit(true);
				if (array[num3] == '+')
				{
					num3++;
					num--;
				}
			}
			while (num > 2 && array[num3] == '0')
			{
				num3++;
				num--;
			}
			if (2 == num && '0' == array[num3] && '.' == array[num3 + 1])
			{
				array[num3] = '.';
				array[num3 + 1] = '0';
			}
			if (num == 0 || num > 39)
			{
				throw new FormatException(SQLResource.FormatMessage);
			}
			while (num > 1 && array[num3] == '0')
			{
				num3++;
				num--;
			}
			int i;
			for (i = 0; i < num; i++)
			{
				char c = array[num3];
				num3++;
				if (c >= '0' && c <= '9')
				{
					c -= '0';
					@null.MultByULong(10U);
					@null.AddULong((uint)c);
				}
				else
				{
					if (c != '.' || num2 >= 0)
					{
						throw new FormatException(SQLResource.FormatMessage);
					}
					num2 = i;
				}
			}
			if (num2 < 0)
			{
				@null.m_bPrec = (byte)i;
				@null.m_bScale = 0;
			}
			else
			{
				@null.m_bPrec = (byte)(i - 1);
				@null.m_bScale = (byte)((int)@null.m_bPrec - num2);
			}
			if (@null.m_bPrec > 38)
			{
				throw new FormatException(SQLResource.FormatMessage);
			}
			if (@null.m_bPrec == 0)
			{
				throw new FormatException(SQLResource.FormatMessage);
			}
			if (@null.FZero())
			{
				@null.SetPositive();
			}
			return @null;
		}

		/// <summary>Returns the a double equal to the contents of the <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> property of this instance.</summary>
		/// <returns>The decimal representation of the <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> property.</returns>
		// Token: 0x060014DC RID: 5340 RVA: 0x0009F884 File Offset: 0x0009EC84
		public double ToDouble()
		{
			if (this.IsNull)
			{
				throw new SqlNullValueException();
			}
			double num = this.m_data4;
			num = num * 4294967296.0 + this.m_data3;
			num = num * 4294967296.0 + this.m_data2;
			num = num * 4294967296.0 + this.m_data1;
			num /= Math.Pow(10.0, (double)this.m_bScale);
			if (!this.IsPositive)
			{
				return -num;
			}
			return num;
		}

		// Token: 0x060014DD RID: 5341 RVA: 0x0009F918 File Offset: 0x0009ED18
		private decimal ToDecimal()
		{
			if (this.IsNull)
			{
				throw new SqlNullValueException();
			}
			if (this.m_data4 != 0U || this.m_bScale > 28)
			{
				throw new OverflowException(SQLResource.ConversionOverflowMessage);
			}
			return new decimal((int)this.m_data1, (int)this.m_data2, (int)this.m_data3, !this.IsPositive, this.m_bScale);
		}

		/// <summary>Converts the <see cref="T:System.Decimal" /> value to <see cref="T:System.Data.SqlTypes.SqlDecimal" />.</summary>
		/// <param name="x">The <see cref="T:System.Decimal" /> value to be converted.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure whose <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> property equals the value of the <see langword="Decimal" /> parameter.</returns>
		// Token: 0x060014DE RID: 5342 RVA: 0x0009F978 File Offset: 0x0009ED78
		public static implicit operator SqlDecimal(decimal x)
		{
			return new SqlDecimal(x);
		}

		/// <summary>Converts the <see cref="T:System.Double" /> parameter to <see cref="T:System.Data.SqlTypes.SqlDecimal" />.</summary>
		/// <param name="x">The <see cref="T:System.Double" /> structure to be converted.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure whose value equals the value of the <see cref="T:System.Double" /> parameter.</returns>
		// Token: 0x060014DF RID: 5343 RVA: 0x0009F98C File Offset: 0x0009ED8C
		public static explicit operator SqlDecimal(double x)
		{
			return new SqlDecimal(x);
		}

		/// <summary>Converts the supplied <see cref="T:System.Int64" /> structure to <see cref="T:System.Data.SqlTypes.SqlDecimal" />.</summary>
		/// <param name="x">The <see cref="T:System.Int64" /> structure to be converted.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure whose <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> property equals the value of the <see cref="T:System.Int64" /> parameter.</returns>
		// Token: 0x060014E0 RID: 5344 RVA: 0x0009F9A0 File Offset: 0x0009EDA0
		public static implicit operator SqlDecimal(long x)
		{
			return new SqlDecimal(new decimal(x));
		}

		/// <summary>Converts the <see cref="T:System.Data.SqlTypes.SqlDecimal" /> parameter to <see cref="T:System.Decimal" />.</summary>
		/// <param name="x">The <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure to be converted.</param>
		/// <returns>A new <see langword="Decimal" /> structure whose value equals the <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlDecimal" /> parameter.</returns>
		// Token: 0x060014E1 RID: 5345 RVA: 0x0009F9B8 File Offset: 0x0009EDB8
		public static explicit operator decimal(SqlDecimal x)
		{
			return x.Value;
		}

		/// <summary>The unary minus operator negates the <see cref="T:System.Data.SqlTypes.SqlDecimal" /> parameter.</summary>
		/// <param name="x">The <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure to be negated.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure whose value contains the results of the negation.</returns>
		// Token: 0x060014E2 RID: 5346 RVA: 0x0009F9CC File Offset: 0x0009EDCC
		public static SqlDecimal operator -(SqlDecimal x)
		{
			if (x.IsNull)
			{
				return SqlDecimal.Null;
			}
			SqlDecimal sqlDecimal = x;
			if (sqlDecimal.FZero())
			{
				sqlDecimal.SetPositive();
			}
			else
			{
				sqlDecimal.SetSignBit(!sqlDecimal.IsPositive);
			}
			return sqlDecimal;
		}

		/// <summary>Calculates the sum of the two <see cref="T:System.Data.SqlTypes.SqlDecimal" /> operators.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure whose <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> property contains the sum.</returns>
		// Token: 0x060014E3 RID: 5347 RVA: 0x0009FA10 File Offset: 0x0009EE10
		public static SqlDecimal operator +(SqlDecimal x, SqlDecimal y)
		{
			if (x.IsNull || y.IsNull)
			{
				return SqlDecimal.Null;
			}
			bool flag = true;
			bool flag2 = x.IsPositive;
			bool flag3 = y.IsPositive;
			int bScale = (int)x.m_bScale;
			int bScale2 = (int)y.m_bScale;
			int num = Math.Max((int)x.m_bPrec - bScale, (int)y.m_bPrec - bScale2);
			int num2 = Math.Max(bScale, bScale2);
			int num3 = num + num2 + 1;
			num3 = Math.Min((int)SqlDecimal.MaxPrecision, num3);
			if (num3 - num < num2)
			{
				num2 = num3 - num;
			}
			if (bScale != num2)
			{
				x.AdjustScale(num2 - bScale, true);
			}
			if (bScale2 != num2)
			{
				y.AdjustScale(num2 - bScale2, true);
			}
			if (!flag2)
			{
				flag2 = !flag2;
				flag3 = !flag3;
				flag = !flag;
			}
			int num4 = (int)x.m_bLen;
			int num5 = (int)y.m_bLen;
			uint[] array = new uint[] { x.m_data1, x.m_data2, x.m_data3, x.m_data4 };
			uint[] array2 = new uint[] { y.m_data1, y.m_data2, y.m_data3, y.m_data4 };
			byte b;
			if (flag3)
			{
				ulong num6 = 0UL;
				int num7 = 0;
				while (num7 < num4 || num7 < num5)
				{
					if (num7 < num4)
					{
						num6 += (ulong)array[num7];
					}
					if (num7 < num5)
					{
						num6 += (ulong)array2[num7];
					}
					array[num7] = (uint)num6;
					num6 >>= 32;
					num7++;
				}
				if (num6 != 0UL)
				{
					if (num7 == 4)
					{
						throw new OverflowException(SQLResource.ArithOverflowMessage);
					}
					array[num7] = (uint)num6;
					num7++;
				}
				b = (byte)num7;
			}
			else
			{
				int num8 = 0;
				if (x.LAbsCmp(y) < 0)
				{
					flag = !flag;
					uint[] array3 = array2;
					array2 = array;
					array = array3;
					num4 = num5;
					num5 = (int)x.m_bLen;
				}
				ulong num6 = 4294967296UL;
				int num7 = 0;
				while (num7 < num4 || num7 < num5)
				{
					if (num7 < num4)
					{
						num6 += (ulong)array[num7];
					}
					if (num7 < num5)
					{
						num6 -= (ulong)array2[num7];
					}
					array[num7] = (uint)num6;
					if (array[num7] != 0U)
					{
						num8 = num7;
					}
					num6 >>= 32;
					num6 += (ulong)(-1);
					num7++;
				}
				b = (byte)(num8 + 1);
			}
			SqlDecimal sqlDecimal = new SqlDecimal(array, b, (byte)num3, (byte)num2, flag);
			if (sqlDecimal.FGt10_38() || sqlDecimal.CalculatePrecision() > 38)
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			if (sqlDecimal.FZero())
			{
				sqlDecimal.SetPositive();
			}
			return sqlDecimal;
		}

		/// <summary>Calculates the results of subtracting the second <see cref="T:System.Data.SqlTypes.SqlDecimal" /> operand from the first.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure whose Value property contains the results of the subtraction.</returns>
		// Token: 0x060014E4 RID: 5348 RVA: 0x0009FC64 File Offset: 0x0009F064
		public static SqlDecimal operator -(SqlDecimal x, SqlDecimal y)
		{
			return x + -y;
		}

		/// <summary>The multiplication operator computes the product of the two <see cref="T:System.Data.SqlTypes.SqlDecimal" /> parameters.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure whose <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> property contains the product of the multiplication.</returns>
		// Token: 0x060014E5 RID: 5349 RVA: 0x0009FC80 File Offset: 0x0009F080
		public static SqlDecimal operator *(SqlDecimal x, SqlDecimal y)
		{
			if (x.IsNull || y.IsNull)
			{
				return SqlDecimal.Null;
			}
			int bLen = (int)y.m_bLen;
			int num = (int)(x.m_bScale + y.m_bScale);
			int num2 = num;
			int num3 = (int)(x.m_bPrec - x.m_bScale + (y.m_bPrec - y.m_bScale) + 1);
			int num4 = num2 + num3;
			if (num4 > 38)
			{
				num4 = 38;
			}
			if (num2 > 38)
			{
				num2 = 38;
			}
			num2 = Math.Min(num4 - num3, num2);
			num2 = Math.Max(num2, Math.Min(num, 6));
			int num5 = num2 - num;
			bool flag = x.IsPositive == y.IsPositive;
			uint[] array = new uint[] { x.m_data1, x.m_data2, x.m_data3, x.m_data4 };
			uint[] array2 = new uint[] { y.m_data1, y.m_data2, y.m_data3, y.m_data4 };
			uint[] array3 = new uint[9];
			int i = 0;
			for (int j = 0; j < (int)x.m_bLen; j++)
			{
				uint num6 = array[j];
				ulong num7 = 0UL;
				i = j;
				for (int k = 0; k < bLen; k++)
				{
					ulong num8 = num7 + (ulong)array3[i];
					ulong num9 = (ulong)array2[k];
					num7 = (ulong)num6 * num9;
					num7 += num8;
					if (num7 < num8)
					{
						num8 = 4294967296UL;
					}
					else
					{
						num8 = 0UL;
					}
					array3[i++] = (uint)num7;
					num7 = (num7 >> 32) + num8;
				}
				if (num7 != 0UL)
				{
					array3[i++] = (uint)num7;
				}
			}
			while (array3[i] == 0U && i > 0)
			{
				i--;
			}
			int num10 = i + 1;
			if (num5 != 0)
			{
				if (num5 < 0)
				{
					uint num11;
					uint num12;
					do
					{
						if (num5 <= -9)
						{
							num11 = SqlDecimal.x_rgulShiftBase[8];
							num5 += 9;
						}
						else
						{
							num11 = SqlDecimal.x_rgulShiftBase[-num5 - 1];
							num5 = 0;
						}
						SqlDecimal.MpDiv1(array3, ref num10, num11, out num12);
					}
					while (num5 != 0);
					if (num10 > 4)
					{
						throw new OverflowException(SQLResource.ArithOverflowMessage);
					}
					for (i = num10; i < 4; i++)
					{
						array3[i] = 0U;
					}
					SqlDecimal sqlDecimal = new SqlDecimal(array3, (byte)num10, (byte)num4, (byte)num2, flag);
					if (sqlDecimal.FGt10_38())
					{
						throw new OverflowException(SQLResource.ArithOverflowMessage);
					}
					if (num12 >= num11 / 2U)
					{
						sqlDecimal.AddULong(1U);
					}
					if (sqlDecimal.FZero())
					{
						sqlDecimal.SetPositive();
					}
					return sqlDecimal;
				}
				else
				{
					if (num10 > 4)
					{
						throw new OverflowException(SQLResource.ArithOverflowMessage);
					}
					for (i = num10; i < 4; i++)
					{
						array3[i] = 0U;
					}
					SqlDecimal sqlDecimal = new SqlDecimal(array3, (byte)num10, (byte)num4, (byte)num, flag);
					if (sqlDecimal.FZero())
					{
						sqlDecimal.SetPositive();
					}
					sqlDecimal.AdjustScale(num5, true);
					return sqlDecimal;
				}
			}
			else
			{
				if (num10 > 4)
				{
					throw new OverflowException(SQLResource.ArithOverflowMessage);
				}
				for (i = num10; i < 4; i++)
				{
					array3[i] = 0U;
				}
				SqlDecimal sqlDecimal = new SqlDecimal(array3, (byte)num10, (byte)num4, (byte)num2, flag);
				if (sqlDecimal.FGt10_38())
				{
					throw new OverflowException(SQLResource.ArithOverflowMessage);
				}
				if (sqlDecimal.FZero())
				{
					sqlDecimal.SetPositive();
				}
				return sqlDecimal;
			}
		}

		/// <summary>The division operator calculates the results of dividing the first <see cref="T:System.Data.SqlTypes.SqlDecimal" /> operand by the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure whose <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> property contains the results of the division.</returns>
		// Token: 0x060014E6 RID: 5350 RVA: 0x0009FF7C File Offset: 0x0009F37C
		public static SqlDecimal operator /(SqlDecimal x, SqlDecimal y)
		{
			if (x.IsNull || y.IsNull)
			{
				return SqlDecimal.Null;
			}
			if (y.FZero())
			{
				throw new DivideByZeroException(SQLResource.DivideByZeroMessage);
			}
			bool flag = x.IsPositive == y.IsPositive;
			int bScale = (int)x.m_bScale;
			int bPrec = (int)x.m_bPrec;
			int num = Math.Max((int)(x.m_bScale + y.m_bPrec + 1), 6);
			int num2 = (int)(x.m_bPrec - x.m_bScale + y.m_bScale);
			int num3 = num + (int)x.m_bPrec + (int)y.m_bPrec + 1;
			int num4 = Math.Min(num, 6);
			num2 = Math.Min(num2, 38);
			num3 = num2 + num;
			if (num3 > 38)
			{
				num3 = 38;
			}
			num = Math.Min(num3 - num2, num);
			num = Math.Max(num, num4);
			int num5 = num - (int)x.m_bScale + (int)y.m_bScale;
			x.AdjustScale(num5, true);
			uint[] array = new uint[] { x.m_data1, x.m_data2, x.m_data3, x.m_data4 };
			uint[] array2 = new uint[] { y.m_data1, y.m_data2, y.m_data3, y.m_data4 };
			uint[] array3 = new uint[5];
			uint[] array4 = new uint[4];
			int num6;
			int num7;
			SqlDecimal.MpDiv(array, (int)x.m_bLen, array2, (int)y.m_bLen, array4, out num6, array3, out num7);
			SqlDecimal.ZeroToMaxLen(array4, num6);
			SqlDecimal sqlDecimal = new SqlDecimal(array4, (byte)num6, (byte)num3, (byte)num, flag);
			if (sqlDecimal.FZero())
			{
				sqlDecimal.SetPositive();
			}
			return sqlDecimal;
		}

		/// <summary>Converts the supplied <see cref="T:System.Data.SqlTypes.SqlBoolean" /> structure to <see cref="T:System.Data.SqlTypes.SqlDecimal" />.</summary>
		/// <param name="x">The <see cref="T:System.Data.SqlTypes.SqlBoolean" /> structure to be converted.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure whose <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> is equal to the <see cref="P:System.Data.SqlTypes.SqlBoolean.ByteValue" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> parameter.</returns>
		// Token: 0x060014E7 RID: 5351 RVA: 0x000A0110 File Offset: 0x0009F510
		public static explicit operator SqlDecimal(SqlBoolean x)
		{
			if (!x.IsNull)
			{
				return new SqlDecimal((int)x.ByteValue);
			}
			return SqlDecimal.Null;
		}

		/// <summary>Converts the supplied <see cref="T:System.Data.SqlTypes.SqlByte" /> structure to <see cref="T:System.Data.SqlTypes.SqlDecimal" />.</summary>
		/// <param name="x">The <see cref="T:System.Data.SqlTypes.SqlByte" /> structure to be converted.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure whose <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> property equals the <see cref="P:System.Data.SqlTypes.SqlByte.Value" /> property of the <see cref="T:System.Data.SqlTypes.SqlByte" /> parameter.</returns>
		// Token: 0x060014E8 RID: 5352 RVA: 0x000A0138 File Offset: 0x0009F538
		public static implicit operator SqlDecimal(SqlByte x)
		{
			if (!x.IsNull)
			{
				return new SqlDecimal((int)x.Value);
			}
			return SqlDecimal.Null;
		}

		/// <summary>Converts the supplied <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure to <see cref="T:System.Data.SqlTypes.SqlDecimal" /></summary>
		/// <param name="x">The <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure to be converted.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure whose <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> property equals the <see cref="P:System.Data.SqlTypes.SqlInt16.Value" /> property of the <see cref="T:System.Data.SqlTypes.SqlInt16" /> parameter.</returns>
		// Token: 0x060014E9 RID: 5353 RVA: 0x000A0160 File Offset: 0x0009F560
		public static implicit operator SqlDecimal(SqlInt16 x)
		{
			if (!x.IsNull)
			{
				return new SqlDecimal((int)x.Value);
			}
			return SqlDecimal.Null;
		}

		/// <summary>Converts the supplied <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure to <see cref="T:System.Data.SqlTypes.SqlDecimal" />.</summary>
		/// <param name="x">The <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure to be converted.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure whose <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> property is equal to the <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> property of the <see cref="T:System.Data.SqlTypes.SqlInt32" /> parameter.</returns>
		// Token: 0x060014EA RID: 5354 RVA: 0x000A0188 File Offset: 0x0009F588
		public static implicit operator SqlDecimal(SqlInt32 x)
		{
			if (!x.IsNull)
			{
				return new SqlDecimal(x.Value);
			}
			return SqlDecimal.Null;
		}

		/// <summary>Converts the supplied <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure to SqlDecimal.</summary>
		/// <param name="x">The <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure to be converted.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure whose <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> equals the <see cref="P:System.Data.SqlTypes.SqlInt64.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlInt64" /> parameter.</returns>
		// Token: 0x060014EB RID: 5355 RVA: 0x000A01B0 File Offset: 0x0009F5B0
		public static implicit operator SqlDecimal(SqlInt64 x)
		{
			if (!x.IsNull)
			{
				return new SqlDecimal(x.Value);
			}
			return SqlDecimal.Null;
		}

		/// <summary>Converts the <see cref="T:System.Data.SqlTypes.SqlMoney" /> operand to <see cref="T:System.Data.SqlTypes.SqlDecimal" />.</summary>
		/// <param name="x">The <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure to be converted.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure whose <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> equals the <see cref="P:System.Data.SqlTypes.SqlMoney.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlMoney" /> parameter.</returns>
		// Token: 0x060014EC RID: 5356 RVA: 0x000A01D8 File Offset: 0x0009F5D8
		public static implicit operator SqlDecimal(SqlMoney x)
		{
			if (!x.IsNull)
			{
				return new SqlDecimal(x.ToDecimal());
			}
			return SqlDecimal.Null;
		}

		/// <summary>Converts the supplied <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure to <see cref="T:System.Data.SqlTypes.SqlDecimal" />.</summary>
		/// <param name="x">The <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure to be converted.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure whose <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> property equals the <see cref="P:System.Data.SqlTypes.SqlSingle.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlSingle" /> parameter.</returns>
		// Token: 0x060014ED RID: 5357 RVA: 0x000A0200 File Offset: 0x0009F600
		public static explicit operator SqlDecimal(SqlSingle x)
		{
			if (!x.IsNull)
			{
				return new SqlDecimal((double)x.Value);
			}
			return SqlDecimal.Null;
		}

		/// <summary>Converts the supplied <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure to <see cref="T:System.Data.SqlTypes.SqlDecimal" />.</summary>
		/// <param name="x">The <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure to be converted.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure whose <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> equals the <see cref="P:System.Data.SqlTypes.SqlDouble.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlDouble" /> parameter.</returns>
		// Token: 0x060014EE RID: 5358 RVA: 0x000A022C File Offset: 0x0009F62C
		public static explicit operator SqlDecimal(SqlDouble x)
		{
			if (!x.IsNull)
			{
				return new SqlDecimal(x.Value);
			}
			return SqlDecimal.Null;
		}

		/// <summary>Converts the supplied <see cref="T:System.Data.SqlTypes.SqlString" /> parameter to <see cref="T:System.Data.SqlTypes.SqlDecimal" />.</summary>
		/// <param name="x">The <see cref="T:System.Data.SqlTypes.SqlString" /> object to be converted.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure whose <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> equals the value represented by the <see cref="T:System.Data.SqlTypes.SqlString" /> parameter.</returns>
		// Token: 0x060014EF RID: 5359 RVA: 0x000A0254 File Offset: 0x0009F654
		public static explicit operator SqlDecimal(SqlString x)
		{
			if (!x.IsNull)
			{
				return SqlDecimal.Parse(x.Value);
			}
			return SqlDecimal.Null;
		}

		// Token: 0x060014F0 RID: 5360 RVA: 0x000A027C File Offset: 0x0009F67C
		[Conditional("DEBUG")]
		private void AssertValid()
		{
			if (this.IsNull)
			{
				return;
			}
			uint[] array = new uint[] { this.m_data1, this.m_data2, this.m_data3, this.m_data4 };
			uint num = array[(int)(this.m_bLen - 1)];
			for (int i = (int)this.m_bLen; i < 4; i++)
			{
			}
		}

		// Token: 0x060014F1 RID: 5361 RVA: 0x000A02DC File Offset: 0x0009F6DC
		private static void ZeroToMaxLen(uint[] rgulData, int cUI4sCur)
		{
			switch (cUI4sCur)
			{
			case 1:
				rgulData[1] = (rgulData[2] = (rgulData[3] = 0U));
				return;
			case 2:
				rgulData[2] = (rgulData[3] = 0U);
				return;
			case 3:
				rgulData[3] = 0U;
				return;
			default:
				return;
			}
		}

		// Token: 0x060014F2 RID: 5362 RVA: 0x000A0320 File Offset: 0x0009F720
		private static byte CLenFromPrec(byte bPrec)
		{
			return SqlDecimal.rgCLenFromPrec[(int)(bPrec - 1)];
		}

		// Token: 0x060014F3 RID: 5363 RVA: 0x000A0338 File Offset: 0x0009F738
		private bool FZero()
		{
			return this.m_data1 == 0U && this.m_bLen <= 1;
		}

		// Token: 0x060014F4 RID: 5364 RVA: 0x000A035C File Offset: 0x0009F75C
		private bool FGt10_38()
		{
			return (ulong)this.m_data4 >= 1262177448UL && this.m_bLen == 4 && ((ulong)this.m_data4 > 1262177448UL || (ulong)this.m_data3 > 1518781562UL || ((ulong)this.m_data3 == 1518781562UL && (ulong)this.m_data2 >= 160047680UL));
		}

		// Token: 0x060014F5 RID: 5365 RVA: 0x000A03C8 File Offset: 0x0009F7C8
		private bool FGt10_38(uint[] rglData)
		{
			return (ulong)rglData[3] >= 1262177448UL && ((ulong)rglData[3] > 1262177448UL || (ulong)rglData[2] > 1518781562UL || ((ulong)rglData[2] == 1518781562UL && (ulong)rglData[1] >= 160047680UL));
		}

		// Token: 0x060014F6 RID: 5366 RVA: 0x000A041C File Offset: 0x0009F81C
		private static byte BGetPrecUI4(uint value)
		{
			int num;
			if (value < 10000U)
			{
				if (value < 100U)
				{
					num = ((value >= 10U) ? 2 : 1);
				}
				else
				{
					num = ((value >= 1000U) ? 4 : 3);
				}
			}
			else if (value < 100000000U)
			{
				if (value < 1000000U)
				{
					num = ((value >= 100000U) ? 6 : 5);
				}
				else
				{
					num = ((value >= 10000000U) ? 8 : 7);
				}
			}
			else
			{
				num = ((value >= 1000000000U) ? 10 : 9);
			}
			return (byte)num;
		}

		// Token: 0x060014F7 RID: 5367 RVA: 0x000A0490 File Offset: 0x0009F890
		private static byte BGetPrecUI8(uint ulU0, uint ulU1)
		{
			ulong num = (ulong)ulU0 + ((ulong)ulU1 << 32);
			return SqlDecimal.BGetPrecUI8(num);
		}

		// Token: 0x060014F8 RID: 5368 RVA: 0x000A04AC File Offset: 0x0009F8AC
		private static byte BGetPrecUI8(ulong dwlVal)
		{
			int num2;
			if (dwlVal < 100000000UL)
			{
				uint num = (uint)dwlVal;
				if (num < 10000U)
				{
					if (num < 100U)
					{
						num2 = ((num >= 10U) ? 2 : 1);
					}
					else
					{
						num2 = ((num >= 1000U) ? 4 : 3);
					}
				}
				else if (num < 1000000U)
				{
					num2 = ((num >= 100000U) ? 6 : 5);
				}
				else
				{
					num2 = ((num >= 10000000U) ? 8 : 7);
				}
			}
			else if (dwlVal < 10000000000000000UL)
			{
				if (dwlVal < 1000000000000UL)
				{
					if (dwlVal < 10000000000UL)
					{
						num2 = ((dwlVal >= 1000000000UL) ? 10 : 9);
					}
					else
					{
						num2 = ((dwlVal >= 100000000000UL) ? 12 : 11);
					}
				}
				else if (dwlVal < 100000000000000UL)
				{
					num2 = ((dwlVal >= 10000000000000UL) ? 14 : 13);
				}
				else
				{
					num2 = ((dwlVal >= 1000000000000000UL) ? 16 : 15);
				}
			}
			else if (dwlVal < 1000000000000000000UL)
			{
				num2 = ((dwlVal >= 100000000000000000UL) ? 18 : 17);
			}
			else
			{
				num2 = ((dwlVal >= 10000000000000000000UL) ? 20 : 19);
			}
			return (byte)num2;
		}

		// Token: 0x060014F9 RID: 5369 RVA: 0x000A05DC File Offset: 0x0009F9DC
		private void AddULong(uint ulAdd)
		{
			ulong num = (ulong)ulAdd;
			int bLen = (int)this.m_bLen;
			uint[] array = new uint[] { this.m_data1, this.m_data2, this.m_data3, this.m_data4 };
			int num2 = 0;
			for (;;)
			{
				num += (ulong)array[num2];
				array[num2] = (uint)num;
				num >>= 32;
				if (num == 0UL)
				{
					break;
				}
				num2++;
				if (num2 >= bLen)
				{
					goto Block_2;
				}
			}
			this.StoreFromWorkingArray(array);
			return;
			Block_2:
			if (num2 == 4)
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			array[num2] = (uint)num;
			this.m_bLen += 1;
			if (this.FGt10_38(array))
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			this.StoreFromWorkingArray(array);
		}

		// Token: 0x060014FA RID: 5370 RVA: 0x000A0684 File Offset: 0x0009FA84
		private void MultByULong(uint uiMultiplier)
		{
			int bLen = (int)this.m_bLen;
			ulong num = 0UL;
			uint[] array = new uint[] { this.m_data1, this.m_data2, this.m_data3, this.m_data4 };
			for (int i = 0; i < bLen; i++)
			{
				ulong num2 = (ulong)array[i];
				ulong num3 = num2 * (ulong)uiMultiplier;
				num += num3;
				if (num < num3)
				{
					num3 = 4294967296UL;
				}
				else
				{
					num3 = 0UL;
				}
				array[i] = (uint)num;
				num = (num >> 32) + num3;
			}
			if (num != 0UL)
			{
				if (bLen == 4)
				{
					throw new OverflowException(SQLResource.ArithOverflowMessage);
				}
				array[bLen] = (uint)num;
				this.m_bLen += 1;
			}
			if (this.FGt10_38(array))
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			this.StoreFromWorkingArray(array);
		}

		// Token: 0x060014FB RID: 5371 RVA: 0x000A074C File Offset: 0x0009FB4C
		private uint DivByULong(uint iDivisor)
		{
			ulong num = (ulong)iDivisor;
			ulong num2 = 0UL;
			bool flag = true;
			if (num == 0UL)
			{
				throw new DivideByZeroException(SQLResource.DivideByZeroMessage);
			}
			uint[] array = new uint[] { this.m_data1, this.m_data2, this.m_data3, this.m_data4 };
			for (int i = (int)this.m_bLen; i > 0; i--)
			{
				num2 = (num2 << 32) + (ulong)array[i - 1];
				uint num3 = (uint)(num2 / num);
				array[i - 1] = num3;
				num2 %= num;
				if (flag && num3 == 0U)
				{
					this.m_bLen -= 1;
				}
				else
				{
					flag = false;
				}
			}
			this.StoreFromWorkingArray(array);
			if (flag)
			{
				this.m_bLen = 1;
			}
			return (uint)num2;
		}

		// Token: 0x060014FC RID: 5372 RVA: 0x000A07FC File Offset: 0x0009FBFC
		internal void AdjustScale(int digits, bool fRound)
		{
			bool flag = false;
			int i = digits;
			if (i + (int)this.m_bScale < 0)
			{
				throw new SqlTruncateException();
			}
			if (i + (int)this.m_bScale > 38)
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			byte b = (byte)(i + (int)this.m_bScale);
			byte b2 = (byte)Math.Min(38, Math.Max(1, i + (int)this.m_bPrec));
			if (i > 0)
			{
				this.m_bScale = b;
				this.m_bPrec = b2;
				while (i > 0)
				{
					uint num;
					if (i >= 9)
					{
						num = SqlDecimal.x_rgulShiftBase[8];
						i -= 9;
					}
					else
					{
						num = SqlDecimal.x_rgulShiftBase[i - 1];
						i = 0;
					}
					this.MultByULong(num);
				}
			}
			else if (i < 0)
			{
				uint num;
				uint num2;
				do
				{
					if (i <= -9)
					{
						num = SqlDecimal.x_rgulShiftBase[8];
						i += 9;
					}
					else
					{
						num = SqlDecimal.x_rgulShiftBase[-i - 1];
						i = 0;
					}
					num2 = this.DivByULong(num);
				}
				while (i < 0);
				flag = num2 >= num / 2U;
				this.m_bScale = b;
				this.m_bPrec = b2;
			}
			if (flag && fRound)
			{
				this.AddULong(1U);
				return;
			}
			if (this.FZero())
			{
				this.SetPositive();
			}
		}

		/// <summary>The scale of the <see cref="T:System.Data.SqlTypes.SqlDecimal" /> operand will be adjusted to the number of digits indicated by the digits parameter. Depending on the value of the fRound parameter, the value will either be rounded to the appropriate number of digits or truncated.</summary>
		/// <param name="n">The <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure to be adjusted.</param>
		/// <param name="digits">The number of digits in the adjusted structure.</param>
		/// <param name="fRound">If this parameter is <see langword="true" />, the new Value will be rounded, if <see langword="false" />, the value will be truncated.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure whose <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> property contains the adjusted number.</returns>
		// Token: 0x060014FD RID: 5373 RVA: 0x000A0900 File Offset: 0x0009FD00
		public static SqlDecimal AdjustScale(SqlDecimal n, int digits, bool fRound)
		{
			if (n.IsNull)
			{
				return SqlDecimal.Null;
			}
			SqlDecimal sqlDecimal = n;
			sqlDecimal.AdjustScale(digits, fRound);
			return sqlDecimal;
		}

		/// <summary>Adjusts the value of the <see cref="T:System.Data.SqlTypes.SqlDecimal" /> operand to the indicated precision and scale.</summary>
		/// <param name="n">The <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure whose value is to be adjusted.</param>
		/// <param name="precision">The precision for the new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <param name="scale">The scale for the new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure whose Value has been adjusted to the precision and scale indicated in the parameters.</returns>
		// Token: 0x060014FE RID: 5374 RVA: 0x000A0928 File Offset: 0x0009FD28
		public static SqlDecimal ConvertToPrecScale(SqlDecimal n, int precision, int scale)
		{
			SqlDecimal.CheckValidPrecScale(precision, scale);
			if (n.IsNull)
			{
				return SqlDecimal.Null;
			}
			SqlDecimal sqlDecimal = n;
			int num = precision - (int)sqlDecimal.m_bPrec;
			int num2 = scale - (int)sqlDecimal.m_bScale;
			sqlDecimal.AdjustScale(num2, true);
			byte b = SqlDecimal.CLenFromPrec((byte)precision);
			if (b < sqlDecimal.m_bLen)
			{
				throw new SqlTruncateException();
			}
			if (b == sqlDecimal.m_bLen && precision < (int)sqlDecimal.CalculatePrecision())
			{
				throw new SqlTruncateException();
			}
			sqlDecimal.m_bPrec = (byte)precision;
			return sqlDecimal;
		}

		// Token: 0x060014FF RID: 5375 RVA: 0x000A09A4 File Offset: 0x0009FDA4
		private int LAbsCmp(SqlDecimal snumOp)
		{
			int bLen = (int)snumOp.m_bLen;
			int bLen2 = (int)this.m_bLen;
			if (bLen != bLen2)
			{
				if (bLen2 <= bLen)
				{
					return -1;
				}
				return 1;
			}
			else
			{
				uint[] array = new uint[] { this.m_data1, this.m_data2, this.m_data3, this.m_data4 };
				uint[] array2 = new uint[] { snumOp.m_data1, snumOp.m_data2, snumOp.m_data3, snumOp.m_data4 };
				int num = bLen - 1;
				while (array[num] == array2[num])
				{
					num--;
					if (num < 0)
					{
						return 0;
					}
				}
				if (array[num] <= array2[num])
				{
					return -1;
				}
				return 1;
			}
		}

		// Token: 0x06001500 RID: 5376 RVA: 0x000A0A48 File Offset: 0x0009FE48
		private static void MpMove(uint[] rgulS, int ciulS, uint[] rgulD, out int ciulD)
		{
			ciulD = ciulS;
			for (int i = 0; i < ciulS; i++)
			{
				rgulD[i] = rgulS[i];
			}
		}

		// Token: 0x06001501 RID: 5377 RVA: 0x000A0A6C File Offset: 0x0009FE6C
		private static void MpSet(uint[] rgulD, out int ciulD, uint iulN)
		{
			ciulD = 1;
			rgulD[0] = iulN;
		}

		// Token: 0x06001502 RID: 5378 RVA: 0x000A0A80 File Offset: 0x0009FE80
		private static void MpNormalize(uint[] rgulU, ref int ciulU)
		{
			while (ciulU > 1 && rgulU[ciulU - 1] == 0U)
			{
				ciulU--;
			}
		}

		// Token: 0x06001503 RID: 5379 RVA: 0x000A0AA4 File Offset: 0x0009FEA4
		private static void MpMul1(uint[] piulD, ref int ciulD, uint iulX)
		{
			uint num = 0U;
			int i;
			for (i = 0; i < ciulD; i++)
			{
				ulong num2 = (ulong)piulD[i];
				ulong num3 = (ulong)num + num2 * (ulong)iulX;
				num = SqlDecimal.HI(num3);
				piulD[i] = SqlDecimal.LO(num3);
			}
			if (num != 0U)
			{
				piulD[i] = num;
				ciulD++;
			}
		}

		// Token: 0x06001504 RID: 5380 RVA: 0x000A0AEC File Offset: 0x0009FEEC
		private static void MpDiv1(uint[] rgulU, ref int ciulU, uint iulD, out uint iulR)
		{
			uint num = 0U;
			ulong num2 = (ulong)iulD;
			int i = ciulU;
			while (i > 0)
			{
				i--;
				ulong num3 = ((ulong)num << 32) + (ulong)rgulU[i];
				rgulU[i] = (uint)(num3 / num2);
				num = (uint)(num3 - (ulong)rgulU[i] * num2);
			}
			iulR = num;
			SqlDecimal.MpNormalize(rgulU, ref ciulU);
		}

		// Token: 0x06001505 RID: 5381 RVA: 0x000A0B34 File Offset: 0x0009FF34
		internal static ulong DWL(uint lo, uint hi)
		{
			return (ulong)lo + ((ulong)hi << 32);
		}

		// Token: 0x06001506 RID: 5382 RVA: 0x000A0B4C File Offset: 0x0009FF4C
		private static uint HI(ulong x)
		{
			return (uint)(x >> 32);
		}

		// Token: 0x06001507 RID: 5383 RVA: 0x000A0B60 File Offset: 0x0009FF60
		private static uint LO(ulong x)
		{
			return (uint)x;
		}

		// Token: 0x06001508 RID: 5384 RVA: 0x000A0B70 File Offset: 0x0009FF70
		private static void MpDiv(uint[] rgulU, int ciulU, uint[] rgulD, int ciulD, uint[] rgulQ, out int ciulQ, uint[] rgulR, out int ciulR)
		{
			if (ciulD == 1 && rgulD[0] == 0U)
			{
				ciulQ = (ciulR = 0);
				return;
			}
			if (ciulU == 1 && ciulD == 1)
			{
				SqlDecimal.MpSet(rgulQ, out ciulQ, rgulU[0] / rgulD[0]);
				SqlDecimal.MpSet(rgulR, out ciulR, rgulU[0] % rgulD[0]);
				return;
			}
			if (ciulD > ciulU)
			{
				SqlDecimal.MpMove(rgulU, ciulU, rgulR, out ciulR);
				SqlDecimal.MpSet(rgulQ, out ciulQ, 0U);
				return;
			}
			if (ciulU <= 2)
			{
				ulong num = SqlDecimal.DWL(rgulU[0], rgulU[1]);
				ulong num2 = (ulong)rgulD[0];
				if (ciulD > 1)
				{
					num2 += (ulong)rgulD[1] << 32;
				}
				ulong num3 = num / num2;
				rgulQ[0] = SqlDecimal.LO(num3);
				rgulQ[1] = SqlDecimal.HI(num3);
				ciulQ = ((SqlDecimal.HI(num3) != 0U) ? 2 : 1);
				num3 = num % num2;
				rgulR[0] = SqlDecimal.LO(num3);
				rgulR[1] = SqlDecimal.HI(num3);
				ciulR = ((SqlDecimal.HI(num3) != 0U) ? 2 : 1);
				return;
			}
			if (ciulD == 1)
			{
				SqlDecimal.MpMove(rgulU, ciulU, rgulQ, out ciulQ);
				uint num4;
				SqlDecimal.MpDiv1(rgulQ, ref ciulQ, rgulD[0], out num4);
				rgulR[0] = num4;
				ciulR = 1;
				return;
			}
			ciulQ = (ciulR = 0);
			if (rgulU != rgulR)
			{
				SqlDecimal.MpMove(rgulU, ciulU, rgulR, out ciulR);
			}
			ciulQ = ciulU - ciulD + 1;
			uint num5 = rgulD[ciulD - 1];
			rgulR[ciulU] = 0U;
			int num6 = ciulU;
			uint num7 = (uint)(4294967296UL / ((ulong)num5 + 1UL));
			if (num7 > 1U)
			{
				SqlDecimal.MpMul1(rgulD, ref ciulD, num7);
				num5 = rgulD[ciulD - 1];
				SqlDecimal.MpMul1(rgulR, ref ciulR, num7);
			}
			uint num8 = rgulD[ciulD - 2];
			do
			{
				ulong num9 = SqlDecimal.DWL(rgulR[num6 - 1], rgulR[num6]);
				uint num10;
				if (num5 == rgulR[num6])
				{
					num10 = uint.MaxValue;
				}
				else
				{
					num10 = (uint)(num9 / (ulong)num5);
				}
				ulong num11 = (ulong)num10;
				uint num12 = (uint)(num9 - num11 * (ulong)num5);
				while ((ulong)num8 * num11 > SqlDecimal.DWL(rgulR[num6 - 2], num12))
				{
					num10 -= 1U;
					if (num12 >= -num5)
					{
						break;
					}
					num12 += num5;
					num11 = (ulong)num10;
				}
				num9 = 4294967296UL;
				ulong num13 = 0UL;
				int i = 0;
				int num14 = num6 - ciulD;
				while (i < ciulD)
				{
					ulong num15 = (ulong)rgulD[i];
					num13 += (ulong)num10 * num15;
					num9 += (ulong)rgulR[num14] - (ulong)SqlDecimal.LO(num13);
					num13 = (ulong)SqlDecimal.HI(num13);
					rgulR[num14] = SqlDecimal.LO(num9);
					num9 = (ulong)SqlDecimal.HI(num9) + 4294967296UL - 1UL;
					i++;
					num14++;
				}
				num9 += (ulong)rgulR[num14] - num13;
				rgulR[num14] = SqlDecimal.LO(num9);
				rgulQ[num6 - ciulD] = num10;
				if (SqlDecimal.HI(num9) == 0U)
				{
					rgulQ[num6 - ciulD] = num10 - 1U;
					uint num16 = 0U;
					i = 0;
					num14 = num6 - ciulD;
					while (i < ciulD)
					{
						num9 = (ulong)rgulD[i] + (ulong)rgulR[num14] + (ulong)num16;
						num16 = SqlDecimal.HI(num9);
						rgulR[num14] = SqlDecimal.LO(num9);
						i++;
						num14++;
					}
					rgulR[num14] += num16;
				}
				num6--;
			}
			while (num6 >= ciulD);
			SqlDecimal.MpNormalize(rgulQ, ref ciulQ);
			ciulR = ciulD;
			SqlDecimal.MpNormalize(rgulR, ref ciulR);
			if (num7 > 1U)
			{
				uint num17;
				SqlDecimal.MpDiv1(rgulD, ref ciulD, num7, out num17);
				SqlDecimal.MpDiv1(rgulR, ref ciulR, num7, out num17);
			}
		}

		// Token: 0x06001509 RID: 5385 RVA: 0x000A0E78 File Offset: 0x000A0278
		private EComparison CompareNm(SqlDecimal snumOp)
		{
			int num = (this.IsPositive ? 1 : (-1));
			int num2 = (snumOp.IsPositive ? 1 : (-1));
			if (num == num2)
			{
				SqlDecimal sqlDecimal = this;
				SqlDecimal sqlDecimal2 = snumOp;
				int num3 = (int)(this.m_bScale - snumOp.m_bScale);
				if (num3 < 0)
				{
					try
					{
						sqlDecimal.AdjustScale(-num3, true);
						goto IL_0079;
					}
					catch (OverflowException)
					{
						return (num > 0) ? EComparison.GT : EComparison.LT;
					}
				}
				if (num3 > 0)
				{
					try
					{
						sqlDecimal2.AdjustScale(num3, true);
					}
					catch (OverflowException)
					{
						return (num > 0) ? EComparison.LT : EComparison.GT;
					}
				}
				IL_0079:
				int num4 = sqlDecimal.LAbsCmp(sqlDecimal2);
				if (num4 == 0)
				{
					return EComparison.EQ;
				}
				int num5 = num * num4;
				if (num5 < 0)
				{
					return EComparison.LT;
				}
				return EComparison.GT;
			}
			if (num != 1)
			{
				return EComparison.LT;
			}
			return EComparison.GT;
		}

		// Token: 0x0600150A RID: 5386 RVA: 0x000A0F50 File Offset: 0x000A0350
		private static void CheckValidPrecScale(byte bPrec, byte bScale)
		{
			if (bPrec < 1 || bPrec > SqlDecimal.MaxPrecision || bScale < 0 || bScale > SqlDecimal.MaxScale || bScale > bPrec)
			{
				throw new SqlTypeException(SQLResource.InvalidPrecScaleMessage);
			}
		}

		// Token: 0x0600150B RID: 5387 RVA: 0x000A0F84 File Offset: 0x000A0384
		private static void CheckValidPrecScale(int iPrec, int iScale)
		{
			if (iPrec < 1 || iPrec > (int)SqlDecimal.MaxPrecision || iScale < 0 || iScale > (int)SqlDecimal.MaxScale || iScale > iPrec)
			{
				throw new SqlTypeException(SQLResource.InvalidPrecScaleMessage);
			}
		}

		/// <summary>Performs a logical comparison of the two <see cref="T:System.Data.SqlTypes.SqlDecimal" /> operands to determine whether they are equal.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the two instances are equal or <see cref="F:System.Data.SqlTypes.SqlBoolean.False" /> if the two instances are not equal. If either instance of <see cref="T:System.Data.SqlTypes.SqlDecimal" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x0600150C RID: 5388 RVA: 0x000A0FB8 File Offset: 0x000A03B8
		public static SqlBoolean operator ==(SqlDecimal x, SqlDecimal y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(x.CompareNm(y) == EComparison.EQ);
			}
			return SqlBoolean.Null;
		}

		/// <summary>Performs a logical comparison of the two <see cref="T:System.Data.SqlTypes.SqlDecimal" /> parameters to determine whether they are not equal.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the two instances are not equal or <see cref="F:System.Data.SqlTypes.SqlBoolean.False" /> if the two instances are equal. If either instance of <see cref="T:System.Data.SqlTypes.SqlDecimal" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x0600150D RID: 5389 RVA: 0x000A0FF0 File Offset: 0x000A03F0
		public static SqlBoolean operator !=(SqlDecimal x, SqlDecimal y)
		{
			return !(x == y);
		}

		/// <summary>Performs a logical comparison of two <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structures to determine whether the first is less than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is less than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlDecimal" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x0600150E RID: 5390 RVA: 0x000A100C File Offset: 0x000A040C
		public static SqlBoolean operator <(SqlDecimal x, SqlDecimal y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(x.CompareNm(y) == EComparison.LT);
			}
			return SqlBoolean.Null;
		}

		/// <summary>Performs a logical comparison of two <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structures to determine whether the first is greater than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is less than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlDecimal" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x0600150F RID: 5391 RVA: 0x000A1044 File Offset: 0x000A0444
		public static SqlBoolean operator >(SqlDecimal x, SqlDecimal y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(x.CompareNm(y) == EComparison.GT);
			}
			return SqlBoolean.Null;
		}

		/// <summary>Performs a logical comparison of the two <see cref="T:System.Data.SqlTypes.SqlDecimal" /> parameters to determine whether the first is less than or equal to the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is less than or equal to the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlDecimal" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x06001510 RID: 5392 RVA: 0x000A107C File Offset: 0x000A047C
		public static SqlBoolean operator <=(SqlDecimal x, SqlDecimal y)
		{
			if (x.IsNull || y.IsNull)
			{
				return SqlBoolean.Null;
			}
			EComparison ecomparison = x.CompareNm(y);
			return new SqlBoolean(ecomparison == EComparison.LT || ecomparison == EComparison.EQ);
		}

		/// <summary>Performs a logical comparison of the two <see cref="T:System.Data.SqlTypes.SqlDecimal" /> parameters to determine whether the first is greater than or equal to the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is greater than or equal to the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlDecimal" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x06001511 RID: 5393 RVA: 0x000A10BC File Offset: 0x000A04BC
		public static SqlBoolean operator >=(SqlDecimal x, SqlDecimal y)
		{
			if (x.IsNull || y.IsNull)
			{
				return SqlBoolean.Null;
			}
			EComparison ecomparison = x.CompareNm(y);
			return new SqlBoolean(ecomparison == EComparison.GT || ecomparison == EComparison.EQ);
		}

		/// <summary>Calculates the sum of the two <see cref="T:System.Data.SqlTypes.SqlDecimal" /> operators.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure whose <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> property contains the sum.</returns>
		// Token: 0x06001512 RID: 5394 RVA: 0x000A10FC File Offset: 0x000A04FC
		public static SqlDecimal Add(SqlDecimal x, SqlDecimal y)
		{
			return x + y;
		}

		/// <summary>Calculates the results of subtracting the second <see cref="T:System.Data.SqlTypes.SqlDecimal" /> operand from the first.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure whose Value property contains the results of the subtraction.</returns>
		// Token: 0x06001513 RID: 5395 RVA: 0x000A1110 File Offset: 0x000A0510
		public static SqlDecimal Subtract(SqlDecimal x, SqlDecimal y)
		{
			return x - y;
		}

		/// <summary>The multiplication operator computes the product of the two <see cref="T:System.Data.SqlTypes.SqlDecimal" /> parameters.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure whose <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> property contains the product of the multiplication.</returns>
		// Token: 0x06001514 RID: 5396 RVA: 0x000A1124 File Offset: 0x000A0524
		public static SqlDecimal Multiply(SqlDecimal x, SqlDecimal y)
		{
			return x * y;
		}

		/// <summary>The division operator calculates the results of dividing the first <see cref="T:System.Data.SqlTypes.SqlDecimal" /> operand by the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure whose <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> property contains the results of the division.</returns>
		// Token: 0x06001515 RID: 5397 RVA: 0x000A1138 File Offset: 0x000A0538
		public static SqlDecimal Divide(SqlDecimal x, SqlDecimal y)
		{
			return x / y;
		}

		/// <summary>Performs a logical comparison of the two <see cref="T:System.Data.SqlTypes.SqlDecimal" /> operands to determine whether they are equal.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <returns>
		///   <see langword="true" /> if the two values are equal. Otherwise, <see langword="false" />. If either instance is null, the value of the <see langword="SqlDecimal" /> will be null.</returns>
		// Token: 0x06001516 RID: 5398 RVA: 0x000A114C File Offset: 0x000A054C
		public static SqlBoolean Equals(SqlDecimal x, SqlDecimal y)
		{
			return x == y;
		}

		/// <summary>Performs a logical comparison of the two <see cref="T:System.Data.SqlTypes.SqlDecimal" /> parameters to determine whether they are not equal.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the two instances are not equal or <see cref="F:System.Data.SqlTypes.SqlBoolean.False" /> if the two instances are equal. If either instance of <see cref="T:System.Data.SqlTypes.SqlDecimal" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x06001517 RID: 5399 RVA: 0x000A1160 File Offset: 0x000A0560
		public static SqlBoolean NotEquals(SqlDecimal x, SqlDecimal y)
		{
			return x != y;
		}

		/// <summary>Performs a logical comparison of two <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structures to determine whether the first is less than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is less than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlDecimal" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x06001518 RID: 5400 RVA: 0x000A1174 File Offset: 0x000A0574
		public static SqlBoolean LessThan(SqlDecimal x, SqlDecimal y)
		{
			return x < y;
		}

		/// <summary>Performs a logical comparison of two <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structures to determine whether the first is greater than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is less than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlDecimal" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x06001519 RID: 5401 RVA: 0x000A1188 File Offset: 0x000A0588
		public static SqlBoolean GreaterThan(SqlDecimal x, SqlDecimal y)
		{
			return x > y;
		}

		/// <summary>Performs a logical comparison of the two <see cref="T:System.Data.SqlTypes.SqlDecimal" /> parameters to determine whether the first is less than or equal to the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is less than or equal to the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlDecimal" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x0600151A RID: 5402 RVA: 0x000A119C File Offset: 0x000A059C
		public static SqlBoolean LessThanOrEqual(SqlDecimal x, SqlDecimal y)
		{
			return x <= y;
		}

		/// <summary>Performs a logical comparison of the two <see cref="T:System.Data.SqlTypes.SqlDecimal" /> parameters to determine whether the first is greater than or equal to the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is greater than or equal to the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlDecimal" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x0600151B RID: 5403 RVA: 0x000A11B0 File Offset: 0x000A05B0
		public static SqlBoolean GreaterThanOrEqual(SqlDecimal x, SqlDecimal y)
		{
			return x >= y;
		}

		/// <summary>Converts this <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure to <see cref="T:System.Data.SqlTypes.SqlBoolean" />.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> is non-zero; <see langword="false" /> if zero; otherwise Null.</returns>
		// Token: 0x0600151C RID: 5404 RVA: 0x000A11C4 File Offset: 0x000A05C4
		public SqlBoolean ToSqlBoolean()
		{
			return (SqlBoolean)this;
		}

		/// <summary>Converts this <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure to <see cref="T:System.Data.SqlTypes.SqlByte" />.</summary>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlByte" /> structure whose <see langword="Value" /> equals the <see langword="Value" /> of this <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure. If the <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure's Value is <see langword="true" />, the <see cref="T:System.Data.SqlTypes.SqlByte" /> structure's <see langword="Value" /> will be 1. Otherwise, the <see cref="T:System.Data.SqlTypes.SqlByte" /> structure's <see langword="Value" /> will be 0.</returns>
		// Token: 0x0600151D RID: 5405 RVA: 0x000A11DC File Offset: 0x000A05DC
		public SqlByte ToSqlByte()
		{
			return (SqlByte)this;
		}

		/// <summary>Converts this <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure to <see cref="T:System.Data.SqlTypes.SqlDouble" />.</summary>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure with the same value as this instance of <see cref="T:System.Data.SqlTypes.SqlDecimal" />.</returns>
		// Token: 0x0600151E RID: 5406 RVA: 0x000A11F4 File Offset: 0x000A05F4
		public SqlDouble ToSqlDouble()
		{
			return this;
		}

		/// <summary>Converts this <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure to <see cref="T:System.Data.SqlTypes.SqlInt16" />.</summary>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure with the same value as this instance of <see cref="T:System.Data.SqlTypes.SqlDecimal" />.</returns>
		// Token: 0x0600151F RID: 5407 RVA: 0x000A120C File Offset: 0x000A060C
		public SqlInt16 ToSqlInt16()
		{
			return (SqlInt16)this;
		}

		/// <summary>Converts this <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure to <see cref="T:System.Data.SqlTypes.SqlInt32" />.</summary>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure with the same value as this instance of <see cref="T:System.Data.SqlTypes.SqlDecimal" />.</returns>
		// Token: 0x06001520 RID: 5408 RVA: 0x000A1224 File Offset: 0x000A0624
		public SqlInt32 ToSqlInt32()
		{
			return (SqlInt32)this;
		}

		/// <summary>Converts this <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure to <see cref="T:System.Data.SqlTypes.SqlInt64" />.</summary>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure with the same value as this instance of <see cref="T:System.Data.SqlTypes.SqlDecimal" />.</returns>
		// Token: 0x06001521 RID: 5409 RVA: 0x000A123C File Offset: 0x000A063C
		public SqlInt64 ToSqlInt64()
		{
			return (SqlInt64)this;
		}

		/// <summary>Converts this <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure to <see cref="T:System.Data.SqlTypes.SqlMoney" />.</summary>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure with the same value as this instance of <see cref="T:System.Data.SqlTypes.SqlDecimal" />.</returns>
		// Token: 0x06001522 RID: 5410 RVA: 0x000A1254 File Offset: 0x000A0654
		public SqlMoney ToSqlMoney()
		{
			return (SqlMoney)this;
		}

		/// <summary>Converts this <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure to <see cref="T:System.Data.SqlTypes.SqlSingle" />.</summary>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure with the same value as this instance of <see cref="T:System.Data.SqlTypes.SqlDecimal" />.</returns>
		// Token: 0x06001523 RID: 5411 RVA: 0x000A126C File Offset: 0x000A066C
		public SqlSingle ToSqlSingle()
		{
			return this;
		}

		/// <summary>Converts this <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure to <see cref="T:System.Data.SqlTypes.SqlString" />.</summary>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlString" /> structure whose value is a string representing the value contained in this <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</returns>
		// Token: 0x06001524 RID: 5412 RVA: 0x000A1284 File Offset: 0x000A0684
		public SqlString ToSqlString()
		{
			return (SqlString)this;
		}

		// Token: 0x06001525 RID: 5413 RVA: 0x000A129C File Offset: 0x000A069C
		private static char ChFromDigit(uint uiDigit)
		{
			return (char)(uiDigit + 48U);
		}

		// Token: 0x06001526 RID: 5414 RVA: 0x000A12B0 File Offset: 0x000A06B0
		private void StoreFromWorkingArray(uint[] rguiData)
		{
			this.m_data1 = rguiData[0];
			this.m_data2 = rguiData[1];
			this.m_data3 = rguiData[2];
			this.m_data4 = rguiData[3];
		}

		// Token: 0x06001527 RID: 5415 RVA: 0x000A12E4 File Offset: 0x000A06E4
		private void SetToZero()
		{
			this.m_bLen = 1;
			this.m_data1 = (this.m_data2 = (this.m_data3 = (this.m_data4 = 0U)));
			this.m_bStatus = 1;
		}

		// Token: 0x06001528 RID: 5416 RVA: 0x000A1324 File Offset: 0x000A0724
		private void MakeInteger(out bool fFraction)
		{
			int i = (int)this.m_bScale;
			fFraction = false;
			while (i > 0)
			{
				uint num;
				if (i >= 9)
				{
					num = this.DivByULong(SqlDecimal.x_rgulShiftBase[8]);
					i -= 9;
				}
				else
				{
					num = this.DivByULong(SqlDecimal.x_rgulShiftBase[i - 1]);
					i = 0;
				}
				if (num != 0U)
				{
					fFraction = true;
				}
			}
			this.m_bScale = 0;
		}

		/// <summary>The Abs method gets the absolute value of the <see cref="T:System.Data.SqlTypes.SqlDecimal" /> parameter.</summary>
		/// <param name="n">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure whose <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> property contains the unsigned number representing the absolute value of the <see cref="T:System.Data.SqlTypes.SqlDecimal" /> parameter.</returns>
		// Token: 0x06001529 RID: 5417 RVA: 0x000A137C File Offset: 0x000A077C
		public static SqlDecimal Abs(SqlDecimal n)
		{
			if (n.IsNull)
			{
				return SqlDecimal.Null;
			}
			n.SetPositive();
			return n;
		}

		/// <summary>Returns the smallest whole number greater than or equal to the specified <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</summary>
		/// <param name="n">The <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure for which the ceiling value is to be calculated.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> representing the smallest whole number greater than or equal to the specified <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</returns>
		// Token: 0x0600152A RID: 5418 RVA: 0x000A13A0 File Offset: 0x000A07A0
		public static SqlDecimal Ceiling(SqlDecimal n)
		{
			if (n.IsNull)
			{
				return SqlDecimal.Null;
			}
			if (n.m_bScale == 0)
			{
				return n;
			}
			bool flag;
			n.MakeInteger(out flag);
			if (flag && n.IsPositive)
			{
				n.AddULong(1U);
			}
			if (n.FZero())
			{
				n.SetPositive();
			}
			return n;
		}

		/// <summary>Rounds a specified <see cref="T:System.Data.SqlTypes.SqlDecimal" /> number to the next lower whole number.</summary>
		/// <param name="n">The <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure for which the floor value is to be calculated.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure that contains the whole number part of this <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</returns>
		// Token: 0x0600152B RID: 5419 RVA: 0x000A13F4 File Offset: 0x000A07F4
		public static SqlDecimal Floor(SqlDecimal n)
		{
			if (n.IsNull)
			{
				return SqlDecimal.Null;
			}
			if (n.m_bScale == 0)
			{
				return n;
			}
			bool flag;
			n.MakeInteger(out flag);
			if (flag && !n.IsPositive)
			{
				n.AddULong(1U);
			}
			if (n.FZero())
			{
				n.SetPositive();
			}
			return n;
		}

		/// <summary>Gets a value that indicates the sign of a <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure's <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> property.</summary>
		/// <param name="n">The <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure whose sign is to be evaluated.</param>
		/// <returns>A number that indicates the sign of the <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</returns>
		// Token: 0x0600152C RID: 5420 RVA: 0x000A1448 File Offset: 0x000A0848
		public static SqlInt32 Sign(SqlDecimal n)
		{
			if (n.IsNull)
			{
				return SqlInt32.Null;
			}
			if (n == new SqlDecimal(0))
			{
				return SqlInt32.Zero;
			}
			if (n.IsNull)
			{
				return SqlInt32.Null;
			}
			if (!n.IsPositive)
			{
				return new SqlInt32(-1);
			}
			return new SqlInt32(1);
		}

		// Token: 0x0600152D RID: 5421 RVA: 0x000A14A4 File Offset: 0x000A08A4
		private static SqlDecimal Round(SqlDecimal n, int lPosition, bool fTruncate)
		{
			if (n.IsNull)
			{
				return SqlDecimal.Null;
			}
			if (lPosition >= 0)
			{
				lPosition = Math.Min(38, lPosition);
				if (lPosition >= (int)n.m_bScale)
				{
					return n;
				}
			}
			else
			{
				lPosition = Math.Max(-38, lPosition);
				if (lPosition < (int)(n.m_bScale - n.m_bPrec))
				{
					n.SetToZero();
					return n;
				}
			}
			uint num = 0U;
			int i = Math.Abs(lPosition - (int)n.m_bScale);
			uint num2 = 1U;
			while (i > 0)
			{
				if (i >= 9)
				{
					num = n.DivByULong(SqlDecimal.x_rgulShiftBase[8]);
					num2 = SqlDecimal.x_rgulShiftBase[8];
					i -= 9;
				}
				else
				{
					num = n.DivByULong(SqlDecimal.x_rgulShiftBase[i - 1]);
					num2 = SqlDecimal.x_rgulShiftBase[i - 1];
					i = 0;
				}
			}
			if (num2 > 1U)
			{
				num /= num2 / 10U;
			}
			if (n.FZero() && (fTruncate || num < 5U))
			{
				n.SetPositive();
				return n;
			}
			if (num >= 5U && !fTruncate)
			{
				n.AddULong(1U);
			}
			i = Math.Abs(lPosition - (int)n.m_bScale);
			while (i-- > 0)
			{
				n.MultByULong(10U);
			}
			return n;
		}

		/// <summary>Gets the number nearest the specified <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure's value with the specified precision.</summary>
		/// <param name="n">The <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure to be rounded.</param>
		/// <param name="position">The number of significant fractional digits (precision) in the return value.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure that contains the results of the rounding operation.</returns>
		// Token: 0x0600152E RID: 5422 RVA: 0x000A15AC File Offset: 0x000A09AC
		public static SqlDecimal Round(SqlDecimal n, int position)
		{
			return SqlDecimal.Round(n, position, false);
		}

		/// <summary>Truncates the specified <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure's value to the that you want position.</summary>
		/// <param name="n">The <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure to be truncated.</param>
		/// <param name="position">The decimal position to which the number will be truncated.</param>
		/// <returns>Supply a negative value for the <paramref name="position" /> parameter in order to truncate the value to the corresponding position to the left of the decimal point.</returns>
		// Token: 0x0600152F RID: 5423 RVA: 0x000A15C4 File Offset: 0x000A09C4
		public static SqlDecimal Truncate(SqlDecimal n, int position)
		{
			return SqlDecimal.Round(n, position, true);
		}

		/// <summary>Raises the value of the specified <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure to the specified exponential power.</summary>
		/// <param name="n">The <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure to be raised to a power.</param>
		/// <param name="exp">A double value that indicates the power to which the number should be raised.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure that contains the results.</returns>
		// Token: 0x06001530 RID: 5424 RVA: 0x000A15DC File Offset: 0x000A09DC
		public static SqlDecimal Power(SqlDecimal n, double exp)
		{
			if (n.IsNull)
			{
				return SqlDecimal.Null;
			}
			byte precision = n.Precision;
			int scale = (int)n.Scale;
			double num = n.ToDouble();
			n = new SqlDecimal(Math.Pow(num, exp));
			n.AdjustScale(scale - (int)n.Scale, true);
			n.m_bPrec = SqlDecimal.MaxPrecision;
			return n;
		}

		/// <summary>Compares this <see cref="T:System.Data.SqlTypes.SqlDecimal" /> instance to the supplied <see cref="T:System.Object" /> and returns an indication of their relative values.</summary>
		/// <param name="value">The <see cref="T:System.Object" /> to be compared.</param>
		/// <returns>A signed number that indicates the relative values of the instance and the object.  
		///   Return Value  
		///
		///   Condition  
		///
		///   Less than zero  
		///
		///   This instance is less than the object.  
		///
		///   Zero  
		///
		///   This instance is the same as the object.  
		///
		///   Greater than zero  
		///
		///   This instance is greater than the object  
		///
		///  -or-  
		///
		///  The object is a null reference (<see langword="Nothing" /> in Visual Basic)</returns>
		// Token: 0x06001531 RID: 5425 RVA: 0x000A163C File Offset: 0x000A0A3C
		public int CompareTo(object value)
		{
			if (value is SqlDecimal)
			{
				SqlDecimal sqlDecimal = (SqlDecimal)value;
				return this.CompareTo(sqlDecimal);
			}
			throw ADP.WrongType(value.GetType(), typeof(SqlDecimal));
		}

		/// <summary>Compares this <see cref="T:System.Data.SqlTypes.SqlDecimal" /> instance to the supplied <see cref="T:System.Data.SqlTypes.SqlDecimal" /> object and returns an indication of their relative values.</summary>
		/// <param name="value">The <see cref="T:System.Data.SqlTypes.SqlDecimal" /> to be compared.</param>
		/// <returns>A signed number that indicates the relative values of the instance and the object.  
		///   Return value  
		///
		///   Condition  
		///
		///   Less than zero  
		///
		///   This instance is less than the object.  
		///
		///   Zero  
		///
		///   This instance is the same as the object.  
		///
		///   Greater than zero  
		///
		///   This instance is greater than the object  
		///
		///  -or-  
		///
		///  The object is a null reference (<see langword="Nothing" /> in Visual Basic)</returns>
		// Token: 0x06001532 RID: 5426 RVA: 0x000A1678 File Offset: 0x000A0A78
		public int CompareTo(SqlDecimal value)
		{
			if (this.IsNull)
			{
				if (!value.IsNull)
				{
					return -1;
				}
				return 0;
			}
			else
			{
				if (value.IsNull)
				{
					return 1;
				}
				if (this < value)
				{
					return -1;
				}
				if (this > value)
				{
					return 1;
				}
				return 0;
			}
		}

		/// <summary>Compares the supplied <see cref="T:System.Object" /> parameter to the <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> property of the <see cref="T:System.Data.SqlTypes.SqlDecimal" /> instance.</summary>
		/// <param name="value">The <see cref="T:System.Object" /> to be compared.</param>
		/// <returns>
		///   <see langword="true" /> if object is an instance of <see cref="T:System.Data.SqlTypes.SqlDecimal" /> and the two are equal. Otherwise, <see langword="false" />.</returns>
		// Token: 0x06001533 RID: 5427 RVA: 0x000A16D0 File Offset: 0x000A0AD0
		public override bool Equals(object value)
		{
			if (!(value is SqlDecimal))
			{
				return false;
			}
			SqlDecimal sqlDecimal = (SqlDecimal)value;
			if (sqlDecimal.IsNull || this.IsNull)
			{
				return sqlDecimal.IsNull && this.IsNull;
			}
			return (this == sqlDecimal).Value;
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06001534 RID: 5428 RVA: 0x000A1728 File Offset: 0x000A0B28
		public override int GetHashCode()
		{
			if (this.IsNull)
			{
				return 0;
			}
			SqlDecimal sqlDecimal = this;
			int num = (int)sqlDecimal.CalculatePrecision();
			sqlDecimal.AdjustScale(38 - num, true);
			int bLen = (int)sqlDecimal.m_bLen;
			int num2 = 0;
			int[] data = sqlDecimal.Data;
			for (int i = 0; i < bLen; i++)
			{
				int num3 = (num2 >> 28) & 255;
				num2 <<= 4;
				num2 = num2 ^ data[i] ^ num3;
			}
			return num2;
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <returns>An <see langword="XmlSchema" />.</returns>
		// Token: 0x06001535 RID: 5429 RVA: 0x000A1798 File Offset: 0x000A0B98
		XmlSchema IXmlSerializable.GetSchema()
		{
			return null;
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <param name="reader">
		///   <see langword="XmlReader" />
		/// </param>
		// Token: 0x06001536 RID: 5430 RVA: 0x000A17A8 File Offset: 0x000A0BA8
		void IXmlSerializable.ReadXml(XmlReader reader)
		{
			string attribute = reader.GetAttribute("nil", "http://www.w3.org/2001/XMLSchema-instance");
			if (attribute != null && XmlConvert.ToBoolean(attribute))
			{
				reader.ReadElementString();
				this.m_bStatus = 254 & this.m_bStatus;
				return;
			}
			SqlDecimal sqlDecimal = SqlDecimal.Parse(reader.ReadElementString());
			this.m_bStatus = sqlDecimal.m_bStatus;
			this.m_bLen = sqlDecimal.m_bLen;
			this.m_bPrec = sqlDecimal.m_bPrec;
			this.m_bScale = sqlDecimal.m_bScale;
			this.m_data1 = sqlDecimal.m_data1;
			this.m_data2 = sqlDecimal.m_data2;
			this.m_data3 = sqlDecimal.m_data3;
			this.m_data4 = sqlDecimal.m_data4;
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <param name="writer">
		///   <see langword="XmlWriter" />
		/// </param>
		// Token: 0x06001537 RID: 5431 RVA: 0x000A1858 File Offset: 0x000A0C58
		void IXmlSerializable.WriteXml(XmlWriter writer)
		{
			if (this.IsNull)
			{
				writer.WriteAttributeString("xsi", "nil", "http://www.w3.org/2001/XMLSchema-instance", "true");
				return;
			}
			writer.WriteString(this.ToString());
		}

		/// <summary>Returns the XML Schema definition language (XSD) of the specified <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</summary>
		/// <param name="schemaSet">A <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</param>
		/// <returns>A <see langword="string" /> value that indicates the XSD of the specified <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</returns>
		// Token: 0x06001538 RID: 5432 RVA: 0x000A189C File Offset: 0x000A0C9C
		public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet)
		{
			return new XmlQualifiedName("decimal", "http://www.w3.org/2001/XMLSchema");
		}

		// Token: 0x04000D90 RID: 3472
		internal byte m_bStatus;

		// Token: 0x04000D91 RID: 3473
		internal byte m_bLen;

		// Token: 0x04000D92 RID: 3474
		internal byte m_bPrec;

		// Token: 0x04000D93 RID: 3475
		internal byte m_bScale;

		// Token: 0x04000D94 RID: 3476
		internal uint m_data1;

		// Token: 0x04000D95 RID: 3477
		internal uint m_data2;

		// Token: 0x04000D96 RID: 3478
		internal uint m_data3;

		// Token: 0x04000D97 RID: 3479
		internal uint m_data4;

		// Token: 0x04000D98 RID: 3480
		private const byte NUMERIC_MAX_PRECISION = 38;

		/// <summary>A constant representing the largest possible value for the <see cref="P:System.Data.SqlTypes.SqlDecimal.Precision" /> property.</summary>
		// Token: 0x04000D99 RID: 3481
		public static readonly byte MaxPrecision = 38;

		/// <summary>A constant representing the maximum value for the <see cref="P:System.Data.SqlTypes.SqlDecimal.Scale" /> property.</summary>
		// Token: 0x04000D9A RID: 3482
		public static readonly byte MaxScale = 38;

		// Token: 0x04000D9B RID: 3483
		private const byte x_bNullMask = 1;

		// Token: 0x04000D9C RID: 3484
		private const byte x_bIsNull = 0;

		// Token: 0x04000D9D RID: 3485
		private const byte x_bNotNull = 1;

		// Token: 0x04000D9E RID: 3486
		private const byte x_bReverseNullMask = 254;

		// Token: 0x04000D9F RID: 3487
		private const byte x_bSignMask = 2;

		// Token: 0x04000DA0 RID: 3488
		private const byte x_bPositive = 0;

		// Token: 0x04000DA1 RID: 3489
		private const byte x_bNegative = 2;

		// Token: 0x04000DA2 RID: 3490
		private const byte x_bReverseSignMask = 253;

		// Token: 0x04000DA3 RID: 3491
		private const uint x_uiZero = 0U;

		// Token: 0x04000DA4 RID: 3492
		private const int x_cNumeMax = 4;

		// Token: 0x04000DA5 RID: 3493
		private const long x_lInt32Base = 4294967296L;

		// Token: 0x04000DA6 RID: 3494
		private const ulong x_ulInt32Base = 4294967296UL;

		// Token: 0x04000DA7 RID: 3495
		private const ulong x_ulInt32BaseForMod = 4294967295UL;

		// Token: 0x04000DA8 RID: 3496
		internal const ulong x_llMax = 9223372036854775807UL;

		// Token: 0x04000DA9 RID: 3497
		private const uint x_ulBase10 = 10U;

		// Token: 0x04000DAA RID: 3498
		private const double DUINT_BASE = 4294967296.0;

		// Token: 0x04000DAB RID: 3499
		private const double DUINT_BASE2 = 1.8446744073709552E+19;

		// Token: 0x04000DAC RID: 3500
		private const double DUINT_BASE3 = 7.922816251426434E+28;

		// Token: 0x04000DAD RID: 3501
		private const double DMAX_NUME = 1E+38;

		// Token: 0x04000DAE RID: 3502
		private const uint DBL_DIG = 17U;

		// Token: 0x04000DAF RID: 3503
		private const byte x_cNumeDivScaleMin = 6;

		// Token: 0x04000DB0 RID: 3504
		private static readonly uint[] x_rgulShiftBase = new uint[] { 10U, 100U, 1000U, 10000U, 100000U, 1000000U, 10000000U, 100000000U, 1000000000U };

		// Token: 0x04000DB1 RID: 3505
		private static readonly uint[] DecimalHelpersLo = new uint[]
		{
			10U, 100U, 1000U, 10000U, 100000U, 1000000U, 10000000U, 100000000U, 1000000000U, 1410065408U,
			1215752192U, 3567587328U, 1316134912U, 276447232U, 2764472320U, 1874919424U, 1569325056U, 2808348672U, 2313682944U, 1661992960U,
			3735027712U, 2990538752U, 4135583744U, 2701131776U, 1241513984U, 3825205248U, 3892314112U, 268435456U, 2684354560U, 1073741824U,
			2147483648U, 0U, 0U, 0U, 0U, 0U, 0U, 0U
		};

		// Token: 0x04000DB2 RID: 3506
		private static readonly uint[] DecimalHelpersMid = new uint[]
		{
			0U, 0U, 0U, 0U, 0U, 0U, 0U, 0U, 0U, 2U,
			23U, 232U, 2328U, 23283U, 232830U, 2328306U, 23283064U, 232830643U, 2328306436U, 1808227885U,
			902409669U, 434162106U, 46653770U, 466537709U, 370409800U, 3704098002U, 2681241660U, 1042612833U, 1836193738U, 1182068202U,
			3230747430U, 2242703233U, 952195850U, 932023908U, 730304488U, 3008077584U, 16004768U, 160047680U
		};

		// Token: 0x04000DB3 RID: 3507
		private static readonly uint[] DecimalHelpersHi = new uint[]
		{
			0U, 0U, 0U, 0U, 0U, 0U, 0U, 0U, 0U, 0U,
			0U, 0U, 0U, 0U, 0U, 0U, 0U, 0U, 0U, 5U,
			54U, 542U, 5421U, 54210U, 542101U, 5421010U, 54210108U, 542101086U, 1126043566U, 2670501072U,
			935206946U, 762134875U, 3326381459U, 3199043520U, 1925664130U, 2076772117U, 3587851993U, 1518781562U
		};

		// Token: 0x04000DB4 RID: 3508
		private static readonly uint[] DecimalHelpersHiHi = new uint[]
		{
			0U, 0U, 0U, 0U, 0U, 0U, 0U, 0U, 0U, 0U,
			0U, 0U, 0U, 0U, 0U, 0U, 0U, 0U, 0U, 0U,
			0U, 0U, 0U, 0U, 0U, 0U, 0U, 0U, 1U, 12U,
			126U, 1262U, 12621U, 126217U, 1262177U, 12621774U, 126217744U, 1262177448U
		};

		// Token: 0x04000DB5 RID: 3509
		private const int HelperTableStartIndexLo = 5;

		// Token: 0x04000DB6 RID: 3510
		private const int HelperTableStartIndexMid = 15;

		// Token: 0x04000DB7 RID: 3511
		private const int HelperTableStartIndexHi = 24;

		// Token: 0x04000DB8 RID: 3512
		private const int HelperTableStartIndexHiHi = 33;

		// Token: 0x04000DB9 RID: 3513
		private static readonly byte[] rgCLenFromPrec = new byte[]
		{
			1, 1, 1, 1, 1, 1, 1, 1, 1, 2,
			2, 2, 2, 2, 2, 2, 2, 2, 2, 3,
			3, 3, 3, 3, 3, 3, 3, 3, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4
		};

		// Token: 0x04000DBA RID: 3514
		private const uint x_ulT1 = 10U;

		// Token: 0x04000DBB RID: 3515
		private const uint x_ulT2 = 100U;

		// Token: 0x04000DBC RID: 3516
		private const uint x_ulT3 = 1000U;

		// Token: 0x04000DBD RID: 3517
		private const uint x_ulT4 = 10000U;

		// Token: 0x04000DBE RID: 3518
		private const uint x_ulT5 = 100000U;

		// Token: 0x04000DBF RID: 3519
		private const uint x_ulT6 = 1000000U;

		// Token: 0x04000DC0 RID: 3520
		private const uint x_ulT7 = 10000000U;

		// Token: 0x04000DC1 RID: 3521
		private const uint x_ulT8 = 100000000U;

		// Token: 0x04000DC2 RID: 3522
		private const uint x_ulT9 = 1000000000U;

		// Token: 0x04000DC3 RID: 3523
		private const ulong x_dwlT10 = 10000000000UL;

		// Token: 0x04000DC4 RID: 3524
		private const ulong x_dwlT11 = 100000000000UL;

		// Token: 0x04000DC5 RID: 3525
		private const ulong x_dwlT12 = 1000000000000UL;

		// Token: 0x04000DC6 RID: 3526
		private const ulong x_dwlT13 = 10000000000000UL;

		// Token: 0x04000DC7 RID: 3527
		private const ulong x_dwlT14 = 100000000000000UL;

		// Token: 0x04000DC8 RID: 3528
		private const ulong x_dwlT15 = 1000000000000000UL;

		// Token: 0x04000DC9 RID: 3529
		private const ulong x_dwlT16 = 10000000000000000UL;

		// Token: 0x04000DCA RID: 3530
		private const ulong x_dwlT17 = 100000000000000000UL;

		// Token: 0x04000DCB RID: 3531
		private const ulong x_dwlT18 = 1000000000000000000UL;

		// Token: 0x04000DCC RID: 3532
		private const ulong x_dwlT19 = 10000000000000000000UL;

		/// <summary>Represents a <see cref="T:System.DBNull" /> that can be assigned to this instance of the <see cref="T:System.Data.SqlTypes.SqlDecimal" /> class.</summary>
		// Token: 0x04000DCD RID: 3533
		public static readonly SqlDecimal Null = new SqlDecimal(true);

		/// <summary>A constant representing the minimum value for a <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</summary>
		// Token: 0x04000DCE RID: 3534
		public static readonly SqlDecimal MinValue = SqlDecimal.Parse("-99999999999999999999999999999999999999");

		/// <summary>A constant representing the maximum value of a <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</summary>
		// Token: 0x04000DCF RID: 3535
		public static readonly SqlDecimal MaxValue = SqlDecimal.Parse("99999999999999999999999999999999999999");
	}
}
