using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using Spire.License;
using Spire.Pdf.Actions;
using Spire.Pdf.Attachments;
using Spire.Pdf.Bookmarks;
using Spire.Pdf.Exceptions;
using Spire.Pdf.Fields;
using Spire.Pdf.General;
using Spire.Pdf.Graphics;
using Spire.Pdf.Graphics.Fonts;
using Spire.Pdf.Security;
using Spire.Pdf.Widget;

namespace Spire.Pdf
{
	/// <summary>
	/// Represent common PdfDocumentBase classes.
	/// </summary>
	// Token: 0x0200058F RID: 1423
	[LicenseProvider(typeof(Spire.License.LicenseProvider))]
	public abstract class PdfDocumentBase : IDisposable
	{
		// Token: 0x1400000F RID: 15
		// (add) Token: 0x060027E9 RID: 10217 RVA: 0x001E85C0 File Offset: 0x001E75C0
		// (remove) Token: 0x060027EA RID: 10218 RVA: 0x001E8658 File Offset: 0x001E7658
		internal event PdfDocumentBase.ᜀ DocumentSaved
		{
			add
			{
				for (;;)
				{
					IL_0038:
					PdfDocumentBase.ᜀ ᜀ = this.\u1714;
					int num = 1;
					for (;;)
					{
						PdfDocumentBase.ᜀ ᜀ2;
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
							switch (num)
							{
							case 0:
								return;
							case 1:
								goto IL_0051;
							case 2:
								if (ᜀ == ᜀ2)
								{
									num = 0;
									continue;
								}
								goto IL_0053;
							}
							goto IL_0038;
						}
						IL_0053:
						ᜀ2 = ᜀ;
						PdfDocumentBase.ᜀ ᜀ3 = (PdfDocumentBase.ᜀ)Delegate.Combine(ᜀ2, value);
						ᜀ = Interlocked.CompareExchange<PdfDocumentBase.ᜀ>(ref this.\u1714, ᜀ3, ᜀ2);
						num = 2;
						continue;
						IL_0051:
						goto IL_0053;
					}
				}
			}
			remove
			{
				for (;;)
				{
					IL_0038:
					PdfDocumentBase.ᜀ ᜀ = this.\u1714;
					int num = 1;
					for (;;)
					{
						PdfDocumentBase.ᜀ ᜀ2;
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
							switch (num)
							{
							case 0:
								return;
							case 1:
								goto IL_0051;
							case 2:
								if (ᜀ == ᜀ2)
								{
									num = 0;
									continue;
								}
								goto IL_0053;
							}
							goto IL_0038;
						}
						IL_0053:
						ᜀ2 = ᜀ;
						PdfDocumentBase.ᜀ ᜀ3 = (PdfDocumentBase.ᜀ)Delegate.Remove(ᜀ2, value);
						ᜀ = Interlocked.CompareExchange<PdfDocumentBase.ᜀ>(ref this.\u1714, ᜀ3, ᜀ2);
						num = 2;
						continue;
						IL_0051:
						goto IL_0053;
					}
				}
			}
		}

		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x060027EB RID: 10219 RVA: 0x001E86F0 File Offset: 0x001E76F0
		internal bool WriteWarning
		{
			get
			{
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.ᜂ)
						{
							num = 1;
							continue;
						}
						return true;
					case 1:
						return false;
					case 2:
						if (true)
						{
						}
						goto IL_005B;
					case 3:
						if (this.ᜁ)
						{
							num = 2;
							continue;
						}
						return false;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_005B;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 5:
						return false;
					}
					if (spr\u20FA.ᜀ(this.InternalLicense))
					{
						num = 5;
						continue;
					}
					num = 3;
					continue;
					IL_005B:
					num = 0;
				}
				return false;
			}
		}

		// Token: 0x1700076F RID: 1903
		// (get) Token: 0x060027EC RID: 10220
		public abstract PdfConformanceLevel Conformance { get; }

		// Token: 0x17000770 RID: 1904
		// (get) Token: 0x060027ED RID: 10221
		public abstract PdfAttachmentCollection Attachments { get; }

		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x060027EE RID: 10222
		// (set) Token: 0x060027EF RID: 10223
		public abstract PdfColorSpace ColorSpace { get; set; }

		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x060027F0 RID: 10224
		public abstract PdfForm Form { get; }

		// Token: 0x17000773 RID: 1907
		// (get) Token: 0x060027F1 RID: 10225
		// (set) Token: 0x060027F2 RID: 10226
		public abstract PdfPageNumber PageLabel { get; set; }

		/// <summary>
		/// Gets the fonts which are available in the PDF document.
		/// </summary>
		/// <value>Retruns the fonts which are used in the PDF document.</value>
		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x060027F3 RID: 10227 RVA: 0x001E87A4 File Offset: 0x001E77A4
		public PdfUsedFont[] UsedFonts
		{
			get
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0038:
					if (this.ᜎ != null)
					{
						goto IL_0072;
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
						this.ᜎ = this.ᜃ();
						if (true)
						{
						}
						num = 1;
						continue;
					case 1:
						goto IL_0070;
					}
					break;
				}
				goto IL_0038;
				IL_0070:
				IL_0072:
				return this.ᜎ.ToArray();
			}
		}

		// Token: 0x17000775 RID: 1909
		// (get) Token: 0x060027F4 RID: 10228 RVA: 0x001E8830 File Offset: 0x001E7830
		public PdfSectionCollection Sections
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
				return this.m_sections;
			}
		}

		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x060027F5 RID: 10229 RVA: 0x001E8874 File Offset: 0x001E7874
		// (set) Token: 0x060027F6 RID: 10230 RVA: 0x001E8900 File Offset: 0x001E7900
		public PdfPageSettings PageSettings
		{
			get
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0040:
					if (this.ᜏ != null)
					{
						goto IL_0076;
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
						this.ᜏ = new PdfPageSettings(40f);
						num = 1;
						continue;
					case 1:
						goto IL_0074;
					case 2:
						goto IL_0024;
					}
					goto IL_0040;
				}
				IL_0024:
				if (true)
				{
				}
				goto IL_0040;
				IL_0074:
				IL_0076:
				return this.ᜏ;
			}
			set
			{
				int num = 17;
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
					if (value != null)
					{
						this.ᜏ = value;
						return;
					}
					break;
				}
				throw new ArgumentNullException(PdfNamedAction.b("\udf8e\uf090\uf492\uf094쒖ﲘ\uef9a\ue99c\uf69e쾠쒢횤", num));
			}
		}

		/// <summary>
		/// Gets or sets a template that is applied to all pages in the document.
		/// </summary>        
		/// <value>The  specifying the default template for the document.</value>
		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x060027F7 RID: 10231 RVA: 0x001E8964 File Offset: 0x001E7964
		// (set) Token: 0x060027F8 RID: 10232 RVA: 0x001E89E8 File Offset: 0x001E79E8
		public PdfDocumentTemplate Template
		{
			get
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0038:
					if (this.ᜐ != null)
					{
						goto IL_0071;
					}
					if (true)
					{
					}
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
						goto IL_006F;
					case 2:
						this.ᜐ = new PdfDocumentTemplate();
						num = 0;
						continue;
					}
					break;
				}
				goto IL_0038;
				IL_006F:
				IL_0071:
				return this.ᜐ;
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
				this.ᜐ = value;
			}
		}

		/// <summary>
		/// Gets the pages.
		/// </summary>
		// Token: 0x17000778 RID: 1912
		// (get) Token: 0x060027F9 RID: 10233 RVA: 0x001E8A2C File Offset: 0x001E7A2C
		public PdfPageCollection Pages
		{
			get
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0038:
					if (this.MPages != null)
					{
						goto IL_0078;
					}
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
						this.MPages = new PdfPageCollection(this, this.CrossTable);
						if (true)
						{
						}
						num = 2;
						continue;
					case 2:
						goto IL_0076;
					}
					break;
				}
				goto IL_0038;
				IL_0076:
				IL_0078:
				return this.MPages;
			}
		}

		// Token: 0x17000779 RID: 1913
		// (get) Token: 0x060027FA RID: 10234 RVA: 0x001E8AB8 File Offset: 0x001E7AB8
		// (set) Token: 0x060027FB RID: 10235 RVA: 0x001E8AFC File Offset: 0x001E7AFC
		internal InternalLicense InternalLicense
		{
			[CompilerGenerated]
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
				return this.\u1715;
			}
			[CompilerGenerated]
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
				this.\u1715 = value;
			}
		}

		// Token: 0x060027FC RID: 10236 RVA: 0x001E8B40 File Offset: 0x001E7B40
		private List<PdfUsedFont> ᜃ()
		{
			switch (0)
			{
			default:
			{
				List<PdfUsedFont> list = new List<PdfUsedFont>();
				PdfPageCollection pages = this.Pages;
				ArrayList arrayList = new ArrayList();
				IEnumerator enumerator = pages.GetEnumerator();
				try
				{
					int num = 1;
					for (;;)
					{
						int num2;
						switch (num)
						{
						case 2:
						{
							PdfFontBase pdfFontBase;
							PdfPageBase pdfPageBase;
							list.Add(new PdfUsedFont(pdfFontBase, pdfPageBase as PdfPageWidget));
							num = 7;
							continue;
						}
						case 3:
						{
							PdfFontBase[] array;
							if (num2 >= array.Length)
							{
								num = 0;
								continue;
							}
							PdfFontBase pdfFontBase = array[num2];
							num = 8;
							continue;
						}
						case 4:
							goto IL_024A;
						case 5:
							goto IL_01CE;
						case 6:
						{
							if (!enumerator.MoveNext())
							{
								num = 9;
								continue;
							}
							PdfPageBase pdfPageBase = (PdfPageBase)enumerator.Current;
							PdfFontBase[] array2 = pdfPageBase.ᜏ();
							PdfFontBase[] array = array2;
							num2 = 0;
							num = 10;
							continue;
						}
						case 7:
							goto IL_017A;
						case 8:
						{
							PdfPageBase pdfPageBase;
							if (pdfPageBase is PdfPageWidget)
							{
								num = 2;
								continue;
							}
							goto IL_017A;
						}
						case 9:
							num = 4;
							continue;
						case 10:
							goto IL_01CE;
						}
						goto IL_0178;
						IL_017A:
						num2++;
						num = 5;
						continue;
						IL_01AE:
						num = 6;
						continue;
						IL_0178:
						goto IL_01AE;
						IL_01CE:
						num = 3;
					}
					IL_024A:
					goto IL_011D;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_0295;
							case 1:
								disposable.Dispose();
								num = 0;
								continue;
							case 2:
								if (disposable != null)
								{
									num = 1;
									continue;
								}
								goto IL_0297;
							}
							break;
						}
					}
					IL_0295:
					IL_0297:;
				}
				return list;
				for (;;)
				{
					IL_011D:
					PdfFontBase[] array3 = new PdfFontBase[arrayList.Count];
					int num3 = 0;
					IEnumerator enumerator2 = arrayList.GetEnumerator();
					try
					{
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
						{
							IL_00A1:
							PdfFontBase pdfFontBase2 = (PdfFontBase)enumerator2.Current;
							array3[num3++] = pdfFontBase2;
							num = 1;
							break;
						}
						default:
							if (false)
							{
							}
							num = 3;
							break;
						}
						for (;;)
						{
							if (true)
							{
							}
							switch (num)
							{
							case 0:
								goto IL_00CF;
							case 2:
								num = 0;
								continue;
							case 4:
								if (!enumerator2.MoveNext())
								{
									num = 2;
									continue;
								}
								goto IL_00A1;
							}
							IL_0084:
							num = 4;
							continue;
							goto IL_0084;
						}
						IL_00CF:
						break;
					}
					finally
					{
						for (;;)
						{
							IDisposable disposable2 = enumerator2 as IDisposable;
							int num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_011A;
								case 1:
									disposable2.Dispose();
									num = 0;
									continue;
								case 2:
									if (disposable2 != null)
									{
										num = 1;
										continue;
									}
									goto IL_011C;
								}
								break;
							}
						}
						IL_011A:
						IL_011C:;
					}
				}
				return list;
			}
			}
		}

		/// <summary>
		/// Gets the security parameters of the document.
		/// </summary>
		// Token: 0x1700077A RID: 1914
		// (get) Token: 0x060027FD RID: 10237 RVA: 0x001E8E1C File Offset: 0x001E7E1C
		public PdfSecurity Security
		{
			get
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0038:
					if (true)
					{
					}
					if (this.ᜄ != null)
					{
						goto IL_0071;
					}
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
						goto IL_006F;
					case 2:
						this.ᜄ = new PdfSecurity();
						num = 0;
						continue;
					}
					break;
				}
				goto IL_0038;
				IL_006F:
				IL_0071:
				return this.ᜄ;
			}
		}

		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x060027FE RID: 10238 RVA: 0x001E8EA0 File Offset: 0x001E7EA0
		internal static bool IsSecurityGranted
		{
			get
			{
				if (true)
				{
				}
				bool flag;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return flag;
				}
				if (false)
				{
				}
				flag = false;
				SecurityPermission securityPermission = new SecurityPermission(PermissionState.Unrestricted);
				try
				{
					securityPermission.Demand();
					flag = true;
				}
				catch (SecurityException)
				{
				}
				return flag;
			}
		}

		/// <summary>
		/// Gets or sets document's information and properties.
		/// </summary>
		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x060027FF RID: 10239 RVA: 0x001E8F04 File Offset: 0x001E7F04
		public virtual PdfDocumentInformation DocumentInformation
		{
			get
			{
				int num = 5;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0041:
					if (this.ᜉ != null)
					{
						goto IL_00A9;
					}
					num2 = 0;
					break;
				default:
					if (false)
					{
					}
					num2 = 1;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						this.ᜉ = new PdfDocumentInformation(this.Catalog);
						this.CrossTable.ᜋ().ᜀ(PdfNamedAction.b("쪂\ueb84\ue186\ue688", num), new spr\u1736(this.ᜉ));
						if (true)
						{
						}
						num2 = 2;
						continue;
					case 2:
						goto IL_00A7;
					}
					break;
				}
				goto IL_0041;
				IL_00A7:
				IL_00A9:
				return this.ᜉ;
			}
		}

		/// <summary>
		/// Gets or sets a viewer preferences object controlling the way the document is to be 
		/// presented on the screen or in print.
		/// </summary>
		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x06002800 RID: 10240 RVA: 0x001E8FC0 File Offset: 0x001E7FC0
		// (set) Token: 0x06002801 RID: 10241 RVA: 0x001E905C File Offset: 0x001E805C
		public PdfViewerPreferences ViewerPreferences
		{
			get
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0040:
					if (this.ᜆ.ᜈ() != null)
					{
						goto IL_0081;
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
						this.ᜆ.ᜀ(new PdfViewerPreferences(this.ᜆ));
						num = 1;
						continue;
					case 1:
						goto IL_007F;
					case 2:
						goto IL_0024;
					}
					goto IL_0040;
				}
				IL_0024:
				if (true)
				{
				}
				goto IL_0040;
				IL_007F:
				IL_0081:
				return this.ᜆ.ᜈ();
			}
			set
			{
				int num = 11;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (value != null)
					{
						if (true)
						{
						}
						this.ᜆ.ᜀ(value);
						return;
					}
					break;
				}
				throw new ArgumentNullException(PdfNamedAction.b("\udf88\ue28a\ue88c\uf88e\uf490\ue192얔\ue596ﲘﶚ\uf89c\ued9e쒠춢욤슦\udaa8", num));
			}
		}

		/// <summary>
		/// Gets or sets the desired level of stream compression.
		/// </summary>
		/// <remarks>All new objects should be compressed with this level of the compression.</remarks>
		// Token: 0x1700077E RID: 1918
		// (get) Token: 0x06002802 RID: 10242 RVA: 0x001E90C8 File Offset: 0x001E80C8
		// (set) Token: 0x06002803 RID: 10243 RVA: 0x001E910C File Offset: 0x001E810C
		public PdfCompressionLevel CompressionLevel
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
				return this.ᜋ;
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
				this.ᜋ = value;
			}
		}

		/// <summary>
		/// Gets or sets the internal structure of the PDF file.
		/// </summary>
		// Token: 0x1700077F RID: 1919
		// (get) Token: 0x06002804 RID: 10244 RVA: 0x001E9150 File Offset: 0x001E8150
		// (set) Token: 0x06002805 RID: 10245 RVA: 0x001E91D4 File Offset: 0x001E81D4
		public PdfFileInfo FileStructure
		{
			get
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0038:
					if (this.ᜌ != null)
					{
						goto IL_0071;
					}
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
						this.ᜌ = new PdfFileInfo();
						if (true)
						{
						}
						num = 2;
						continue;
					case 2:
						goto IL_006F;
					}
					break;
				}
				goto IL_0038;
				IL_006F:
				IL_0071:
				return this.ᜌ;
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
				this.ᜌ = value;
			}
		}

		/// <summary>
		/// Gets the additional document's actions.
		/// </summary>
		/// <value>The  specifying the document action.</value>
		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x06002806 RID: 10246 RVA: 0x001E9218 File Offset: 0x001E8218
		public PdfDocumentActions JavaScripts
		{
			get
			{
				int num = 10;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0041:
					if (this.ᜇ != null)
					{
						goto IL_00A4;
					}
					num2 = 2;
					break;
				default:
					if (false)
					{
					}
					num2 = 1;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00A2;
					case 2:
						if (true)
						{
						}
						this.ᜇ = new PdfDocumentActions(this.Catalog);
						this.Catalog.ᜀ(PdfNamedAction.b("즇쮉", num), ((sprℓ)this.ᜇ).ᜀ());
						num2 = 0;
						continue;
					}
					break;
				}
				goto IL_0041;
				IL_00A2:
				IL_00A4:
				return this.ᜇ;
			}
		}

		/// <summary>
		/// Gets the bookmarks.
		/// </summary>
		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x06002807 RID: 10247
		public abstract PdfBookmarkCollection Bookmarks { get; }

		/// <summary>
		/// Gets the Private Font Collection
		/// </summary>
		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x06002808 RID: 10248 RVA: 0x001E92D0 File Offset: 0x001E82D0
		internal static PrivateFontCollection PrivateFonts
		{
			get
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0038:
					if (PdfDocumentBase.\u1712 != null)
					{
						goto IL_0067;
					}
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
						goto IL_0065;
					case 1:
						PdfDocumentBase.\u1712 = new PrivateFontCollection();
						num = 0;
						continue;
					}
					break;
				}
				goto IL_0038;
				IL_0065:
				IL_0067:
				if (true)
				{
				}
				return PdfDocumentBase.\u1712;
			}
		}

		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x06002809 RID: 10249
		internal abstract bool WasEncrypted { get; }

		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x0600280A RID: 10250 RVA: 0x001E9354 File Offset: 0x001E8354
		internal sprᦄ PdfObjects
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
				return this.ᜃ;
			}
		}

		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x0600280B RID: 10251 RVA: 0x001E9398 File Offset: 0x001E8398
		// (set) Token: 0x0600280C RID: 10252 RVA: 0x001E93DC File Offset: 0x001E83DC
		internal spr\u1A7C CurrentSavingObj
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
				return this.ᜅ;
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
				this.ᜅ = value;
			}
		}

		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x0600280D RID: 10253 RVA: 0x001E9420 File Offset: 0x001E8420
		internal spr\u202B CrossTable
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
				return this.ᜈ;
			}
		}

		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x0600280E RID: 10254 RVA: 0x001E9464 File Offset: 0x001E8464
		internal spr\u21D8 Catalog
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
				return this.ᜆ;
			}
		}

		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x0600280F RID: 10255 RVA: 0x001E94A8 File Offset: 0x001E84A8
		internal List<IDisposable> DisposeObjects
		{
			get
			{
				if (true)
				{
				}
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0040:
					if (this.ᜍ != null)
					{
						goto IL_0071;
					}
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
						goto IL_006F;
					case 2:
						this.ᜍ = new List<IDisposable>();
						num = 1;
						continue;
					}
					break;
				}
				goto IL_0040;
				IL_006F:
				IL_0071:
				return this.ᜍ;
			}
		}

		// Token: 0x06002810 RID: 10256
		public abstract object Clone();

		/// <summary>
		/// Splits a PDF file to many PDF files, each of them consists of one page from the source file.
		/// </summary>
		/// <param name="destFilePattern">Template for destination file names.</param>
		/// <remarks>
		/// Each destination file will have 'destFileName{0***}' name,
		/// where *** is an optional format string for the number of the
		/// page inside of the source document.
		/// </remarks>
		// Token: 0x06002811 RID: 10257 RVA: 0x001E952C File Offset: 0x001E852C
		public void Split(string destFilePattern)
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
			this.Split(destFilePattern, 0);
		}

		/// <summary>
		/// Splits a PDF file to many PDF files, each of them consists of
		/// one page from the source file.
		/// </summary>
		/// <param name="destFilePattern">Template for destination file
		/// names.</param>
		/// <param name="startNumber">The number that is use as a start
		/// point for the page numbering.</param>
		/// <remarks>
		/// Each destination file will have 'destFileName{0***}' name,
		/// where *** is an optional format string for the number of the
		/// page inside of the source document.
		/// </remarks>
		// Token: 0x06002812 RID: 10258 RVA: 0x001E9570 File Offset: 0x001E8570
		public void Split(string destFilePattern, int startNumber)
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				int num2 = 3;
				for (;;)
				{
					Regex regex;
					int num4;
					int count;
					switch (num2)
					{
					case 0:
						if (!regex.Match(destFilePattern).Success)
						{
							num2 = 4;
							continue;
						}
						goto IL_006D;
					case 1:
					{
						int num3;
						if (num3 < 0)
						{
							num2 = 2;
							continue;
						}
						destFilePattern = string.Format(PdfNamedAction.b("\uf387몉\uf18b\uf58dꆏ\uef91\uef93꒕\ue597", num), destFilePattern.Substring(0, num3), PdfNamedAction.b("\uf387몉\uf18b", num), destFilePattern.Substring(num3, destFilePattern.Length - num3));
						num2 = 5;
						continue;
					}
					case 2:
						destFilePattern = string.Format(PdfNamedAction.b("\uf387몉\uf18b\uf58dꆏ\uef91", num), destFilePattern, PdfNamedAction.b("\uf387몉\uf18bꂍ\ue08f\uf691\uf293", num));
						num2 = 11;
						continue;
					case 4:
					{
						int num3 = destFilePattern.LastIndexOf('.');
						num2 = 1;
						continue;
					}
					case 5:
						goto IL_006D;
					case 6:
						return;
					case 7:
						goto IL_0068;
					case 8:
					{
						if (num4 >= count)
						{
							num2 = 6;
							continue;
						}
						PdfNewDocument pdfNewDocument = new PdfNewDocument();
						pdfNewDocument.ImportPage(this, num4);
						pdfNewDocument.Save(string.Format(destFilePattern, num4 + startNumber));
						pdfNewDocument.Close();
						num4++;
						num2 = 10;
						continue;
					}
					case 9:
						goto IL_0148;
					case 10:
						goto IL_0148;
					case 11:
						goto IL_006D;
					}
					if (destFilePattern == null)
					{
						num2 = 7;
						continue;
					}
					regex = new Regex(PdfNamedAction.b("풇ﶉꚋ튍\ueb8fꊑ몓법쒗\ue799삛\ue99d誟", num), RegexOptions.None);
					num2 = 0;
					continue;
					IL_006D:
					num4 = 0;
					count = this.Pages.Count;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0068;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num2 = 9;
						continue;
					}
					IL_0148:
					num2 = 8;
				}
				IL_0068:
				throw new ArgumentNullException(PdfNamedAction.b("\uec87\uef89ﾋ揄횏ﮑ\uf893\uf395횗ﮙ\uf19bﮝ", num));
			}
			}
		}

		/// <summary>
		/// Merges the specified source documents and return destination document.
		/// </summary>
		/// <param name="dest">The destination document, where the other documents are merged into.
		/// If it's null a new document object will be created.</param>
		/// <param name="sourceDocuments">The source documents.</param>
		/// <returns>The document containing merged documents.</returns>
		// Token: 0x06002813 RID: 10259 RVA: 0x001E9798 File Offset: 0x001E8798
		public static PdfDocumentBase Merge(PdfDocumentBase dest, params object[] sourceDocuments)
		{
			int num = 12;
			switch (0)
			{
			default:
			{
				int num2 = 4;
				object obj;
				for (;;)
				{
					spr\u2586 spr_u;
					int num3;
					int num4;
					switch (num2)
					{
					case 0:
						goto IL_038C;
					case 1:
						if ((dest as PdfNewDocument).Form != null)
						{
							num2 = 23;
							continue;
						}
						goto IL_01D8;
					case 2:
						goto IL_038C;
					case 3:
						if ((spr_u.Form as PdfFormWidget).IsXFAForm)
						{
							num2 = 28;
							continue;
						}
						num2 = 7;
						continue;
					case 5:
						if (spr_u != null)
						{
							num2 = 13;
							continue;
						}
						goto IL_00EF;
					case 6:
						if (num3 >= num4)
						{
							num2 = 22;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_038C;
						default:
						{
							if (false)
							{
							}
							obj = sourceDocuments[num3];
							string text = obj as string;
							Stream stream = obj as Stream;
							byte[] array = obj as byte[];
							spr_u = obj as spr\u2586;
							num2 = 12;
							continue;
						}
						}
						break;
					case 7:
						if (spr_u.ᜎ())
						{
							num2 = 27;
							continue;
						}
						goto IL_01D8;
					case 8:
					{
						if (true)
						{
						}
						Stream stream;
						spr_u = new spr\u2586(stream);
						num2 = 2;
						continue;
					}
					case 9:
						dest = new PdfNewDocument();
						num2 = 20;
						continue;
					case 10:
						if (spr_u.Form != null)
						{
							num2 = 15;
							continue;
						}
						goto IL_01D8;
					case 11:
						if (dest is PdfNewDocument)
						{
							num2 = 14;
							continue;
						}
						goto IL_01D8;
					case 12:
					{
						string text;
						if (text != null)
						{
							num2 = 19;
							continue;
						}
						num2 = 30;
						continue;
					}
					case 13:
						num2 = 0;
						continue;
					case 14:
						num2 = 1;
						continue;
					case 15:
						num2 = 3;
						continue;
					case 16:
					{
						byte[] array;
						spr_u = new spr\u2586(array);
						num2 = 21;
						continue;
					}
					case 17:
						goto IL_01D8;
					case 18:
					{
						byte[] array;
						if (array != null)
						{
							num2 = 16;
							continue;
						}
						num2 = 5;
						continue;
					}
					case 19:
					{
						string text;
						spr_u = new spr\u2586(text);
						num2 = 29;
						continue;
					}
					case 20:
						goto IL_02CD;
					case 21:
						goto IL_038C;
					case 22:
						return dest;
					case 23:
						num2 = 10;
						continue;
					case 24:
						goto IL_0260;
					case 25:
						goto IL_01D8;
					case 26:
						goto IL_0260;
					case 27:
						(dest as PdfNewDocument).Form.NeedAppearances = true;
						(dest as PdfNewDocument).Form.IsXFA = true;
						num2 = 25;
						continue;
					case 28:
						(dest as PdfNewDocument).Form.NeedAppearances = true;
						(dest as PdfNewDocument).Form.IsXFA = true;
						num2 = 17;
						continue;
					case 29:
						goto IL_038C;
					case 30:
					{
						Stream stream;
						if (stream != null)
						{
							num2 = 8;
							continue;
						}
						num2 = 18;
						continue;
					}
					}
					if (dest == null)
					{
						num2 = 9;
						continue;
					}
					goto IL_02CD;
					IL_01D8:
					num3++;
					num2 = 26;
					continue;
					IL_0260:
					num2 = 6;
					continue;
					IL_02CD:
					num3 = 0;
					num4 = sourceDocuments.Length;
					num2 = 24;
					continue;
					IL_038C:
					dest.ᜁ(spr_u);
					num2 = 11;
				}
				IL_00EF:
				throw new ArgumentException(PdfNamedAction.b("\udf89\ue28bﶍ\ue58f\ue291\ue493秊\uea97\uee99鍊瞧肟쎡횣솥\udda7잩즫삭쒯銱삳쾵좷\udfb9蚻麽", num) + obj.GetType());
			}
			}
		}

		// Token: 0x06002814 RID: 10260 RVA: 0x001E9B6C File Offset: 0x001E8B6C
		internal static PdfNewDocument ᜀ(string[] A_0)
		{
			int num = 19;
			switch (0)
			{
			default:
			{
				int num2 = 7;
				for (;;)
				{
					PdfNewDocument pdfNewDocument;
					bool flag;
					spr\u2586 spr_u;
					int num3;
					switch (num2)
					{
					case 0:
						goto IL_0147;
					case 1:
						if (pdfNewDocument != null)
						{
							num2 = 9;
							continue;
						}
						return pdfNewDocument;
					case 2:
						if (flag)
						{
							num2 = 10;
							continue;
						}
						return pdfNewDocument;
					case 3:
						goto IL_0147;
					case 4:
						if ((spr_u.Form as PdfFormWidget).IsXFAForm)
						{
							num2 = 13;
							continue;
						}
						goto IL_0147;
					case 5:
						goto IL_01F0;
					case 6:
						if (spr_u.Form != null)
						{
							if (true)
							{
							}
							num2 = 20;
							continue;
						}
						goto IL_0147;
					case 8:
						return pdfNewDocument;
					case 9:
						num2 = 12;
						continue;
					case 10:
						pdfNewDocument.Form.NeedAppearances = true;
						num2 = 8;
						continue;
					case 11:
						goto IL_00FB;
					case 12:
						if (pdfNewDocument.Form != null)
						{
							num2 = 17;
							continue;
						}
						return pdfNewDocument;
					case 13:
						flag = true;
						pdfNewDocument.Form.IsXFA = true;
						num2 = 3;
						continue;
					case 14:
						goto IL_0099;
					case 15:
						goto IL_0099;
					case 16:
					{
						if (num3 >= A_0.Length)
						{
							num2 = 5;
							continue;
						}
						string text = A_0[num3];
						num2 = 21;
						continue;
					}
					case 17:
						num2 = 2;
						continue;
					case 18:
						if (spr_u.ᜎ())
						{
							num2 = 19;
							continue;
						}
						num2 = 6;
						continue;
					case 19:
						flag = true;
						pdfNewDocument.Form.IsXFA = true;
						num2 = 0;
						continue;
					case 20:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01F0;
						default:
							if (false)
							{
							}
							num2 = 4;
							continue;
						}
						break;
					case 21:
					{
						string text;
						if (text == null)
						{
							num2 = 11;
							continue;
						}
						spr_u = new spr\u2586(text);
						num2 = 18;
						continue;
					}
					case 22:
						goto IL_0094;
					}
					if (A_0 == null)
					{
						num2 = 22;
						continue;
					}
					pdfNewDocument = new PdfNewDocument();
					flag = false;
					num3 = 0;
					num2 = 15;
					continue;
					IL_0099:
					num2 = 16;
					continue;
					IL_0147:
					pdfNewDocument.ᜁ(spr_u);
					num3++;
					num2 = 14;
					continue;
					IL_01F0:
					num2 = 1;
				}
				IL_0094:
				throw new ArgumentNullException(PdfNamedAction.b("\ue190\uf292\ue194ﾖ\uea98", num));
				IL_00FB:
				throw new ArgumentNullException(PdfNamedAction.b("\ue190\uf292\ue194ﾖ", num));
			}
			}
		}

		// Token: 0x06002815 RID: 10261 RVA: 0x001E9E3C File Offset: 0x001E8E3C
		internal static PdfDocumentBase ᜀ(PdfDocumentBase A_0, spr\u2586 A_1)
		{
			int num = 10;
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0068;
				case 1:
					if (A_1.ᜎ())
					{
						num2 = 6;
						continue;
					}
					num2 = 16;
					continue;
				case 2:
					return A_0;
				case 3:
					if (A_0 is PdfNewDocument)
					{
						num2 = 14;
						continue;
					}
					return A_0;
				case 4:
					goto IL_019E;
				case 6:
					(A_0 as PdfNewDocument).Form.NeedAppearances = true;
					(A_0 as PdfNewDocument).Form.IsXFA = true;
					num2 = 2;
					continue;
				case 7:
					return A_0;
				case 8:
					num2 = 1;
					continue;
				case 9:
					A_0 = new PdfNewDocument();
					num2 = 4;
					continue;
				case 10:
					if (A_0 == null)
					{
						num2 = 9;
						continue;
					}
					goto IL_019E;
				case 11:
					(A_0 as PdfNewDocument).Form.NeedAppearances = true;
					(A_0 as PdfNewDocument).Form.IsXFA = true;
					num2 = 7;
					continue;
				case 12:
					num2 = 13;
					continue;
				case 13:
					if ((A_1.Form as PdfFormWidget).IsXFAForm)
					{
						num2 = 11;
						continue;
					}
					return A_0;
				case 14:
					num2 = 15;
					continue;
				case 15:
					if ((A_0 as PdfNewDocument).Form != null)
					{
						num2 = 8;
						continue;
					}
					return A_0;
				case 16:
					if (true)
					{
					}
					if (A_1.Form == null)
					{
						return A_0;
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
						num2 = 12;
						continue;
					}
					break;
				}
				if (A_1 == null)
				{
					num2 = 0;
					continue;
				}
				num2 = 10;
				continue;
				IL_019E:
				A_0.ᜁ(A_1);
				num2 = 3;
			}
			IL_0068:
			throw new ArgumentNullException(PdfNamedAction.b("ﮇ\uf889\uef8b", num));
		}

		// Token: 0x06002816 RID: 10262 RVA: 0x001EA04C File Offset: 0x001E904C
		internal PdfDocumentBase()
		{
			this.ᜁ = true;
			this.ᜀ();
		}

		// Token: 0x06002817 RID: 10263 RVA: 0x001EA07C File Offset: 0x001E907C
		private void ᜀ()
		{
			for (;;)
			{
				this.ᜁ = true;
				License license = null;
				LicenseManager.IsValid(typeof(PdfDocumentBase), this, out license);
				switch (spr\u20FA.ᜀ(license))
				{
				case LicenseType.None:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						goto IL_0057;
					}
					break;
				case LicenseType.Demo:
					goto IL_0039;
				case LicenseType.Runtime:
					goto IL_0078;
				}
				break;
			}
			return;
			IL_0039:
			this.ᜁ = true;
			return;
			IL_0057:
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜁ = true;
			return;
			IL_0078:
			this.ᜁ = false;
		}

		/// <summary>
		/// Adds an object to a collection of the objects that will be disposed during document closing.
		/// </summary>
		/// <param name="obj">The object that will be disposed during document closing.</param>
		// Token: 0x06002818 RID: 10264 RVA: 0x001EA108 File Offset: 0x001E9108
		public void DisposeOnClose(IDisposable obj)
		{
			if (true)
			{
			}
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.DisposeObjects.Add(obj);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (false)
						{
						}
						num = 1;
						continue;
					}
					break;
				case 1:
					return;
				}
				if (obj == null)
				{
					break;
				}
				num = 0;
			}
		}

		// Token: 0x06002819 RID: 10265 RVA: 0x001EA184 File Offset: 0x001E9184
		public void Save(string fileName, FileFormat fileformat)
		{
			int num = 6;
			for (;;)
			{
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00FA;
					case 1:
						return;
					case 2:
						if (true)
						{
						}
						if (!(this is spr\u2586))
						{
							num2 = 5;
							continue;
						}
						goto IL_00AB;
					case 3:
						switch (fileformat)
						{
						case FileFormat.PDF:
							goto IL_00A3;
						case FileFormat.XPS:
							num2 = 4;
							continue;
						case FileFormat.DOC:
							num2 = 2;
							continue;
						case FileFormat.HTML:
							goto IL_00FC;
						default:
							num2 = 1;
							continue;
						}
						break;
					case 4:
						if (!(this is spr\u2586))
						{
							num2 = 0;
							continue;
						}
						goto IL_007F;
					case 5:
						goto IL_007D;
					}
					break;
				}
			}
			return;
			IL_007D:
			throw new Exception(PdfNamedAction.b("쪃\ue385ﾇꪉﲋ\uea8d\uf68f늑\uf093秊ﮗ\uef99\uf19bﮝ캟횡蒣얥즧쒩貫삭\udfaf욱钳풵\uddb7骹쾻쮽낿닁ꯃ듅볇꿉\ua8cb\ue0cd", num));
			IL_007F:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			default:
				if (false)
				{
				}
				this.SaveToXPS(fileName);
				return;
			}
			IL_00A3:
			this.Save(fileName);
			return;
			IL_00AB:
			this.SaveToDoc(fileName);
			return;
			IL_00FA:
			throw new Exception(PdfNamedAction.b("쪃\ue385ﾇꪉﲋ\uea8d\uf68f늑\uf093秊ﮗ\uef99\uf19bﮝ캟횡蒣얥즧쒩貫삭\udfaf욱钳풵\uddb7骹쾻쮽낿닁ꯃ듅볇꿉\ua8cb\ue0cd", num));
			IL_00FC:
			throw new Exception(PdfNamedAction.b("힃\ue785ﺇ\uef89겋揄ﾏ늑ﲓ\ue295\uf597\uf699벛ﶝ솟첡蒣좥잧\udea9貫청햯銱잳쎵좷쪹펻첽뒿\uecc1", num));
		}

		/// <summary>
		/// Saves PDF document page as image
		/// </summary>
		/// <param name="pageIndex">Page with page index to save as image</param>
		/// <returns>Returns  page as BitmapSource</returns>
		// Token: 0x0600281A RID: 10266 RVA: 0x001EA2A0 File Offset: 0x001E92A0
		public Bitmap SaveAsImage(int pageIndex)
		{
			int num = 7;
			switch (0)
			{
			default:
			{
				int num2 = 0;
				for (;;)
				{
					Graphics graphics;
					sprỘ sprỘ;
					Bitmap bitmap;
					switch (num2)
					{
					case 1:
						goto IL_0059;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_005E;
						default:
							if (false)
							{
							}
							goto IL_0232;
						}
						break;
					case 3:
						if (pageIndex >= 0)
						{
							num2 = 2;
							continue;
						}
						goto IL_00BB;
					case 4:
						if (pageIndex >= this.Pages.Count)
						{
							if (true)
							{
							}
							num2 = 6;
							continue;
						}
						goto IL_005E;
					case 5:
						try
						{
							for (;;)
							{
								graphics.SmoothingMode = SmoothingMode.HighQuality;
								graphics.TranslateTransform(0f, 0f);
								graphics.FillRectangle(Brushes.White, new Rectangle(0, 0, sprỘ.ᜃ().Width, sprỘ.ᜃ().Height));
								num2 = 0;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										if (sprỘ.ᜇ() == null)
										{
											num2 = 1;
											continue;
										}
										goto IL_01B5;
									case 1:
										sprỘ.ᜀ(this.Pages[pageIndex], true);
										num2 = 2;
										continue;
									case 2:
										goto IL_01B5;
									case 3:
										goto IL_01F2;
									}
									break;
									IL_01B5:
									new spr\u21BB(sprỘ.ᜇ(), sprỘ.ᜎ(), graphics, sprỘ, true).\u1716();
									graphics.Transform = new Matrix();
									this.ᜀ(graphics, sprỘ.ᜃ());
									num2 = 3;
								}
							}
							IL_01F2:
							return bitmap;
						}
						finally
						{
							num2 = 0;
							for (;;)
							{
								switch (num2)
								{
								case 1:
									((IDisposable)graphics).Dispose();
									num2 = 2;
									continue;
								case 2:
									goto IL_022F;
								}
								if (graphics == null)
								{
									break;
								}
								num2 = 1;
							}
							IL_022F:;
						}
						goto IL_0232;
					case 6:
						goto IL_0263;
					}
					if (!(this is spr\u2586))
					{
						num2 = 1;
						continue;
					}
					num2 = 3;
					continue;
					IL_005E:
					sprỘ = new sprỘ(this.Pages[pageIndex]);
					sprỘ.ᜀ(this.Pages[pageIndex], false);
					bitmap = new Bitmap(sprỘ.ᜃ().Width, sprỘ.ᜃ().Height);
					graphics = Graphics.FromImage(bitmap);
					num2 = 5;
					continue;
					IL_0232:
					num2 = 4;
				}
				IL_0059:
				return null;
				IL_00BB:
				throw new IndexOutOfRangeException(PdfNamedAction.b("햄\ue686\uee88\uee8a권\ue68eﾐ\uf792\uf094\uef96릘\uf29a\uee9c뾞캠횢톤螦욨춪趬\udbae\ud9b0횲閴얶\ud8b8햺\udabc\udabe\ue1c0곂ꏄ\ue7c6뷈ꏊ\ua8cc\uefceꇐ닒닔닖\uaad8ﯚ드뇞쇠韢跤苦짨迪苬賮蓰黲郴駶跸", num));
				IL_0263:
				goto IL_00BB;
			}
			}
		}

		// Token: 0x0600281B RID: 10267 RVA: 0x001EA528 File Offset: 0x001E9528
		public void SaveToDoc(string filename)
		{
			int num = 8;
			switch (0)
			{
			default:
			{
				int num2 = 0;
				string fullPath;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						if (File.Exists(fullPath))
						{
							num2 = 2;
							continue;
						}
						goto IL_015C;
					case 2:
					{
						FileAttributes attributes = File.GetAttributes(fullPath);
						num2 = 8;
						continue;
					}
					case 3:
						goto IL_017C;
					case 4:
						goto IL_008C;
					case 5:
					{
						if (filename.Length == 0)
						{
							num2 = 9;
							continue;
						}
						fullPath = Path.GetFullPath(filename);
						string directoryName = Path.GetDirectoryName(fullPath);
						num2 = 11;
						continue;
					}
					case 6:
					{
						string directoryName;
						Directory.CreateDirectory(directoryName);
						num2 = 4;
						continue;
					}
					case 7:
						goto IL_01D1;
					case 8:
					{
						FileAttributes attributes;
						if ((attributes & FileAttributes.ReadOnly) != (FileAttributes)0)
						{
							num2 = 7;
							continue;
						}
						goto IL_015C;
					}
					case 9:
						goto IL_00D4;
					case 10:
						goto IL_006D;
					case 11:
					{
						string directoryName;
						if (!Directory.Exists(directoryName))
						{
							num2 = 6;
							continue;
						}
						goto IL_008C;
					}
					}
					if (true)
					{
					}
					if (filename == null)
					{
						num2 = 10;
						continue;
					}
					num2 = 5;
					continue;
					IL_008C:
					num2 = 1;
					continue;
					IL_015C:
					FileStream fileStream = new FileStream(filename, FileMode.Create, FileAccess.ReadWrite, FileShare.Read);
					num2 = 3;
				}
				IL_006D:
				goto IL_0148;
				IL_00D4:
				throw new ArgumentException(PdfNamedAction.b("\ue085\ue187\ue689\ue98b삍\uf18fﾑ\uf193뚕떗몙\uef9b\uea9d튟쮡쪣솥袧즩춫삭邯\udcb1\udbb3습颷\ud8b9\ud9bb麽ꖿ꿁듃닅뇇", num));
				IL_0148:
				throw new ArgumentNullException(PdfNamedAction.b("\ue085\ue187\ue689\ue98b삍\uf18fﾑ\uf193", num));
				IL_017C:
				try
				{
					sprᨷ sprᨷ = new sprᨷ();
					FileStream fileStream;
					sprᨷ.ᜁ(this, fileStream);
					return;
				}
				finally
				{
					num2 = 2;
					for (;;)
					{
						FileStream fileStream;
						switch (num2)
						{
						case 0:
							((IDisposable)fileStream).Dispose();
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0147;
							default:
								if (false)
								{
								}
								num2 = 1;
								continue;
							}
							break;
						case 1:
							goto IL_0145;
						}
						if (fileStream == null)
						{
							break;
						}
						num2 = 0;
					}
					IL_0145:
					IL_0147:;
				}
				goto IL_0148;
				IL_01D1:
				throw new ArgumentException(PdfNamedAction.b("삅\ue187\ue689\ue98b꺍\uf18f\ue691\ue093\ue495\uf197\uf899\ue99b\uea9d얟톡蒣향춧\udea9貫\udaad\udfaf銱\ue6b3펵\ud9b7\udeb9醻톽꺿껁뷃\ue6c5믇뻉귋뫍뗏ﳑ\uf4d3郕뇗뛙맛ﻝ껟菡解菥틧쫩", num) + fullPath);
			}
			}
		}

		// Token: 0x0600281C RID: 10268 RVA: 0x001EA754 File Offset: 0x001E9754
		public void SaveToXPS(string filename)
		{
			int num = 14;
			switch (0)
			{
			default:
			{
				int num2 = 6;
				string fullPath;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00C9;
					case 1:
					{
						if (filename.Length == 0)
						{
							num2 = 0;
							continue;
						}
						fullPath = Path.GetFullPath(filename);
						string directoryName = Path.GetDirectoryName(fullPath);
						num2 = 8;
						continue;
					}
					case 2:
						goto IL_0179;
					case 3:
						if (File.Exists(fullPath))
						{
							num2 = 5;
							continue;
						}
						goto IL_0151;
					case 4:
						goto IL_0065;
					case 5:
					{
						FileAttributes attributes = File.GetAttributes(fullPath);
						num2 = 9;
						continue;
					}
					case 7:
						goto IL_0084;
					case 8:
					{
						string directoryName;
						if (!Directory.Exists(directoryName))
						{
							num2 = 11;
							continue;
						}
						goto IL_0084;
					}
					case 9:
					{
						FileAttributes attributes;
						if ((attributes & FileAttributes.ReadOnly) != (FileAttributes)0)
						{
							num2 = 10;
							continue;
						}
						goto IL_0151;
					}
					case 10:
						goto IL_01CE;
					case 11:
					{
						string directoryName;
						Directory.CreateDirectory(directoryName);
						num2 = 7;
						continue;
					}
					}
					if (filename == null)
					{
						num2 = 4;
						continue;
					}
					num2 = 1;
					continue;
					IL_0084:
					num2 = 3;
					continue;
					IL_0151:
					if (true)
					{
					}
					FileStream fileStream = new FileStream(filename, FileMode.Create, FileAccess.ReadWrite, FileShare.Read);
					num2 = 2;
				}
				IL_0065:
				goto IL_013D;
				IL_00C9:
				throw new ArgumentException(PdfNamedAction.b("\uea8b\ue78dﲏ\uf791\uda93\uf795\uf597ﾙ벛뎝肟톡킣풥솧쒩쮫躭펯펱\udab3隵횷햹좻麽ꊿꟁ\ue4c3ꏅꗇ뫉룋럍", num));
				IL_013D:
				throw new ArgumentNullException(PdfNamedAction.b("\uea8b\ue78dﲏ\uf791\uda93\uf795\uf597ﾙ", num));
				IL_0179:
				try
				{
					spr\u17FA spr_u17FA = new spr\u17FA();
					FileStream fileStream;
					spr_u17FA.ᜃ(this, fileStream);
					return;
				}
				finally
				{
					num2 = 2;
					for (;;)
					{
						FileStream fileStream;
						switch (num2)
						{
						case 0:
							goto IL_013A;
						case 1:
							((IDisposable)fileStream).Dispose();
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_013C;
							default:
								if (false)
								{
								}
								num2 = 0;
								continue;
							}
							break;
						}
						if (fileStream == null)
						{
							break;
						}
						num2 = 1;
					}
					IL_013A:
					IL_013C:;
				}
				goto IL_013D;
				IL_01CE:
				throw new ArgumentException(PdfNamedAction.b("쪋\ue78dﲏ\uf791뒓\uf795\uec97\uee99\uee9b\uf79d슟힡킣쎥\udba7誩\udfab쮭쒯銱삳\ud9b5颷\ue8b9\ud9bb\udfbd꒿\uefc1ꯃ\ua8c5\ua4c7돉\ueccb뷍\ua4cf돑ꃓ돕\uf6d7龎髛럝賟蟡쓣\ua8e5觧蟩觫퓭탯", num) + fullPath);
			}
			}
		}

		// Token: 0x0600281D RID: 10269 RVA: 0x001EA97C File Offset: 0x001E997C
		internal void ᜀ(Graphics A_0, Rectangle A_1)
		{
			int num = 15;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				if (this.WriteWarning)
				{
					if (true)
					{
					}
					try
					{
						float num2 = 10f;
						float num3 = 0f;
						PointF pointF = new PointF(num2, num3);
						A_0.DrawString(PdfNamedAction.b("좌年\uf090ﾒ\ue094\uf696\ued98\uf29a\uf29c\uf19e膠\uf4a2쒤햦잨슪쎬좮醰覲閴\ue3b6톸\udeba鶼즾꓀뇂뛄껆ꛈꗊ\uedcc곎냐뷒\uf5d4뗖볘ﯚ\ua8dc곞蓠蟢엤裦蟨蟪铬쿮韰鳲蟴ퟶ鳸跺鳼鏾琀戂焄渆昈攊ⴌ缎搐愒攔砖樘縚㌜ㄞ༠", num), new Font(PdfNamedAction.b("얌\uea8e\ufd90\ue592\uf094\ue396\uf098\uf89aﲜ", num), 10f), Brushes.Red, pointF);
					}
					catch
					{
					}
				}
				break;
			}
		}

		// Token: 0x0600281E RID: 10270 RVA: 0x001EAA28 File Offset: 0x001E9A28
		internal Image ᜀ(Stream A_0, int A_1)
		{
			int num = 17;
			for (;;)
			{
				switch (0)
				{
				default:
					for (;;)
					{
						Image image = null;
						int num2 = 5;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_00F3;
							case 1:
								goto IL_0270;
							case 2:
								goto IL_00CB;
							case 3:
								if (A_1 == 0)
								{
									num2 = 6;
									continue;
								}
								goto IL_0270;
							case 4:
								goto IL_0067;
							case 5:
								if (!(this is spr\u2586))
								{
									num2 = 4;
									continue;
								}
								num2 = 3;
								continue;
							case 6:
								this.ᜢ();
								num2 = 1;
								continue;
							case 7:
								num2 = 9;
								continue;
							case 8:
								if (A_1 >= 0)
								{
									num2 = 7;
									continue;
								}
								goto IL_0240;
							case 9:
							{
								if (A_1 >= this.Pages.Count)
								{
									num2 = 0;
									continue;
								}
								sprỘ sprỘ = this.Pages[A_1].RenderPage;
								Rectangle rectangle = new Rectangle(0, 0, sprỘ.ᜁ(), sprỘ.ᜊ());
								image = sprỘ.ᜀ(A_0, sprỘ.ᜃ().Width, sprỘ.ᜃ().Height);
								Graphics graphics = Graphics.FromImage(image);
								num2 = 2;
								continue;
							}
							}
							break;
							IL_0270:
							num2 = 8;
						}
					}
					IL_0240:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						goto IL_0256;
					}
					IL_00F3:
					goto IL_0240;
				}
			}
			IL_0067:
			goto IL_023E;
			IL_00CB:
			try
			{
				for (;;)
				{
					Graphics graphics;
					graphics.SmoothingMode = SmoothingMode.HighQuality;
					graphics.TranslateTransform(0f, 0f);
					sprỘ sprỘ;
					graphics.FillRectangle(Brushes.White, new Rectangle(0, 0, sprỘ.ᜃ().Width, sprỘ.ᜃ().Height));
					Rectangle rectangle;
					graphics.SetClip(rectangle, CombineMode.Replace);
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							sprỘ.ᜀ(this.Pages[A_1], true);
							num2 = 2;
							continue;
						case 1:
							if (sprỘ.ᜇ() == null)
							{
								if (true)
								{
								}
								num2 = 0;
								continue;
							}
							goto IL_01D5;
						case 2:
							goto IL_01D5;
						case 3:
							goto IL_01FB;
						}
						break;
						IL_01D5:
						new spr\u21BB(sprỘ.ᜇ(), sprỘ.ᜎ(), graphics, sprỘ, true).ᜀ(true);
						num2 = 3;
					}
				}
				IL_01FB:
				Image image;
				return image;
			}
			finally
			{
				int num2 = 1;
				for (;;)
				{
					Graphics graphics;
					switch (num2)
					{
					case 0:
						goto IL_023B;
					case 2:
						((IDisposable)graphics).Dispose();
						num2 = 0;
						continue;
					}
					if (graphics == null)
					{
						break;
					}
					num2 = 2;
				}
				IL_023B:;
			}
			IL_023E:
			return null;
			IL_0256:
			if (false)
			{
			}
			throw new IndexOutOfRangeException(PdfNamedAction.b("\udf8e\uf090\uf492\uf094랖\uf098\uf59a列爵\ud9a0莢첤풦覨쒪\ud8ac\udbae醰\udcb2펴鞶춸펺\ud8bc龾돀ꋂꯄꃆ곈\uebcaꋌ\ua9ce\uf1d0\ua7d2뷔닖律ꯚ볜룞蓠郢엤軦蟨쯪駬蟮铰폲釴飶髸軺郼髾漀眂", num));
		}

		// Token: 0x0600281F RID: 10271 RVA: 0x001EACEC File Offset: 0x001E9CEC
		internal void ᜀ(int A_0)
		{
			int num = 19;
			int num2 = 6;
			sprỘ sprỘ;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00BC;
				case 1:
					if (true)
					{
					}
					if (sprỘ.ᜇ() == null)
					{
						num2 = 4;
						continue;
					}
					goto IL_00FA;
				case 2:
					goto IL_00F8;
				case 3:
					goto IL_0041;
				case 4:
					sprỘ.ᜀ(this.Pages[A_0], true);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0041;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					break;
				case 5:
					if (A_0 >= this.Pages.Count)
					{
						num2 = 0;
						continue;
					}
					sprỘ = this.Pages[A_0].RenderPage;
					num2 = 1;
					continue;
				}
				if (A_0 >= 0)
				{
					num2 = 3;
					continue;
				}
				break;
				IL_0041:
				num2 = 5;
			}
			IL_0084:
			throw new IndexOutOfRangeException(PdfNamedAction.b("손\uf292\uf294\uf296릘\uf29a\uf39cﮞ쒠\udba2薤캦\udaa8讪슬\udaae얰鎲\udab4톶馸쾺햼\udabe\ue1c0뇂꓄꧆껈껊\uedccꃎ럐\uf3d2ꇔ뿖볘ﯚ규뻞蛠蛢雤쟦胨藪췬鯮駰雲헴鏶雸飺裼鋾搀洂焄", num));
			IL_00BC:
			goto IL_0084;
			IL_00F8:
			IL_00FA:
			spr\u21BB spr_u21BB = new spr\u21BB(sprỘ.ᜇ(), sprỘ.ᜎ(), sprỘ);
			spr_u21BB.ᜃ(true);
			spr_u21BB.ᜏ();
		}

		/// <summary>
		/// Saves the document to the specified filename.
		/// </summary>
		/// <param name="filename">The filename.</param>
		// Token: 0x06002820 RID: 10272 RVA: 0x001EAE14 File Offset: 0x001E9E14
		public void Save(string filename)
		{
			int num = 19;
			switch (0)
			{
			default:
			{
				int num2 = 3;
				string fullPath;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0084;
					case 1:
						goto IL_0065;
					case 2:
					{
						if (filename.Length == 0)
						{
							num2 = 8;
							continue;
						}
						fullPath = Path.GetFullPath(filename);
						string directoryName = Path.GetDirectoryName(fullPath);
						num2 = 4;
						continue;
					}
					case 4:
					{
						string directoryName;
						if (!Directory.Exists(directoryName))
						{
							num2 = 7;
							continue;
						}
						goto IL_0084;
					}
					case 5:
						goto IL_014A;
					case 6:
					{
						FileAttributes attributes;
						if ((attributes & FileAttributes.ReadOnly) == (FileAttributes)0)
						{
							goto IL_0134;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0189;
						default:
							if (false)
							{
							}
							num2 = 9;
							continue;
						}
						break;
					}
					case 7:
					{
						string directoryName;
						Directory.CreateDirectory(directoryName);
						num2 = 0;
						continue;
					}
					case 8:
						goto IL_00C9;
					case 9:
						goto IL_01C2;
					case 10:
						if (File.Exists(fullPath))
						{
							num2 = 11;
							continue;
						}
						goto IL_0134;
					case 11:
					{
						FileAttributes attributes = File.GetAttributes(fullPath);
						goto IL_0189;
					}
					}
					if (filename == null)
					{
						num2 = 1;
						continue;
					}
					num2 = 2;
					continue;
					IL_0084:
					num2 = 10;
					continue;
					IL_0134:
					FileStream fileStream = new FileStream(filename, FileMode.Create, FileAccess.ReadWrite, FileShare.Read);
					num2 = 5;
					continue;
					IL_0189:
					num2 = 6;
				}
				IL_0065:
				goto IL_0120;
				IL_00C9:
				if (true)
				{
				}
				throw new ArgumentException(PdfNamedAction.b("\uf790朗璉\uf296힘漢\uf09c爵膠躢薤풦\udda8\ud9aa쒬솮횰鎲횴횶ힸ鮺펼킾뗀\ue3c2Ꞔꋆ\ue9c8껊ꃌ뿎ꗐ\uaad2", num));
				IL_0120:
				throw new ArgumentNullException(PdfNamedAction.b("\uf790朗璉\uf296힘漢\uf09c爵", num));
				IL_014A:
				try
				{
					FileStream fileStream;
					this.Save(fileStream);
					return;
				}
				finally
				{
					num2 = 1;
					for (;;)
					{
						FileStream fileStream;
						switch (num2)
						{
						case 0:
							goto IL_011D;
						case 2:
							((IDisposable)fileStream).Dispose();
							num2 = 0;
							continue;
						}
						if (fileStream == null)
						{
							break;
						}
						num2 = 2;
					}
					IL_011D:;
				}
				goto IL_0120;
				IL_01C2:
				throw new ArgumentException(PdfNamedAction.b("힐朗璉\uf296릘漢\ue99c\ueb9e펠쪢잤튦\udda8캪\udeac辮슰횲솴鞶춸풺鶼\uedbe꓀ꋂꇄ\ueac6ꛈꗊꇌ뛎\uf1d0ꃒꇔ뛖귘뻚\uf3dc\uffde\ua7e0諢觤苦짨ꗪ賬苮铰짲헴", num) + fullPath);
			}
			}
		}

		/// <summary>
		/// Saves the document into a HTTP response stream.
		/// </summary>
		/// <param name="fileName">The name of the document.</param>
		/// <param name="response">The HTTP response stream object.</param>
		/// <param name="type">The type of the reading document.</param>
		/// <remarks>
		/// If a document containing digital signature needs to be saved then
		/// the destination stream must support seeking, otherwise an exception will be raised.
		/// Since the HTTP response stream does not support seeking please write the document to a memory stream first and then flush it to the destination stream to avoid raising an exception.
		/// </remarks>
		// Token: 0x06002821 RID: 10273 RVA: 0x001EB030 File Offset: 0x001EA030
		public void Save(string fileName, HttpResponse response, HttpReadType type)
		{
			int num = 1;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (type == HttpReadType.Open)
					{
						num2 = 11;
						continue;
					}
					num2 = 4;
					continue;
				case 2:
					goto IL_012D;
				case 3:
					goto IL_00CA;
				case 4:
					if (type != HttpReadType.Save)
					{
						goto IL_00CF;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00AC;
					default:
						if (false)
						{
						}
						num2 = 9;
						continue;
					}
					break;
				case 5:
					goto IL_00CF;
				case 6:
				{
					if (response == null)
					{
						num2 = 3;
						continue;
					}
					response.ClearContent();
					response.Expires = 0;
					response.Buffer = true;
					string text = PdfNamedAction.b("᱾\uee80\ued82\uf184\ue286\ue788ﾊꂌ\ueb8e\uf890\ue092\ue594\uf896\uea98\uf29a\ue99c\uf69e캠춢", num);
					num2 = 0;
					continue;
				}
				case 7:
					if (PdfDocumentBase.IsSecurityGranted)
					{
						num2 = 2;
						continue;
					}
					goto IL_01E3;
				case 8:
					goto IL_0054;
				case 9:
				{
					if (true)
					{
					}
					string text;
					response.AddHeader(text, PdfNamedAction.b("Ṿ\uf580\uf782\ue484\ue486\ue188\ue68a\ue88c\ue18e\ue590ꢒ떔\uf196\uf098\uf79a\uf89c\uf19e삠캢삤骦", num) + fileName);
					num2 = 5;
					continue;
				}
				case 10:
					goto IL_00AC;
				case 11:
				{
					string text;
					response.AddHeader(text, PdfNamedAction.b("ᙾ\uef80\uef82\uec84\ue986\uec88낊권\ue98e\uf890ﾒ\uf094練\uf898\uf69a\uf89cꊞ", num) + fileName);
					num2 = 10;
					continue;
				}
				}
				if (fileName == null)
				{
					num2 = 8;
					continue;
				}
				num2 = 6;
				continue;
				IL_00CF:
				response.AddHeader(PdfNamedAction.b("㱾\uee80\ued82\uf184\ue286\ue788ﾊꂌ\udb8e\ue890\ue392\uf094", num), PdfNamedAction.b("Ṿ\uf180\uf382\ue984\uee86\uea88\uea8a歷\ue68eﺐﶒ몔\ue796ﶘﶚ", num));
				response.Clear();
				this.Save(response.OutputStream);
				num2 = 7;
				continue;
				IL_00AC:
				goto IL_00CF;
			}
			IL_0054:
			throw new ArgumentNullException(PdfNamedAction.b("\u197e\ue880\uef82\ue084즆\ue888\ue68a\ue88c", num));
			IL_00CA:
			throw new ArgumentNullException(PdfNamedAction.b("ൾ\ue480\uf082\uf584\ue886\ue788\uf88a\ue88c", num));
			IL_012D:
			response.Flush();
			response.Close();
			return;
			IL_01E3:
			response.End();
		}

		/// <summary>
		/// Saves the document into a HTTP response stream.
		/// </summary>
		/// <param name="stream">The stream.</param>
		/// <param name="response">The HTTP response stream object.</param>
		// Token: 0x06002822 RID: 10274 RVA: 0x001EB228 File Offset: 0x001EA228
		public void Save(Stream stream, HttpContext response)
		{
			int num = 15;
			int num2 = 10;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
					goto IL_00D9;
				case 1:
					if (response == null)
					{
						num2 = 3;
						continue;
					}
					this.Save(stream);
					stream.Position = 0L;
					response.Response.Clear();
					response.Response.ClearContent();
					response.Response.ClearHeaders();
					response.Response.ContentType = PdfNamedAction.b("\uec8cﾎ\ue190ﾒﲔ\uf496\uf898\uef9a\uf49c\uf09e쾠貢햤쎦쾨", num);
					num3 = 0;
					num2 = 0;
					continue;
				case 2:
					goto IL_00D9;
				case 3:
					goto IL_00D4;
				case 4:
				{
					int num4;
					if (num4 > -1)
					{
						num2 = 5;
						continue;
					}
					goto IL_0112;
				}
				case 5:
				{
					int num4;
					response.Response.OutputStream.WriteByte((byte)num4);
					num2 = 9;
					continue;
				}
				case 6:
				{
					if ((long)num3 >= stream.Length)
					{
						num2 = 7;
						continue;
					}
					if (true)
					{
					}
					int num4 = stream.ReadByte();
					num2 = 4;
					continue;
				}
				case 7:
					goto IL_00F9;
				case 8:
					goto IL_0050;
				case 9:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0188;
					default:
						if (false)
						{
						}
						goto IL_0112;
					}
					break;
				}
				if (stream == null)
				{
					num2 = 8;
					continue;
				}
				num2 = 1;
				continue;
				IL_00D9:
				num2 = 6;
				continue;
				IL_0112:
				num3++;
				num2 = 2;
			}
			IL_0050:
			throw new ArgumentNullException(PdfNamedAction.b("\ueb8c\ue68e\ufd90\uf692\udb94\uf696\uf498ﺚ", num));
			IL_00D4:
			goto IL_0188;
			IL_00F9:
			response.Response.Flush();
			response.Response.Close();
			stream.Close();
			return;
			IL_0188:
			throw new ArgumentNullException(PdfNamedAction.b("ﾌ\uea8e\ue290\ue392杖練\uea98ﺚ", num));
		}

		// Token: 0x06002823 RID: 10275 RVA: 0x001EB3F0 File Offset: 0x001EA3F0
		internal void ᜢ()
		{
			int num = 4;
			while (this.WriteWarning)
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
					try
					{
						for (;;)
						{
							PdfPageBase pdfPageBase = null;
							int num2 = 0;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									if (this.Sections.Count > 0)
									{
										num2 = 6;
										continue;
									}
									goto IL_0177;
								case 1:
									pdfPageBase.Canvas.DrawString(PdfNamedAction.b("잁\uf283\ue785\ue487ﾉ\ued8b揄憐\ufd91望뚕쾗ﮙ\uee9b\uf09d즟첡쎣蚥銧誩\uf8ab욭햯銱킳\ud9b5\udbb7쾹톻\udbbd꺿뛁\ue4c3뇅꧇막\ueccb귍ꋏ럑뗓ꋕ뷗뻙ﳛ\ua9dd觟雡賣웥믧髩藫鳭闯\udcf1ꓳ답뻷\udaf9髻釽狿∁⨃䠅䴇帉∋", num), new PdfFont(PdfFontFamily.Helvetica, 10f), new PdfSolidBrush(Color.Red), 0f, 0f);
									num2 = 2;
									continue;
								case 2:
									goto IL_019D;
								case 3:
									if (this.Pages.Count > 0)
									{
										num2 = 4;
										continue;
									}
									goto IL_013F;
								case 4:
									pdfPageBase = this.Pages[0];
									num2 = 8;
									continue;
								case 5:
									if (this.Sections[0].Pages.Count > 0)
									{
										num2 = 9;
										continue;
									}
									goto IL_0177;
								case 6:
									num2 = 5;
									continue;
								case 7:
									if (pdfPageBase != null)
									{
										num2 = 1;
										continue;
									}
									goto IL_019D;
								case 8:
									goto IL_013F;
								case 9:
									pdfPageBase = this.Sections[0].Pages[0];
									num2 = 11;
									continue;
								case 10:
									goto IL_01AF;
								case 11:
									goto IL_013F;
								}
								break;
								IL_013F:
								num2 = 7;
								continue;
								IL_0177:
								num2 = 3;
								continue;
								IL_019D:
								this.ᜂ = true;
								num2 = 10;
							}
						}
						IL_01AF:;
					}
					catch
					{
					}
					goto IL_01B4;
				}
			}
			IL_01B4:
			if (true)
			{
			}
		}

		/// <summary>
		/// Closes the document. Releases all common resources.
		/// </summary>
		// Token: 0x06002824 RID: 10276 RVA: 0x001EB5D8 File Offset: 0x001EA5D8
		public void Close()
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
			this.Close(true);
		}

		/// <summary> 
		/// Closes the document.
		/// </summary>
		/// <param name="completely">if set to <c>true</c> the document should close its stream as well.</param>
		// Token: 0x06002825 RID: 10277 RVA: 0x001EB61C File Offset: 0x001EA61C
		public virtual void Close(bool completely)
		{
			for (;;)
			{
				this.ᜄ = null;
				this.ᜃ = null;
				this.ᜅ = null;
				this.ᜆ = null;
				int num = 2;
				for (;;)
				{
					int num2;
					switch (num)
					{
					case 0:
						this.ᜍ.Clear();
						this.ᜍ = null;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							if (false)
							{
							}
							num = 12;
							continue;
						}
						break;
					case 1:
					{
						IDisposable disposable;
						disposable.Dispose();
						num = 14;
						continue;
					}
					case 2:
						if (completely)
						{
							num = 9;
							continue;
						}
						goto IL_018C;
					case 3:
						if (this.ᜈ != null)
						{
							num = 6;
							continue;
						}
						goto IL_018C;
					case 4:
					{
						IDisposable disposable;
						if (disposable != null)
						{
							num = 1;
							continue;
						}
						goto IL_0078;
					}
					case 5:
						goto IL_00D4;
					case 6:
						this.ᜈ.ᜄ();
						num = 13;
						continue;
					case 7:
					{
						num2 = 0;
						int count = this.ᜍ.Count;
						num = 11;
						continue;
					}
					case 8:
					{
						int count;
						if (num2 >= count)
						{
							num = 0;
							continue;
						}
						IDisposable disposable = this.ᜍ[num2];
						num = 4;
						continue;
					}
					case 9:
						num = 3;
						continue;
					case 10:
						if (this.ᜍ != null)
						{
							num = 7;
							continue;
						}
						return;
					case 11:
						goto IL_00D4;
					case 12:
						return;
					case 13:
						goto IL_018C;
					case 14:
						goto IL_0078;
					}
					break;
					IL_0078:
					if (true)
					{
					}
					num2++;
					num = 5;
					continue;
					IL_00D4:
					num = 8;
					continue;
					IL_018C:
					this.ᜈ = null;
					this.ᜐ = null;
					this.ᜉ = null;
					this.ᜋ = PdfCompressionLevel.Normal;
					this.ᜇ = null;
					num = 10;
				}
			}
		}

		/// <summary>
		/// Saves the document to the specified stream.
		/// </summary>
		/// <param name="stream">The stream object where PDF document will be saved.</param>
		// Token: 0x06002826 RID: 10278
		public abstract void Save(Stream stream);

		/// <summary>
		/// Imports a page.
		/// </summary>
		/// <param name="ldDoc">The loaded document.</param>
		/// <param name="page">The page.</param>
		/// <returns>The page in the target document.</returns>
		// Token: 0x06002827 RID: 10279 RVA: 0x001EB7F8 File Offset: 0x001EA7F8
		public PdfPageBase ImportPage(PdfDocumentBase ldDoc, PdfPageBase page)
		{
			int num = 10;
			int num2 = 2;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				case 1:
					goto IL_0033;
				default:
					goto IL_0033;
				}
				IL_007B:
				num2 = 0;
				continue;
				IL_0033:
				if (false)
				{
				}
				switch (num2)
				{
				case 0:
					goto IL_0083;
				case 1:
					if (page == null)
					{
						goto IL_007B;
					}
					goto IL_0099;
				case 3:
					goto IL_005A;
				}
				if (ldDoc == null)
				{
					num2 = 3;
				}
				else
				{
					num2 = 1;
				}
			}
			IL_005A:
			throw new ArgumentNullException(PdfNamedAction.b("\ue487\uee89좋\ue18d\uf38f", num));
			IL_0083:
			throw new ArgumentNullException(PdfNamedAction.b("\uf887\ueb89\ueb8b\ueb8d", num));
			IL_0099:
			if (true)
			{
			}
			int num3 = ldDoc.Pages.IndexOf(page);
			return this.ImportPage(ldDoc, num3);
		}

		/// <summary>
		/// Imports a page.
		/// </summary>
		/// <param name="ldDoc">The loaded document.</param>
		/// <param name="pageIndex">Index of the page.</param>
		/// <returns>The page in the target document.</returns>
		// Token: 0x06002828 RID: 10280 RVA: 0x001EB8BC File Offset: 0x001EA8BC
		public PdfPageBase ImportPage(PdfDocumentBase ldDoc, int pageIndex)
		{
			int num = 7;
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0062;
				case 1:
					num2 = 0;
					continue;
				case 2:
					goto IL_0058;
				case 3:
					if (pageIndex >= 0)
					{
						num2 = 1;
						continue;
					}
					goto IL_00BC;
				case 4:
					goto IL_0078;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0062:
					if (pageIndex < ldDoc.Pages.Count)
					{
						goto IL_00D0;
					}
					num2 = 4;
					break;
				default:
					if (false)
					{
					}
					if (ldDoc == null)
					{
						num2 = 2;
					}
					else
					{
						num2 = 3;
					}
					break;
				}
			}
			IL_0058:
			throw new ArgumentNullException(PdfNamedAction.b("\ue984\ue386춈\ue48a\uee8c", num));
			IL_0078:
			if (true)
			{
			}
			IL_00BC:
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uf584\ue686\uee88\uee8a쒌\ue18e\uf590\uf692\ued94", num));
			IL_00D0:
			return this.ImportPageRange(ldDoc, pageIndex, pageIndex);
		}

		/// <summary>
		/// Imports a page range from a loaded document.
		/// </summary>
		/// <param name="ldDoc">The loaded document.</param>
		/// <param name="startIndex">The start page index.</param>
		/// <param name="endIndex">The end page index.</param>
		/// <returns>The last created page in the target document.</returns>
		// Token: 0x06002829 RID: 10281 RVA: 0x001EB9A4 File Offset: 0x001EA9A4
		public PdfPageBase ImportPageRange(PdfDocumentBase ldDoc, int startIndex, int endIndex)
		{
			int num = 12;
			switch (0)
			{
			default:
			{
				int num2 = 19;
				Dictionary<spr\u23E2, PdfPageBase> dictionary;
				List<spr\u2077> list;
				List<PdfBookmarkCollection> list4;
				PdfPageBase pdfPageBase4;
				for (;;)
				{
					PdfPageBase pdfPageBase2;
					List<object> list2;
					int num4;
					List<PdfField> list3;
					switch (num2)
					{
					case 0:
						num2 = 23;
						continue;
					case 1:
						goto IL_08B9;
					case 2:
						num2 = 48;
						continue;
					case 3:
						goto IL_06F8;
					case 4:
						this.ᜀ(dictionary, list);
						num2 = 51;
						continue;
					case 5:
					{
						spr\u2586 spr_u = this.CrossTable.ᜍ() as spr\u2586;
						PdfPageCollection pages;
						IEnumerator enumerator = pages.GetEnumerator();
						num2 = 21;
						continue;
					}
					case 6:
					{
						int num3;
						PdfPageBase pdfPageBase;
						if (num3 >= pdfPageBase.Contents.ᜈ())
						{
							num2 = 37;
							continue;
						}
						pdfPageBase2.Contents.ᜃ(pdfPageBase.Contents.ᜂ(0));
						num3++;
						num2 = 12;
						continue;
					}
					case 7:
					{
						PdfPageBase pdfPageBase;
						Dictionary<PdfPageBase, object> dictionary2;
						list2 = dictionary2[pdfPageBase] as List<object>;
						goto IL_03C9;
					}
					case 8:
					{
						PdfPageBase pdfPageBase;
						spr\u1C3E spr_u1C3E = (pdfPageBase.Dictionary.ᜈ(PdfNamedAction.b("\uda89\ued8bﲍ\uf58fﲑ\ue093", num)) as spr\u1736).ᜅ() as spr\u1C3E;
						num2 = 28;
						continue;
					}
					case 9:
					{
						(pdfPageBase2 as PdfNewPage).Dictionary.ᜇ(PdfNamedAction.b("\ud889\ue98bﶍﾏ\ue791\ue693\uf595ﶗ\ue999", num));
						spr\u1C3E spr_u1C3E;
						(pdfPageBase2 as PdfNewPage).Dictionary.ᜀ(PdfNamedAction.b("\ud889\ue98bﶍﾏ\ue791\ue693\uf595ﶗ\ue999", num), new spr\u1736((spr_u1C3E.ᜈ(PdfNamedAction.b("\ud889\ue98bﶍﾏ\ue791\ue693\uf595ﶗ\ue999", num)) as spr\u1736).ᜅ() as spr\u1C3E));
						pdfPageBase2.Contents.ᜆ();
						int num3 = 0;
						num2 = 17;
						continue;
					}
					case 10:
					{
						spr\u1736 spr_u2 = ldDoc.CrossTable.ᜊ().ᜈ(PdfNamedAction.b("\uda89\ued8b\ue98d\uf58f\ue191", num)) as spr\u1736;
						spr\u1C3E spr_u1C3E2 = spr_u2.ᜅ() as spr\u1C3E;
						spr\u2077 spr_u3 = spr_u1C3E2.ᜈ(PdfNamedAction.b("솉\ue58b\uea8d\ue38f", num)) as spr\u2077;
						num2 = 31;
						continue;
					}
					case 11:
						num2 = 38;
						continue;
					case 12:
						goto IL_0924;
					case 13:
					{
						PdfPageBase pdfPageBase;
						if (pdfPageBase.Dictionary.ᜆ(PdfNamedAction.b("\uda89\ued8bﲍ\uf58fﲑ\ue093", num)))
						{
							num2 = 8;
							continue;
						}
						goto IL_05B0;
					}
					case 14:
					{
						if (num4 > endIndex)
						{
							num2 = 4;
							continue;
						}
						if (true)
						{
						}
						PdfPageCollection pages;
						PdfPageBase pdfPageBase = pages[num4];
						this.CheckFields(ldDoc, pdfPageBase, list3);
						pdfPageBase2 = this.ClonePage(ldDoc, pdfPageBase, list);
						dictionary[((sprℓ)pdfPageBase).ᜀ()] = pdfPageBase2;
						num2 = 24;
						continue;
					}
					case 15:
						num2 = 42;
						continue;
					case 16:
					{
						spr\u1C3E spr_u1C3E;
						spr\u25C9 spr_u25C = new spr\u25C9((spr_u1C3E.ᜈ(PdfNamedAction.b("\ud889\ue98bﶍﾏ\ue791\ue693\uf595ﶗ\ue999", num)) as spr\u1736).ᜅ() as spr\u1C3E);
						num2 = 45;
						continue;
					}
					case 17:
						goto IL_0924;
					case 18:
						if (this.CrossTable.ᜍ() is spr\u2586)
						{
							num2 = 5;
							continue;
						}
						goto IL_0242;
					case 20:
						if (ldDoc.CrossTable.ᜊ().ᜆ(PdfNamedAction.b("\uda89\ued8b\ue98d\uf58f\ue191", num)))
						{
							num2 = 10;
							continue;
						}
						goto IL_02D0;
					case 21:
						try
						{
							num2 = 3;
							PdfPageBase pdfPageBase3;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_068E;
								case 1:
								{
									IEnumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num2 = 6;
										continue;
									}
									PdfPageWidget pdfPageWidget = (PdfPageWidget)enumerator.Current;
									num2 = 4;
									continue;
								}
								case 2:
									pdfPageBase3 = null;
									num2 = 5;
									continue;
								case 4:
								{
									spr\u2586 spr_u;
									PdfPageWidget pdfPageWidget;
									if (spr_u.Pages.IndexOf(pdfPageWidget) >= 0)
									{
										num2 = 2;
										continue;
									}
									break;
								}
								case 5:
									goto IL_067D;
								case 6:
									num2 = 0;
									continue;
								}
								IL_0654:
								num2 = 1;
								continue;
								goto IL_0654;
							}
							IL_067D:
							return pdfPageBase3;
							IL_068E:
							goto IL_0242;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator;
								IDisposable disposable = enumerator as IDisposable;
								num2 = 2;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_06D9;
									case 1:
										disposable.Dispose();
										num2 = 0;
										continue;
									case 2:
										if (disposable != null)
										{
											num2 = 1;
											continue;
										}
										goto IL_06DB;
									}
									break;
								}
							}
							IL_06D9:
							IL_06DB:;
						}
						goto IL_06DC;
					case 22:
					{
						Dictionary<PdfPageBase, object> dictionary2;
						this.ᜀ(ldDoc, list4, dictionary, dictionary2);
						this.Bookmarks.CrossTable.ᜂ(this);
						num2 = 33;
						continue;
					}
					case 23:
					{
						PdfPageCollection pages;
						if (startIndex >= pages.Count)
						{
							num2 = 25;
							continue;
						}
						list3 = new List<PdfField>();
						list4 = new List<PdfBookmarkCollection>();
						list = new List<spr\u2077>();
						dictionary = new Dictionary<spr\u23E2, PdfPageBase>(endIndex - startIndex);
						Dictionary<PdfPageBase, object> dictionary2 = ldDoc.ᜠ();
						bool flag = dictionary2 != null;
						num4 = startIndex;
						num2 = 35;
						continue;
					}
					case 24:
					{
						bool flag;
						if (flag)
						{
							num2 = 46;
							continue;
						}
						goto IL_0282;
					}
					case 25:
						goto IL_042C;
					case 26:
						num2 = 32;
						continue;
					case 27:
					{
						PdfPageCollection pages;
						IEnumerator enumerator2 = pages.GetEnumerator();
						num2 = 50;
						continue;
					}
					case 28:
					{
						spr\u1C3E spr_u1C3E;
						if (spr_u1C3E.ᜆ(PdfNamedAction.b("\ud889\ue98bﶍﾏ\ue791\ue693\uf595ﶗ\ue999", num)))
						{
							num2 = 15;
							continue;
						}
						goto IL_05B0;
					}
					case 29:
					{
						PdfPageBase pdfPageBase;
						ldDoc.Form.ᜌ.Add(pdfPageBase.Dictionary, pdfPageBase2);
						num2 = 47;
						continue;
					}
					case 30:
					{
						PdfPageBase pdfPageBase;
						Dictionary<PdfPageBase, object> dictionary2;
						if (!dictionary2.ContainsKey(pdfPageBase))
						{
							num2 = 2;
							continue;
						}
						num2 = 7;
						continue;
					}
					case 31:
					{
						PdfPageCollection pages;
						spr\u2077 spr_u3;
						if (spr_u3.ᜈ() != pages.Count)
						{
							num2 = 27;
							continue;
						}
						goto IL_02D0;
					}
					case 32:
					{
						PdfPageBase pdfPageBase;
						if (!ldDoc.Form.ᜌ.ContainsKey(pdfPageBase.Dictionary))
						{
							num2 = 29;
							continue;
						}
						goto IL_0228;
					}
					case 33:
						goto IL_097E;
					case 34:
					{
						spr\u1C3E spr_u1C3E;
						if ((spr_u1C3E.ᜈ(PdfNamedAction.b("\ud889\ue98bﶍﾏ\ue791\ue693\uf595ﶗ\ue999", num)) as spr\u1736).ᜅ() is spr\u1C3E)
						{
							num2 = 16;
							continue;
						}
						goto IL_05B0;
					}
					case 35:
						goto IL_08FF;
					case 36:
					{
						if (startIndex > endIndex)
						{
							num2 = 3;
							continue;
						}
						pdfPageBase4 = null;
						PdfPageCollection pages = ldDoc.Pages;
						num2 = 18;
						continue;
					}
					case 37:
						(pdfPageBase2 as PdfNewPage).Dictionary.\u1718();
						num2 = 44;
						continue;
					case 38:
						if ((pdfPageBase2 as PdfNewPage).Dictionary.ᜆ(PdfNamedAction.b("\ud889\ue98bﶍﾏ\ue791\ue693\uf595ﶗ\ue999", num)))
						{
							num2 = 9;
							continue;
						}
						goto IL_05B0;
					case 39:
						goto IL_010E;
					case 40:
						goto IL_0282;
					case 41:
						goto IL_08FF;
					case 42:
					{
						spr\u1C3E spr_u1C3E;
						if (spr_u1C3E.ᜈ(PdfNamedAction.b("\ud889\ue98bﶍﾏ\ue791\ue693\uf595ﶗ\ue999", num)) is spr\u1736)
						{
							num2 = 1;
							continue;
						}
						goto IL_05B0;
					}
					case 43:
						if (ldDoc.Form != null)
						{
							num2 = 26;
							continue;
						}
						goto IL_0228;
					case 44:
						goto IL_05B0;
					case 45:
					{
						spr\u25C9 spr_u25C;
						if (spr_u25C != null)
						{
							num2 = 11;
							continue;
						}
						goto IL_05B0;
					}
					case 46:
						num2 = 30;
						continue;
					case 47:
						goto IL_0228;
					case 48:
						list2 = null;
						goto IL_03C9;
					case 49:
					{
						PdfPageCollection pages;
						if (endIndex < pages.Count)
						{
							num2 = 0;
							continue;
						}
						goto IL_03E6;
					}
					case 50:
						try
						{
							num2 = 6;
							for (;;)
							{
								switch (num2)
								{
								case 1:
									num2 = 3;
									continue;
								case 2:
								{
									IEnumerator enumerator2;
									if (!enumerator2.MoveNext())
									{
										num2 = 1;
										continue;
									}
									PdfPageWidget pdfPageWidget2 = (PdfPageWidget)enumerator2.Current;
									num2 = 4;
									continue;
								}
								case 3:
									goto IL_084F;
								case 4:
								{
									PdfPageWidget pdfPageWidget2;
									if (pdfPageWidget2.Contents.ᜈ() == 0)
									{
										num2 = 5;
										continue;
									}
									break;
								}
								case 5:
								{
									PdfPageWidget pdfPageWidget2;
									spr\u1C3E spr_u1C3E3 = ((sprℓ)pdfPageWidget2).ᜀ() as spr\u1C3E;
									spr\u2077 spr_u4 = ((spr_u1C3E3.ᜈ(PdfNamedAction.b("\uda89\ued8bﲍ\uf58fﲑ\ue093", num)) as spr\u1736).ᜅ() as spr\u1C3E).ᜈ(PdfNamedAction.b("솉\ue58b\uea8d\ue38f", num)) as spr\u2077;
									spr_u4.ᜂ(new spr\u1736(spr_u1C3E3));
									num2 = 0;
									continue;
								}
								}
								IL_0820:
								num2 = 2;
								continue;
								goto IL_0820;
							}
							IL_084F:
							goto IL_02D0;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator2;
								IDisposable disposable2 = enumerator2 as IDisposable;
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									IL_0897:
									if (disposable2 == null)
									{
										goto IL_08B8;
									}
									num2 = 2;
									break;
								default:
									if (false)
									{
									}
									num2 = 0;
									break;
								}
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_0897;
									case 1:
										goto IL_08B6;
									case 2:
										disposable2.Dispose();
										num2 = 1;
										continue;
									}
									break;
								}
							}
							IL_08B6:
							IL_08B8:;
						}
						goto IL_08B9;
					case 51:
					{
						bool flag;
						if (flag)
						{
							num2 = 22;
							continue;
						}
						goto IL_09EC;
					}
					}
					if (ldDoc == null)
					{
						num2 = 39;
						continue;
					}
					goto IL_06DC;
					IL_0228:
					pdfPageBase4 = pdfPageBase2;
					num4++;
					num2 = 41;
					continue;
					IL_0242:
					num2 = 20;
					continue;
					IL_0282:
					this.AddFields(ldDoc, pdfPageBase2, list3);
					list3.Clear();
					num2 = 13;
					continue;
					IL_02D0:
					num2 = 49;
					continue;
					IL_03C9:
					List<object> list5 = list2;
					this.ᜀ(list5, list4);
					num2 = 40;
					continue;
					IL_05B0:
					num2 = 43;
					continue;
					IL_06DC:
					num2 = 36;
					continue;
					IL_08B9:
					num2 = 34;
					continue;
					IL_08FF:
					num2 = 14;
					continue;
					IL_0924:
					num2 = 6;
				}
				IL_010E:
				throw new ArgumentNullException(PdfNamedAction.b("\ue689\ue88b쪍ﾏ\uf191", num));
				IL_03E6:
				throw new ArgumentException(PdfNamedAction.b("쎉\ue28b\uea8d\uf58f\uea91뒓秊\ued97\uee99벛\uf19d욟芡횣장욧충즫", num), PdfNamedAction.b("\uef89\ue28b\uea8d\ud98fﲑ\uf093\uf395\ue097뚙벛\ued9d풟쎡횣튥\ue1a7쒩좫쮭좯", num));
				IL_042C:
				goto IL_03E6;
				IL_06F8:
				throw new ArgumentException(PdfNamedAction.b("\ude89\ue48b\ueb8d낏\ue191\ue093\uf795\uea97\uee99벛\uf79d캟욡솣\udea5袧쎩\udfab躭\ud7af삱톳ힵ첷\udfb9캻麽뒿\uaac1ꇃ\ua8c5\ue8c7뻉\ua4cbꯍ\uf0cf럑뫓닕\uf8d7동닛뫝藟髡쫣", num));
				IL_097E:
				IL_09EC:
				list4.Clear();
				list.Clear();
				dictionary = null;
				return pdfPageBase4;
			}
			}
		}

		// Token: 0x0600282A RID: 10282 RVA: 0x001EC464 File Offset: 0x001EB464
		internal Dictionary<PdfPageBase, object> ᜠ()
		{
			switch (0)
			{
			default:
				for (;;)
				{
					PdfBookmarkCollection pdfBookmarkCollection = this.Bookmarks;
					int num = 15;
					for (;;)
					{
						Stack<PdfDocumentBase.ᜁ> stack;
						PdfDocumentBase.ᜁ ᜁ;
						List<object> list;
						List<object> list2;
						switch (num)
						{
						case 0:
							goto IL_00E5;
						case 1:
							goto IL_00EA;
						case 2:
							goto IL_0160;
						case 3:
							goto IL_027A;
						case 4:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00E5;
							default:
								if (false)
								{
								}
								num = 21;
								continue;
							}
							break;
						case 5:
							goto IL_0230;
						case 6:
							num = 13;
							continue;
						case 7:
							goto IL_0160;
						case 8:
							stack.Push(ᜁ);
							ᜁ = new PdfDocumentBase.ᜁ(pdfBookmarkCollection.List);
							num = 11;
							continue;
						case 9:
						{
							PdfDestination destination;
							if (destination != null)
							{
								num = 19;
								continue;
							}
							goto IL_00EA;
						}
						case 10:
						{
							PdfPageBase page;
							list = this.ᜑ[page] as List<object>;
							goto IL_02AD;
						}
						case 11:
							goto IL_01DA;
						case 12:
							num = 16;
							continue;
						case 13:
							list = null;
							goto IL_02AD;
						case 14:
							goto IL_01DA;
						case 15:
							if (this.ᜑ == null)
							{
								num = 12;
								continue;
							}
							goto IL_03BD;
						case 16:
							if (pdfBookmarkCollection != null)
							{
								num = 20;
								continue;
							}
							goto IL_03BD;
						case 17:
						{
							if (ᜁ.ᜁ >= ᜁ.ᜀ.Count)
							{
								num = 26;
								continue;
							}
							pdfBookmarkCollection = ᜁ.ᜀ[ᜁ.ᜁ];
							PdfDestination destination = (pdfBookmarkCollection as PdfBookmark).Destination;
							num = 9;
							continue;
						}
						case 18:
						{
							list2 = new List<object>();
							PdfPageBase page;
							this.ᜑ[page] = list2;
							num = 5;
							continue;
						}
						case 19:
						{
							PdfDestination destination;
							PdfPageBase page = destination.Page;
							num = 23;
							continue;
						}
						case 20:
							this.ᜑ = new Dictionary<PdfPageBase, object>();
							stack = new Stack<PdfDocumentBase.ᜁ>();
							ᜁ = new PdfDocumentBase.ᜁ(pdfBookmarkCollection.List);
							num = 14;
							continue;
						case 21:
							if (stack.Count <= 0)
							{
								num = 3;
								continue;
							}
							ᜁ = stack.Pop();
							num = 2;
							continue;
						case 22:
							if (pdfBookmarkCollection.Count > 0)
							{
								num = 8;
								continue;
							}
							goto IL_01DA;
						case 23:
						{
							if (true)
							{
							}
							PdfPageBase page;
							if (!this.ᜑ.ContainsKey(page))
							{
								num = 6;
								continue;
							}
							num = 10;
							continue;
						}
						case 24:
							if (stack.Count > 0)
							{
								num = 0;
								continue;
							}
							goto IL_027A;
						case 25:
							if (ᜁ.ᜁ == ᜁ.ᜀ.Count)
							{
								num = 4;
								continue;
							}
							goto IL_027A;
						case 26:
							num = 24;
							continue;
						case 27:
							if (ᜁ.ᜁ >= ᜁ.ᜀ.Count)
							{
								num = 29;
								continue;
							}
							goto IL_01DA;
						case 28:
							if (list2 == null)
							{
								num = 18;
								continue;
							}
							goto IL_0230;
						case 29:
							goto IL_02A8;
						}
						break;
						IL_00E5:
						ᜁ = stack.Pop();
						num = 7;
						continue;
						IL_00EA:
						ᜁ.ᜁ++;
						num = 22;
						continue;
						IL_0160:
						num = 25;
						continue;
						IL_01DA:
						num = 17;
						continue;
						IL_0230:
						list2.Add(pdfBookmarkCollection);
						num = 1;
						continue;
						IL_027A:
						num = 27;
						continue;
						IL_02AD:
						list2 = list;
						num = 28;
					}
				}
				IL_02A8:
				IL_03BD:
				return this.ᜑ;
			}
		}

		// Token: 0x0600282B RID: 10283 RVA: 0x001EC834 File Offset: 0x001EB834
		internal void ᜁ(PdfDocumentBase A_0)
		{
			int num = 7;
			int num2 = 8;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					((PdfNewDocument)this).Form.IsXFA = true;
					num2 = 2;
					continue;
				case 1:
					if (A_0 is spr\u2586)
					{
						num2 = 12;
						continue;
					}
					goto IL_010B;
				case 2:
					goto IL_010B;
				case 3:
					(A_0.Form as PdfFormWidget).IsXFAForm;
					num2 = 4;
					continue;
				case 4:
					goto IL_0180;
				case 5:
					goto IL_006C;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_006C;
					default:
						if (false)
						{
						}
						num2 = 7;
						continue;
					}
					break;
				case 7:
					if (!(A_0 as spr\u2586).ᜎ())
					{
						num2 = 15;
						continue;
					}
					goto IL_01D0;
				case 8:
					if (true)
					{
					}
					break;
				case 9:
					if (A_0 is spr\u2586)
					{
						num2 = 6;
						continue;
					}
					goto IL_01D0;
				case 10:
					if (A_0.Form != null)
					{
						num2 = 3;
						continue;
					}
					goto IL_01D0;
				case 11:
					if (this is PdfNewDocument)
					{
						num2 = 0;
						continue;
					}
					goto IL_010B;
				case 12:
					num2 = 13;
					continue;
				case 13:
					if ((A_0 as spr\u2586).ᜎ())
					{
						num2 = 14;
						continue;
					}
					goto IL_010B;
				case 14:
					num2 = 11;
					continue;
				case 15:
					num2 = 10;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 5;
					continue;
				}
				num2 = 1;
				continue;
				IL_010B:
				this.ᜀ(A_0 as spr\u2586);
				num2 = 9;
			}
			IL_006C:
			throw new ArgumentNullException(PdfNamedAction.b("\ue984\ue386춈\ue48a\uee8c", num));
			IL_0180:
			IL_01D0:
			int num3 = 0;
			int num4 = A_0.Pages.Count - 1;
			this.ImportPageRange(A_0, num3, num4);
			this.ᜀ(A_0);
		}

		// Token: 0x0600282C RID: 10284 RVA: 0x001ECA34 File Offset: 0x001EBA34
		private bool ᜀ(spr\u2586 A_0)
		{
			int num = 15;
			switch (0)
			{
			default:
			{
				int num2 = 8;
				bool flag;
				for (;;)
				{
					spr\u23E2 spr_u23E;
					spr\u1C3E spr_u1C3E;
					bool flag2;
					switch (num2)
					{
					case 0:
					{
						if (spr_u23E == null)
						{
							num2 = 5;
							continue;
						}
						spr\u2077 spr_u = spr_u23E as spr\u2077;
						sprᡧ sprᡧ = spr_u.ᜂ(0) as sprᡧ;
						spr\u23B8 spr_u23B = new spr\u23B8();
						spr_u23B.ᜁ(spr_u1C3E);
						num2 = 13;
						continue;
					}
					case 1:
						if (spr_u1C3E != null)
						{
							if (true)
							{
							}
							num2 = 11;
							continue;
						}
						return flag;
					case 2:
						if (spr_u1C3E.ᜆ(PdfNamedAction.b("좌\ue18e\uf290\ue192\uec94\ue796\ued98횚\uf89c\ueb9e삠잢쒤펦좨", num)))
						{
							num2 = 7;
							continue;
						}
						goto IL_02DA;
					case 3:
						if (this.ᜊ == null)
						{
							num2 = 18;
							continue;
						}
						goto IL_02A2;
					case 4:
						num2 = 3;
						continue;
					case 5:
						goto IL_02D5;
					case 6:
						num2 = 2;
						continue;
					case 7:
						flag2 = (spr_u1C3E.ᜈ(PdfNamedAction.b("좌\ue18e\uf290\ue192\uec94\ue796\ued98횚\uf89c\ueb9e삠잢쒤펦좨", num)) as spr\u1DD5).ᜃ();
						num2 = 14;
						continue;
					case 9:
						if (!this.Security.Encryptor.\u171C())
						{
							num2 = 12;
							continue;
						}
						return flag;
					case 10:
						goto IL_01B0;
					case 11:
						num2 = 15;
						continue;
					case 12:
					{
						spr\u23B8 spr_u23B;
						PdfSecurity pdfSecurity;
						pdfSecurity.Encryptor = spr_u23B;
						this.ᜀ(pdfSecurity);
						flag = true;
						this.Security.Encryptor = spr_u23B;
						num2 = 20;
						continue;
					}
					case 13:
					{
						sprᡧ sprᡧ;
						spr\u23B8 spr_u23B;
						if (!spr_u23B.ᜀ(this.ᜊ, sprᡧ))
						{
							num2 = 10;
							continue;
						}
						spr_u1C3E.ᜃ(false);
						PdfSecurity pdfSecurity = new PdfSecurity();
						num2 = 9;
						continue;
					}
					case 14:
						goto IL_02DA;
					case 15:
						if (flag2)
						{
							num2 = 4;
							continue;
						}
						return flag;
					case 16:
						return false;
					case 17:
						if (spr_u1C3E != null)
						{
							num2 = 6;
							continue;
						}
						goto IL_02DA;
					case 18:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return flag;
						default:
							if (false)
							{
							}
							this.ᜊ = string.Empty;
							num2 = 19;
							continue;
						}
						break;
					case 19:
						goto IL_02A2;
					case 20:
						goto IL_01E1;
					}
					if (A_0 == null)
					{
						num2 = 16;
						continue;
					}
					flag = false;
					spr\u1C3E spr_u1C3E2 = A_0.CrossTable.ᜋ();
					spr_u1C3E = A_0.CrossTable.ᜇ();
					this.ᜊ = A_0.ᜌ();
					flag2 = true;
					num2 = 17;
					continue;
					IL_02A2:
					spr_u23E = spr_u1C3E2.ᜈ(PdfNamedAction.b("쒌쮎", num));
					num2 = 0;
					continue;
					IL_02DA:
					num2 = 1;
				}
				return false;
				IL_01B0:
				this.Close(true);
				throw new PdfDocumentException(PdfNamedAction.b("슌ﾎ\uf490ﶒ떔\uf196\uf098\uf79a\uf89c뾞쒠톢\ud7a4좦\udba8螪趬\ue0ae솰횲\udbb4鞶\ud8b8햺鶼\udabe꿀ꃂ럄뻆마뿊\ua8ccꯎ\uf1d0럒뫔듖곘뛚룜뇞闠쏢鋤軦鷨菪췬軮퇰髲鯴臶飸韺铼鯾℀猂搄理稈簊戌紎甐㴒", num));
				IL_01E1:
				return flag;
				IL_02D5:
				throw new PdfDocumentException(PdfNamedAction.b("\ud88c\ue18e\uf090\uf192璉\uf296릘\uef9a\uf29c뾞얠욢욤햦킨\udbaa\ud9ac辮햰\udcb2횴슶풸\udeba펼쮾\ue1c0듂계돆ꇈ\ua4ca료믎\uf1d0럒뫔듖곘뛚룜뇞闠쏢賤菦쟨", num));
			}
			}
		}

		// Token: 0x0600282D RID: 10285
		internal abstract PdfForm GetForm();

		// Token: 0x0600282E RID: 10286 RVA: 0x001ECD6C File Offset: 0x001EBD6C
		internal void ᜀ(sprᦄ A_0)
		{
			int num = 0;
			if (A_0 == null)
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
					break;
				}
				if (true)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("\u137d\uef7f\ue181", num));
			}
			this.ᜃ = A_0;
		}

		// Token: 0x0600282F RID: 10287 RVA: 0x001ECDD0 File Offset: 0x001EBDD0
		internal void ᜀ(PdfSecurity A_0)
		{
			int num = 3;
			if (true)
			{
			}
			if (A_0 == null)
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
					break;
				}
				throw new ArgumentNullException(PdfNamedAction.b("\uf280\ue682\ue684\uf286ﮈ\ue28a歷\uf68e", num));
			}
			this.ᜄ = A_0;
		}

		// Token: 0x06002830 RID: 10288 RVA: 0x001ECE34 File Offset: 0x001EBE34
		internal void ᜀ(spr\u202B A_0)
		{
			int num = 17;
			if (A_0 == null)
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
					break;
				}
				throw new ArgumentNullException(PdfNamedAction.b("\uec8e얐\uf292\uf794ﮖﲘ", num));
			}
			this.ᜈ = A_0;
		}

		// Token: 0x06002831 RID: 10289 RVA: 0x001ECE98 File Offset: 0x001EBE98
		internal void ᜀ(spr\u21D8 A_0)
		{
			int num = 1;
			if (A_0 == null)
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
					break;
				}
				if (true)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("᱾\ue080\uf782\ue484\ueb86\ue688\uec8a", num));
			}
			this.ᜆ = A_0;
		}

		// Token: 0x06002832 RID: 10290 RVA: 0x001ECEFC File Offset: 0x001EBEFC
		internal void ᜀ(sprᨰ A_0)
		{
			int num = 16;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					this.\u1714(this, A_0);
					goto IL_0059;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0059;
					default:
						goto IL_0077;
					}
					break;
				case 2:
					goto IL_0040;
				case 3:
					if (true)
					{
					}
					break;
				case 4:
					if (this.\u1714 != null)
					{
						num2 = 0;
						continue;
					}
					return;
				}
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 4;
				continue;
				IL_0059:
				num2 = 1;
			}
			IL_0040:
			throw new ArgumentNullException(PdfNamedAction.b("\uef8d\ue28f\uf591\ue793", num));
			IL_0077:
			if (false)
			{
			}
		}

		// Token: 0x06002833 RID: 10291
		internal abstract void AddFields(PdfDocumentBase ldDoc, PdfPageBase newPage, List<PdfField> fields);

		// Token: 0x06002834 RID: 10292
		internal abstract PdfPageBase ClonePage(PdfDocumentBase ldDoc, PdfPageBase page, List<spr\u2077> destinations);

		// Token: 0x06002835 RID: 10293 RVA: 0x001ECFB8 File Offset: 0x001EBFB8
		internal spr\u2077 ᜀ(spr\u2017 A_0)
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
			spr\u1C3E spr_u1C3E = this.Catalog.ᜅ();
			spr\u23E2 spr_u23E = spr_u1C3E.ᜀ(A_0);
			return PdfDocumentBase.ᜀ(spr_u23E);
		}

		// Token: 0x06002836 RID: 10294 RVA: 0x001ED010 File Offset: 0x001EC010
		internal spr\u2077 ᜀ(sprᡧ A_0)
		{
			switch (0)
			{
			default:
			{
				spr\u2077 spr_u;
				for (;;)
				{
					sprᝏ sprᝏ = this.Catalog.ᜁ();
					spr_u = null;
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
						{
							spr\u1C3E spr_u1C3E = sprᝏ.ᜂ();
							spr\u23E2 spr_u23E = sprᝏ.ᜃ(spr_u1C3E, A_0);
							spr_u = PdfDocumentBase.ᜀ(spr_u23E);
							num = 2;
							continue;
						}
						case 1:
							if (true)
							{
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
								if (A_0 != null)
								{
									num = 0;
									continue;
								}
								return spr_u;
							}
							break;
						case 2:
							return spr_u;
						}
						break;
					}
				}
				return spr_u;
			}
			}
		}

		// Token: 0x06002837 RID: 10295 RVA: 0x001ED0BC File Offset: 0x001EC0BC
		private static spr\u2077 ᜀ(spr\u23E2 A_0)
		{
			int num = 6;
			if (true)
			{
			}
			spr\u2077 spr_u;
			for (;;)
			{
				spr\u1C3E spr_u1C3E = A_0 as spr\u1C3E;
				spr_u = A_0 as spr\u2077;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_007E;
					case 1:
						goto IL_0048;
					case 2:
						if (spr_u1C3E != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_007E;
					}
					break;
					IL_0048:
					A_0 = spr\u202B.ᜂ(spr_u1C3E.ᜈ(PdfNamedAction.b("삃", num)));
					spr_u = A_0 as spr\u2077;
					num2 = 0;
					continue;
					IL_007E:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0048;
					default:
						goto IL_0094;
					}
				}
			}
			IL_0094:
			if (false)
			{
			}
			return spr_u;
		}

		// Token: 0x06002838 RID: 10296 RVA: 0x001ED164 File Offset: 0x001EC164
		protected virtual void CheckFields(PdfDocumentBase ldDoc, PdfPageBase page, List<PdfField> fields)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					PdfForm form = ldDoc.Form;
					int num = 1;
					for (;;)
					{
						int num2;
						switch (num)
						{
						case 0:
							goto IL_0082;
						case 1:
							if (form == null)
							{
								return;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0082;
							default:
								if (false)
								{
								}
								num = 3;
								continue;
							}
							break;
						case 2:
						{
							PdfField pdfField;
							fields.Add(pdfField);
							num = 0;
							continue;
						}
						case 3:
						{
							num2 = 0;
							int count = form.Fields.Count;
							num = 6;
							continue;
						}
						case 4:
							goto IL_00C2;
						case 5:
							goto IL_00DE;
						case 6:
							goto IL_00C2;
						case 7:
						{
							PdfField pdfField;
							if (pdfField.Page == page)
							{
								num = 2;
								continue;
							}
							goto IL_0082;
						}
						case 8:
						{
							int count;
							if (num2 >= count)
							{
								num = 5;
								continue;
							}
							PdfField pdfField = form.Fields[num2];
							num = 7;
							continue;
						}
						}
						break;
						IL_0082:
						num2++;
						num = 4;
						continue;
						IL_00C2:
						num = 8;
					}
				}
				IL_00DE:
				if (true)
				{
				}
				return;
			}
		}

		// Token: 0x06002839 RID: 10297 RVA: 0x001ED290 File Offset: 0x001EC290
		private void ᜀ(PdfDocumentBase A_0)
		{
			for (;;)
			{
				sprᝏ sprᝏ = A_0.Catalog.ᜁ();
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (sprᝏ != null)
						{
							num = 1;
							continue;
						}
						goto IL_0065;
					case 1:
						goto IL_0035;
					case 2:
						goto IL_0065;
					}
					break;
					IL_0035:
					this.Catalog.ᜇ();
					this.Catalog.ᜁ().ᜀ(sprᝏ);
					num = 2;
					continue;
					IL_0065:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0035;
					default:
						goto IL_0083;
					}
				}
			}
			IL_0083:
			if (false)
			{
			}
		}

		// Token: 0x0600283A RID: 10298 RVA: 0x001ED328 File Offset: 0x001EC328
		private void ᜀ(PdfDocumentBase A_0, List<PdfBookmarkCollection> A_1, Dictionary<spr\u23E2, PdfPageBase> A_2, Dictionary<PdfPageBase, object> A_3)
		{
			int num = 8;
			switch (0)
			{
			default:
				for (;;)
				{
					PdfBookmarkCollection pdfBookmarkCollection = this.Bookmarks;
					PdfBookmarkCollection pdfBookmarkCollection2 = A_0.Bookmarks;
					List<string> list = null;
					int count = this.Pages.Count;
					int num2 = 57;
					for (;;)
					{
						PdfBookmark pdfBookmark;
						PdfDocumentBase.ᜂ ᜂ;
						int num3;
						PdfBookmark pdfBookmark3;
						PdfDestination destination;
						PdfPageBase pdfPageBase;
						PdfPageBase pdfPageBase2;
						PdfBookmark pdfBookmark4;
						Stack<PdfDocumentBase.ᜂ> stack;
						switch (num2)
						{
						case 0:
							if (pdfBookmark.Dictionary.ᜆ(PdfNamedAction.b("입", num)))
							{
								num2 = 2;
								continue;
							}
							goto IL_01B2;
						case 1:
							num2 = 7;
							continue;
						case 2:
						{
							PdfBookmark pdfBookmark2;
							pdfBookmark2.Dictionary.ᜁ(PdfNamedAction.b("입", num), pdfBookmark.Dictionary.ᜈ(PdfNamedAction.b("입", num)));
							num2 = 45;
							continue;
						}
						case 3:
							if (ᜂ.ᜀ == ᜂ.ᜂ.Count)
							{
								num2 = 15;
								continue;
							}
							goto IL_07BB;
						case 4:
							pdfBookmark3 = pdfBookmarkCollection2[num3++];
							num2 = 20;
							continue;
						case 5:
							if (A_0.Pages.Count != count)
							{
								num2 = 76;
								continue;
							}
							goto IL_055A;
						case 6:
						{
							pdfPageBase = destination.Page;
							pdfPageBase2 = A_2[((sprℓ)pdfPageBase).ᜀ()];
							PdfBookmark pdfBookmark2 = pdfBookmarkCollection.Add(pdfBookmark.Title);
							num2 = 0;
							continue;
						}
						case 7:
							if (A_0.Pages.IndexOf(destination.Page) < A_2.Count)
							{
								num2 = 46;
								continue;
							}
							goto IL_0994;
						case 8:
							if (pdfBookmarkCollection == null)
							{
								num2 = 30;
								continue;
							}
							goto IL_0816;
						case 9:
						{
							pdfPageBase2 = A_2[((sprℓ)pdfPageBase).ᜀ()];
							PdfDestination pdfDestination = new PdfDestination(pdfPageBase2, destination.Location);
							pdfBookmark4.Destination = pdfDestination;
							num2 = 59;
							continue;
						}
						case 10:
							goto IL_0816;
						case 11:
							goto IL_07BB;
						case 12:
							goto IL_0664;
						case 13:
							if (pdfBookmarkCollection2 is PdfBookmark)
							{
								num2 = 41;
								continue;
							}
							num2 = 27;
							continue;
						case 14:
							if (pdfBookmark3 == null)
							{
								num2 = 38;
								continue;
							}
							num2 = 63;
							continue;
						case 15:
							num2 = 67;
							continue;
						case 16:
							pdfBookmark3 = pdfBookmarkCollection2[num3++];
							num2 = 74;
							continue;
						case 17:
							if (pdfBookmark.Dictionary.ᜆ(PdfNamedAction.b("입", num)))
							{
								num2 = 55;
								continue;
							}
							goto IL_0664;
						case 18:
							goto IL_0994;
						case 19:
							num2 = 56;
							continue;
						case 20:
							goto IL_0973;
						case 21:
							return;
						case 22:
							ᜂ = stack.Pop();
							num2 = 28;
							continue;
						case 23:
							num2 = 39;
							continue;
						case 24:
							if (ᜂ.ᜀ >= ᜂ.ᜂ.Count)
							{
								num2 = 26;
								continue;
							}
							goto IL_055A;
						case 25:
							if (pdfBookmarkCollection2.Count > 0)
							{
								num2 = 35;
								continue;
							}
							goto IL_019E;
						case 26:
							num2 = 68;
							continue;
						case 27:
							if (pdfBookmarkCollection2 != null)
							{
								num2 = 23;
								continue;
							}
							goto IL_0973;
						case 28:
							goto IL_0422;
						case 29:
							if (pdfBookmarkCollection2.Count > 0)
							{
								num2 = 60;
								continue;
							}
							pdfBookmarkCollection = ᜂ.ᜁ;
							num2 = 66;
							continue;
						case 30:
							if (true)
							{
							}
							pdfBookmarkCollection = (this as spr\u2586).ᜍ();
							num2 = 10;
							continue;
						case 31:
							if (ᜂ.ᜀ >= ᜂ.ᜂ.Count)
							{
								num2 = 71;
								continue;
							}
							goto IL_07D4;
						case 32:
							pdfBookmark4 = pdfBookmarkCollection.Add(pdfBookmark.Title);
							num2 = 17;
							continue;
						case 33:
							goto IL_0973;
						case 34:
							num2 = 8;
							continue;
						case 35:
							num2 = 65;
							continue;
						case 36:
							if (A_0.Pages.Count == A_2.Count)
							{
								num2 = 32;
								continue;
							}
							num2 = 49;
							continue;
						case 37:
							pdfPageBase = destination.Page;
							num2 = 61;
							continue;
						case 38:
							ᜂ.ᜀ++;
							num2 = 29;
							continue;
						case 39:
							if (pdfBookmarkCollection2.Count > 0)
							{
								num2 = 4;
								continue;
							}
							goto IL_0973;
						case 40:
							num2 = 25;
							continue;
						case 41:
							pdfBookmark3 = pdfBookmarkCollection2 as PdfBookmark;
							num2 = 33;
							continue;
						case 42:
							if (pdfPageBase2 != null)
							{
								num2 = 47;
								continue;
							}
							goto IL_0994;
						case 43:
							if (pdfBookmarkCollection2 == null)
							{
								goto IL_019E;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_07D4;
							default:
								if (false)
								{
								}
								num2 = 40;
								continue;
							}
							break;
						case 44:
						{
							PdfBookmark pdfBookmark5 = pdfBookmark3;
							PdfBookmark pdfBookmark6 = pdfBookmarkCollection.Add(pdfBookmark5.Title);
							pdfBookmark6.DisplayStyle = pdfBookmark5.DisplayStyle;
							pdfBookmark6.Color = pdfBookmark5.Color;
							PdfDestination destination2 = pdfBookmark5.Destination;
							PdfPageBase page = destination2.Page;
							PdfPageBase pdfPageBase3 = A_2[((sprℓ)page).ᜀ()];
							PdfDestination pdfDestination2 = new PdfDestination(pdfPageBase3, destination2.Location);
							pdfBookmark6.Destination = pdfDestination2;
							pdfBookmarkCollection = pdfBookmark6;
							list.Add(pdfBookmark6.Title);
							num2 = 18;
							continue;
						}
						case 45:
							goto IL_01B2;
						case 46:
							num2 = 53;
							continue;
						case 47:
						{
							PdfBookmark pdfBookmark2;
							pdfBookmark2.DisplayStyle = pdfBookmark.DisplayStyle;
							pdfBookmark2.Color = pdfBookmark.Color;
							PdfDestination pdfDestination = new PdfDestination(pdfPageBase2, destination.Location);
							pdfBookmark2.Destination = pdfDestination;
							pdfBookmarkCollection = pdfBookmark2;
							num2 = 50;
							continue;
						}
						case 48:
							if (destination != null)
							{
								num2 = 37;
								continue;
							}
							goto IL_04B5;
						case 49:
							if (destination != null)
							{
								num2 = 19;
								continue;
							}
							goto IL_0994;
						case 50:
							goto IL_0994;
						case 51:
							goto IL_0422;
						case 52:
							goto IL_0859;
						case 53:
							if (A_2.ContainsKey(((sprℓ)destination.Page).ᜀ()))
							{
								num2 = 6;
								continue;
							}
							goto IL_0994;
						case 54:
							if (!list.Contains(pdfBookmark3.Title))
							{
								num2 = 44;
								continue;
							}
							goto IL_03D9;
						case 55:
							pdfBookmark4.Dictionary.ᜁ(PdfNamedAction.b("입", num), pdfBookmark.Dictionary.ᜈ(PdfNamedAction.b("입", num)));
							num2 = 12;
							continue;
						case 56:
							if (destination.Page != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_0994;
						case 57:
							if (pdfBookmarkCollection2 != null)
							{
								num2 = 34;
								continue;
							}
							return;
						case 58:
							list.Clear();
							num2 = 21;
							continue;
						case 59:
							goto IL_04B5;
						case 60:
							stack.Push(ᜂ);
							ᜂ = new PdfDocumentBase.ᜂ(pdfBookmarkCollection, pdfBookmarkCollection2.List);
							num2 = 69;
							continue;
						case 61:
							if (A_2.ContainsKey(((sprℓ)pdfPageBase).ᜀ()))
							{
								num2 = 9;
								continue;
							}
							pdfBookmark4.Dictionary.ᜇ(PdfNamedAction.b("입", num));
							num2 = 73;
							continue;
						case 62:
							if (stack.Count > 0)
							{
								num2 = 22;
								continue;
							}
							goto IL_0859;
						case 63:
							if (A_1.Contains(pdfBookmarkCollection2))
							{
								num2 = 77;
								continue;
							}
							goto IL_03D9;
						case 64:
							num2 = 54;
							continue;
						case 65:
							if (pdfBookmark3.Parent != (pdfBookmarkCollection2 as PdfBookmarkWidget).Parent)
							{
								num2 = 16;
								continue;
							}
							goto IL_019E;
						case 66:
							goto IL_055A;
						case 67:
							if (stack.Count <= 0)
							{
								num2 = 11;
								continue;
							}
							ᜂ = stack.Pop();
							num2 = 51;
							continue;
						case 68:
							if (list != null)
							{
								num2 = 58;
								continue;
							}
							return;
						case 69:
							goto IL_055A;
						case 70:
							goto IL_0994;
						case 71:
							num2 = 62;
							continue;
						case 72:
							goto IL_055A;
						case 73:
							goto IL_04B5;
						case 74:
							goto IL_0973;
						case 75:
							if (list != null)
							{
								num2 = 64;
								continue;
							}
							goto IL_03D9;
						case 76:
							ᜂ = new PdfDocumentBase.ᜂ(pdfBookmarkCollection, A_1);
							list = new List<string>();
							num2 = 72;
							continue;
						case 77:
							num2 = 75;
							continue;
						case 78:
							goto IL_0973;
						}
						break;
						IL_019E:
						pdfBookmark3 = null;
						num2 = 78;
						continue;
						IL_01B2:
						num2 = 42;
						continue;
						IL_03D9:
						pdfBookmark = pdfBookmark3;
						destination = pdfBookmark.Destination;
						pdfPageBase2 = null;
						pdfPageBase = null;
						num2 = 36;
						continue;
						IL_0422:
						num2 = 3;
						continue;
						IL_04B5:
						pdfBookmarkCollection = pdfBookmark4;
						num2 = 70;
						continue;
						IL_055A:
						num2 = 31;
						continue;
						IL_0664:
						pdfBookmark4.DisplayStyle = pdfBookmark.DisplayStyle;
						pdfBookmark4.Color = pdfBookmark.Color;
						num2 = 48;
						continue;
						IL_07BB:
						pdfBookmarkCollection = ᜂ.ᜁ;
						num2 = 52;
						continue;
						IL_07D4:
						pdfBookmarkCollection2 = ᜂ.ᜂ[ᜂ.ᜀ];
						num3 = 0;
						pdfBookmark3 = null;
						num2 = 13;
						continue;
						IL_0816:
						stack = new Stack<PdfDocumentBase.ᜂ>();
						ᜂ = new PdfDocumentBase.ᜂ(pdfBookmarkCollection, pdfBookmarkCollection2.List);
						num2 = 5;
						continue;
						IL_0859:
						num2 = 24;
						continue;
						IL_0973:
						num2 = 14;
						continue;
						IL_0994:
						num2 = 43;
					}
				}
				return;
			}
		}

		// Token: 0x0600283B RID: 10299 RVA: 0x001EDDC8 File Offset: 0x001ECDC8
		private void ᜀ(List<object> A_0, List<PdfBookmarkCollection> A_1)
		{
			int num = 13;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					goto IL_0116;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0128;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 2:
					goto IL_0128;
				}
				if (A_0 != null)
				{
					num2 = 0;
					continue;
				}
				break;
				IL_0116:
				List<object>.Enumerator enumerator = A_0.GetEnumerator();
				num2 = 2;
				continue;
				IL_0128:
				try
				{
					num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 2:
							num2 = 3;
							continue;
						case 3:
							goto IL_0106;
						case 4:
							goto IL_00CF;
						case 5:
						{
							if (!enumerator.MoveNext())
							{
								num2 = 2;
								continue;
							}
							object obj = enumerator.Current;
							num2 = 6;
							continue;
						}
						case 6:
						{
							object obj;
							if (!(obj is PdfBookmarkCollection))
							{
								num2 = 4;
								continue;
							}
							A_1.Add(obj as PdfBookmarkCollection);
							num2 = 1;
							continue;
						}
						}
						IL_0094:
						num2 = 5;
						continue;
						goto IL_0094;
					}
					IL_00CF:
					throw new Exception(PdfNamedAction.b("\udf8a\uf48cﾎ\uf490뎒ﮔ\uf896\ued98뮚\uee9c\uef9e쒠삢첤솦삨캪즬辮솰솲\udab4잶\udcb8즺톼욾", num));
					IL_0106:
					break;
				}
				finally
				{
					((IDisposable)enumerator).Dispose();
				}
				goto IL_0116;
			}
		}

		// Token: 0x0600283C RID: 10300 RVA: 0x001EDF14 File Offset: 0x001ECF14
		private void ᜀ(PdfBookmarkCollection A_0, List<PdfBookmarkCollection> A_1)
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
			A_1.Add(A_0);
		}

		// Token: 0x0600283D RID: 10301 RVA: 0x001EDF58 File Offset: 0x001ECF58
		private void ᜀ(Dictionary<spr\u23E2, PdfPageBase> A_0, List<spr\u2077> A_1)
		{
			if (true)
			{
			}
			switch (0)
			{
			default:
				for (;;)
				{
					spr\u23C6 spr_u23C = new spr\u23C6();
					int num = 0;
					int count = A_1.Count;
					int num2 = 7;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							if (num >= count)
							{
								num2 = 5;
								continue;
							}
							spr\u2077 spr_u = A_1[num];
							num2 = 8;
							continue;
						}
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_009E;
							default:
								if (false)
								{
								}
								goto IL_013D;
							}
							break;
						case 2:
						{
							spr\u1736 spr_u2;
							if (spr\u1736.ᜀ(spr_u2, null))
							{
								num2 = 6;
								continue;
							}
							goto IL_013D;
						}
						case 3:
							goto IL_013D;
						case 4:
							goto IL_00FA;
						case 5:
							return;
						case 6:
						{
							spr\u1736 spr_u2;
							PdfPageBase pdfPageBase = A_0[spr_u2.ᜅ()];
							spr\u2077 spr_u;
							spr_u.ᜁ(0);
							num2 = 9;
							continue;
						}
						case 7:
							goto IL_00FA;
						case 8:
						{
							spr\u2077 spr_u;
							if (spr_u != null)
							{
								num2 = 10;
								continue;
							}
							goto IL_013D;
						}
						case 9:
						{
							PdfPageBase pdfPageBase;
							if (pdfPageBase != null)
							{
								num2 = 11;
								continue;
							}
							spr\u2077 spr_u;
							spr_u.ᜀ(0, spr_u23C);
							num2 = 3;
							continue;
						}
						case 10:
						{
							spr\u2077 spr_u;
							spr\u1736 spr_u2 = spr_u.ᜂ(0) as spr\u1736;
							num2 = 2;
							continue;
						}
						case 11:
						{
							PdfPageBase pdfPageBase;
							spr\u1736 spr_u2 = new spr\u1736(pdfPageBase);
							spr\u2077 spr_u;
							spr_u.ᜀ(0, spr_u2);
							goto IL_009E;
						}
						}
						break;
						IL_009E:
						num2 = 1;
						continue;
						IL_00FA:
						num2 = 0;
						continue;
						IL_013D:
						num++;
						num2 = 4;
					}
				}
				return;
			}
		}

		// Token: 0x0600283E RID: 10302 RVA: 0x001EE0F0 File Offset: 0x001ED0F0
		public virtual void Dispose()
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
			this.Close();
		}

		// Token: 0x04002033 RID: 8243
		internal const float ᜀ = 40f;

		// Token: 0x04002034 RID: 8244
		private bool ᜁ = true;

		// Token: 0x04002035 RID: 8245
		internal bool ᜂ;

		// Token: 0x04002036 RID: 8246
		protected PdfSectionCollection m_sections;

		// Token: 0x04002037 RID: 8247
		private sprᦄ ᜃ;

		// Token: 0x04002038 RID: 8248
		private PdfSecurity ᜄ;

		// Token: 0x04002039 RID: 8249
		private spr\u1A7C ᜅ;

		// Token: 0x0400203A RID: 8250
		private spr\u21D8 ᜆ;

		// Token: 0x0400203B RID: 8251
		protected PdfPageCollection MPages;

		// Token: 0x0400203C RID: 8252
		private PdfDocumentActions ᜇ;

		// Token: 0x0400203D RID: 8253
		internal spr\u202B ᜈ;

		// Token: 0x0400203E RID: 8254
		private PdfDocumentInformation ᜉ;

		// Token: 0x0400203F RID: 8255
		private string ᜊ;

		// Token: 0x04002040 RID: 8256
		private PdfCompressionLevel ᜋ = PdfCompressionLevel.Normal;

		// Token: 0x04002041 RID: 8257
		private PdfFileInfo ᜌ;

		// Token: 0x04002042 RID: 8258
		private List<IDisposable> ᜍ;

		// Token: 0x04002043 RID: 8259
		private List<PdfUsedFont> ᜎ;

		// Token: 0x04002044 RID: 8260
		internal PdfPageSettings ᜏ;

		// Token: 0x04002045 RID: 8261
		private PdfDocumentTemplate ᜐ;

		// Token: 0x04002046 RID: 8262
		private Dictionary<PdfPageBase, object> ᜑ;

		// Token: 0x04002047 RID: 8263
		internal static PrivateFontCollection \u1712;

		// Token: 0x04002048 RID: 8264
		private LicenseInfo \u1713;

		// Token: 0x04002049 RID: 8265
		private PdfDocumentBase.ᜀ \u1714;

		// Token: 0x0400204A RID: 8266
		[CompilerGenerated]
		private InternalLicense \u1715;

		// Token: 0x02000DE4 RID: 3556
		// (Invoke) Token: 0x060068F9 RID: 26873
		internal delegate void ᜀ(object A_0, sprᨰ A_1);

		// Token: 0x02000DE5 RID: 3557
		private class ᜂ
		{
			// Token: 0x060068FC RID: 26876 RVA: 0x0054D82C File Offset: 0x0054C82C
			public ᜂ(PdfBookmarkCollection A_0, List<PdfBookmarkCollection> A_1)
			{
				int num = 5;
				base..ctor();
				if (A_0 == null)
				{
					throw new ArgumentNullException(PdfNamedAction.b("\ue182\uea84\ue886\ue288\ue68a\uec8cﶎ敖톒\uf494\ue496ﲘ", num));
				}
				if (A_1 == null)
				{
					throw new ArgumentNullException(PdfNamedAction.b("\ue882\uec84\ue386愈", num));
				}
				this.ᜁ = A_0;
				this.ᜂ = A_1;
			}

			// Token: 0x040053B6 RID: 21430
			public int ᜀ;

			// Token: 0x040053B7 RID: 21431
			public PdfBookmarkCollection ᜁ;

			// Token: 0x040053B8 RID: 21432
			public List<PdfBookmarkCollection> ᜂ;
		}

		// Token: 0x02000DE6 RID: 3558
		private class ᜁ
		{
			// Token: 0x060068FD RID: 26877 RVA: 0x0054D888 File Offset: 0x0054C888
			public ᜁ(List<PdfBookmarkCollection> A_0)
			{
				this.ᜀ = A_0;
				this.ᜁ = 0;
			}

			// Token: 0x060068FE RID: 26878 RVA: 0x0054D8AC File Offset: 0x0054C8AC
			public ᜁ(List<PdfBookmarkCollection> A_0, int A_1)
				: this(A_0)
			{
				this.ᜁ = A_1;
			}

			// Token: 0x040053B9 RID: 21433
			public List<PdfBookmarkCollection> ᜀ;

			// Token: 0x040053BA RID: 21434
			public int ᜁ;
		}
	}
}
