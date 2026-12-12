using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.Icc;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Color
{
	// Token: 0x02000D8D RID: 3469
	public abstract class ColorSpaceMapper : ImgDataAdapter, BlkImgDataSrc
	{
		// Token: 0x060067E6 RID: 26598 RVA: 0x00544730 File Offset: 0x00543730
		private void ᜁ()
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
			this.computed = new ColorSpaceMapper.ComputedComponents(this);
		}

		// Token: 0x17000852 RID: 2130
		// (get) Token: 0x060067E7 RID: 26599 RVA: 0x00544778 File Offset: 0x00543778
		public static string[][] ParameterInfo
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
				return ColorSpaceMapper.ᜀ;
			}
		}

		// Token: 0x17000853 RID: 2131
		// (set) Token: 0x060067E8 RID: 26600 RVA: 0x005447B8 File Offset: 0x005437B8
		protected internal static DataBlk InternalBuffer
		{
			set
			{
				int num = 12;
				for (;;)
				{
					int dataType = value.DataType;
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num2 = 9;
							continue;
						case 1:
							switch (dataType)
							{
							case 3:
								num2 = 2;
								continue;
							case 4:
								num2 = 10;
								continue;
							default:
								num2 = 3;
								continue;
							}
							break;
						case 2:
							IL_00D2:
							if (value.Data != null)
							{
								num2 = 7;
								continue;
							}
							goto IL_0121;
						case 3:
							num2 = 5;
							continue;
						case 4:
							goto IL_00A5;
						case 5:
							goto IL_0106;
						case 6:
							if (((int[])value.Data).Length < value.w * value.h)
							{
								num2 = 8;
								continue;
							}
							return;
						case 7:
							num2 = 6;
							continue;
						case 8:
							goto IL_0121;
						case 9:
							if (((float[])value.Data).Length < value.w * value.h)
							{
								num2 = 4;
								continue;
							}
							return;
						case 10:
							if (value.Data != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_0108;
						}
						break;
						IL_0121:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00D2;
						default:
							goto IL_0137;
						}
					}
				}
				IL_00A5:
				goto IL_0108;
				IL_0106:
				throw new ArgumentException(PdfNamedAction.b("쎉\ue28b\uf88d\uf18fﺑﶓ\uf295뢗\uf599\ue99b\uea9d킟힡킣蚥첧쮩\ud8ab쾭튯\udeb1\udbb3햵펷骹좻잽낿ꟁ", num));
				IL_0108:
				value.Data = new float[value.w * value.h];
				return;
				IL_0137:
				if (false)
				{
				}
				if (true)
				{
				}
				value.Data = new int[value.w * value.h];
			}
		}

		// Token: 0x060067E9 RID: 26601 RVA: 0x00544958 File Offset: 0x00543958
		protected internal static void copyGeometry(DataBlk tgt, DataBlk src)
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
			tgt.offset = 0;
			tgt.h = src.h;
			tgt.w = src.w;
			tgt.ulx = src.ulx;
			tgt.uly = src.uly;
			tgt.scanw = src.w;
			ColorSpaceMapper.InternalBuffer = tgt;
		}

		// Token: 0x060067EA RID: 26602 RVA: 0x005449DC File Offset: 0x005439DC
		public static BlkImgDataSrc createInstance(BlkImgDataSrc src, ColorSpace csMap)
		{
			int num = 6;
			for (;;)
			{
				csMap.pl.checkList('I', ParameterList.toNameArray(ColorSpaceMapper.ᜀ));
				int num2 = 8;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00CD;
					case 1:
						goto IL_00F3;
					case 2:
						goto IL_0160;
					case 3:
					{
						ColorSpace.CSEnum colorSpace;
						if (colorSpace == ColorSpace.CSEnum.Unknown)
						{
							num2 = 1;
							continue;
						}
						goto IL_0162;
					}
					case 4:
					{
						ColorSpace.CSEnum colorSpace;
						if (colorSpace == ColorSpace.CSEnum.GreyScale)
						{
							num2 = 2;
							continue;
						}
						num2 = 5;
						continue;
					}
					case 5:
					{
						ColorSpace.CSEnum colorSpace;
						if (colorSpace == ColorSpace.CSEnum.sYCC)
						{
							num2 = 6;
							continue;
						}
						num2 = 7;
						continue;
					}
					case 6:
						goto IL_00A5;
					case 7:
					{
						ColorSpace.CSEnum colorSpace;
						if (colorSpace == ColorSpace.CSEnum.esRGB)
						{
							num2 = 10;
							continue;
						}
						num2 = 3;
						continue;
					}
					case 8:
					{
						if (csMap.Method == ColorSpace.MethodEnum.ICC_PROFILED)
						{
							num2 = 11;
							continue;
						}
						ColorSpace.CSEnum colorSpace = csMap.getColorSpace();
						num2 = 9;
						continue;
					}
					case 9:
					{
						ColorSpace.CSEnum colorSpace;
						if (colorSpace == ColorSpace.CSEnum.sRGB)
						{
							num2 = 0;
							continue;
						}
						num2 = 4;
						continue;
					}
					case 10:
						goto IL_0089;
					case 11:
						goto IL_0070;
					}
					break;
				}
			}
			IL_0070:
			return ICCProfiler.createInstance(src, csMap);
			IL_0089:
			return EsRgbColorSpaceMapper.createInstance(src, csMap);
			IL_00A5:
			return SYccColorSpaceMapper.createInstance(src, csMap);
			IL_00CD:
			return EnumeratedColorSpaceMapper.createInstance(src, csMap);
			IL_00F3:
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_00A5;
			default:
				if (false)
				{
				}
				return null;
			}
			IL_0160:
			return EnumeratedColorSpaceMapper.createInstance(src, csMap);
			IL_0162:
			throw new ColorSpaceException(PdfNamedAction.b("욃\ue785\uec87ꪉ\uef8b\ue18dﲏ\ufd91\ue693뚕\ueb97\uea99ﶛﶝ얟芡힣횥춧즩얫좭\ud9af톱햳습톷햹튻麽\ua9bf곁\ue4c3꿅ꗇꯉꯋꯍ", num));
		}

		// Token: 0x060067EB RID: 26603 RVA: 0x00544B60 File Offset: 0x00543B60
		protected internal ColorSpaceMapper(BlkImgDataSrc src, ColorSpace csMap)
			: base(src)
		{
			this.ᜁ();
			this.src = src;
			this.csMap = csMap;
			this.ᜀ();
		}

		// Token: 0x060067EC RID: 26604 RVA: 0x00544B90 File Offset: 0x00543B90
		private void ᜀ()
		{
			for (;;)
			{
				this.pl = this.csMap.pl;
				this.ncomps = this.src.NumComps;
				this.shiftValueArray = new int[this.ncomps];
				this.maxValueArray = new int[this.ncomps];
				this.fixedPtBitsArray = new int[this.ncomps];
				this.srcBlk = new DataBlk[this.ncomps];
				this.inInt = new DataBlkInt[this.ncomps];
				this.inFloat = new DataBlkFloat[this.ncomps];
				this.workInt = new DataBlkInt[this.ncomps];
				this.workFloat = new DataBlkFloat[this.ncomps];
				this.dataInt = new int[this.ncomps][];
				this.dataFloat = new float[this.ncomps][];
				this.workDataInt = new int[this.ncomps][];
				this.workDataFloat = new float[this.ncomps][];
				this.dataInt = new int[this.ncomps][];
				this.dataFloat = new float[this.ncomps][];
				int num = 0;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (true)
						{
						}
						goto IL_0142;
					case 1:
						if (num >= this.ncomps)
						{
							num2 = 3;
							continue;
						}
						this.shiftValueArray[num] = 1 << this.src.getNomRangeBits(num) - 1;
						this.maxValueArray[num] = (1 << this.src.getNomRangeBits(num)) - 1;
						this.fixedPtBitsArray[num] = this.src.getFixedPoint(num);
						this.inInt[num] = new DataBlkInt();
						this.inFloat[num] = new DataBlkFloat();
						this.workInt[num] = new DataBlkInt();
						this.workInt[num].progressive = this.inInt[num].progressive;
						this.workFloat[num] = new DataBlkFloat();
						this.workFloat[num].progressive = this.inFloat[num].progressive;
						num++;
						goto IL_023B;
					case 2:
						goto IL_0142;
					case 3:
						return;
					}
					break;
					IL_0142:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_023B:
						num2 = 2;
						break;
					default:
						if (false)
						{
						}
						num2 = 1;
						break;
					}
				}
			}
		}

		// Token: 0x060067ED RID: 26605 RVA: 0x00544DF4 File Offset: 0x00543DF4
		public virtual int getFixedPoint(int c)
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
			return this.src.getFixedPoint(c);
		}

		// Token: 0x060067EE RID: 26606 RVA: 0x00544E3C File Offset: 0x00543E3C
		public virtual DataBlk getCompData(DataBlk out_Renamed, int c)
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
			return this.src.getCompData(out_Renamed, c);
		}

		// Token: 0x060067EF RID: 26607 RVA: 0x00544E84 File Offset: 0x00543E84
		public virtual DataBlk getInternCompData(DataBlk out_Renamed, int c)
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
			return this.src.getInternCompData(out_Renamed, c);
		}

		// Token: 0x060067F0 RID: 26608 RVA: 0x00544ECC File Offset: 0x00543ECC
		// Note: this type is marked as 'beforefieldinit'.
		static ColorSpaceMapper()
		{
			int num = 8;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			ColorSpaceMapper.eol = Environment.NewLine;
			ColorSpaceMapper.ᜀ = new string[][] { new string[]
			{
				PdfNamedAction.b("쾅\ueb87\ue589\ue08b\ue18d\ue28f솑\ue493\uf795ﮗﾙ\uf89bﮝ슟힡쎣", num),
				null,
				PdfNamedAction.b("횅慎\ue389\ue28b揄낏\uf691\uf193\uf495\ued97ﶙﮛ\uf79d캟얡蒣쮥춧\ud9a9\udfab쾭\ud7afힱ잳隵\udcb7쾹캻ힽ꺿ꗁ\ue4c3ꗅꟇꛉꏋ볍ꏏꋑ뗓뗕뷗龎뇛뿝郟鋡跣裥迧쓩", num),
				PdfNamedAction.b("\ue985\uee87\uec89", num)
			} };
		}

		// Token: 0x04004F55 RID: 20309
		public const char OPT_PREFIX = 'I';

		// Token: 0x04004F56 RID: 20310
		protected internal static readonly string eol;

		// Token: 0x04004F57 RID: 20311
		protected internal DataBlkInt[] inInt;

		// Token: 0x04004F58 RID: 20312
		protected internal DataBlkFloat[] inFloat;

		// Token: 0x04004F59 RID: 20313
		protected internal DataBlkInt[] workInt;

		// Token: 0x04004F5A RID: 20314
		protected internal DataBlkFloat[] workFloat;

		// Token: 0x04004F5B RID: 20315
		protected internal int[][] dataInt;

		// Token: 0x04004F5C RID: 20316
		protected internal float[][] dataFloat;

		// Token: 0x04004F5D RID: 20317
		protected internal float[][] workDataFloat;

		// Token: 0x04004F5E RID: 20318
		protected internal int[][] workDataInt;

		// Token: 0x04004F5F RID: 20319
		protected internal int[] shiftValueArray;

		// Token: 0x04004F60 RID: 20320
		protected internal int[] maxValueArray;

		// Token: 0x04004F61 RID: 20321
		protected internal int[] fixedPtBitsArray;

		// Token: 0x04004F62 RID: 20322
		private static readonly string[][] ᜀ;

		// Token: 0x04004F63 RID: 20323
		protected internal ParameterList pl;

		// Token: 0x04004F64 RID: 20324
		protected internal ColorSpace csMap;

		// Token: 0x04004F65 RID: 20325
		protected internal int ncomps;

		// Token: 0x04004F66 RID: 20326
		protected internal BlkImgDataSrc src;

		// Token: 0x04004F67 RID: 20327
		protected internal DataBlk[] srcBlk;

		// Token: 0x04004F68 RID: 20328
		protected internal ColorSpaceMapper.ComputedComponents computed;

		// Token: 0x02000F64 RID: 3940
		protected internal class ComputedComponents
		{
			// Token: 0x060074DC RID: 29916 RVA: 0x005E9310 File Offset: 0x005E8310
			private void ᜀ(ColorSpaceMapper A_0)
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
				this.ᜀ = A_0;
			}

			// Token: 0x17000C39 RID: 3129
			// (get) Token: 0x060074DD RID: 29917 RVA: 0x005E9354 File Offset: 0x005E8354
			public ColorSpaceMapper Enclosing_Instance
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
					return this.ᜀ;
				}
			}

			// Token: 0x060074DE RID: 29918 RVA: 0x005E9398 File Offset: 0x005E8398
			public ComputedComponents(ColorSpaceMapper enclosingInstance)
			{
				this.ᜀ(enclosingInstance);
				this.clear();
			}

			// Token: 0x060074DF RID: 29919 RVA: 0x005E93E4 File Offset: 0x005E83E4
			public ComputedComponents(ColorSpaceMapper enclosingInstance, DataBlk db)
			{
				this.ᜀ(enclosingInstance);
				this.set_Renamed(db);
			}

			// Token: 0x060074E0 RID: 29920 RVA: 0x005E9430 File Offset: 0x005E8430
			public virtual void set_Renamed(DataBlk db)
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
				this.ᜁ = db.h;
				this.ᜂ = db.w;
				this.ᜃ = db.ulx;
				this.ᜄ = db.uly;
				this.ᜅ = db.offset;
				this.ᜆ = db.scanw;
			}

			// Token: 0x060074E1 RID: 29921 RVA: 0x005E94B4 File Offset: 0x005E84B4
			public virtual void clear()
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
				this.ᜁ = (this.ᜂ = (this.ᜃ = (this.ᜄ = (this.ᜅ = (this.ᜆ = -1)))));
			}

			// Token: 0x060074E2 RID: 29922 RVA: 0x005E9528 File Offset: 0x005E8528
			public bool Equals(ColorSpaceMapper.ComputedComponents cc)
			{
				int num = 9;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.ᜄ == cc.ᜄ)
						{
							num = 5;
							continue;
						}
						return false;
					case 1:
						goto IL_00B8;
					case 2:
						num = 6;
						continue;
					case 3:
						num = 0;
						continue;
					case 4:
						if (this.ᜅ == cc.ᜅ)
						{
							num = 8;
							continue;
						}
						return false;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00B8;
						default:
							if (false)
							{
							}
							num = 4;
							continue;
						}
						break;
					case 6:
						if (this.ᜃ == cc.ᜃ)
						{
							num = 3;
							continue;
						}
						return false;
					case 7:
						if (true)
						{
						}
						if (this.ᜂ == cc.ᜂ)
						{
							num = 2;
							continue;
						}
						return false;
					case 8:
						goto IL_0074;
					}
					if (this.ᜁ == cc.ᜁ)
					{
						num = 1;
						continue;
					}
					return false;
					IL_00B8:
					num = 7;
				}
				IL_0074:
				return this.ᜆ == cc.ᜆ;
			}

			// Token: 0x04006083 RID: 24707
			private ColorSpaceMapper ᜀ;

			// Token: 0x04006084 RID: 24708
			private int ᜁ = -1;

			// Token: 0x04006085 RID: 24709
			private int ᜂ = -1;

			// Token: 0x04006086 RID: 24710
			private int ᜃ = -1;

			// Token: 0x04006087 RID: 24711
			private int ᜄ = -1;

			// Token: 0x04006088 RID: 24712
			private int ᜅ = -1;

			// Token: 0x04006089 RID: 24713
			private int ᜆ = -1;
		}
	}
}
