using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Parser.Biff_Records.ObjRecords;
using Spire.Xls.Core.Spreadsheet.Shapes;

namespace Spire.Xls.Core.Spreadsheet.Collections
{
	// Token: 0x02000027 RID: 39
	public class XlsHeaderFooterShapeCollection : ShapeCollectionBase
	{
		// Token: 0x060002AA RID: 682 RVA: 0x00017F54 File Offset: 0x00016F54
		internal XlsHeaderFooterShapeCollection(spr\u1DF5 A_0, object A_1)
			: base(A_0, A_1)
		{
		}

		// Token: 0x060002AB RID: 683 RVA: 0x00017F6C File Offset: 0x00016F6C
		internal XlsHeaderFooterShapeCollection(spr\u1DF5 A_0, object A_1, spr\u21EB A_2, ExcelParseOptions A_3)
			: base(A_0, A_1, A_2, A_3)
		{
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060002AC RID: 684 RVA: 0x00017F84 File Offset: 0x00016F84
		internal override TBIFFRecord RecordCode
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
				return TBIFFRecord.HeaderFooterImage;
			}
		}

		// Token: 0x060002AD RID: 685 RVA: 0x00017FC4 File Offset: 0x00016FC4
		internal override XlsShape CreateShape(TObjType objType, sprὙ shapeContainer, ExcelParseOptions options, List<spr\u25AD> subRecords, int cmoIndex)
		{
			XlsShape xlsShape;
			for (;;)
			{
				xlsShape = null;
				if (true)
				{
				}
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return xlsShape;
					case 1:
						if (objType == TObjType.otPicture)
						{
							num = 2;
							continue;
						}
						return xlsShape;
					case 2:
						xlsShape = new ExcelPicture((spr\u2158)base.ReservedHandle, this, shapeContainer);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return xlsShape;
						default:
							if (false)
							{
							}
							num = 0;
							continue;
						}
						break;
					}
					break;
				}
			}
			return xlsShape;
		}

		// Token: 0x060002AE RID: 686 RVA: 0x0001804C File Offset: 0x0001704C
		internal override void CreateData(Stream stream, spr\u20A0 dgContainer, List<int> arrBreaks, List<List<BiffRecordRaw>> arrRecords)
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
			stream.Write(spr\u1976.ᜁ, 0, spr\u1976.ᜁ.Length);
			base.CreateData(stream, dgContainer, arrBreaks, arrRecords);
		}

		// Token: 0x060002AF RID: 687 RVA: 0x000180A8 File Offset: 0x000170A8
		internal override XlsShape AddShape(sprὙ shapeContainer, ExcelParseOptions options)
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
			shapeContainer.ᜀ();
			XlsShape xlsShape = this.CreateShape(TObjType.otPicture, shapeContainer, options, null, -1);
			return base.AddShape(xlsShape);
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060002B0 RID: 688 RVA: 0x00018100 File Offset: 0x00017100
		public override XlsWorkbookShapeData ShapeData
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
				return base.Workbook.HeaderFooterData;
			}
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x00018148 File Offset: 0x00017148
		protected override void RegisterInWorksheet()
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
			base.WorksheetBase.InnerHeaderFooterShapes = this;
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x00018190 File Offset: 0x00017190
		internal new void ᜀ(spr\u1976 A_0, ExcelParseOptions A_1)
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
			base.ᜀ(A_0.ᜃ(), A_1);
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x000181D8 File Offset: 0x000171D8
		public XlsShape SetPicture(string strShapeName, Image image)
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
			return this.SetPicture(strShapeName, image, -1);
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0001821C File Offset: 0x0001721C
		public XlsShape SetPicture(string strShapeName, Image image, int iIndex)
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
			return this.SetPicture(strShapeName, image, iIndex, true);
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x00018264 File Offset: 0x00017264
		public XlsShape SetPicture(string strShapeName, Image image, int iIndex, bool bIncludeOptions)
		{
			int num = 19;
			switch (0)
			{
			default:
			{
				int num2 = 10;
				XlsShape xlsShape;
				for (;;)
				{
					XlsBitmapShape xlsBitmapShape;
					int num3;
					switch (num2)
					{
					case 0:
					{
						bool flag;
						if (flag)
						{
							num2 = 11;
							continue;
						}
						return xlsShape;
					}
					case 1:
						goto IL_02BE;
					case 2:
						xlsBitmapShape = new ExcelPicture((spr\u2158)base.ReservedHandle, this, bIncludeOptions);
						num2 = 8;
						continue;
					case 3:
						num3 = iIndex;
						goto IL_00E4;
					case 4:
						return xlsShape;
					case 5:
					{
						XlsWorkbookShapeData shapeData;
						num3 = shapeData.AddPicture(image, ImageFormatType.Original, strShapeName);
						goto IL_00E4;
					}
					case 6:
						num2 = 19;
						continue;
					case 7:
						if (image != null)
						{
							num2 = 6;
							continue;
						}
						num2 = 0;
						continue;
					case 8:
						goto IL_0243;
					case 9:
						goto IL_0088;
					case 11:
						base.Remove(xlsBitmapShape);
						num2 = 4;
						continue;
					case 12:
						goto IL_0193;
					case 13:
						goto IL_016E;
					case 14:
						if (xlsBitmapShape != null)
						{
							num2 = 15;
							continue;
						}
						goto IL_02BE;
					case 15:
					{
						uint blipId = xlsBitmapShape.BlipId;
						XlsWorkbookShapeData shapeData;
						shapeData.RemovePicture(blipId, true);
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0262;
						default:
							if (false)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					}
					case 16:
						goto IL_0262;
					case 17:
						if (iIndex == -1)
						{
							num2 = 16;
							continue;
						}
						num2 = 3;
						continue;
					case 18:
					{
						if (strShapeName.Length == 0)
						{
							num2 = 12;
							continue;
						}
						xlsShape = null;
						xlsBitmapShape = base[strShapeName] as XlsBitmapShape;
						bool flag = xlsBitmapShape != null;
						XlsWorkbookShapeData shapeData = this.ShapeData;
						num2 = 14;
						continue;
					}
					case 19:
					{
						bool flag;
						if (!flag)
						{
							num2 = 2;
							continue;
						}
						goto IL_0243;
					}
					}
					if (strShapeName == null)
					{
						num2 = 9;
						continue;
					}
					num2 = 18;
					continue;
					IL_00E4:
					int num4 = num3;
					xlsBitmapShape.BlipId = (uint)num4;
					xlsBitmapShape.SetName(strShapeName);
					xlsBitmapShape.IsShortVersion = true;
					double num5 = spr\u17FF.ᜁ(1.0, MeasureUnits.Inch);
					xlsBitmapShape.ClientAnchor.ᜆ((int)Math.Round((double)image.Height * num5 / (double)image.VerticalResolution));
					xlsBitmapShape.ClientAnchor.ᜇ((int)Math.Round((double)image.Width * num5 / (double)image.HorizontalResolution));
					xlsBitmapShape.VmlShape = true;
					xlsShape = base.AddShape(xlsBitmapShape);
					num2 = 13;
					continue;
					IL_0243:
					num2 = 17;
					continue;
					IL_0262:
					num2 = 5;
					continue;
					IL_02BE:
					num2 = 7;
				}
				IL_0088:
				throw new ArgumentNullException(RecordTableEnumerator.b("㩈㽊㽌ᱎ㥐㉒╔㉖\u1758㩚ぜ㩞", num));
				IL_016E:
				return xlsShape;
				IL_0193:
				throw new ArgumentException(RecordTableEnumerator.b("㩈㽊㽌ᱎ㥐㉒╔㉖\u1758㩚ぜ㩞䅠乢䕤ᑦᵨᥪѬŮᙰ卲ᙴᙶ\u1778ᕺቼ\u0b7eꆀ\ue182\ue084Ꞇ\uec88\ue68aﶌﮎ\ue890붒", num));
			}
			}
		}
	}
}
