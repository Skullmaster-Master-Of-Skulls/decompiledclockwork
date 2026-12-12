using System;
using System.Collections;
using System.IO;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.Color;
using Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Tags;
using Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Types;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Icc
{
	// Token: 0x02000D8F RID: 3471
	public abstract class ICCProfile
	{
		// Token: 0x17000854 RID: 2132
		// (get) Token: 0x060067F3 RID: 26611 RVA: 0x00544FA8 File Offset: 0x00543FA8
		// (set) Token: 0x060067F4 RID: 26612 RVA: 0x00544FF0 File Offset: 0x00543FF0
		private int ProfileSize
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜁ.dwProfileSize;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜁ.dwProfileSize = value;
			}
		}

		// Token: 0x17000855 RID: 2133
		// (get) Token: 0x060067F5 RID: 26613 RVA: 0x00545038 File Offset: 0x00544038
		// (set) Token: 0x060067F6 RID: 26614 RVA: 0x00545080 File Offset: 0x00544080
		private int CMMTypeSignature
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return this.ᜁ.dwCMMTypeSignature;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				this.ᜁ.dwCMMTypeSignature = value;
			}
		}

		// Token: 0x17000856 RID: 2134
		// (get) Token: 0x060067F7 RID: 26615 RVA: 0x005450C8 File Offset: 0x005440C8
		// (set) Token: 0x060067F8 RID: 26616 RVA: 0x00545110 File Offset: 0x00544110
		private int ProfileClass
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜁ.dwProfileClass;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜁ.dwProfileClass = value;
			}
		}

		// Token: 0x17000857 RID: 2135
		// (get) Token: 0x060067F9 RID: 26617 RVA: 0x00545158 File Offset: 0x00544158
		// (set) Token: 0x060067FA RID: 26618 RVA: 0x005451A0 File Offset: 0x005441A0
		private int ColorSpaceType
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜁ.dwColorSpaceType;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜁ.dwColorSpaceType = value;
			}
		}

		// Token: 0x17000858 RID: 2136
		// (get) Token: 0x060067FB RID: 26619 RVA: 0x005451E8 File Offset: 0x005441E8
		// (set) Token: 0x060067FC RID: 26620 RVA: 0x00545230 File Offset: 0x00544230
		private int PCSType
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜁ.dwPCSType;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				this.ᜁ.dwPCSType = value;
			}
		}

		// Token: 0x17000859 RID: 2137
		// (get) Token: 0x060067FD RID: 26621 RVA: 0x00545278 File Offset: 0x00544278
		// (set) Token: 0x060067FE RID: 26622 RVA: 0x005452C0 File Offset: 0x005442C0
		private int ProfileSignature
		{
			get
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				return this.ᜁ.dwProfileSignature;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜁ.dwProfileSignature = value;
			}
		}

		// Token: 0x1700085A RID: 2138
		// (get) Token: 0x060067FF RID: 26623 RVA: 0x00545308 File Offset: 0x00544308
		// (set) Token: 0x06006800 RID: 26624 RVA: 0x00545350 File Offset: 0x00544350
		private int PlatformSignature
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜁ.dwPlatformSignature;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜁ.dwPlatformSignature = value;
			}
		}

		// Token: 0x1700085B RID: 2139
		// (get) Token: 0x06006801 RID: 26625 RVA: 0x00545398 File Offset: 0x00544398
		// (set) Token: 0x06006802 RID: 26626 RVA: 0x005453E0 File Offset: 0x005443E0
		private int CMMFlags
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜁ.dwCMMFlags;
			}
			set
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				this.ᜁ.dwCMMFlags = value;
			}
		}

		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x06006803 RID: 26627 RVA: 0x00545428 File Offset: 0x00544428
		// (set) Token: 0x06006804 RID: 26628 RVA: 0x00545470 File Offset: 0x00544470
		private int DeviceManufacturer
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return this.ᜁ.dwDeviceManufacturer;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜁ.dwDeviceManufacturer = value;
			}
		}

		// Token: 0x1700085D RID: 2141
		// (get) Token: 0x06006805 RID: 26629 RVA: 0x005454B8 File Offset: 0x005444B8
		// (set) Token: 0x06006806 RID: 26630 RVA: 0x00545500 File Offset: 0x00544500
		private int DeviceModel
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return this.ᜁ.dwDeviceModel;
			}
			set
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				this.ᜁ.dwDeviceModel = value;
			}
		}

		// Token: 0x1700085E RID: 2142
		// (get) Token: 0x06006807 RID: 26631 RVA: 0x00545548 File Offset: 0x00544548
		// (set) Token: 0x06006808 RID: 26632 RVA: 0x00545590 File Offset: 0x00544590
		private int DeviceAttributes1
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜁ.dwDeviceAttributes1;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				this.ᜁ.dwDeviceAttributes1 = value;
			}
		}

		// Token: 0x1700085F RID: 2143
		// (get) Token: 0x06006809 RID: 26633 RVA: 0x005455D8 File Offset: 0x005445D8
		// (set) Token: 0x0600680A RID: 26634 RVA: 0x00545620 File Offset: 0x00544620
		private int DeviceAttributesReserved
		{
			get
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				return this.ᜁ.dwDeviceAttributesReserved;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				this.ᜁ.dwDeviceAttributesReserved = value;
			}
		}

		// Token: 0x17000860 RID: 2144
		// (get) Token: 0x0600680B RID: 26635 RVA: 0x00545668 File Offset: 0x00544668
		// (set) Token: 0x0600680C RID: 26636 RVA: 0x005456B0 File Offset: 0x005446B0
		private int RenderingIntent
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return this.ᜁ.dwRenderingIntent;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				this.ᜁ.dwRenderingIntent = value;
			}
		}

		// Token: 0x17000861 RID: 2145
		// (get) Token: 0x0600680D RID: 26637 RVA: 0x005456F8 File Offset: 0x005446F8
		// (set) Token: 0x0600680E RID: 26638 RVA: 0x00545740 File Offset: 0x00544740
		private int CreatorSig
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜁ.dwCreatorSig;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜁ.dwCreatorSig = value;
			}
		}

		// Token: 0x17000862 RID: 2146
		// (get) Token: 0x0600680F RID: 26639 RVA: 0x00545788 File Offset: 0x00544788
		// (set) Token: 0x06006810 RID: 26640 RVA: 0x005457D0 File Offset: 0x005447D0
		private ICCProfileVersion ProfileVersion
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return this.ᜁ.profileVersion;
			}
			set
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				this.ᜁ.profileVersion = value;
			}
		}

		// Token: 0x17000863 RID: 2147
		// (set) Token: 0x06006811 RID: 26641 RVA: 0x00545818 File Offset: 0x00544818
		private XYZNumber PCSIlluminant
		{
			set
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				this.ᜁ.PCSIlluminant = value;
			}
		}

		// Token: 0x17000864 RID: 2148
		// (set) Token: 0x06006812 RID: 26642 RVA: 0x00545860 File Offset: 0x00544860
		private ICCDateTime DateTime
		{
			set
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜁ.dateTime = value;
			}
		}

		// Token: 0x17000865 RID: 2149
		// (get) Token: 0x06006813 RID: 26643 RVA: 0x005458A8 File Offset: 0x005448A8
		public virtual ICCProfileHeader Header
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜁ;
			}
		}

		// Token: 0x17000866 RID: 2150
		// (get) Token: 0x06006814 RID: 26644 RVA: 0x005458EC File Offset: 0x005448EC
		public virtual ICCTagTable TagTable
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜂ;
			}
		}

		// Token: 0x06006815 RID: 26645 RVA: 0x00545930 File Offset: 0x00544930
		public static int getIntFromString(string fourChar)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			byte[] array = spr\u238D.ᜀ(fourChar);
			return ICCProfile.getInt(array, 0);
		}

		// Token: 0x06006816 RID: 26646 RVA: 0x0054597C File Offset: 0x0054497C
		public static XYZNumber getXYZNumber(byte[] data, int offset)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			int @int = ICCProfile.getInt(data, offset);
			int int2 = ICCProfile.getInt(data, offset + 4);
			int int3 = ICCProfile.getInt(data, offset + 8);
			return new XYZNumber(@int, int2, int3);
		}

		// Token: 0x06006817 RID: 26647 RVA: 0x005459DC File Offset: 0x005449DC
		public static ICCProfileVersion getICCProfileVersion(byte[] data, int offset)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			byte b = data[offset];
			byte b2 = data[offset + 1];
			byte b3 = data[offset + 2];
			byte b4 = data[offset + 3];
			return new ICCProfileVersion(b, b2, b3, b4);
		}

		// Token: 0x06006818 RID: 26648 RVA: 0x00545A38 File Offset: 0x00544A38
		public static ICCDateTime getICCDateTime(byte[] data, int offset)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			short @short = ICCProfile.getShort(data, offset);
			short short2 = ICCProfile.getShort(data, offset + 2);
			short short3 = ICCProfile.getShort(data, offset + 4);
			short short4 = ICCProfile.getShort(data, offset + 6);
			short short5 = ICCProfile.getShort(data, offset + 8);
			short short6 = ICCProfile.getShort(data, offset + 10);
			return new ICCDateTime(@short, short2, short3, short4, short5, short6);
		}

		// Token: 0x06006819 RID: 26649 RVA: 0x00545AC0 File Offset: 0x00544AC0
		public static string getString(byte[] bfr, int offset, int length, bool swap)
		{
			switch (0)
			{
			default:
			{
				byte[] array;
				for (;;)
				{
					array = new byte[length];
					int num = 10;
					for (;;)
					{
						int num2;
						int num3;
						int num4;
						int num5;
						int num6;
						switch (num)
						{
						case 0:
							goto IL_008F;
						case 1:
							num = 8;
							continue;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_008F;
							default:
								if (false)
								{
								}
								num2 = 1;
								goto IL_00ED;
							}
							break;
						case 3:
							num = 2;
							continue;
						case 4:
							if (true)
							{
							}
							if (num3 >= length)
							{
								num = 0;
								continue;
							}
							array[num3] = bfr[num4];
							num4 += num5;
							num3++;
							num = 6;
							continue;
						case 5:
							num6 = offset + length - 1;
							goto IL_0128;
						case 6:
							goto IL_0071;
						case 7:
							if (!swap)
							{
								num = 1;
								continue;
							}
							num = 5;
							continue;
						case 8:
							num6 = offset;
							goto IL_0128;
						case 9:
							goto IL_0071;
						case 10:
							if (!swap)
							{
								num = 3;
								continue;
							}
							num = 11;
							continue;
						case 11:
							num2 = -1;
							goto IL_00ED;
						}
						break;
						IL_0071:
						num = 4;
						continue;
						IL_00ED:
						num5 = num2;
						num = 7;
						continue;
						IL_0128:
						int num7 = num6;
						num3 = 0;
						num4 = num7;
						num = 9;
					}
				}
				IL_008F:
				return new string(spr\u238D.ᜀ(array));
			}
			}
		}

		// Token: 0x0600681A RID: 26650 RVA: 0x00545C18 File Offset: 0x00544C18
		public static short getShort(byte[] bfr, int off, bool swap)
		{
			int num;
			int num2;
			for (;;)
			{
				num = (int)(bfr[off] & byte.MaxValue);
				num2 = (int)(bfr[off + 1] & byte.MaxValue);
				int num3 = 0;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						if (swap)
						{
							num3 = 3;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							num3 = 1;
							continue;
						}
						break;
					case 1:
						num3 = 2;
						continue;
					case 2:
						goto IL_0080;
					case 3:
						goto IL_0071;
					}
					break;
				}
			}
			IL_0071:
			short num4 = (short)((num2 << 8) | num);
			goto IL_008F;
			IL_0080:
			if (true)
			{
			}
			num4 = (short)((num << 8) | num2);
			IL_008F:
			return num4;
		}

		// Token: 0x0600681B RID: 26651 RVA: 0x00545CB8 File Offset: 0x00544CB8
		public static short getShort(byte[] bfr, int off)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			int num = (int)(bfr[off] & byte.MaxValue);
			int num2 = (int)(bfr[off + 1] & byte.MaxValue);
			return (short)((num << 8) | num2);
		}

		// Token: 0x0600681C RID: 26652 RVA: 0x00545D10 File Offset: 0x00544D10
		public static byte[] setInt(int d)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return ICCProfile.setInt(d, new byte[4]);
		}

		// Token: 0x0600681D RID: 26653 RVA: 0x00545D58 File Offset: 0x00544D58
		public static byte[] setInt(int d, byte[] b)
		{
			int num = 4;
			for (;;)
			{
				int num2;
				switch (num)
				{
				case 0:
					return b;
				case 1:
					if (num2 >= 4)
					{
						num = 0;
						continue;
					}
					b[num2] = (byte)(d & 255);
					d >>= 8;
					num2++;
					goto IL_0069;
				case 2:
					goto IL_0073;
				case 3:
					goto IL_00A6;
				case 5:
					goto IL_00A6;
				case 6:
					b = new byte[4];
					num = 2;
					continue;
				}
				if (b != null)
				{
					goto IL_0073;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num = 6;
					continue;
				}
				IL_0069:
				num = 3;
				continue;
				IL_0073:
				num2 = 0;
				if (true)
				{
				}
				num = 5;
				continue;
				IL_00A6:
				num = 1;
			}
			return b;
		}

		// Token: 0x0600681E RID: 26654 RVA: 0x00545E28 File Offset: 0x00544E28
		public static byte[] setLong(long d)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return ICCProfile.setLong(d, new byte[4]);
		}

		// Token: 0x0600681F RID: 26655 RVA: 0x00545E70 File Offset: 0x00544E70
		public static byte[] setLong(long d, byte[] b)
		{
			int num = 2;
			for (;;)
			{
				int num2;
				switch (num)
				{
				case 0:
					return b;
				case 1:
					goto IL_00A7;
				case 3:
					goto IL_007C;
				case 4:
					goto IL_00A7;
				case 5:
					b = new byte[8];
					num = 3;
					continue;
				case 6:
					if (num2 >= 8)
					{
						num = 0;
						continue;
					}
					b[num2] = (byte)(d & 255L);
					d >>= 8;
					num2++;
					goto IL_006A;
				}
				if (b != null)
				{
					goto IL_007C;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num = 5;
					continue;
				}
				IL_006A:
				if (true)
				{
				}
				num = 1;
				continue;
				IL_007C:
				num2 = 0;
				num = 4;
				continue;
				IL_00A7:
				num = 6;
			}
			return b;
		}

		// Token: 0x06006820 RID: 26656 RVA: 0x00545F44 File Offset: 0x00544F44
		public static int getInt(byte[] bfr, int off, bool swap)
		{
			int num = (int)ICCProfile.getShort(bfr, off, swap) & 65535;
			int num2 = (int)ICCProfile.getShort(bfr, off + 2, swap) & 65535;
			if (swap)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					return (num2 << 16) | num;
				}
			}
			if (true)
			{
			}
			return (num << 16) | num2;
		}

		// Token: 0x06006821 RID: 26657 RVA: 0x00545FB4 File Offset: 0x00544FB4
		public static int getInt(byte[] bfr, int off)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			int num = (int)ICCProfile.getShort(bfr, off) & 65535;
			int num2 = (int)ICCProfile.getShort(bfr, off + 2) & 65535;
			return (num << 16) | num2;
		}

		// Token: 0x06006822 RID: 26658 RVA: 0x00546014 File Offset: 0x00545014
		public static long getLong(byte[] bfr, int off)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			long num = (long)(ICCProfile.getInt(bfr, off) & -1);
			long num2 = (long)(ICCProfile.getInt(bfr, off + 4) & -1);
			return (num << 32) | num2;
		}

		// Token: 0x06006823 RID: 26659 RVA: 0x00546070 File Offset: 0x00545070
		private ICCProfile()
		{
			int num = 1;
			base..ctor();
			throw new ICCProfileException(PdfNamedAction.b("ᙾ\ued80\uef82\ue084\ue086\ue888\ue78a권ﮎﺐ뎒ﲔ練\uef98\uf49a\uf69c爵膠욢좤\ud7a6\udda8튪趬첮\udeb0\uddb2운쎶쮸캺\udebc쮾껀뇂", num));
		}

		// Token: 0x06006824 RID: 26660 RVA: 0x005460A0 File Offset: 0x005450A0
		protected internal ICCProfile(ColorSpace csm)
		{
			this.ᜄ = csm.pl;
			this.ᜃ = csm.ICCProfile;
			this.ᜀ(this.ᜃ);
		}

		// Token: 0x06006825 RID: 26661 RVA: 0x005460D8 File Offset: 0x005450D8
		private void ᜀ(byte[] A_0)
		{
			int num = 3;
			for (;;)
			{
				this.ᜁ = new ICCProfileHeader(A_0);
				this.ᜂ = ICCTagTable.createInstance(A_0);
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (true)
						{
						}
						num2 = 10;
						continue;
					case 1:
						goto IL_0077;
					case 2:
						goto IL_011D;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_008F;
						default:
							if (false)
							{
							}
							num2 = 8;
							continue;
						}
						break;
					case 4:
						goto IL_009A;
					case 5:
						if (this.ProfileClass == ICCProfile.kdwDisplayProfile)
						{
							num2 = 7;
							continue;
						}
						goto IL_011D;
					case 6:
						if (this.PCSType != ICCProfile.kdwXYZData)
						{
							goto IL_008F;
						}
						return;
					case 7:
					{
						string text = PdfNamedAction.b("쾀첂톄슆ꢈꪊ권\udb8e\uf490\uf092ﶔ練\uf098\uf89aﲜ\uf39e춠\udaa2覤螦\udda8쎪쒬\udcae醰쎲잴\ud8b6\udfb8튺톼\udabe\ue1c0ꫂ뛄\ue7c6\ua8c8\uebca觌ꛎꋐꏒ맔뛖ꃘﯚ규귞軠藢賤详賨쟪췬臮黰蟲헴零韸\udbfa듼釾焀瘂焄✆夈礊戌椎砐缒瀔㬖㤘稚猜笞Ġ圢䴤刦娨ପ䐬尮ᄰ崲娴䌶\u1938娺ᴼ䤾\u2040⽂ⱄ⍆楈᥊⡌㱎═⅒㱔㑖ⵘ㹚㥜罞⡠\u2062♤䝦ᥨᥪɬ८ᡰὲ\u1074奶奸㍺ቼࡾ\ue480\uf582\ue084\uf586ꖈꮊ\ue48cﮎ놐朗\ue694랖\ue898\uee9a\uf49c\ueb9e쒠莢햤좦\udaa8\ud8aa쒬춮\uddb0횲閴쎶톸\udaba즼龾뗀ꯂ계듆\ue9c8믊뿌ꃎ럐뫒맔닖律닚껜\uffde铠郢蓤藦藨軪췬軮苰폲铴ퟶ꯸黺軼课猀樂昄猆氈漊ⴌ䘎刐倒㔔朖欘琚笜瘞䴠䘢तܦ娨䐪ബ嬮夰娲䘴᜶娸吺夼娾慀㑂ⱄ⭆╈歊\u244c⡎㽐㱒❔㉖祘⽚㕜㙞በ䍢ᙤ፦ࡨὪ\u086c佮ၰᵲᅴ坶ॸॺቼ᱾\ue480\ue682\ue184Ꞇﺈ\ue28a歷\ue78e놐\ue392\ue794\uf896滛ﺚ\uee9c\uec9e좠춢스覦", num);
						FacilityManager.getMsgLogger().printmsg(2, text);
						num2 = 2;
						continue;
					}
					case 8:
						if (this.ProfileClass == ICCProfile.kdwDisplayProfile)
						{
							num2 = 1;
							continue;
						}
						goto IL_0117;
					case 9:
						if (this.ProfileSignature == ICCProfile.kdwProfileSignature)
						{
							num2 = 0;
							continue;
						}
						goto IL_0117;
					case 10:
						if (this.ProfileClass != ICCProfile.kdwInputProfile)
						{
							num2 = 3;
							continue;
						}
						goto IL_0077;
					}
					break;
					IL_0077:
					num2 = 6;
					continue;
					IL_008F:
					num2 = 4;
					continue;
					IL_011D:
					num2 = 9;
				}
			}
			IL_009A:
			IL_0117:
			throw new ICCProfileInvalidException();
		}

		// Token: 0x06006826 RID: 26662 RVA: 0x00546254 File Offset: 0x00545254
		public override string ToString()
		{
			int num = 11;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			StringBuilder stringBuilder = new StringBuilder(PdfNamedAction.b("튈슊캌첎손\ue192杖\uf196\uf098\uf79a\uf89cꖞ", num));
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append(ICCProfile.ᜀ).Append(this.ᜁ);
			stringBuilder2.Append(ICCProfile.ᜀ).Append(ICCProfile.ᜀ).Append(this.ᜂ);
			stringBuilder.Append(ColorSpace.indent(PdfNamedAction.b("ꦈꮊ", num), stringBuilder2));
			return stringBuilder.Append(PdfNamedAction.b("품", num)).ToString();
		}

		// Token: 0x06006827 RID: 26663 RVA: 0x00546320 File Offset: 0x00545320
		public static string toHexString(byte i)
		{
			int num = 7;
			int num2 = 2;
			string text;
			for (;;)
			{
				string text2;
				switch (num2)
				{
				case 0:
					return text;
				case 1:
					if (i >= 16)
					{
						num2 = 7;
						continue;
					}
					num2 = 6;
					continue;
				case 3:
					if (text.Length > 2)
					{
						goto IL_00D7;
					}
					return text;
				case 4:
					num2 = 1;
					continue;
				case 5:
					text2 = "";
					goto IL_00B5;
				case 6:
					text2 = PdfNamedAction.b("떄", num);
					goto IL_00B5;
				case 7:
					goto IL_0067;
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00D7;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						text = text.Substring(text.Length - 2);
						num2 = 0;
						continue;
					}
					break;
				}
				if (i >= 0)
				{
					num2 = 4;
					continue;
				}
				IL_0067:
				num2 = 5;
				continue;
				IL_00B5:
				text = text2 + Convert.ToString((int)i, 16);
				num2 = 3;
				continue;
				IL_00D7:
				num2 = 8;
			}
			return text;
		}

		// Token: 0x06006828 RID: 26664 RVA: 0x0054643C File Offset: 0x0054543C
		public static string toHexString(short i)
		{
			int num = 11;
			int num2 = 18;
			string text;
			for (;;)
			{
				string text2;
				switch (num2)
				{
				case 0:
					goto IL_0174;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						if (text.Length <= 4)
						{
							return text;
						}
						break;
					}
					num2 = 12;
					continue;
				case 2:
					if ((text2 = Convert.ToString((int)i, 16)) == null)
					{
						num2 = 10;
						continue;
					}
					goto IL_01D1;
				case 3:
					num2 = 5;
					continue;
				case 4:
					num2 = 8;
					continue;
				case 5:
					if (i < 16)
					{
						num2 = 16;
						continue;
					}
					goto IL_014D;
				case 6:
					text = PdfNamedAction.b("릈뮊", num) + Convert.ToString((int)i, 16);
					num2 = 13;
					continue;
				case 7:
					text = PdfNamedAction.b("릈", num) + Convert.ToString((int)i, 16);
					num2 = 0;
					continue;
				case 8:
					if (i < 256)
					{
						num2 = 6;
						continue;
					}
					goto IL_00CA;
				case 9:
					if (i >= 0)
					{
						num2 = 15;
						continue;
					}
					goto IL_0132;
				case 10:
					text2 = "";
					goto IL_01D1;
				case 11:
					if (i >= 0)
					{
						num2 = 4;
						continue;
					}
					goto IL_00CA;
				case 12:
					text = text.Substring(text.Length - 4);
					num2 = 20;
					continue;
				case 13:
					goto IL_0174;
				case 14:
					goto IL_0174;
				case 15:
					num2 = 19;
					continue;
				case 16:
					text = PdfNamedAction.b("릈뮊붌", num) + Convert.ToString((int)i, 16);
					num2 = 14;
					continue;
				case 17:
					goto IL_0174;
				case 19:
					if (i < 4096)
					{
						num2 = 7;
						continue;
					}
					goto IL_0132;
				case 20:
					return text;
				}
				if (i >= 0)
				{
					num2 = 3;
					continue;
				}
				goto IL_014D;
				IL_00CA:
				num2 = 9;
				continue;
				IL_0132:
				num2 = 2;
				continue;
				IL_014D:
				if (true)
				{
				}
				num2 = 11;
				continue;
				IL_0174:
				num2 = 1;
				continue;
				IL_01D1:
				text = text2;
				num2 = 17;
			}
			return text;
		}

		// Token: 0x06006829 RID: 26665 RVA: 0x00546698 File Offset: 0x00545698
		public static string toHexString(int i)
		{
			int num = 0;
			int num2 = 23;
			string text2;
			for (;;)
			{
				string text;
				switch (num2)
				{
				case 0:
					if (i < 16777216)
					{
						num2 = 39;
						continue;
					}
					goto IL_00D7;
				case 1:
					text = "";
					goto IL_0337;
				case 2:
					num2 = 11;
					continue;
				case 3:
					goto IL_01E8;
				case 4:
					goto IL_01E8;
				case 5:
					if (i >= 0)
					{
						num2 = 22;
						continue;
					}
					goto IL_00D7;
				case 6:
					if (i < 16)
					{
						num2 = 12;
						continue;
					}
					goto IL_019D;
				case 7:
					return text2;
				case 8:
					if (i < 4096)
					{
						num2 = 25;
						continue;
					}
					goto IL_0318;
				case 9:
					goto IL_01E8;
				case 10:
					num2 = 17;
					continue;
				case 11:
					if (i < 65536)
					{
						num2 = 37;
						continue;
					}
					goto IL_039A;
				case 12:
					text2 = PdfNamedAction.b("乽끿늁뒃뚅뢇몉", num) + Convert.ToString(i, 16);
					num2 = 32;
					continue;
				case 13:
					goto IL_01E8;
				case 14:
					num2 = 8;
					continue;
				case 15:
					if (i >= 0)
					{
						num2 = 33;
						continue;
					}
					goto IL_02D6;
				case 16:
					text2 = text2.Substring(text2.Length - 8);
					num2 = 7;
					continue;
				case 17:
					if (i < 268435456)
					{
						num2 = 28;
						continue;
					}
					goto IL_017F;
				case 18:
					if (text2.Length > 8)
					{
						num2 = 16;
						continue;
					}
					return text2;
				case 19:
					text2 = PdfNamedAction.b("乽끿늁", num) + Convert.ToString(i, 16);
					num2 = 3;
					continue;
				case 20:
					if (i >= 0)
					{
						num2 = 2;
						continue;
					}
					goto IL_039A;
				case 21:
					num2 = 6;
					continue;
				case 22:
					num2 = 0;
					continue;
				case 24:
					goto IL_01E8;
				case 25:
					text2 = PdfNamedAction.b("乽끿늁뒃뚅", num) + Convert.ToString(i, 16);
					num2 = 13;
					continue;
				case 26:
					goto IL_01E8;
				case 27:
					if (i >= 0)
					{
						num2 = 14;
						continue;
					}
					goto IL_0318;
				case 28:
					text2 = PdfNamedAction.b("乽", num) + Convert.ToString(i, 16);
					num2 = 24;
					continue;
				case 29:
					if (i >= 0)
					{
						num2 = 10;
						continue;
					}
					goto IL_017F;
				case 30:
					if ((text = Convert.ToString(i, 16)) == null)
					{
						goto IL_0259;
					}
					goto IL_0337;
				case 31:
					if (i < 1048576)
					{
						num2 = 19;
						continue;
					}
					goto IL_0466;
				case 32:
					goto IL_01E8;
				case 33:
					num2 = 40;
					continue;
				case 34:
					goto IL_01E8;
				case 35:
					if (i >= 0)
					{
						num2 = 38;
						continue;
					}
					goto IL_0466;
				case 36:
					text2 = PdfNamedAction.b("乽끿늁뒃뚅뢇", num) + Convert.ToString(i, 16);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0259;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						num2 = 4;
						continue;
					}
					break;
				case 37:
					text2 = PdfNamedAction.b("乽끿늁뒃", num) + Convert.ToString(i, 16);
					num2 = 26;
					continue;
				case 38:
					num2 = 31;
					continue;
				case 39:
					text2 = PdfNamedAction.b("乽끿", num) + Convert.ToString(i, 16);
					num2 = 9;
					continue;
				case 40:
					if (i < 256)
					{
						num2 = 36;
						continue;
					}
					goto IL_02D6;
				}
				if (i >= 0)
				{
					num2 = 21;
					continue;
				}
				goto IL_019D;
				IL_00D7:
				num2 = 29;
				continue;
				IL_017F:
				num2 = 30;
				continue;
				IL_019D:
				num2 = 15;
				continue;
				IL_01E8:
				num2 = 18;
				continue;
				IL_0259:
				num2 = 1;
				continue;
				IL_02D6:
				num2 = 27;
				continue;
				IL_0318:
				num2 = 20;
				continue;
				IL_0337:
				text2 = text;
				num2 = 34;
				continue;
				IL_039A:
				num2 = 35;
				continue;
				IL_0466:
				num2 = 5;
			}
			return text2;
		}

		// Token: 0x0600682A RID: 26666 RVA: 0x00546B30 File Offset: 0x00545B30
		public static string ToString(byte[] data)
		{
			int num = 5;
			switch (0)
			{
			default:
			{
				StringBuilder stringBuilder;
				StringBuilder stringBuilder2;
				StringBuilder stringBuilder3;
				StringBuilder stringBuilder4;
				for (;;)
				{
					stringBuilder = new StringBuilder();
					stringBuilder2 = null;
					stringBuilder3 = null;
					stringBuilder4 = null;
					int num2 = 16;
					int num3 = data.Length / num2;
					int num4 = data.Length % num2;
					byte[] array = new byte[8];
					int num5 = 0;
					int num6 = 0;
					int num7 = 32;
					for (;;)
					{
						int num8;
						byte b;
						byte b2;
						switch (num7)
						{
						case 0:
							goto IL_0473;
						case 1:
						{
							char c;
							if (c.CompareTo('$') != 0)
							{
								num7 = 49;
								continue;
							}
							goto IL_02DD;
						}
						case 2:
							stringBuilder2 = new StringBuilder(new string(spr\u238D.ᜀ(array)));
							num8 = 0;
							num7 = 5;
							continue;
						case 3:
							goto IL_0473;
						case 4:
							if (num8 >= num2)
							{
								num7 = 43;
								continue;
							}
							b = data[num6++];
							num7 = 22;
							continue;
						case 5:
							goto IL_032B;
						case 6:
							goto IL_03FE;
						case 7:
							if (!char.IsLetter((char)b))
							{
								num7 = 10;
								continue;
							}
							goto IL_02DD;
						case 8:
							goto IL_01D9;
						case 9:
							goto IL_0673;
						case 10:
						{
							char c = (char)b;
							num7 = 1;
							continue;
						}
						case 11:
							if (num5 >= num3)
							{
								num7 = 34;
								continue;
							}
							stringBuilder3 = new StringBuilder();
							stringBuilder4 = new StringBuilder();
							num6 = 0;
							num7 = 46;
							continue;
						case 12:
						{
							byte[] bytes = Encoding.ASCII.GetBytes(Convert.ToString(num5 * 16, 16));
							int num9 = 0;
							int num10 = array.Length - bytes.Length;
							num7 = 0;
							continue;
						}
						case 13:
						{
							char c2;
							if (c2.CompareTo('$') != 0)
							{
								num7 = 14;
								continue;
							}
							goto IL_059D;
						}
						case 14:
						{
							char c3 = (char)b2;
							num7 = 36;
							continue;
						}
						case 15:
							goto IL_01D9;
						case 16:
							goto IL_0690;
						case 17:
							goto IL_05EB;
						case 18:
							goto IL_0319;
						case 19:
							if (num6 >= 8)
							{
								num7 = 12;
								continue;
							}
							array[num6] = 0;
							num6++;
							num7 = 6;
							continue;
						case 20:
						{
							char c4;
							if (c4.CompareTo('_') == 0)
							{
								num7 = 41;
								continue;
							}
							stringBuilder4.Append(PdfNamedAction.b("궂", num));
							num7 = 18;
							continue;
						}
						case 21:
							goto IL_03A7;
						case 22:
							stringBuilder3.Append(ICCProfile.toHexString(b)).Append((num6 % 2 == 0) ? PdfNamedAction.b("ꎂ", num) : "");
							num7 = 7;
							continue;
						case 23:
							stringBuilder3.Append(PdfNamedAction.b("ꎂꖄ", num)).Append((num8 % 2 == 0) ? PdfNamedAction.b("ꎂ", num) : "");
							num8++;
							num7 = 33;
							continue;
						case 24:
							goto IL_05EB;
						case 25:
						{
							int num11;
							byte[] bytes2;
							if (num11 >= bytes2.Length)
							{
								num7 = 2;
								continue;
							}
							int num12;
							array[num12] = bytes2[num11];
							num12++;
							num11++;
							num7 = 8;
							continue;
						}
						case 26:
						{
							byte[] bytes;
							int num9;
							if (num9 < bytes.Length)
							{
								int num10;
								array[num10] = bytes[num9];
								num10++;
								num9++;
								num7 = 3;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_03D9;
							default:
								if (false)
								{
								}
								num7 = 45;
								continue;
							}
							break;
						}
						case 27:
							if (num8 >= 16)
							{
								num7 = 16;
								continue;
							}
							num7 = 23;
							continue;
						case 28:
							goto IL_032B;
						case 29:
						{
							char c2 = (char)b2;
							num7 = 13;
							continue;
						}
						case 30:
							num8 = num4;
							num7 = 9;
							continue;
						case 31:
							goto IL_05D9;
						case 32:
							goto IL_03A7;
						case 33:
							goto IL_0673;
						case 34:
							stringBuilder3 = new StringBuilder();
							stringBuilder4 = new StringBuilder();
							num6 = 0;
							goto IL_03D9;
						case 35:
							if (num6 >= 8)
							{
								num7 = 50;
								continue;
							}
							array[num6] = 0;
							num6++;
							num7 = 37;
							continue;
						case 36:
						{
							char c3;
							if (c3.CompareTo('_') == 0)
							{
								num7 = 42;
								continue;
							}
							stringBuilder4.Append(PdfNamedAction.b("궂", num));
							num7 = 31;
							continue;
						}
						case 37:
							goto IL_0164;
						case 38:
							goto IL_0319;
						case 39:
							if (num8 >= num4)
							{
								num7 = 30;
								continue;
							}
							b2 = data[num6++];
							num7 = 40;
							continue;
						case 40:
							stringBuilder3.Append(ICCProfile.toHexString(b2)).Append((num6 % 2 == 0) ? PdfNamedAction.b("ꎂ", num) : "");
							num7 = 44;
							continue;
						case 41:
							goto IL_02DD;
						case 42:
							goto IL_059D;
						case 43:
							stringBuilder.Append(stringBuilder2).Append(PdfNamedAction.b("ꎂ뾄Ꞇꦈ", num)).Append(stringBuilder3)
								.Append(PdfNamedAction.b("릂ꖄꞆ", num))
								.Append(stringBuilder4)
								.Append(ICCProfile.ᜀ);
							num5++;
							num7 = 21;
							continue;
						case 44:
							if (!char.IsLetter((char)b2))
							{
								num7 = 29;
								continue;
							}
							goto IL_059D;
						case 45:
							stringBuilder2 = new StringBuilder(Encoding.ASCII.GetString(array));
							num8 = 0;
							num7 = 24;
							continue;
						case 46:
							goto IL_0164;
						case 47:
							goto IL_05D9;
						case 48:
							goto IL_03FE;
						case 49:
						{
							char c4 = (char)b;
							num7 = 20;
							continue;
						}
						case 50:
						{
							byte[] bytes2 = Encoding.ASCII.GetBytes(Convert.ToString(num5 * 16, 16));
							int num11 = 0;
							int num12 = array.Length - bytes2.Length;
							num7 = 15;
							continue;
						}
						}
						break;
						IL_0164:
						num7 = 35;
						continue;
						IL_01D9:
						num7 = 25;
						continue;
						IL_02DD:
						stringBuilder4.Append((char)b);
						num7 = 38;
						continue;
						IL_0319:
						num8++;
						num7 = 28;
						continue;
						IL_032B:
						num7 = 4;
						continue;
						IL_03A7:
						num7 = 11;
						continue;
						IL_03D9:
						num7 = 48;
						continue;
						IL_03FE:
						num7 = 19;
						continue;
						IL_0473:
						num7 = 26;
						continue;
						IL_059D:
						stringBuilder4.Append((char)b2);
						num7 = 47;
						continue;
						IL_05D9:
						num8++;
						num7 = 17;
						continue;
						IL_05EB:
						num7 = 39;
						continue;
						IL_0673:
						num7 = 27;
					}
				}
				IL_0690:
				if (true)
				{
				}
				stringBuilder.Append(stringBuilder2).Append(PdfNamedAction.b("ꎂ뾄Ꞇꦈ", num)).Append(stringBuilder3)
					.Append(PdfNamedAction.b("릂ꖄꞆ", num))
					.Append(stringBuilder4)
					.Append(ICCProfile.ᜀ);
				return stringBuilder.ToString();
			}
			}
		}

		// Token: 0x0600682B RID: 26667 RVA: 0x00547228 File Offset: 0x00546228
		public virtual RestrictedICCProfile parse()
		{
			int num = 8;
			switch (0)
			{
			default:
			{
				ICCCurveType icccurveType;
				ICCCurveType icccurveType2;
				for (;;)
				{
					icccurveType = (ICCCurveType)this.ᜂ[ICCProfile.kdwGrayTRCTag];
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (icccurveType != null)
							{
								num2 = 3;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (true)
								{
								}
								if (false)
								{
								}
								icccurveType2 = (ICCCurveType)this.ᜂ[ICCProfile.kdwRedTRCTag];
								break;
							}
							num2 = 1;
							continue;
						case 1:
							if (icccurveType2 != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_0174;
						case 2:
							goto IL_0168;
						case 3:
							goto IL_006D;
						}
						break;
					}
				}
				IL_006D:
				return RestrictedICCProfile.createInstance(icccurveType);
				IL_0168:
				ICCCurveType icccurveType3 = (ICCCurveType)this.ᜂ[ICCProfile.kdwGreenTRCTag];
				ICCCurveType icccurveType4 = (ICCCurveType)this.ᜂ[ICCProfile.kdwBlueTRCTag];
				ICCXYZType iccxyztype = (ICCXYZType)this.ᜂ[ICCProfile.kdwRedColorantTag];
				ICCXYZType iccxyztype2 = (ICCXYZType)this.ᜂ[ICCProfile.kdwGreenColorantTag];
				ICCXYZType iccxyztype3 = (ICCXYZType)this.ᜂ[ICCProfile.kdwBlueColorantTag];
				return RestrictedICCProfile.createInstance(icccurveType2, icccurveType3, icccurveType4, iccxyztype, iccxyztype2, iccxyztype3);
				IL_0174:
				throw new ICCProfileInvalidException(PdfNamedAction.b("\ue585ﶇ\uf889懲\ueb8d낏\uf691\uf593\ue295聯몙\uf29b\uf19d풟芡슣즥\udda7쒩좫躭\ud9af\udcb1钳욵쪷햹\udabbힽ겿ꟁ", num));
			}
			}
		}

		// Token: 0x0600682C RID: 26668 RVA: 0x005473BC File Offset: 0x005463BC
		public virtual void write(FileStream os)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.Header.write(os);
			this.TagTable.write(os);
		}

		// Token: 0x0600682D RID: 26669 RVA: 0x00547410 File Offset: 0x00546410
		static ICCProfile()
		{
			int num = 3;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			ICCProfile.ᜀ = Environment.NewLine;
			ICCProfile.kdwProfileSignature = ICCProfile.ᜀ(PdfNamedAction.b("\ue080\ue082\uf684\uf786", num));
			ICCProfile.kdwProfileSigReverse = ICCProfile.ᜀ(PdfNamedAction.b("\uf180\uf082\ue684\ue686", num));
			ICCProfile.kdwInputProfile = ICCProfile.ᜀ(PdfNamedAction.b("\uf280\ue082\ueb84\uf586", num));
			ICCProfile.kdwDisplayProfile = ICCProfile.ᜀ(PdfNamedAction.b("\uec80\ued82\uf184\uf586", num));
			ICCProfile.kdwRGBData = ICCProfile.ᜀ(PdfNamedAction.b("펀쒂임Ꞇ", num));
			ICCProfile.kdwGrayData = ICCProfile.ᜀ(PdfNamedAction.b("욀톂쒄\ude86", num));
			ICCProfile.kdwXYZData = ICCProfile.ᜀ(PdfNamedAction.b("\ud980\uda82\udf84Ꞇ", num));
			ICCProfile.kdwGrayTRCTag = ICCProfile.ᜀ(PdfNamedAction.b("\uea80힂힄쒆", num));
			ICCProfile.kdwRedColorantTag = ICCProfile.ᜀ(PdfNamedAction.b("\uf380\udb82\udc84\udd86", num));
			ICCProfile.kdwGreenColorantTag = ICCProfile.ᜀ(PdfNamedAction.b("\ue680\udb82\udc84\udd86", num));
			ICCProfile.kdwBlueColorantTag = ICCProfile.ᜀ(PdfNamedAction.b("\ue380\udb82\udc84\udd86", num));
			ICCProfile.kdwRedTRCTag = ICCProfile.ᜀ(PdfNamedAction.b("\uf380힂힄쒆", num));
			ICCProfile.kdwGreenTRCTag = ICCProfile.ᜀ(PdfNamedAction.b("\ue680힂힄쒆", num));
			ICCProfile.kdwBlueTRCTag = ICCProfile.ᜀ(PdfNamedAction.b("\ue380힂힄쒆", num));
			ICCProfile.kdwCopyrightTag = ICCProfile.ᜀ(PdfNamedAction.b("\ue280\uf382\uf784\uf386", num));
			ICCProfile.kdwMediaWhiteTag = ICCProfile.ᜀ(PdfNamedAction.b("\uf680\uf782\uf584\uf386", num));
			ICCProfile.kdwProfileDescTag = ICCProfile.ᜀ(PdfNamedAction.b("\ue580\ue682\uf684\ue486", num));
		}

		// Token: 0x0600682E RID: 26670 RVA: 0x005475F8 File Offset: 0x005465F8
		private static int ᜀ(string A_0)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			byte[] bytes = Encoding.ASCII.GetBytes(A_0);
			Array.Reverse(bytes);
			return BitConverter.ToInt32(bytes, 0);
		}

		// Token: 0x04004F69 RID: 20329
		public const int GRAY = 0;

		// Token: 0x04004F6A RID: 20330
		public const int RED = 0;

		// Token: 0x04004F6B RID: 20331
		public const int GREEN = 1;

		// Token: 0x04004F6C RID: 20332
		public const int BLUE = 2;

		// Token: 0x04004F6D RID: 20333
		public const int boolean_size = 1;

		// Token: 0x04004F6E RID: 20334
		public const int byte_size = 1;

		// Token: 0x04004F6F RID: 20335
		public const int char_size = 2;

		// Token: 0x04004F70 RID: 20336
		public const int short_size = 2;

		// Token: 0x04004F71 RID: 20337
		public const int int_size = 4;

		// Token: 0x04004F72 RID: 20338
		public const int float_size = 4;

		// Token: 0x04004F73 RID: 20339
		public const int long_size = 8;

		// Token: 0x04004F74 RID: 20340
		public const int double_size = 8;

		// Token: 0x04004F75 RID: 20341
		public const int BITS_PER_BYTE = 8;

		// Token: 0x04004F76 RID: 20342
		public const int BITS_PER_SHORT = 16;

		// Token: 0x04004F77 RID: 20343
		public const int BITS_PER_INT = 32;

		// Token: 0x04004F78 RID: 20344
		public const int BITS_PER_LONG = 64;

		// Token: 0x04004F79 RID: 20345
		public const int BYTES_PER_SHORT = 2;

		// Token: 0x04004F7A RID: 20346
		public const int BYTES_PER_INT = 4;

		// Token: 0x04004F7B RID: 20347
		public const int BYTES_PER_LONG = 8;

		// Token: 0x04004F7C RID: 20348
		public const int kMonochromeInput = 0;

		// Token: 0x04004F7D RID: 20349
		public const int kThreeCompInput = 1;

		// Token: 0x04004F7E RID: 20350
		private static readonly string ᜀ;

		// Token: 0x04004F7F RID: 20351
		public static readonly int kdwProfileSignature;

		// Token: 0x04004F80 RID: 20352
		public static readonly int kdwProfileSigReverse;

		// Token: 0x04004F81 RID: 20353
		public static readonly int kdwInputProfile;

		// Token: 0x04004F82 RID: 20354
		public static readonly int kdwDisplayProfile;

		// Token: 0x04004F83 RID: 20355
		public static readonly int kdwRGBData;

		// Token: 0x04004F84 RID: 20356
		public static readonly int kdwGrayData;

		// Token: 0x04004F85 RID: 20357
		public static readonly int kdwXYZData;

		// Token: 0x04004F86 RID: 20358
		public static readonly int kdwGrayTRCTag;

		// Token: 0x04004F87 RID: 20359
		public static readonly int kdwRedColorantTag;

		// Token: 0x04004F88 RID: 20360
		public static readonly int kdwGreenColorantTag;

		// Token: 0x04004F89 RID: 20361
		public static readonly int kdwBlueColorantTag;

		// Token: 0x04004F8A RID: 20362
		public static readonly int kdwRedTRCTag;

		// Token: 0x04004F8B RID: 20363
		public static readonly int kdwGreenTRCTag;

		// Token: 0x04004F8C RID: 20364
		public static readonly int kdwBlueTRCTag;

		// Token: 0x04004F8D RID: 20365
		public static readonly int kdwCopyrightTag;

		// Token: 0x04004F8E RID: 20366
		public static readonly int kdwMediaWhiteTag;

		// Token: 0x04004F8F RID: 20367
		public static readonly int kdwProfileDescTag;

		// Token: 0x04004F90 RID: 20368
		private ICCProfileHeader ᜁ;

		// Token: 0x04004F91 RID: 20369
		private ICCTagTable ᜂ;

		// Token: 0x04004F92 RID: 20370
		private byte[] ᜃ;

		// Token: 0x04004F93 RID: 20371
		private ParameterList ᜄ;

		// Token: 0x02000D90 RID: 3472
		[Serializable]
		private class ᜀ : Hashtable
		{
			// Token: 0x0600682F RID: 26671 RVA: 0x0054764C File Offset: 0x0054664C
			public static void ᜀ(int A_0, string A_1)
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				ICCProfile.ᜀ.ᜀ[A_0] = A_1;
			}

			// Token: 0x06006830 RID: 26672 RVA: 0x00547698 File Offset: 0x00546698
			public static string ᜁ(int A_0)
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return (string)ICCProfile.ᜀ.ᜀ[A_0];
			}

			// Token: 0x06006831 RID: 26673 RVA: 0x005476E8 File Offset: 0x005466E8
			public static string ᜀ(int A_0)
			{
				int num = 6;
				for (;;)
				{
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_0098;
						case 1:
							switch (A_0)
							{
							case 1:
								goto IL_004B;
							case 2:
								goto IL_005A;
							default:
								num2 = 2;
								continue;
							}
							break;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_009A;
							default:
								if (false)
								{
								}
								if (true)
								{
								}
								num2 = 0;
								continue;
							}
							break;
						}
						break;
					}
				}
				IL_004B:
				return PdfNamedAction.b("솃\ue885ﶇ\ue789\ue98bﲍ\uf18f\ue691\uf193\uf295뢗\ud999\uf39b\uf29d쾟킡蒣\uf5a5\ud8a7쮩쾫쮭", num);
				IL_005A:
				return PdfNamedAction.b("횃\ue385ﮇﺉﺋ\ue78d\uf38f\ue691\uf193\uf295뢗펙\udf9b\udd9d肟\uf2a1횣즥캧쎩삫쮭", num);
				IL_0098:
				IL_009A:
				return PdfNamedAction.b("톃\ue885\uec87\uef89\uea8b\ue78dﺏ\uf791\uf093뚕\udb97\uf599\uf09b\uf19d튟芡\uf7a3횥춧즩貫\ue3ad햯욱\udcb3\ud9b5\udcb7", num);
			}

			// Token: 0x06006832 RID: 26674 RVA: 0x005477A0 File Offset: 0x005467A0
			static ᜀ()
			{
				int num = 17;
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				ICCProfile.ᜀ.ᜀ = Hashtable.Synchronized(new Hashtable());
				ICCProfile.ᜀ.ᜀ(1651532643, PdfNamedAction.b("춎\ud890잒요좖즘\ude9a쾜삞\ue2a0\ueca2\ue8a4\uf7a6\ue6a8\ue5aa\ue8ac\ue1ae\ue5b0\uecb2\uf7b4\uf8b6\ue1b8", num));
				ICCProfile.ᜀ.ᜀ(1919251299, PdfNamedAction.b("첎킐쎒솔슖쮘\ude9a슜춞\ue4a0\uf0a2\ueaa4\ueba6ﲨﾪ\ue4ac\ue0aeﾰ\uecb2\uf7b4\uf8b6\ue1b8", num));
				ICCProfile.ᜀ.ᜀ(1667523942, PdfNamedAction.b("첎\ud990튒\udb94\ud996\udc98힚슜\udb9e\ue4a0\ue5a2\ueca4\ue9a6\ue0a8ﾪ\ue4ac\ue0aeﾰ\uecb2\uf7b4\uf8b6\ue1b8", num));
				ICCProfile.ᜀ.ᜀ(1668246642, PdfNamedAction.b("첎\ude90\udf92\uda94슖쮘쒚캜쾞\ue4a0\ue0a2\ueca4\ue1a6\ue0a8\ue8aa\uecacﮮ\uf8b0ﲲ\ufbb4\ue8b6\ufbb8\uf4ba\ue5bc", num));
				ICCProfile.ᜀ.ᜀ(1668112752, PdfNamedAction.b("첎\ude90\ude92얔\ud896힘\ude9a펜쮞ﺠ\ueea2\ue4a4\uf7a6令\ue2aa\ue3ac\ue8ae\ueeb0\uf1b2華\uefb6", num));
				ICCProfile.ᜀ.ᜀ(1785737827, PdfNamedAction.b("첎\ude90\udd92솔\ude96\ude98캚튜쪞\uf2a0ﲢ\ue6a4\ue8a6\ueda8\ueeaaﺬﮮ\ue3b0\uf6b2\uf4b4襁\ue6b8了\uf2bc\ue7be", num));
				ICCProfile.ᜀ.ᜀ(1919251300, PdfNamedAction.b("쮎풐햒풔슖햘쾚슜\udb9e\ue8a0\uf0a2\uf5a4\ueba6\ue8a8\uf2aa\uf2acﶮ\uf4b0\ue0b2華\ufbb6\uecb8\uefba\uf4bc\uf0be迀鳂蟄裆釈", num));
				ICCProfile.ᜀ.ᜀ(1718909296, PdfNamedAction.b("즎\ud890\udf92킔좖춘슚출\uda9eﺠ\ue1a2\ueaa4ﾦ", num));
				ICCProfile.ᜀ.ᜀ(1768449138, PdfNamedAction.b("욎\udc90튒튔튖욘펚\ud89c\ude9e\ue5a0\ue6a2\uf7a4\uf8a6\ueba8\ue4aa\uf5ac", num));
				ICCProfile.ᜀ.ᜀ(1685074537, PdfNamedAction.b("욎\udf90잒킔\udb96햘\ude9a\ude9c쮞\uf4a0\ue2a2\ue9a4\uf8a6令寧\ue2acﾮ\uf4b0\ue1b2\ue1b4\ueeb6\ue6b8了\uf2bc\ue7be", num));
				ICCProfile.ᜀ.ᜀ(1785737832, PdfNamedAction.b("얎손ꆒ쪔\udf96\udc98\uda9a\ud99c\uda9e\uf3a0ﲢ\ue7a4\ue8a6\uf1a8", num));
				ICCProfile.ᜀ.ᜀ(1783636000, PdfNamedAction.b("얎손ꆒ쪔쒖킘\udc9a펜\ude9e\uf5a0\uf6a2\uf7a4\ue2a6\uf6a8\ue9aa\ue2ac\uf7ae", num));
				ICCProfile.ᜀ.ᜀ(1885564018, PdfNamedAction.b("\udf8e킐\udf92킔쎖춘\ude9a슜\udd9e\ueea0ﮢ", num));
				ICCProfile.ᜀ.ᜀ(1919251232, PdfNamedAction.b("\udd8e풐삒\uda94\udb96처쾚풜킞\uefa0ﲢ\ue7a4\ue8a6\uf1a8", num));
				ICCProfile.ᜀ.ᜀ(1970433056, PdfNamedAction.b("\uda8e쎐\udf92쪔햖횘쎚", num));
				ICCProfile.ᜀ.ᜀ(1970628964, PdfNamedAction.b("\uda8e쒐\uda92톔좖\udb98풚얜", num));
				ICCProfile.ᜀ.ᜀ(1969843814, PdfNamedAction.b("\uda8e쒐\uda92톔좖킘햚\udb9c킞ﺠ\ue1a2\ueaa4ﾦ", num));
				ICCProfile.ᜀ.ᜀ(1969451892, PdfNamedAction.b("\uda8e쒐\uda92톔좖햘튚캜쮞ﺠ\ue1a2\ueaa4ﾦ", num));
				ICCProfile.ᜀ.ᜀ(2020437024, PdfNamedAction.b("힎\udc90\udf92쪔햖횘쎚", num));
			}

			// Token: 0x04004F94 RID: 20372
			private static Hashtable ᜀ;
		}
	}
}
