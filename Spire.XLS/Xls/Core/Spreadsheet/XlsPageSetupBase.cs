using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using Spire.Xls.Core.Interfaces;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.Security;
using Spire.Xls.Core.Spreadsheet.Shapes;

namespace Spire.Xls.Core.Spreadsheet
{
	// Token: 0x02000626 RID: 1574
	public class XlsPageSetupBase : XlsObject, IPageSetupBase, IRecordStorage
	{
		/// <summary>
		/// Indicates whether fit to page.
		/// </summary>
		// Token: 0x17000F8C RID: 3980
		// (get) Token: 0x06005FCB RID: 24523 RVA: 0x003C868C File Offset: 0x003C768C
		// (set) Token: 0x06005FCC RID: 24524 RVA: 0x003C86D0 File Offset: 0x003C76D0
		public virtual bool IsFitToPage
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
				return this.ᜇ;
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
				this.ᜇ = value;
			}
		}

		// Token: 0x17000F8D RID: 3981
		// (get) Token: 0x06005FCD RID: 24525 RVA: 0x003C8714 File Offset: 0x003C7714
		// (set) Token: 0x06005FCE RID: 24526 RVA: 0x003C875C File Offset: 0x003C775C
		public int FitToPagesTall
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
				return (int)this.ᜄ.\u1712();
			}
			set
			{
				for (;;)
				{
					IL_003C:
					ushort num = (ushort)value;
					int num2 = 4;
					for (;;)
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
							switch (num2)
							{
							case 0:
								if (!this.ᜅ.ParentWorkbook.Loading)
								{
									num2 = 5;
									continue;
								}
								return;
							case 1:
								return;
							case 2:
								goto IL_00C6;
							case 3:
								if (true)
								{
								}
								this.ᜄ.ᜅ(num);
								this.SetChanged();
								num2 = 2;
								continue;
							case 4:
								if (this.ᜄ.\u1712() != num)
								{
									num2 = 3;
									continue;
								}
								goto IL_0070;
							case 5:
								this.IsFitToPage = true;
								num2 = 1;
								continue;
							}
							goto IL_003C;
						}
						IL_0070:
						num2 = 0;
						continue;
						IL_00C6:
						goto IL_0070;
					}
				}
			}
		}

		// Token: 0x17000F8E RID: 3982
		// (get) Token: 0x06005FCF RID: 24527 RVA: 0x003C8834 File Offset: 0x003C7834
		// (set) Token: 0x06005FD0 RID: 24528 RVA: 0x003C887C File Offset: 0x003C787C
		public int FitToPagesWide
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
				return (int)this.ᜄ.ᜌ();
			}
			set
			{
				for (;;)
				{
					IL_003C:
					ushort num = (ushort)value;
					if (true)
					{
					}
					int num2 = 4;
					for (;;)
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
							switch (num2)
							{
							case 0:
								return;
							case 1:
								goto IL_00C6;
							case 2:
								this.ᜄ.ᜄ(num);
								this.SetChanged();
								num2 = 1;
								continue;
							case 3:
								if (!this.ᜅ.ParentWorkbook.Loading)
								{
									num2 = 5;
									continue;
								}
								return;
							case 4:
								if (this.ᜄ.ᜌ() != num)
								{
									num2 = 2;
									continue;
								}
								goto IL_0078;
							case 5:
								this.IsFitToPage = true;
								num2 = 0;
								continue;
							}
							goto IL_003C;
						}
						IL_0078:
						num2 = 3;
						continue;
						IL_00C6:
						goto IL_0078;
					}
				}
			}
		}

		// Token: 0x17000F8F RID: 3983
		// (get) Token: 0x06005FD1 RID: 24529 RVA: 0x003C8954 File Offset: 0x003C7954
		// (set) Token: 0x06005FD2 RID: 24530 RVA: 0x003C899C File Offset: 0x003C799C
		public bool IsSettingsNotValid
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
				return this.ᜄ.ᜅ();
			}
			internal set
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
				this.ᜄ.ᜆ(value);
			}
		}

		/// <summary>
		/// Indicates whether FirstPageNumber is set to Auto or not.
		/// </summary>
		// Token: 0x17000F90 RID: 3984
		// (get) Token: 0x06005FD3 RID: 24531 RVA: 0x003C89E4 File Offset: 0x003C79E4
		// (set) Token: 0x06005FD4 RID: 24532 RVA: 0x003C8A30 File Offset: 0x003C7A30
		public bool AutoFirstPageNumber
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
				return !this.ᜄ.ᜎ();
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
				this.ᜄ.ᜇ(!value);
			}
		}

		/// <summary>
		/// True if elements of the document will be printed in black and white.
		/// </summary>
		// Token: 0x17000F91 RID: 3985
		// (get) Token: 0x06005FD5 RID: 24533 RVA: 0x003C8A7C File Offset: 0x003C7A7C
		// (set) Token: 0x06005FD6 RID: 24534 RVA: 0x003C8AC4 File Offset: 0x003C7AC4
		public bool BlackAndWhite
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
				return this.ᜄ.ᜋ();
			}
			set
			{
				for (;;)
				{
					IL_0000:
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							return;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0000;
							default:
								if (false)
								{
								}
								this.ᜄ.ᜁ(value);
								this.SetChanged();
								num = 0;
								continue;
							}
							break;
						}
						if (true)
						{
						}
						if (this.ᜄ.ᜋ() == value)
						{
							return;
						}
						num = 2;
					}
				}
			}
		}

		/// <summary>
		/// Returns or sets the size of the bottom margin, in inches.
		/// </summary>
		// Token: 0x17000F92 RID: 3986
		// (get) Token: 0x06005FD7 RID: 24535 RVA: 0x003C8B50 File Offset: 0x003C7B50
		// (set) Token: 0x06005FD8 RID: 24536 RVA: 0x003C8B94 File Offset: 0x003C7B94
		public double BottomMargin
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
				return this.m_dBottomMargin;
			}
			set
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_006A:
					num = 0;
					break;
				default:
					if (false)
					{
					}
					num = 2;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						goto IL_005B;
					case 2:
						if (true)
						{
						}
						break;
					}
					if (this.m_dBottomMargin == value)
					{
						return;
					}
					num = 1;
				}
				IL_005B:
				this.m_dBottomMargin = value;
				this.SetChanged();
				goto IL_006A;
			}
		}

		/// <summary>
		/// Returns or sets the center part of the footer.
		/// </summary>
		// Token: 0x17000F93 RID: 3987
		// (get) Token: 0x06005FD9 RID: 24537 RVA: 0x003C8C18 File Offset: 0x003C7C18
		// (set) Token: 0x06005FDA RID: 24538 RVA: 0x003C8C5C File Offset: 0x003C7C5C
		public string CenterFooter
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
				return this.m_arrFooters[1];
			}
			set
			{
				if (true)
				{
				}
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0073:
					num = 0;
					break;
				default:
					if (false)
					{
					}
					num = 1;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 2:
						goto IL_0062;
					}
					if (!(this.m_arrFooters[1] != value))
					{
						return;
					}
					num = 2;
				}
				IL_0062:
				this.m_arrFooters[1] = value;
				this.SetChanged();
				goto IL_0073;
			}
		}

		/// <summary>
		/// Gets or set image for center part of the footer.
		/// </summary>
		// Token: 0x17000F94 RID: 3988
		// (get) Token: 0x06005FDB RID: 24539 RVA: 0x003C8CE8 File Offset: 0x003C7CE8
		// (set) Token: 0x06005FDC RID: 24540 RVA: 0x003C8D50 File Offset: 0x003C7D50
		public Image CenterFooterImage
		{
			get
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (false)
					{
					}
					XlsBitmapShape xlsBitmapShape = (XlsBitmapShape)this.ᜅ.HeaderFooterShapes[XlsPageSetupBase.ᜁ[1]];
					if (xlsBitmapShape != null)
					{
						return xlsBitmapShape.Picture;
					}
					break;
				}
				}
				if (true)
				{
				}
				return null;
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
				this.ᜅ.HeaderFooterShapes.SetPicture(XlsPageSetupBase.ᜁ[1], value);
			}
		}

		/// <summary>
		/// Gets or set image for center part of the header.
		/// </summary>
		// Token: 0x17000F95 RID: 3989
		// (get) Token: 0x06005FDD RID: 24541 RVA: 0x003C8DA4 File Offset: 0x003C7DA4
		// (set) Token: 0x06005FDE RID: 24542 RVA: 0x003C8E0C File Offset: 0x003C7E0C
		public Image CenterHeaderImage
		{
			get
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (false)
					{
					}
					XlsBitmapShape xlsBitmapShape = (XlsBitmapShape)this.ᜅ.HeaderFooterShapes[XlsPageSetupBase.ᜀ[1]];
					if (xlsBitmapShape != null)
					{
						if (true)
						{
						}
						return xlsBitmapShape.Picture;
					}
					break;
				}
				}
				return null;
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
				this.ᜅ.HeaderFooterShapes.SetPicture(XlsPageSetupBase.ᜀ[1], value);
			}
		}

		/// <summary>
		/// Returns or sets the center part of the header. 
		/// </summary>
		// Token: 0x17000F96 RID: 3990
		// (get) Token: 0x06005FDF RID: 24543 RVA: 0x003C8E60 File Offset: 0x003C7E60
		// (set) Token: 0x06005FE0 RID: 24544 RVA: 0x003C8EA4 File Offset: 0x003C7EA4
		public string CenterHeader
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
				return this.m_arrHeaders[1];
			}
			set
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_006B:
					if (true)
					{
					}
					num = 0;
					break;
				default:
					if (false)
					{
					}
					num = 2;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						goto IL_005A;
					}
					if (!(this.m_arrHeaders[1] != value))
					{
						return;
					}
					num = 1;
				}
				IL_005A:
				this.m_arrHeaders[1] = value;
				this.SetChanged();
				goto IL_006B;
			}
		}

		/// <summary>
		/// True if the sheet is centered horizontally on the page when it is
		/// printed. 
		/// </summary>
		// Token: 0x17000F97 RID: 3991
		// (get) Token: 0x06005FE1 RID: 24545 RVA: 0x003C8F30 File Offset: 0x003C7F30
		// (set) Token: 0x06005FE2 RID: 24546 RVA: 0x003C8F74 File Offset: 0x003C7F74
		public bool CenterHorizontally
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
				return this.m_bHCenter;
			}
			set
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_006A:
					num = 0;
					break;
				default:
					if (false)
					{
					}
					num = 2;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						goto IL_0053;
					}
					if (this.m_bHCenter == value)
					{
						return;
					}
					num = 1;
				}
				IL_0053:
				if (true)
				{
				}
				this.m_bHCenter = value;
				this.SetChanged();
				goto IL_006A;
			}
		}

		/// <summary>
		/// True if the sheet is centered vertically on the page when it is
		/// printed. Read/write Boolean.
		/// </summary>
		// Token: 0x17000F98 RID: 3992
		// (get) Token: 0x06005FE3 RID: 24547 RVA: 0x003C8FF8 File Offset: 0x003C7FF8
		// (set) Token: 0x06005FE4 RID: 24548 RVA: 0x003C903C File Offset: 0x003C803C
		public bool CenterVertically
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
				return this.m_bVCenter;
			}
			set
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0062:
					num = 1;
					break;
				default:
					if (false)
					{
					}
					num = 2;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0053;
					case 1:
						goto IL_006A;
					}
					if (this.m_bVCenter == value)
					{
						return;
					}
					num = 0;
				}
				IL_0053:
				this.m_bVCenter = value;
				this.SetChanged();
				goto IL_0062;
				IL_006A:
				if (true)
				{
				}
			}
		}

		/// <summary>
		/// Number of copies to print.
		/// </summary>
		// Token: 0x17000F99 RID: 3993
		// (get) Token: 0x06005FE5 RID: 24549 RVA: 0x003C90C0 File Offset: 0x003C80C0
		// (set) Token: 0x06005FE6 RID: 24550 RVA: 0x003C9108 File Offset: 0x003C8108
		public int Copies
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
				return (int)this.ᜄ.ᜄ();
			}
			set
			{
				int num = 19;
				int num2 = 7;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						if (true)
						{
						}
						this.ᜄ.ᜃ((ushort)value);
						this.ᜄ.ᜆ(false);
						this.SetChanged();
						num2 = 0;
						continue;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0089;
						default:
							if (false)
							{
							}
							if (((XlsWorkbook)this.ᜅ.Workbook).Loading)
							{
								num2 = 5;
								continue;
							}
							goto IL_0075;
						}
						break;
					case 3:
						goto IL_0051;
					case 4:
						goto IL_0089;
					case 5:
						value = 1;
						num2 = 3;
						continue;
					case 6:
						if (this.ᜄ.ᜄ() != (ushort)value)
						{
							num2 = 1;
							continue;
						}
						return;
					}
					if (value < 1)
					{
						num2 = 4;
						continue;
					}
					IL_0051:
					num2 = 6;
					continue;
					IL_0089:
					num2 = 2;
				}
				IL_0075:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("\u0748㹊⁌ⵎ㑐⅒畔㡖㽘筚㹜ぞᅠ\u0a62dᑦ䥨ࡪ౬Ů兰ᵲ\u1a74Ͷ奸\u197a\u187c彾\ued80\ue682\uf684\uf486ꦈﾊ\ue58c\uea8eﾐ뎒꒔", num));
			}
		}

		/// <summary>
		/// True if the sheet will be printed without graphics.
		/// </summary>
		// Token: 0x17000F9A RID: 3994
		// (get) Token: 0x06005FE7 RID: 24551 RVA: 0x003C9230 File Offset: 0x003C8230
		// (set) Token: 0x06005FE8 RID: 24552 RVA: 0x003C9278 File Offset: 0x003C8278
		public bool Draft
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
				return this.ᜄ.ᜊ();
			}
			set
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0074:
					num = 2;
					break;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num = 0;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_0060;
					case 2:
						return;
					}
					if (this.ᜄ.ᜊ() == value)
					{
						return;
					}
					num = 1;
				}
				IL_0060:
				this.ᜄ.ᜂ(value);
				this.SetChanged();
				goto IL_0074;
			}
		}

		/// <summary>
		/// Returns or sets the first page number that will be used when
		/// this sheet is printed. 
		/// </summary>
		// Token: 0x17000F9B RID: 3995
		// (get) Token: 0x06005FE9 RID: 24553 RVA: 0x003C9304 File Offset: 0x003C8304
		// (set) Token: 0x06005FEA RID: 24554 RVA: 0x003C934C File Offset: 0x003C834C
		public int FirstPageNumber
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
				return (int)this.ᜄ.ᜐ();
			}
			set
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_007D:
					num = 1;
					break;
				default:
					if (false)
					{
					}
					num = 2;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0059;
					case 1:
						return;
					}
					if (this.ᜄ.ᜐ() == (short)value)
					{
						return;
					}
					num = 0;
				}
				IL_0059:
				if (true)
				{
				}
				this.ᜄ.ᜀ((short)value);
				this.AutoFirstPageNumber = false;
				this.SetChanged();
				goto IL_007D;
			}
		}

		/// <summary>
		/// Returns or sets the distance from the bottom of the page to the footer,
		/// in inches.
		/// </summary>
		// Token: 0x17000F9C RID: 3996
		// (get) Token: 0x06005FEB RID: 24555 RVA: 0x003C93E0 File Offset: 0x003C83E0
		// (set) Token: 0x06005FEC RID: 24556 RVA: 0x003C9428 File Offset: 0x003C8428
		public double FooterMarginInch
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
				return this.ᜄ.ᜁ();
			}
			set
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0074:
					num = 0;
					break;
				default:
					if (false)
					{
					}
					num = 1;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 2:
						goto IL_0060;
					}
					if (true)
					{
					}
					if (this.ᜄ.ᜁ() == value)
					{
						return;
					}
					num = 2;
				}
				IL_0060:
				this.ᜄ.ᜁ(value);
				this.SetChanged();
				goto IL_0074;
			}
		}

		/// <summary>
		/// Returns or sets the distance from the top of the page to the header,
		/// in inches. Read/write Double.
		/// </summary>
		// Token: 0x17000F9D RID: 3997
		// (get) Token: 0x06005FED RID: 24557 RVA: 0x003C94B4 File Offset: 0x003C84B4
		// (set) Token: 0x06005FEE RID: 24558 RVA: 0x003C94FC File Offset: 0x003C84FC
		public double HeaderMarginInch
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
				return this.ᜄ.ᜑ();
			}
			set
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0074:
					num = 1;
					break;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num = 2;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0060;
					case 1:
						return;
					}
					if (this.ᜄ.ᜑ() == value)
					{
						return;
					}
					num = 0;
				}
				IL_0060:
				this.ᜄ.ᜀ(value);
				this.SetChanged();
				goto IL_0074;
			}
		}

		/// <summary>
		/// Returns or sets the left part of the footer
		/// </summary>
		// Token: 0x17000F9E RID: 3998
		// (get) Token: 0x06005FEF RID: 24559 RVA: 0x003C9588 File Offset: 0x003C8588
		// (set) Token: 0x06005FF0 RID: 24560 RVA: 0x003C95CC File Offset: 0x003C85CC
		public string LeftFooter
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
				return this.m_arrFooters[0];
			}
			set
			{
				if (true)
				{
				}
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0073:
					num = 2;
					break;
				default:
					if (false)
					{
					}
					num = 1;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0062;
					case 2:
						return;
					}
					if (!(this.m_arrFooters[0] != value))
					{
						return;
					}
					num = 0;
				}
				IL_0062:
				this.m_arrFooters[0] = value;
				this.SetChanged();
				goto IL_0073;
			}
		}

		/// <summary>
		/// Returns or sets the left part of the header. 
		/// </summary>
		// Token: 0x17000F9F RID: 3999
		// (get) Token: 0x06005FF1 RID: 24561 RVA: 0x003C9658 File Offset: 0x003C8658
		// (set) Token: 0x06005FF2 RID: 24562 RVA: 0x003C969C File Offset: 0x003C869C
		public string LeftHeader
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
				return this.m_arrHeaders[0];
			}
			set
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_006B:
					num = 0;
					break;
				default:
					if (false)
					{
					}
					num = 2;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0073;
					case 1:
						goto IL_005A;
					}
					if (!(this.m_arrHeaders[0] != value))
					{
						return;
					}
					num = 1;
				}
				IL_005A:
				this.m_arrHeaders[0] = value;
				this.SetChanged();
				goto IL_006B;
				IL_0073:
				if (true)
				{
				}
			}
		}

		/// <summary>
		/// Gets or set image for left part of the footer.
		/// </summary>
		// Token: 0x17000FA0 RID: 4000
		// (get) Token: 0x06005FF3 RID: 24563 RVA: 0x003C9728 File Offset: 0x003C8728
		// (set) Token: 0x06005FF4 RID: 24564 RVA: 0x003C9790 File Offset: 0x003C8790
		public Image LeftFooterImage
		{
			get
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (true)
					{
					}
					if (false)
					{
					}
					XlsBitmapShape xlsBitmapShape = (XlsBitmapShape)this.ᜅ.HeaderFooterShapes[XlsPageSetupBase.ᜁ[0]];
					if (xlsBitmapShape != null)
					{
						return xlsBitmapShape.Picture;
					}
					break;
				}
				}
				return null;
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
				this.ᜅ.HeaderFooterShapes.SetPicture(XlsPageSetupBase.ᜁ[0], value);
			}
		}

		/// <summary>
		/// Gets or set image for left part of the header.
		/// </summary>
		// Token: 0x17000FA1 RID: 4001
		// (get) Token: 0x06005FF5 RID: 24565 RVA: 0x003C97E4 File Offset: 0x003C87E4
		// (set) Token: 0x06005FF6 RID: 24566 RVA: 0x003C984C File Offset: 0x003C884C
		public Image LeftHeaderImage
		{
			get
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (false)
					{
					}
					XlsBitmapShape xlsBitmapShape = (XlsBitmapShape)this.ᜅ.HeaderFooterShapes[XlsPageSetupBase.ᜀ[0]];
					if (xlsBitmapShape != null)
					{
						return xlsBitmapShape.Picture;
					}
					if (true)
					{
					}
					break;
				}
				}
				return null;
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
				this.ᜅ.HeaderFooterShapes.SetPicture(XlsPageSetupBase.ᜀ[0], value);
			}
		}

		/// <summary>
		/// Returns or sets the size of the left margin, in inches.
		/// Read/write Double.
		/// </summary>
		// Token: 0x17000FA2 RID: 4002
		// (get) Token: 0x06005FF7 RID: 24567 RVA: 0x003C98A0 File Offset: 0x003C88A0
		// (set) Token: 0x06005FF8 RID: 24568 RVA: 0x003C98E4 File Offset: 0x003C88E4
		public double LeftMargin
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
				return this.m_dLeftMargin;
			}
			set
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_006A:
					num = 1;
					break;
				default:
					if (false)
					{
					}
					num = 0;
					break;
				}
				for (;;)
				{
					if (true)
					{
					}
					switch (num)
					{
					case 1:
						return;
					case 2:
						goto IL_005B;
					}
					if (this.m_dLeftMargin == value)
					{
						return;
					}
					num = 2;
				}
				IL_005B:
				this.m_dLeftMargin = value;
				this.SetChanged();
				goto IL_006A;
			}
		}

		/// <summary>
		/// Returns or sets the order that Microsoft Excel uses to number pages when printing a large worksheet.
		/// </summary>
		// Token: 0x17000FA3 RID: 4003
		// (get) Token: 0x06005FF9 RID: 24569 RVA: 0x003C9968 File Offset: 0x003C8968
		// (set) Token: 0x06005FFA RID: 24570 RVA: 0x003C99B8 File Offset: 0x003C89B8
		public OrderType Order
		{
			get
			{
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
					if (this.ᜄ.ᜍ())
					{
						return OrderType.OverThenDown;
					}
					break;
				}
				return OrderType.DownThenOver;
			}
			set
			{
				bool flag;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
				{
					IL_0047:
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							return;
						case 1:
							this.ᜄ.ᜄ(flag);
							this.SetChanged();
							num = 0;
							continue;
						case 2:
							if (this.ᜄ.ᜍ() != flag)
							{
								num = 1;
								continue;
							}
							return;
						}
						goto IL_0042;
					}
					return;
				}
				}
				if (true)
				{
				}
				if (false)
				{
				}
				IL_0042:
				flag = value == OrderType.OverThenDown;
				goto IL_0047;
			}
		}

		// Token: 0x17000FA4 RID: 4004
		// (get) Token: 0x06005FFB RID: 24571 RVA: 0x003C9A48 File Offset: 0x003C8A48
		// (set) Token: 0x06005FFC RID: 24572 RVA: 0x003C9A98 File Offset: 0x003C8A98
		public PageOrientationType Orientation
		{
			get
			{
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
					if (this.ᜄ.ᜀ())
					{
						return PageOrientationType.Portrait;
					}
					break;
				}
				return PageOrientationType.Landscape;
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
				this.ᜄ.ᜅ(value == PageOrientationType.Portrait);
				this.ᜄ.ᜆ(false);
				this.ᜄ.ᜀ(false);
				this.SetChanged();
			}
		}

		/// <summary>
		/// Returns or sets the size of the paper.
		/// </summary>
		// Token: 0x17000FA5 RID: 4005
		// (get) Token: 0x06005FFD RID: 24573 RVA: 0x003C9B00 File Offset: 0x003C8B00
		// (set) Token: 0x06005FFE RID: 24574 RVA: 0x003C9B48 File Offset: 0x003C8B48
		public PaperSizeType PaperSize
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
				return (PaperSizeType)this.ᜄ.\u1715();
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
				this.ᜄ.ᜀ((ushort)value);
				this.ᜄ.ᜆ(false);
				this.SetChanged();
			}
		}

		/// <summary>
		/// Returns or sets the way comments are printed with the sheet.
		/// </summary>
		// Token: 0x17000FA6 RID: 4006
		// (get) Token: 0x06005FFF RID: 24575 RVA: 0x003C9BA4 File Offset: 0x003C8BA4
		// (set) Token: 0x06006000 RID: 24576 RVA: 0x003C9C3C File Offset: 0x003C8C3C
		public PrintCommentType PrintComments
		{
			get
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (false)
					{
					}
					if (true)
					{
					}
					int num = 3;
					for (;;)
					{
						switch (num)
						{
						case 0:
							return PrintCommentType.InPlace;
						case 1:
							goto IL_0059;
						case 2:
							if (this.ᜄ.ᜇ())
							{
								num = 0;
								continue;
							}
							return PrintCommentType.SheetEnd;
						}
						if (!this.ᜄ.\u1714())
						{
							num = 1;
						}
						else
						{
							num = 2;
						}
					}
					IL_0059:
					break;
				}
				}
				return PrintCommentType.NoComments;
			}
			set
			{
				for (;;)
				{
					int num = 4;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_007C;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0068;
							default:
								goto IL_00A9;
							}
							break;
						case 2:
							num = 1;
							continue;
						case 3:
							goto IL_0066;
						case 4:
							switch (value)
							{
							case PrintCommentType.InPlace:
								this.ᜄ.ᜃ(true);
								this.ᜄ.ᜈ(true);
								num = 3;
								continue;
							case PrintCommentType.NoComments:
								goto IL_0068;
							case PrintCommentType.SheetEnd:
								this.ᜄ.ᜃ(true);
								this.ᜄ.ᜈ(false);
								num = 5;
								continue;
							default:
								num = 2;
								continue;
							}
							break;
						case 5:
							goto IL_00D4;
						}
						break;
						IL_0068:
						this.ᜄ.ᜃ(false);
						num = 0;
					}
				}
				IL_0066:
				IL_007C:
				goto IL_00D6;
				IL_00A9:
				if (false)
				{
				}
				IL_00D4:
				IL_00D6:
				if (true)
				{
				}
				this.SetChanged();
			}
		}

		// Token: 0x17000FA7 RID: 4007
		// (get) Token: 0x06006001 RID: 24577 RVA: 0x003C9D30 File Offset: 0x003C8D30
		// (set) Token: 0x06006002 RID: 24578 RVA: 0x003C9D78 File Offset: 0x003C8D78
		public PrintErrorsType PrintErrors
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
				return this.ᜄ.ᜈ();
			}
			set
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0074:
					num = 2;
					break;
				default:
					if (false)
					{
					}
					num = 0;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_0060;
					case 2:
						return;
					}
					if (true)
					{
					}
					if (this.ᜄ.ᜈ() == value)
					{
						return;
					}
					num = 1;
				}
				IL_0060:
				this.ᜄ.ᜀ(value);
				this.SetChanged();
				goto IL_0074;
			}
		}

		/// <summary>
		/// True if cell notes are printed as end notes with the sheet. Applies
		/// only to worksheets. Read/write Boolean.
		/// </summary>
		// Token: 0x17000FA8 RID: 4008
		// (get) Token: 0x06006003 RID: 24579 RVA: 0x003C9E04 File Offset: 0x003C8E04
		// (set) Token: 0x06006004 RID: 24580 RVA: 0x003C9E4C File Offset: 0x003C8E4C
		public bool PrintNotes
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
				return this.ᜄ.\u1714();
			}
			set
			{
				if (true)
				{
				}
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0074:
					num = 1;
					break;
				default:
					if (false)
					{
					}
					num = 2;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0060;
					case 1:
						return;
					}
					if (this.ᜄ.\u1714() == value)
					{
						return;
					}
					num = 0;
				}
				IL_0060:
				this.ᜄ.ᜃ(value);
				this.SetChanged();
				goto IL_0074;
			}
		}

		/// <summary>
		/// Returns or sets the print quality. Read / write ushort.
		/// </summary>
		// Token: 0x17000FA9 RID: 4009
		// (get) Token: 0x06006005 RID: 24581 RVA: 0x003C9ED8 File Offset: 0x003C8ED8
		// (set) Token: 0x06006006 RID: 24582 RVA: 0x003C9F20 File Offset: 0x003C8F20
		public int PrintQuality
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
				return (int)this.ᜄ.ᜉ();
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
				this.ᜄ.ᜁ((ushort)value);
				this.ᜄ.ᜂ((ushort)value);
				this.ᜄ.ᜆ(false);
				this.SetChanged();
			}
		}

		/// <summary>
		/// Returns or sets the right part of the footer. 
		/// </summary>
		// Token: 0x17000FAA RID: 4010
		// (get) Token: 0x06006007 RID: 24583 RVA: 0x003C9F88 File Offset: 0x003C8F88
		// (set) Token: 0x06006008 RID: 24584 RVA: 0x003C9FCC File Offset: 0x003C8FCC
		public string RightFooter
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
				return this.m_arrFooters[2];
			}
			set
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0073:
					num = 2;
					break;
				default:
					if (false)
					{
					}
					num = 0;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_0062;
					case 2:
						return;
					}
					if (true)
					{
					}
					if (!(this.m_arrFooters[2] != value))
					{
						return;
					}
					num = 1;
				}
				IL_0062:
				this.m_arrFooters[2] = value;
				this.SetChanged();
				goto IL_0073;
			}
		}

		/// <summary>
		/// Gets or sets image for right part of the footer.
		/// </summary>
		// Token: 0x17000FAB RID: 4011
		// (get) Token: 0x06006009 RID: 24585 RVA: 0x003CA058 File Offset: 0x003C9058
		// (set) Token: 0x0600600A RID: 24586 RVA: 0x003CA0C0 File Offset: 0x003C90C0
		public Image RightFooterImage
		{
			get
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (false)
					{
					}
					XlsBitmapShape xlsBitmapShape = (XlsBitmapShape)this.ᜅ.HeaderFooterShapes[XlsPageSetupBase.ᜁ[2]];
					if (xlsBitmapShape != null)
					{
						return xlsBitmapShape.Picture;
					}
					break;
				}
				}
				if (true)
				{
				}
				return null;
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
				this.ᜅ.HeaderFooterShapes.SetPicture(XlsPageSetupBase.ᜁ[2], value);
			}
		}

		/// <summary>
		/// Returns or sets the right part of the header
		/// </summary>
		// Token: 0x17000FAC RID: 4012
		// (get) Token: 0x0600600B RID: 24587 RVA: 0x003CA114 File Offset: 0x003C9114
		// (set) Token: 0x0600600C RID: 24588 RVA: 0x003CA158 File Offset: 0x003C9158
		public string RightHeader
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
				return this.m_arrHeaders[2];
			}
			set
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						this.m_arrHeaders[2] = value;
						this.SetChanged();
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							num = 2;
							continue;
						}
						break;
					case 2:
						return;
					}
					if (!(this.m_arrHeaders[2] != value))
					{
						break;
					}
					if (true)
					{
					}
					num = 1;
				}
			}
		}

		/// <summary>
		/// Gets or sets image for right part of the header.
		/// </summary>
		// Token: 0x17000FAD RID: 4013
		// (get) Token: 0x0600600D RID: 24589 RVA: 0x003CA1E4 File Offset: 0x003C91E4
		// (set) Token: 0x0600600E RID: 24590 RVA: 0x003CA24C File Offset: 0x003C924C
		public Image RightHeaderImage
		{
			get
			{
				XlsBitmapShape xlsBitmapShape;
				for (;;)
				{
					if (true)
					{
					}
					xlsBitmapShape = (XlsBitmapShape)this.ᜅ.HeaderFooterShapes[XlsPageSetupBase.ᜀ[2]];
					if (xlsBitmapShape == null)
					{
						break;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					goto Block_1;
				}
				return null;
				Block_1:
				if (false)
				{
				}
				return xlsBitmapShape.Picture;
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
				this.ᜅ.HeaderFooterShapes.SetPicture(XlsPageSetupBase.ᜀ[2], value);
			}
		}

		/// <summary>
		/// Returns or sets the size of the right margin, in inches.
		/// Read/write Double.
		/// </summary>
		// Token: 0x17000FAE RID: 4014
		// (get) Token: 0x0600600F RID: 24591 RVA: 0x003CA2A0 File Offset: 0x003C92A0
		// (set) Token: 0x06006010 RID: 24592 RVA: 0x003CA2E4 File Offset: 0x003C92E4
		public double RightMargin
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
				return this.m_dRightMargin;
			}
			set
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						this.m_dRightMargin = value;
						this.SetChanged();
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							num = 2;
							continue;
						}
						break;
					case 2:
						return;
					}
					if (true)
					{
					}
					if (this.m_dRightMargin == value)
					{
						break;
					}
					num = 1;
				}
			}
		}

		/// <summary>
		/// Returns or sets the size of the top margin, in points.
		/// Read/write Double.
		/// </summary>
		// Token: 0x17000FAF RID: 4015
		// (get) Token: 0x06006011 RID: 24593 RVA: 0x003CA368 File Offset: 0x003C9368
		// (set) Token: 0x06006012 RID: 24594 RVA: 0x003CA3AC File Offset: 0x003C93AC
		public double TopMargin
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
				return this.m_dTopMargin;
			}
			set
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 2:
						this.m_dTopMargin = value;
						this.SetChanged();
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							num = 0;
							continue;
						}
						break;
					}
					if (this.m_dTopMargin == value)
					{
						break;
					}
					num = 2;
				}
			}
		}

		/// <summary>
		/// Returns or sets a percentage (between 10 and 400 percent) by which Microsoft Excel will scale the worksheet for printing. Applies only to worksheets
		/// </summary>
		// Token: 0x17000FB0 RID: 4016
		// (get) Token: 0x06006013 RID: 24595 RVA: 0x003CA430 File Offset: 0x003C9430
		// (set) Token: 0x06006014 RID: 24596 RVA: 0x003CA478 File Offset: 0x003C9478
		public int Zoom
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
				return (int)this.ᜄ.ᜆ();
			}
			set
			{
				int num = 19;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 1;
						continue;
					case 1:
						if (value <= 400)
						{
							goto IL_0094;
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
							num2 = 2;
							continue;
						}
						break;
					case 2:
						goto IL_0092;
					case 3:
						if (true)
						{
						}
						break;
					}
					if (value < 10)
					{
						break;
					}
					num2 = 0;
				}
				IL_004A:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ፈ⑊≌≎煐╒㑔㭖ⱘ㹚絜㉞ᑠ\u1062ᅤ䝦୨\u0e6a䵬൮ᑰᙲŴvᱸṺ፼彾낀뎂ꖄ\ue686\ue788\uef8a권뮎ꆐꎒ떔\ue796ﲘ\ue99aﺜ爵쾠힢认", num));
				IL_0092:
				goto IL_004A;
				IL_0094:
				this.ᜄ.ᜆ((ushort)value);
				this.ᜄ.ᜆ(false);
				this.SetChanged();
			}
		}

		// Token: 0x17000FB1 RID: 4017
		// (get) Token: 0x06006015 RID: 24597 RVA: 0x003CA538 File Offset: 0x003C9538
		// (set) Token: 0x06006016 RID: 24598 RVA: 0x003CA58C File Offset: 0x003C958C
		public Bitmap BackgoundImage
		{
			get
			{
				while (this.ᜆ != null)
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
						if (true)
						{
						}
						return this.ᜆ.ᜊ();
					}
				}
				return null;
			}
			set
			{
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0099;
					case 1:
						goto IL_007C;
					case 2:
						if (this.ᜆ == null)
						{
							num = 0;
							continue;
						}
						goto IL_00A3;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0099;
						default:
							goto IL_0057;
						}
						break;
					case 4:
						if (true)
						{
						}
						break;
					}
					if (value == null)
					{
						num = 3;
						continue;
					}
					num = 2;
					continue;
					IL_0099:
					this.ᜆ = (spr\u1DA6)spr\u175E.ᜀ(TBIFFRecord.Bitmap);
					num = 1;
				}
				IL_0057:
				if (false)
				{
				}
				this.ᜆ = null;
				return;
				IL_007C:
				IL_00A3:
				this.ᜆ.ᜀ(value);
			}
		}

		/// <summary>
		/// Returns page width in points. Read-only.
		/// </summary>
		// Token: 0x17000FB2 RID: 4018
		// (get) Token: 0x06006017 RID: 24599 RVA: 0x003CA648 File Offset: 0x003C9648
		public double PageWidth
		{
			get
			{
				int num = 5;
				XlsPageSetupBase.PaperSizeEntry paperSizeEntry2;
				for (;;)
				{
					XlsPageSetupBase.PaperSizeEntry paperSizeEntry;
					switch (num)
					{
					case 0:
						goto IL_0072;
					case 1:
						paperSizeEntry = XlsPageSetupBase.ᜂ[(int)this.PaperSize];
						goto IL_008F;
					case 2:
						if (this.Orientation != PageOrientationType.Portrait)
						{
							num = 3;
							continue;
						}
						goto IL_00CE;
					case 3:
						goto IL_00AF;
					case 4:
						paperSizeEntry = XlsPageSetupBase.ᜂ[9];
						goto IL_008F;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0072:
						num = 4;
						continue;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						if (!XlsPageSetupBase.ᜂ.ContainsKey((int)this.PaperSize))
						{
							num = 0;
							continue;
						}
						num = 1;
						continue;
					}
					IL_008F:
					paperSizeEntry2 = paperSizeEntry;
					num = 2;
				}
				IL_00AF:
				return paperSizeEntry2.Height;
				IL_00CE:
				return paperSizeEntry2.Width;
			}
		}

		/// <summary>
		/// Returns page width in points. Read-only.
		/// </summary>
		// Token: 0x17000FB3 RID: 4019
		// (get) Token: 0x06006018 RID: 24600 RVA: 0x003CA72C File Offset: 0x003C972C
		public double PageHeight
		{
			get
			{
				int num = 2;
				XlsPageSetupBase.PaperSizeEntry paperSizeEntry2;
				for (;;)
				{
					XlsPageSetupBase.PaperSizeEntry paperSizeEntry;
					switch (num)
					{
					case 0:
						if (true)
						{
						}
						goto IL_0072;
					case 1:
						paperSizeEntry = XlsPageSetupBase.ᜂ[9];
						goto IL_008F;
					case 3:
						if (this.Orientation != PageOrientationType.Portrait)
						{
							num = 4;
							continue;
						}
						goto IL_00CE;
					case 4:
						goto IL_00AF;
					case 5:
						paperSizeEntry = XlsPageSetupBase.ᜂ[(int)this.PaperSize];
						goto IL_008F;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0072:
						num = 1;
						continue;
					default:
						if (false)
						{
						}
						if (!XlsPageSetupBase.ᜂ.ContainsKey((int)this.PaperSize))
						{
							num = 0;
							continue;
						}
						num = 5;
						continue;
					}
					IL_008F:
					paperSizeEntry2 = paperSizeEntry;
					num = 3;
				}
				IL_00AF:
				return paperSizeEntry2.Width;
				IL_00CE:
				return paperSizeEntry2.Height;
			}
		}

		/// <summary>
		/// Gets or sets horizontal resolution in dpi.
		/// </summary>
		// Token: 0x17000FB4 RID: 4020
		// (get) Token: 0x06006019 RID: 24601 RVA: 0x003CA810 File Offset: 0x003C9810
		// (set) Token: 0x0600601A RID: 24602 RVA: 0x003CA858 File Offset: 0x003C9858
		public int HResolution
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
				return (int)this.ᜄ.ᜉ();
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
				this.ᜄ.ᜁ((ushort)value);
			}
		}

		/// <summary>
		/// Gets or sets vertical resolution in dpi.
		/// </summary>
		// Token: 0x17000FB5 RID: 4021
		// (get) Token: 0x0600601B RID: 24603 RVA: 0x003CA8A0 File Offset: 0x003C98A0
		// (set) Token: 0x0600601C RID: 24604 RVA: 0x003CA8E8 File Offset: 0x003C98E8
		public int VResolution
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
				return (int)this.ᜄ.ᜂ();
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
				this.ᜄ.ᜂ((ushort)value);
			}
		}

		/// <summary>
		/// Represents full header string. Read only.
		/// </summary>
		// Token: 0x17000FB6 RID: 4022
		// (get) Token: 0x0600601D RID: 24605 RVA: 0x003CA930 File Offset: 0x003C9930
		// (set) Token: 0x0600601E RID: 24606 RVA: 0x003CA978 File Offset: 0x003C9978
		public string FullHeaderString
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
				return this.CreateHeaderFooterString(this.m_arrHeaders);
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
				this.m_arrHeaders = this.ParseHeaderFooterString(value);
			}
		}

		/// <summary>
		/// Gets footer full string. Read only.
		/// </summary>
		// Token: 0x17000FB7 RID: 4023
		// (get) Token: 0x0600601F RID: 24607 RVA: 0x003CA9C0 File Offset: 0x003C99C0
		// (set) Token: 0x06006020 RID: 24608 RVA: 0x003CAA08 File Offset: 0x003C9A08
		public string FullFooterString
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
				return this.CreateHeaderFooterString(this.m_arrFooters);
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
				this.m_arrFooters = this.ParseHeaderFooterString(value);
			}
		}

		// Token: 0x06006021 RID: 24609 RVA: 0x003CAA50 File Offset: 0x003C9A50
		static XlsPageSetupBase()
		{
			int num = 13;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			XlsPageSetupBase.ᜀ = new string[]
			{
				RecordTableEnumerator.b("ག\u0d44", num),
				RecordTableEnumerator.b("B\u0d44", num),
				RecordTableEnumerator.b("ᅂ\u0d44", num)
			};
			XlsPageSetupBase.ᜁ = new string[]
			{
				RecordTableEnumerator.b("ག\u0344", num),
				RecordTableEnumerator.b("B\u0344", num),
				RecordTableEnumerator.b("ᅂ\u0344", num)
			};
			XlsPageSetupBase.ᜂ = new Dictionary<int, XlsPageSetupBase.PaperSizeEntry>();
			XlsPageSetupBase.ᜂ.Add(1, new XlsPageSetupBase.PaperSizeEntry(8.5, 11.0, MeasureUnits.Inch));
			XlsPageSetupBase.ᜂ.Add(2, new XlsPageSetupBase.PaperSizeEntry(8.5, 11.0, MeasureUnits.Inch));
			XlsPageSetupBase.ᜂ.Add(3, new XlsPageSetupBase.PaperSizeEntry(11.0, 17.0, MeasureUnits.Inch));
			XlsPageSetupBase.ᜂ.Add(4, new XlsPageSetupBase.PaperSizeEntry(17.0, 11.0, MeasureUnits.Inch));
			XlsPageSetupBase.ᜂ.Add(5, new XlsPageSetupBase.PaperSizeEntry(8.5, 14.0, MeasureUnits.Inch));
			XlsPageSetupBase.ᜂ.Add(6, new XlsPageSetupBase.PaperSizeEntry(5.5, 8.5, MeasureUnits.Inch));
			XlsPageSetupBase.ᜂ.Add(7, new XlsPageSetupBase.PaperSizeEntry(7.25, 10.5, MeasureUnits.Inch));
			XlsPageSetupBase.ᜂ.Add(8, new XlsPageSetupBase.PaperSizeEntry(297.0, 420.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(9, new XlsPageSetupBase.PaperSizeEntry(210.0, 297.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(10, new XlsPageSetupBase.PaperSizeEntry(210.0, 297.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(11, new XlsPageSetupBase.PaperSizeEntry(148.0, 210.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(12, new XlsPageSetupBase.PaperSizeEntry(257.0, 368.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(13, new XlsPageSetupBase.PaperSizeEntry(182.0, 257.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(14, new XlsPageSetupBase.PaperSizeEntry(8.5, 13.0, MeasureUnits.Inch));
			XlsPageSetupBase.ᜂ.Add(15, new XlsPageSetupBase.PaperSizeEntry(215.0, 275.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(16, new XlsPageSetupBase.PaperSizeEntry(10.0, 14.0, MeasureUnits.Inch));
			XlsPageSetupBase.ᜂ.Add(17, new XlsPageSetupBase.PaperSizeEntry(11.0, 17.0, MeasureUnits.Inch));
			XlsPageSetupBase.ᜂ.Add(18, new XlsPageSetupBase.PaperSizeEntry(8.5, 11.0, MeasureUnits.Inch));
			XlsPageSetupBase.ᜂ.Add(19, new XlsPageSetupBase.PaperSizeEntry(3.875, 8.875, MeasureUnits.Inch));
			XlsPageSetupBase.ᜂ.Add(20, new XlsPageSetupBase.PaperSizeEntry(4.125, 9.5, MeasureUnits.Inch));
			XlsPageSetupBase.ᜂ.Add(21, new XlsPageSetupBase.PaperSizeEntry(4.5, 10.375, MeasureUnits.Inch));
			XlsPageSetupBase.ᜂ.Add(22, new XlsPageSetupBase.PaperSizeEntry(4.75, 11.0, MeasureUnits.Inch));
			XlsPageSetupBase.ᜂ.Add(23, new XlsPageSetupBase.PaperSizeEntry(5.0, 11.5, MeasureUnits.Inch));
			XlsPageSetupBase.ᜂ.Add(24, new XlsPageSetupBase.PaperSizeEntry(17.0, 22.0, MeasureUnits.Inch));
			XlsPageSetupBase.ᜂ.Add(25, new XlsPageSetupBase.PaperSizeEntry(22.0, 34.0, MeasureUnits.Inch));
			XlsPageSetupBase.ᜂ.Add(26, new XlsPageSetupBase.PaperSizeEntry(34.0, 44.0, MeasureUnits.Inch));
			XlsPageSetupBase.ᜂ.Add(27, new XlsPageSetupBase.PaperSizeEntry(110.0, 220.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(28, new XlsPageSetupBase.PaperSizeEntry(162.0, 229.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(29, new XlsPageSetupBase.PaperSizeEntry(324.0, 458.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(30, new XlsPageSetupBase.PaperSizeEntry(229.0, 324.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(31, new XlsPageSetupBase.PaperSizeEntry(114.0, 162.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(32, new XlsPageSetupBase.PaperSizeEntry(114.0, 229.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(33, new XlsPageSetupBase.PaperSizeEntry(250.0, 353.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(34, new XlsPageSetupBase.PaperSizeEntry(176.0, 250.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(35, new XlsPageSetupBase.PaperSizeEntry(125.0, 176.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(36, new XlsPageSetupBase.PaperSizeEntry(110.0, 230.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(37, new XlsPageSetupBase.PaperSizeEntry(3.875, 7.5, MeasureUnits.Inch));
			XlsPageSetupBase.ᜂ.Add(38, new XlsPageSetupBase.PaperSizeEntry(3.625, 6.5, MeasureUnits.Inch));
			XlsPageSetupBase.ᜂ.Add(39, new XlsPageSetupBase.PaperSizeEntry(14.875, 11.0, MeasureUnits.Inch));
			XlsPageSetupBase.ᜂ.Add(40, new XlsPageSetupBase.PaperSizeEntry(8.5, 12.0, MeasureUnits.Inch));
			XlsPageSetupBase.ᜂ.Add(41, new XlsPageSetupBase.PaperSizeEntry(8.5, 13.0, MeasureUnits.Inch));
			XlsPageSetupBase.ᜂ.Add(42, new XlsPageSetupBase.PaperSizeEntry(250.0, 353.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(43, new XlsPageSetupBase.PaperSizeEntry(100.0, 148.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(44, new XlsPageSetupBase.PaperSizeEntry(9.0, 11.0, MeasureUnits.Inch));
			XlsPageSetupBase.ᜂ.Add(45, new XlsPageSetupBase.PaperSizeEntry(10.0, 11.0, MeasureUnits.Inch));
			XlsPageSetupBase.ᜂ.Add(46, new XlsPageSetupBase.PaperSizeEntry(15.0, 11.0, MeasureUnits.Inch));
			XlsPageSetupBase.ᜂ.Add(47, new XlsPageSetupBase.PaperSizeEntry(220.0, 220.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(50, new XlsPageSetupBase.PaperSizeEntry(9.5, 12.0, MeasureUnits.Inch));
			XlsPageSetupBase.ᜂ.Add(51, new XlsPageSetupBase.PaperSizeEntry(9.5, 15.0, MeasureUnits.Inch));
			XlsPageSetupBase.ᜂ.Add(52, new XlsPageSetupBase.PaperSizeEntry(11.6875, 18.0, MeasureUnits.Inch));
			XlsPageSetupBase.ᜂ.Add(53, new XlsPageSetupBase.PaperSizeEntry(235.0, 322.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(54, new XlsPageSetupBase.PaperSizeEntry(8.5, 11.0, MeasureUnits.Inch));
			XlsPageSetupBase.ᜂ.Add(55, new XlsPageSetupBase.PaperSizeEntry(210.0, 297.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(56, new XlsPageSetupBase.PaperSizeEntry(9.5, 12.0, MeasureUnits.Inch));
			XlsPageSetupBase.ᜂ.Add(57, new XlsPageSetupBase.PaperSizeEntry(227.0, 356.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(58, new XlsPageSetupBase.PaperSizeEntry(305.0, 487.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(59, new XlsPageSetupBase.PaperSizeEntry(8.5, 12.6875, MeasureUnits.Inch));
			XlsPageSetupBase.ᜂ.Add(60, new XlsPageSetupBase.PaperSizeEntry(210.0, 330.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(61, new XlsPageSetupBase.PaperSizeEntry(148.0, 210.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(62, new XlsPageSetupBase.PaperSizeEntry(182.0, 257.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(63, new XlsPageSetupBase.PaperSizeEntry(322.0, 445.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(64, new XlsPageSetupBase.PaperSizeEntry(174.0, 235.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(65, new XlsPageSetupBase.PaperSizeEntry(201.0, 276.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(66, new XlsPageSetupBase.PaperSizeEntry(420.0, 594.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(67, new XlsPageSetupBase.PaperSizeEntry(297.0, 420.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(68, new XlsPageSetupBase.PaperSizeEntry(322.0, 445.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(69, new XlsPageSetupBase.PaperSizeEntry(200.0, 148.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(70, new XlsPageSetupBase.PaperSizeEntry(105.0, 148.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(75, new XlsPageSetupBase.PaperSizeEntry(11.0, 8.5, MeasureUnits.Inch));
			XlsPageSetupBase.ᜂ.Add(76, new XlsPageSetupBase.PaperSizeEntry(420.0, 297.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(77, new XlsPageSetupBase.PaperSizeEntry(297.0, 210.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(78, new XlsPageSetupBase.PaperSizeEntry(210.0, 148.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(79, new XlsPageSetupBase.PaperSizeEntry(364.0, 257.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(80, new XlsPageSetupBase.PaperSizeEntry(257.0, 182.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(81, new XlsPageSetupBase.PaperSizeEntry(148.0, 100.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(82, new XlsPageSetupBase.PaperSizeEntry(148.0, 200.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(83, new XlsPageSetupBase.PaperSizeEntry(148.0, 105.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(88, new XlsPageSetupBase.PaperSizeEntry(128.0, 182.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(89, new XlsPageSetupBase.PaperSizeEntry(182.0, 128.0, MeasureUnits.Millimeter));
			XlsPageSetupBase.ᜂ.Add(90, new XlsPageSetupBase.PaperSizeEntry(12.0, 11.0, MeasureUnits.Inch));
		}

		// Token: 0x06006022 RID: 24610 RVA: 0x003CB658 File Offset: 0x003CA658
		internal XlsPageSetupBase(spr\u1DF5 A_0, object A_1)
			: base(A_0, A_1)
		{
			this.ᜄ = (spr\u1A56)spr\u175E.ᜀ(TBIFFRecord.PrintSetup);
			this.FindParents();
		}

		// Token: 0x06006023 RID: 24611 RVA: 0x003CB710 File Offset: 0x003CA710
		protected virtual void FindParents()
		{
			int num = 8;
			for (;;)
			{
				this.ᜅ = XlsObject.FindParent(base.Parent, typeof(XlsWorksheetBase), true) as XlsWorksheetBase;
				if (this.ᜅ == null)
				{
					break;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				goto Block_2;
			}
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("渽ℿぁ⅃⡅㱇橉⍋ⱍ㩏㝑㝓≕硗㥙㵛そ\u0e5fൡ\u1063䙥੧ཀྵ䱫\u086dὯݱ\u1a73ት噷", num));
			Block_2:
			if (false)
			{
			}
		}

		// Token: 0x06006024 RID: 24612 RVA: 0x003CB794 File Offset: 0x003CA794
		protected string[] ParseHeaderFooterString(string strToSplit)
		{
			int num = 8;
			switch (0)
			{
			default:
			{
				int num2 = 6;
				string[] array;
				for (;;)
				{
					int num4;
					int num5;
					int num6;
					int num7;
					int length;
					switch (num2)
					{
					case 0:
					{
						int num3;
						if (num3 <= num4)
						{
							goto IL_01DD;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0449;
						default:
							if (false)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					}
					case 1:
					{
						int num3;
						num5 = num3;
						goto IL_0449;
					}
					case 2:
						goto IL_01DD;
					case 3:
						if (num6 >= 0)
						{
							num2 = 18;
							continue;
						}
						goto IL_0336;
					case 4:
						num2 = 26;
						continue;
					case 5:
						goto IL_0261;
					case 7:
					{
						int num3;
						if (num3 == -1)
						{
							num2 = 33;
							continue;
						}
						goto IL_0312;
					}
					case 8:
					{
						int num3;
						if (num3 >= 0)
						{
							num2 = 31;
							continue;
						}
						return array;
					}
					case 9:
						if (num6 > 0)
						{
							num2 = 4;
							continue;
						}
						goto IL_0336;
					case 10:
						if (num6 > num4)
						{
							num2 = 22;
							continue;
						}
						num2 = 0;
						continue;
					case 11:
						goto IL_00D6;
					case 12:
					{
						int num3;
						if (num3 > num6)
						{
							num2 = 15;
							continue;
						}
						goto IL_00DB;
					}
					case 13:
					{
						int num3;
						array[1] = strToSplit.Substring(0, num3);
						num2 = 5;
						continue;
					}
					case 14:
						goto IL_0336;
					case 15:
					{
						if (true)
						{
						}
						int num3;
						num7 = num3;
						num2 = 29;
						continue;
					}
					case 16:
						goto IL_01DD;
					case 17:
					{
						if (length == 0)
						{
							num2 = 35;
							continue;
						}
						num4 = strToSplit.IndexOf(RecordTableEnumerator.b("ᠽ\u0c3f", num));
						num6 = strToSplit.IndexOf(RecordTableEnumerator.b("ᠽ\u033f", num));
						int num3 = strToSplit.IndexOf(RecordTableEnumerator.b("ᠽሿ", num));
						num2 = 36;
						continue;
					}
					case 18:
						num7 = length;
						num2 = 12;
						continue;
					case 19:
						if (num4 >= 0)
						{
							num2 = 32;
							continue;
						}
						goto IL_0111;
					case 20:
					{
						int num3;
						if (num3 > 0)
						{
							num2 = 23;
							continue;
						}
						return array;
					}
					case 21:
						goto IL_0111;
					case 22:
						num5 = num6;
						num2 = 2;
						continue;
					case 23:
						num2 = 37;
						continue;
					case 24:
						num2 = 34;
						continue;
					case 25:
						num2 = 27;
						continue;
					case 26:
						if (num4 < 0)
						{
							num2 = 28;
							continue;
						}
						goto IL_0336;
					case 27:
					{
						int num3;
						if (num6 == num3)
						{
							num2 = 30;
							continue;
						}
						goto IL_0312;
					}
					case 28:
						array[0] = strToSplit.Substring(0, num6);
						num2 = 14;
						continue;
					case 29:
						goto IL_00DB;
					case 30:
						num2 = 7;
						continue;
					case 31:
					{
						int num8 = length;
						int num3;
						array[2] = strToSplit.Substring(num3 + 2, num8 - num3 - 2);
						num2 = 20;
						continue;
					}
					case 32:
						num5 = length;
						num2 = 10;
						continue;
					case 33:
						goto IL_0220;
					case 34:
						if (num4 < 0)
						{
							num2 = 13;
							continue;
						}
						return array;
					case 35:
						return array;
					case 36:
						if (num4 == num6)
						{
							num2 = 25;
							continue;
						}
						goto IL_0312;
					case 37:
						if (num6 < 0)
						{
							num2 = 24;
							continue;
						}
						return array;
					}
					if (strToSplit == null)
					{
						num2 = 11;
						continue;
					}
					array = new string[]
					{
						string.Empty,
						string.Empty,
						string.Empty
					};
					length = strToSplit.Length;
					num2 = 17;
					continue;
					IL_00DB:
					array[1] = strToSplit.Substring(num6 + 2, num7 - num6 - 2);
					num2 = 9;
					continue;
					IL_0111:
					num2 = 3;
					continue;
					IL_01DD:
					array[0] = strToSplit.Substring(num4 + 2, num5 - num4 - 2);
					num2 = 21;
					continue;
					IL_0312:
					num2 = 19;
					continue;
					IL_0336:
					num2 = 8;
					continue;
					IL_0449:
					num2 = 16;
				}
				IL_00D6:
				throw new ArgumentNullException(RecordTableEnumerator.b("䴽㐿ぁ၃⥅ᭇ㩉⁋❍\u244f", num));
				IL_0220:
				array[1] = strToSplit;
				return array;
				IL_0261:
				return array;
			}
			}
		}

		// Token: 0x06006025 RID: 24613 RVA: 0x003CBC18 File Offset: 0x003CAC18
		protected string CreateHeaderFooterString(string[] parts)
		{
			int num = 15;
			int num2 = 16;
			string text;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 4;
					continue;
				case 1:
					num2 = 10;
					continue;
				case 2:
					goto IL_01F8;
				case 3:
					num2 = 6;
					continue;
				case 4:
					if (parts[1].Length > 0)
					{
						num2 = 13;
						continue;
					}
					goto IL_01F8;
				case 5:
					if (parts[2] != null)
					{
						num2 = 12;
						continue;
					}
					return text;
				case 6:
					if (parts[0].Length > 0)
					{
						num2 = 15;
						continue;
					}
					goto IL_0218;
				case 7:
					if (parts[1] != null)
					{
						num2 = 0;
						continue;
					}
					goto IL_01F8;
				case 8:
					goto IL_0083;
				case 9:
					goto IL_00F7;
				case 10:
					goto IL_00E3;
				case 11:
					goto IL_018F;
				case 12:
					num2 = 14;
					continue;
				case 13:
					text = text + RecordTableEnumerator.b("捄ц", num) + parts[1];
					num2 = 2;
					continue;
				case 14:
					if (parts[2].Length > 0)
					{
						num2 = 20;
						continue;
					}
					return text;
				case 15:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00E3;
					default:
						if (false)
						{
						}
						text = text + RecordTableEnumerator.b("捄\u0b46", num) + parts[0];
						num2 = 17;
						continue;
					}
					break;
				case 17:
					goto IL_0218;
				case 18:
					if (parts.Length >= 3)
					{
						num2 = 1;
						continue;
					}
					goto IL_01D6;
				case 19:
					if (parts[0] != null)
					{
						num2 = 3;
						continue;
					}
					goto IL_0218;
				case 20:
					text = text + RecordTableEnumerator.b("捄ᕆ", num) + parts[2];
					num2 = 11;
					continue;
				}
				if (parts == null)
				{
					if (true)
					{
					}
					num2 = 8;
					continue;
				}
				num2 = 18;
				continue;
				IL_00E3:
				if (parts.Length > 3)
				{
					num2 = 9;
					continue;
				}
				text = string.Empty;
				num2 = 19;
				continue;
				IL_01F8:
				num2 = 5;
				continue;
				IL_0218:
				num2 = 7;
			}
			IL_0083:
			throw new ArgumentNullException(RecordTableEnumerator.b("㕄♆㭈㽊㹌", num));
			IL_00F7:
			goto IL_01D6;
			IL_018F:
			return text;
			IL_01D6:
			throw new ArgumentException(RecordTableEnumerator.b("ᕄ♆㭈㽊㹌潎ぐ⅒❔㙖⁘筚⹜㝞\u0e60ᙢ।\u0366䥨\u036a౬\u196eᑰ卲Ŵὶ\u0b78Ṻ\u187c彾\ue480\uef82\ue084\uea86\uec88\ue58a歷ﲎ", num), RecordTableEnumerator.b("㕄♆㭈㽊㹌", num));
		}

		// Token: 0x06006026 RID: 24614 RVA: 0x003CBEA4 File Offset: 0x003CAEA4
		internal virtual void SerializeDataToList(RecordArrayList records)
		{
			int num = 14;
			switch (0)
			{
			default:
			{
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this.ᜃ != null)
						{
							num2 = 6;
							continue;
						}
						goto IL_0235;
					case 1:
						goto IL_0059;
					case 2:
					{
						spr\u1B3F spr_u1B3F;
						spr_u1B3F.ᜀ(this.m_bHCenter ? 1 : 0);
						records.ᜀ(spr_u1B3F);
						spr\u1B3F spr_u1B3F2 = (spr\u1B3F)spr\u175E.ᜀ(TBIFFRecord.VCenter);
						num2 = 7;
						continue;
					}
					case 4:
						goto IL_0093;
					case 5:
						goto IL_0233;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							break;
						}
						records.ᜀ(this.ᜃ);
						if (true)
						{
						}
						num2 = 5;
						continue;
					case 7:
					{
						spr\u1B3F spr_u1B3F2;
						spr_u1B3F2.ᜀ(this.m_bVCenter ? 1 : 0);
						records.ᜀ(spr_u1B3F2);
						this.ᜀ(records, TBIFFRecord.LeftMargin, this.m_dLeftMargin, 0.75);
						this.ᜀ(records, TBIFFRecord.RightMargin, this.m_dRightMargin, 0.75);
						this.ᜀ(records, TBIFFRecord.TopMargin, this.m_dTopMargin, 1.0);
						this.ᜀ(records, TBIFFRecord.BottomMargin, this.m_dBottomMargin, 1.0);
						num2 = 0;
						continue;
					}
					case 8:
					{
						if (this.ᜄ == null)
						{
							num2 = 4;
							continue;
						}
						this.SerializeStartRecords(records);
						sprᢔ sprᢔ = (sprᢔ)spr\u175E.ᜀ(TBIFFRecord.Header);
						sprᢔ.ᜀ(this.CreateHeaderFooterString(this.m_arrHeaders));
						records.ᜀ(sprᢔ);
						sprᢔ sprᢔ2 = (sprᢔ)spr\u175E.ᜀ(TBIFFRecord.Footer);
						sprᢔ2.ᜀ(this.CreateHeaderFooterString(this.m_arrFooters));
						records.ᜀ(sprᢔ2);
						spr\u1B3F spr_u1B3F = (spr\u1B3F)spr\u175E.ᜀ(TBIFFRecord.HCenter);
						num2 = 2;
						continue;
					}
					}
					if (records == null)
					{
						num2 = 1;
					}
					else
					{
						num2 = 8;
					}
				}
				IL_0059:
				throw new ArgumentNullException(RecordTableEnumerator.b("㙃⍅⭇╉㹋⩍⍏", num));
				IL_0093:
				throw new ArgumentNullException(RecordTableEnumerator.b("⥃᥅ᭇ⽉㡋㭍⁏", num));
				IL_0233:
				IL_0235:
				records.ᜀ(this.ᜄ);
				this.SerializeEndRecords(records);
				return;
			}
			}
		}

		// Token: 0x06006027 RID: 24615 RVA: 0x003CC0FC File Offset: 0x003CB0FC
		internal virtual void SerializeStartRecords(RecordArrayList records)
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
		}

		// Token: 0x06006028 RID: 24616 RVA: 0x003CC138 File Offset: 0x003CB138
		internal virtual void SerializeEndRecords(RecordArrayList records)
		{
			int num = 7;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.ᜆ != null)
					{
						num2 = 5;
						continue;
					}
					return;
				case 2:
					records.ᜀ(this.ᜆ);
					num2 = 6;
					continue;
				case 3:
					goto IL_0048;
				case 4:
					if (this.ᜆ.ᜊ() != null)
					{
						num2 = 2;
						continue;
					}
					return;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						num2 = 4;
						continue;
					}
					break;
				case 6:
					return;
				}
				if (true)
				{
				}
				if (records == null)
				{
					num2 = 3;
				}
				else
				{
					num2 = 0;
				}
			}
			IL_0048:
			throw new ArgumentNullException(RecordTableEnumerator.b("似娾≀ⱂ㝄⍆㩈", num));
		}

		// Token: 0x06006029 RID: 24617 RVA: 0x003CC220 File Offset: 0x003CB220
		internal virtual int Parse(IList<BiffRecordRaw> data, int position)
		{
			int num = 10;
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (position >= 0)
					{
						goto IL_008F;
					}
					goto IL_011F;
				case 1:
					goto IL_011F;
				case 2:
					goto IL_0103;
				case 3:
					num2 = 9;
					continue;
				case 5:
					goto IL_0058;
				case 6:
					position--;
					num2 = 7;
					continue;
				case 7:
					goto IL_0067;
				case 8:
					goto IL_0103;
				case 9:
				{
					if (position > data.Count - 1)
					{
						num2 = 1;
						continue;
					}
					int count = data.Count;
					num2 = 8;
					continue;
				}
				case 10:
				{
					BiffRecordRaw biffRecordRaw;
					if (!this.ParseRecord(biffRecordRaw))
					{
						num2 = 6;
						continue;
					}
					position++;
					num2 = 2;
					continue;
				}
				case 11:
					goto IL_011D;
				case 12:
				{
					int count;
					if (position >= count)
					{
						num2 = 11;
						continue;
					}
					BiffRecordRaw biffRecordRaw = data[position];
					num2 = 10;
					continue;
				}
				}
				if (data == null)
				{
					num2 = 5;
					continue;
				}
				num2 = 0;
				continue;
				IL_008F:
				num2 = 3;
				continue;
				IL_011F:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_008F;
				default:
					goto IL_0135;
				}
				IL_0103:
				num2 = 12;
			}
			IL_0058:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("\u243f⍁ぃ❅", num));
			IL_0067:
			IL_011D:
			return position;
			IL_0135:
			if (false)
			{
			}
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("〿ⵁ㝃⽅㱇⍉⍋⁍", num), RecordTableEnumerator.b("ᘿ⍁⡃㍅ⵇ橉⽋⽍㹏㱑㭓≕硗㡙㥛繝\u0c5fݡᝣᕥ䡧ṩѫ\u0f6dṯ剱䑳噵\u1977ᑹ\u187b幽\ue77f\uf081\ue183\ue785ﲇ\uef89ﺋ꺍\ue48f晴\uf593\uf895뢗ﺙﶛ\uea9d솟財\ue7a3즥\udda7쒩\ud8ab躭鶯銱薳", num));
		}

		// Token: 0x0600602A RID: 24618 RVA: 0x003CC3B4 File Offset: 0x003CB3B4
		internal virtual bool ParseRecord(BiffRecordRaw record)
		{
			int num = 4;
			switch (0)
			{
			default:
			{
				int num2 = 22;
				for (;;)
				{
					TBIFFRecord typeCode;
					switch (num2)
					{
					case 0:
						goto IL_01E0;
					case 1:
						goto IL_01B2;
					case 2:
						num2 = 27;
						continue;
					case 3:
						if (typeCode != TBIFFRecord.PrinterSettings)
						{
							num2 = 18;
							continue;
						}
						this.ᜃ = (sprᾂ)record;
						num2 = 7;
						continue;
					case 4:
						num2 = 0;
						continue;
					case 5:
						goto IL_022D;
					case 6:
						num2 = 25;
						continue;
					case 7:
						goto IL_01CF;
					case 8:
						if (typeCode != TBIFFRecord.Bitmap)
						{
							num2 = 32;
							continue;
						}
						this.ᜆ = (spr\u1DA6)record;
						num2 = 29;
						continue;
					case 9:
						goto IL_00C6;
					case 10:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_03B6;
						default:
							goto IL_0454;
						}
						break;
					case 11:
						if (typeCode <= TBIFFRecord.PrintSetup)
						{
							num2 = 2;
							continue;
						}
						num2 = 8;
						continue;
					case 12:
						goto IL_037F;
					case 13:
						goto IL_010D;
					case 14:
						goto IL_0157;
					case 15:
						num2 = 28;
						continue;
					case 16:
						if (typeCode != TBIFFRecord.PrintSetup)
						{
							num2 = 33;
							continue;
						}
						this.ᜄ = (spr\u1A56)record;
						num2 = 23;
						continue;
					case 17:
						goto IL_0240;
					case 18:
						num2 = 26;
						continue;
					case 19:
						if (typeCode != TBIFFRecord.HeaderFooter)
						{
							num2 = 4;
							continue;
						}
						return true;
					case 20:
						num2 = 16;
						continue;
					case 21:
						if (typeCode <= TBIFFRecord.PrinterSettings)
						{
							num2 = 15;
							continue;
						}
						num2 = 11;
						continue;
					case 23:
						goto IL_00E3;
					case 24:
						num2 = 3;
						continue;
					case 25:
						switch (typeCode)
						{
						case TBIFFRecord.LeftMargin:
						{
							spr\u24EA spr_u24EA = (spr\u24EA)record;
							this.m_dLeftMargin = spr_u24EA.ᜁ();
							num2 = 30;
							continue;
						}
						case TBIFFRecord.RightMargin:
						{
							spr\u24EA spr_u24EA = (spr\u24EA)record;
							this.m_dRightMargin = spr_u24EA.ᜁ();
							num2 = 14;
							continue;
						}
						case TBIFFRecord.TopMargin:
						{
							spr\u24EA spr_u24EA = (spr\u24EA)record;
							this.m_dTopMargin = spr_u24EA.ᜁ();
							num2 = 5;
							continue;
						}
						case TBIFFRecord.BottomMargin:
						{
							spr\u24EA spr_u24EA = (spr\u24EA)record;
							this.m_dBottomMargin = spr_u24EA.ᜁ();
							num2 = 31;
							continue;
						}
						default:
							num2 = 24;
							continue;
						}
						break;
					case 26:
						goto IL_0265;
					case 27:
						switch (typeCode)
						{
						case TBIFFRecord.HCenter:
						{
							spr\u1B3F spr_u1B3F = (spr\u1B3F)record;
							this.m_bHCenter = spr_u1B3F.ᜀ() != 0;
							num2 = 12;
							continue;
						}
						case TBIFFRecord.VCenter:
						{
							spr\u1B3F spr_u1B3F2 = (spr\u1B3F)record;
							this.m_bVCenter = spr_u1B3F2.ᜀ() != 0;
							num2 = 1;
							continue;
						}
						default:
							num2 = 20;
							continue;
						}
						break;
					case 28:
						switch (typeCode)
						{
						case TBIFFRecord.Header:
						{
							sprᢔ sprᢔ = (sprᢔ)record;
							this.m_arrHeaders = this.ParseHeaderFooterString(sprᢔ.ᜁ());
							num2 = 13;
							continue;
						}
						case TBIFFRecord.Footer:
						{
							sprᢔ sprᢔ2 = (sprᢔ)record;
							this.m_arrFooters = this.ParseHeaderFooterString(sprᢔ2.ᜁ());
							num2 = 10;
							continue;
						}
						default:
							num2 = 6;
							continue;
						}
						break;
					case 29:
						goto IL_0306;
					case 30:
						goto IL_040D;
					case 31:
						goto IL_02E9;
					case 32:
						num2 = 19;
						continue;
					case 33:
						num2 = 17;
						continue;
					}
					if (record == null)
					{
						num2 = 9;
						continue;
					}
					IL_03B6:
					typeCode = record.TypeCode;
					if (true)
					{
					}
					num2 = 21;
				}
				IL_00C6:
				throw new ArgumentNullException(RecordTableEnumerator.b("䠹夻崽⼿ぁ⁃", num));
				IL_00E3:
				IL_010D:
				IL_0157:
				IL_01B2:
				IL_01CF:
				return true;
				IL_01E0:
				return false;
				IL_022D:
				return true;
				IL_0240:
				IL_0265:
				return false;
				IL_02E9:
				IL_0306:
				IL_037F:
				IL_040D:
				return true;
				IL_0454:
				if (false)
				{
				}
				return true;
			}
			}
		}

		// Token: 0x0600602B RID: 24619 RVA: 0x003CC824 File Offset: 0x003CB824
		internal BiffRecordRaw ᜀ(IList A_0, ref int A_1, TBIFFRecord A_2)
		{
			BiffRecordRaw biffRecordRaw;
			for (;;)
			{
				IL_0018:
				biffRecordRaw = (BiffRecordRaw)A_0[A_1];
				for (;;)
				{
					IL_0026:
					int num = 3;
					for (;;)
					{
						switch (num)
						{
						case 0:
							return biffRecordRaw;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0026;
							default:
								if (false)
								{
								}
								biffRecordRaw = spr\u175E.ᜀ(A_2);
								num = 0;
								continue;
							}
							break;
						case 2:
							goto IL_004F;
						case 3:
							if (biffRecordRaw.TypeCode != A_2)
							{
								num = 1;
								continue;
							}
							A_1++;
							num = 2;
							continue;
						}
						goto IL_0018;
					}
				}
			}
			IL_004F:
			if (true)
			{
			}
			return biffRecordRaw;
		}

		// Token: 0x0600602C RID: 24620 RVA: 0x003CC8C8 File Offset: 0x003CB8C8
		internal BiffRecordRaw ᜁ(IList A_0, ref int A_1)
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
			return (BiffRecordRaw)A_0[A_1++];
		}

		// Token: 0x0600602D RID: 24621 RVA: 0x003CC918 File Offset: 0x003CB918
		internal BiffRecordRaw ᜁ(IList A_0, ref int A_1, TBIFFRecord A_2)
		{
			BiffRecordRaw biffRecordRaw;
			for (;;)
			{
				biffRecordRaw = null;
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0065;
					case 1:
						if (true)
						{
						}
						biffRecordRaw = null;
						num = 3;
						continue;
					case 2:
						if (biffRecordRaw.TypeCode == A_2)
						{
							num = 4;
							continue;
						}
						goto IL_0065;
					case 3:
						goto IL_0098;
					case 4:
						goto IL_0098;
					case 5:
						if (A_1 >= A_0.Count)
						{
							num = 1;
							continue;
						}
						goto IL_002C;
					}
					break;
					IL_002C:
					num = 2;
					continue;
					IL_0065:
					biffRecordRaw = (BiffRecordRaw)A_0[A_1];
					A_1++;
					num = 5;
					continue;
					IL_0098:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_002C;
					default:
						goto IL_00AE;
					}
				}
			}
			IL_00AE:
			if (false)
			{
			}
			return biffRecordRaw;
		}

		// Token: 0x0600602E RID: 24622 RVA: 0x003CC9DC File Offset: 0x003CB9DC
		private void ᜀ(RecordArrayList A_0, TBIFFRecord A_1, double A_2, double A_3)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
				{
					spr\u24EA spr_u24EA = (spr\u24EA)spr\u175E.ᜀ(A_1);
					spr_u24EA.ᜀ(A_2);
					A_0.ᜀ(spr_u24EA);
					if (true)
					{
					}
					num = 0;
					continue;
				}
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
					if (A_2 == A_3)
					{
						return;
					}
					break;
				}
				num = 1;
			}
		}

		// Token: 0x0600602F RID: 24623 RVA: 0x003CCA68 File Offset: 0x003CBA68
		protected void SetChanged()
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
			this.ᜅ.SetChanged();
		}

		// Token: 0x17000FB8 RID: 4024
		// (get) Token: 0x06006030 RID: 24624 RVA: 0x003CCAB0 File Offset: 0x003CBAB0
		public TBIFFRecord TypeCode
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
				return TBIFFRecord.Unknown;
			}
		}

		// Token: 0x17000FB9 RID: 4025
		// (get) Token: 0x06006031 RID: 24625 RVA: 0x003CCAEC File Offset: 0x003CBAEC
		public int RecordCode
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
				return 0;
			}
		}

		// Token: 0x17000FBA RID: 4026
		// (get) Token: 0x06006032 RID: 24626 RVA: 0x003CCB28 File Offset: 0x003CBB28
		public bool NeedDataArray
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
				return false;
			}
		}

		// Token: 0x17000FBB RID: 4027
		// (get) Token: 0x06006033 RID: 24627 RVA: 0x003CCB64 File Offset: 0x003CBB64
		// (set) Token: 0x06006034 RID: 24628 RVA: 0x003CCBA4 File Offset: 0x003CBBA4
		public long StreamPos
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
				return -1L;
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
			}
		}

		// Token: 0x06006035 RID: 24629 RVA: 0x003CCBE0 File Offset: 0x003CBBE0
		public virtual int GetStoreSize(ExcelVersion version)
		{
			int num;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_018B:
				if (this.ᜆ == null)
				{
					return num;
				}
				num2 = 2;
				break;
			default:
				if (false)
				{
				}
				if (true)
				{
				}
				num2 = 9;
				break;
			}
			for (;;)
			{
				int length;
				int length2;
				switch (num2)
				{
				case 0:
					num += length * 2 + 3;
					num2 = 4;
					continue;
				case 1:
					num += length2 * 2 + 3;
					num2 = 6;
					continue;
				case 2:
					num += this.ᜆ.GetStoreSize(version) + 4;
					num2 = 7;
					continue;
				case 3:
					if (length2 > 0)
					{
						num2 = 1;
						continue;
					}
					goto IL_0180;
				case 4:
					goto IL_014B;
				case 5:
					goto IL_018B;
				case 6:
					goto IL_0180;
				case 7:
					return num;
				case 8:
					if (length > 0)
					{
						num2 = 0;
						continue;
					}
					goto IL_014B;
				}
				num = 12 + this.ᜄ.GetStoreSize(version) + 4 + ((this.ᜃ != null) ? (this.ᜃ.GetStoreSize(version) + 4) : 0) + ((this.m_dBottomMargin != 1.0) ? 12 : 0) + ((this.m_dTopMargin != 1.0) ? 12 : 0) + ((this.m_dRightMargin != 0.75) ? 12 : 0) + ((this.m_dLeftMargin != 0.75) ? 12 : 0);
				length = this.FullHeaderString.Length;
				length2 = this.FullFooterString.Length;
				num2 = 8;
				continue;
				IL_014B:
				num += 4;
				num2 = 3;
				continue;
				IL_0180:
				num2 = 5;
			}
			return num;
		}

		// Token: 0x06006036 RID: 24630 RVA: 0x003CCDAC File Offset: 0x003CBDAC
		public int FillStream(BinaryWriter writer, DataProvider provider, IEncryptor encryptor, int streamPosition)
		{
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
			{
				IL_0074:
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_01A9;
					case 1:
						num2 += this.ᜀ(writer, provider, encryptor, TBIFFRecord.HCenter, this.m_bHCenter ? 1 : 0, streamPosition + num2);
						if (true)
						{
						}
						num = 2;
						continue;
					case 2:
						num2 += this.ᜀ(writer, provider, encryptor, TBIFFRecord.VCenter, this.m_bVCenter ? 1 : 0, streamPosition + num2);
						num2 += this.ᜀ(writer, provider, encryptor, TBIFFRecord.LeftMargin, this.m_dLeftMargin, 0.75, streamPosition + num2);
						num2 += this.ᜀ(writer, provider, encryptor, TBIFFRecord.RightMargin, this.m_dRightMargin, 0.75, streamPosition + num2);
						num2 += this.ᜀ(writer, provider, encryptor, TBIFFRecord.TopMargin, this.m_dTopMargin, 1.0, streamPosition + num2);
						num2 += this.ᜀ(writer, provider, encryptor, TBIFFRecord.BottomMargin, this.m_dBottomMargin, 1.0, streamPosition + num2);
						num = 3;
						continue;
					case 3:
						if (this.ᜃ != null)
						{
							num = 4;
							continue;
						}
						goto IL_01AB;
					case 4:
						num2 += this.ᜃ.FillStream(writer, provider, encryptor, streamPosition + num2);
						num = 0;
						continue;
					}
					goto IL_0038;
				}
				IL_01A9:
				IL_01AB:
				num2 += this.ᜄ.FillStream(writer, provider, encryptor, streamPosition + num2);
				num2 += this.FillStreamEnd(writer, provider, encryptor, streamPosition + num2);
				return num2;
			}
			default:
				if (false)
				{
				}
				break;
			}
			IL_0038:
			num2 = this.FillStreamStart(writer, provider, encryptor, streamPosition);
			num2 += this.ᜀ(writer, provider, encryptor, TBIFFRecord.Header, this.FullHeaderString, streamPosition + num2);
			num2 += this.ᜀ(writer, provider, encryptor, TBIFFRecord.Footer, this.FullFooterString, streamPosition + num2);
			goto IL_0074;
		}

		// Token: 0x06006037 RID: 24631 RVA: 0x003CCF8C File Offset: 0x003CBF8C
		private int ᜀ(BinaryWriter A_0, DataProvider A_1, IEncryptor A_2, TBIFFRecord A_3, string A_4, int A_5)
		{
			int num4;
			spr\u24E5 spr_u24E;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				if (true)
				{
				}
				for (;;)
				{
					int num = 0;
					A_1.WriteUInt16(num, (ushort)A_3);
					num += 2;
					int num2 = 2;
					for (;;)
					{
						int num3;
						switch (num2)
						{
						case 0:
							goto IL_00E9;
						case 1:
							num3 = 0;
							goto IL_00A2;
						case 2:
							if (A_4 == null)
							{
								num2 = 6;
								continue;
							}
							num2 = 3;
							continue;
						case 3:
							num3 = A_4.Length * 2;
							goto IL_00A2;
						case 4:
							goto IL_00EB;
						case 5:
							if (A_2 != null)
							{
								num2 = 9;
								continue;
							}
							goto IL_0128;
						case 6:
							num2 = 1;
							continue;
						case 7:
							num4 += 3;
							num2 = 4;
							continue;
						case 8:
							if (num4 > 0)
							{
								num2 = 7;
								continue;
							}
							goto IL_00EB;
						case 9:
							A_2.Encrypt(A_1, 4, num4, (long)(A_5 + 4));
							num2 = 0;
							continue;
						}
						break;
						IL_00A2:
						num4 = num3;
						num2 = 8;
						continue;
						IL_00EB:
						A_1.WriteInt16(num, (short)num4);
						num += 2;
						A_1.WriteString16BitUpdateOffset(ref num, A_4);
						num4 += 4;
						spr_u24E = (spr\u24E5)A_1;
						num2 = 5;
					}
				}
				break;
			}
			IL_00E9:
			IL_0128:
			A_1.WriteInto(A_0, 0, num4, spr_u24E.ᜅ());
			return num4;
		}

		// Token: 0x06006038 RID: 24632 RVA: 0x003CD0D4 File Offset: 0x003CC0D4
		[CLSCompliant(false)]
		internal int ᜀ(BinaryWriter A_0, DataProvider A_1, IEncryptor A_2, TBIFFRecord A_3, ushort A_4, int A_5)
		{
			for (;;)
			{
				for (;;)
				{
					A_1.WriteUInt16(0, (ushort)A_3);
					A_1.WriteUInt16(2, 2);
					A_1.WriteUInt16(4, A_4);
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							A_2.Encrypt(A_1, 4, 2, (long)(A_5 + 4));
							num = 2;
							continue;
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
								if (A_2 != null)
								{
									num = 0;
									continue;
								}
								goto IL_0082;
							}
							break;
						case 2:
							goto IL_0080;
						}
						break;
					}
				}
			}
			IL_0080:
			IL_0082:
			if (true)
			{
			}
			A_1.WriteInto(A_0, 0, 6, null);
			return 6;
		}

		// Token: 0x06006039 RID: 24633 RVA: 0x003CD178 File Offset: 0x003CC178
		private int ᜀ(BinaryWriter A_0, DataProvider A_1, IEncryptor A_2, TBIFFRecord A_3, double A_4, double A_5, int A_6)
		{
			int num;
			for (;;)
			{
				num = 0;
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						A_2.Encrypt(A_1, 4, 8, (long)(A_6 + 4));
						if (true)
						{
						}
						num2 = 1;
						continue;
					case 1:
						goto IL_003D;
					case 2:
						if (A_2 == null)
						{
							goto IL_003D;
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
							num2 = 0;
							continue;
						}
						break;
					case 3:
						A_1.WriteUInt16(0, (ushort)A_3);
						A_1.WriteUInt16(2, 8);
						A_1.WriteDouble(4, A_4);
						num2 = 2;
						continue;
					case 4:
						return num;
					case 5:
						if (A_4 != A_5)
						{
							num2 = 3;
							continue;
						}
						return num;
					}
					break;
					IL_003D:
					A_1.WriteInto(A_0, 0, 12, null);
					num = 12;
					num2 = 4;
				}
			}
			return num;
		}

		// Token: 0x0600603A RID: 24634 RVA: 0x003CD258 File Offset: 0x003CC258
		internal virtual int FillStreamStart(BinaryWriter writer, DataProvider provider, IEncryptor encryptor, int streamPosition)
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
			return 0;
		}

		// Token: 0x0600603B RID: 24635 RVA: 0x003CD294 File Offset: 0x003CC294
		internal virtual int FillStreamEnd(BinaryWriter writer, DataProvider provider, IEncryptor encryptor, int streamPosition)
		{
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
			{
				IL_003A:
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num2 = this.ᜆ.FillStream(writer, provider, encryptor, streamPosition);
						num = 2;
						continue;
					case 1:
						if (this.ᜆ != null)
						{
							num = 4;
							continue;
						}
						return num2;
					case 2:
						return num2;
					case 3:
						if (this.ᜆ.ᜊ() != null)
						{
							num = 0;
							continue;
						}
						return num2;
					case 4:
						if (true)
						{
						}
						num = 3;
						continue;
					}
					goto IL_0038;
				}
				return num2;
			}
			default:
				if (false)
				{
				}
				break;
			}
			IL_0038:
			num2 = 0;
			goto IL_003A;
		}

		// Token: 0x04002E26 RID: 11814
		public const double DEFAULT_TOP_MARGIN = 1.0;

		// Token: 0x04002E27 RID: 11815
		public const double DEFAULT_BOTTOM_MARGIN = 1.0;

		// Token: 0x04002E28 RID: 11816
		public const double DEFAULT_LEFT_MARGIN = 0.75;

		// Token: 0x04002E29 RID: 11817
		public const double DEFAULT_RIGHT_MARGIN = 0.75;

		// Token: 0x04002E2A RID: 11818
		private static readonly string[] ᜀ;

		// Token: 0x04002E2B RID: 11819
		private static readonly string[] ᜁ;

		// Token: 0x04002E2C RID: 11820
		private static readonly Dictionary<int, XlsPageSetupBase.PaperSizeEntry> ᜂ;

		// Token: 0x04002E2D RID: 11821
		protected bool m_bHCenter;

		// Token: 0x04002E2E RID: 11822
		protected bool m_bVCenter;

		// Token: 0x04002E2F RID: 11823
		[CLSCompliant(false)]
		internal sprᾂ ᜃ;

		// Token: 0x04002E30 RID: 11824
		[CLSCompliant(false)]
		internal spr\u1A56 ᜄ;

		// Token: 0x04002E31 RID: 11825
		[CLSCompliant(false)]
		protected double m_dBottomMargin = 1.0;

		// Token: 0x04002E32 RID: 11826
		[CLSCompliant(false)]
		protected double m_dLeftMargin = 0.75;

		// Token: 0x04002E33 RID: 11827
		[CLSCompliant(false)]
		protected double m_dRightMargin = 0.75;

		// Token: 0x04002E34 RID: 11828
		[CLSCompliant(false)]
		protected double m_dTopMargin = 1.0;

		// Token: 0x04002E35 RID: 11829
		protected string[] m_arrHeaders = new string[]
		{
			string.Empty,
			string.Empty,
			string.Empty
		};

		// Token: 0x04002E36 RID: 11830
		protected string[] m_arrFooters = new string[]
		{
			string.Empty,
			string.Empty,
			string.Empty
		};

		// Token: 0x04002E37 RID: 11831
		private XlsWorksheetBase ᜅ;

		// Token: 0x04002E38 RID: 11832
		internal spr\u1DA6 ᜆ;

		// Token: 0x04002E39 RID: 11833
		private bool ᜇ;

		// Token: 0x02000627 RID: 1575
		protected enum THeaderSide
		{
			// Token: 0x04002E3B RID: 11835
			Left,
			// Token: 0x04002E3C RID: 11836
			Center,
			// Token: 0x04002E3D RID: 11837
			Right
		}

		// Token: 0x02000628 RID: 1576
		public sealed class PaperSizeEntry
		{
			// Token: 0x0600603C RID: 24636 RVA: 0x003CD344 File Offset: 0x003CC344
			private PaperSizeEntry()
			{
			}

			// Token: 0x0600603D RID: 24637 RVA: 0x003CD358 File Offset: 0x003CC358
			public PaperSizeEntry(double width, double height, MeasureUnits units)
			{
				this.Width = spr\u17FF.ᜀ(width, units, MeasureUnits.Point);
				this.Height = spr\u17FF.ᜀ(height, units, MeasureUnits.Point);
			}

			// Token: 0x04002E3E RID: 11838
			private int \u25D9\u00AB\u00AC\u008F;

			// Token: 0x04002E3F RID: 11839
			public double Width;

			// Token: 0x04002E40 RID: 11840
			public double Height;
		}
	}
}
