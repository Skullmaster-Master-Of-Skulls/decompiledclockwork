using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using Spire.Pdf.Actions;
using Spire.Pdf.Fields;
using Spire.Pdf.Security;

namespace Spire.Pdf.Widget
{
	/// <summary>
	/// Represents Loaded form.
	/// </summary>
	// Token: 0x02000075 RID: 117
	public class PdfFormWidget : PdfForm
	{
		/// <summary>
		/// Gets the field collection.
		/// </summary>
		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000341 RID: 833 RVA: 0x0007C950 File Offset: 0x0007B950
		public PdfFormFieldWidgetCollection FieldsWidget
		{
			get
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_0070;
					case 2:
						this.ᜀ = new PdfFormFieldWidgetCollection(this);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0072;
						default:
							if (false)
							{
							}
							num = 1;
							continue;
						}
						break;
					}
					if (true)
					{
					}
					if (this.ᜀ != null)
					{
						break;
					}
					num = 2;
				}
				IL_0070:
				IL_0072:
				return this.ᜀ;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether the form is read only.
		/// </summary>
		/// <value>True if the field is read-only, false otherwise. Default is false.</value>
		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000342 RID: 834 RVA: 0x0007C9D8 File Offset: 0x0007B9D8
		// (set) Token: 0x06000343 RID: 835 RVA: 0x0007CA1C File Offset: 0x0007BA1C
		public override bool ReadOnly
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
				return base.ReadOnly;
			}
			set
			{
				base.ReadOnly = value;
				IEnumerator enumerator = this.FieldsWidget.GetEnumerator();
				try
				{
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
						{
							if (!enumerator.MoveNext())
							{
								num = 2;
								continue;
							}
							PdfField pdfField = (PdfField)enumerator.Current;
							pdfField.ReadOnly = value;
							num = 3;
							continue;
						}
						case 2:
							num = 4;
							continue;
						case 4:
							goto IL_007A;
						}
						IL_0058:
						num = 0;
						continue;
						goto IL_0058;
					}
					IL_007A:;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00D6;
							case 1:
								if (disposable != null)
								{
									num = 2;
									continue;
								}
								goto IL_00D8;
							case 2:
								disposable.Dispose();
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00D8;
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
					IL_00D6:
					IL_00D8:;
				}
				if (true)
				{
				}
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000344 RID: 836 RVA: 0x0007CB24 File Offset: 0x0007BB24
		// (set) Token: 0x06000345 RID: 837 RVA: 0x0007CB68 File Offset: 0x0007BB68
		internal override SignatureFlags SignatureFlags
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
				return base.SignatureFlags;
			}
			set
			{
				int num = 5;
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				base.SignatureFlags = value;
				this.IsModified = true;
				this.Dictionary.ᜀ(PdfNamedAction.b("킂\uec84\ue086쾈\ue78a\uec8c\ue88e\ue290", num), (int)value);
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether need appearances.
		/// </summary>
		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000346 RID: 838 RVA: 0x0007CBD4 File Offset: 0x0007BBD4
		// (set) Token: 0x06000347 RID: 839 RVA: 0x0007CC18 File Offset: 0x0007BC18
		public override bool NeedAppearances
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
				return base.NeedAppearances;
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
				base.NeedAppearances = value;
				this.IsModified = true;
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000348 RID: 840 RVA: 0x0007CC64 File Offset: 0x0007BC64
		// (set) Token: 0x06000349 RID: 841 RVA: 0x0007CCA8 File Offset: 0x0007BCA8
		internal override spr\u25C9 Resources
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
				return base.Resources;
			}
			set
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
				base.Resources = value;
				this.IsModified = true;
				this.Dictionary.ᜁ(PdfNamedAction.b("쾊\udf8c", num), value);
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600034A RID: 842 RVA: 0x0007CD14 File Offset: 0x0007BD14
		// (set) Token: 0x0600034B RID: 843 RVA: 0x0007CD58 File Offset: 0x0007BD58
		internal bool IsModified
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
				this.ᜃ = value;
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x0600034C RID: 844 RVA: 0x0007CD9C File Offset: 0x0007BD9C
		internal spr\u202B CrossTable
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

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x0600034D RID: 845 RVA: 0x0007CDE0 File Offset: 0x0007BDE0
		// (set) Token: 0x0600034E RID: 846 RVA: 0x0007CE24 File Offset: 0x0007BE24
		internal List<spr\u1C3E> TerminalFields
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
				this.ᜂ = value;
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x0600034F RID: 847 RVA: 0x0007CE68 File Offset: 0x0007BE68
		// (set) Token: 0x06000350 RID: 848 RVA: 0x0007CEAC File Offset: 0x0007BEAC
		internal bool IsXFAForm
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
				return this.ᜄ;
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
				this.ᜄ = value;
			}
		}

		// Token: 0x06000351 RID: 849 RVA: 0x0007CEF0 File Offset: 0x0007BEF0
		internal PdfFormWidget(spr\u1C3E A_0, spr\u202B A_1)
			: this(A_1)
		{
			this.ᜀ(A_0, A_1);
		}

		// Token: 0x06000352 RID: 850 RVA: 0x0007CF0C File Offset: 0x0007BF0C
		internal PdfFormWidget(spr\u202B A_0)
		{
			int num = 0;
			this.ᜂ = new List<spr\u1C3E>();
			base..ctor();
			this.ᜁ = A_0;
			this.Dictionary.ᜀ(PdfNamedAction.b("ぽ\ue57f\ue781\ue083입\uf887憎\ue98b\uef8d\ue28f\uf391望\uf595ﶗ\ue999", num), this.NeedAppearances);
			this.CrossTable.ᜍ().Catalog.ᜁ(new sprỨ(this.Dictionary_BeginSave));
			this.CrossTable.ᜍ().Catalog.\u1718();
		}

		// Token: 0x06000353 RID: 851 RVA: 0x0007CF90 File Offset: 0x0007BF90
		private void ᜀ(spr\u1C3E A_0, spr\u202B A_1)
		{
			int num = 19;
			switch (0)
			{
			default:
			{
				int num2 = 6;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this.Dictionary.ᜆ(PdfNamedAction.b("햐솒", num)))
						{
							num2 = 13;
							continue;
						}
						return;
					case 1:
						goto IL_0081;
					case 2:
						goto IL_0081;
					case 3:
						return;
					case 4:
						if (this.Dictionary.ᜆ(PdfNamedAction.b("슐朗\uf294톖\uf598漢煮\uec9e", num)))
						{
							num2 = 11;
							continue;
						}
						goto IL_0115;
					case 5:
						if (this.Dictionary.ᜆ(PdfNamedAction.b("즐햒풔", num)))
						{
							num2 = 10;
							continue;
						}
						goto IL_0268;
					case 7:
						goto IL_007C;
					case 8:
						goto IL_016B;
					case 9:
						if (this.Dictionary.ᜆ(PdfNamedAction.b("\udf90\uf692\uf094\uf396\ud898\ueb9a\ued9c爵삠톢쒤즦쪨캪\udeac", num)))
						{
							num2 = 16;
							continue;
						}
						base.SetAppearanceDictionary = false;
						num2 = 1;
						continue;
					case 10:
						goto IL_01DF;
					case 11:
					{
						spr\u22BC spr_u22BC = this.ᜁ.ᜄ(this.Dictionary.ᜈ(PdfNamedAction.b("슐朗\uf294톖\uf598漢煮\uec9e", num))) as spr\u22BC;
						base.SignatureFlags = (SignatureFlags)spr_u22BC.ᜀ();
						num2 = 14;
						continue;
					}
					case 12:
						goto IL_0268;
					case 13:
					{
						spr\u1C3E spr_u1C3E = this.ᜁ.ᜄ(this.Dictionary.ᜈ(PdfNamedAction.b("햐솒", num))) as spr\u1C3E;
						spr\u25C9 spr_u25C = new spr\u25C9(spr_u1C3E);
						this.Resources = spr_u25C;
						base.Resources = spr_u25C;
						num2 = 3;
						continue;
					}
					case 14:
						goto IL_0115;
					case 15:
						if (A_1 == null)
						{
							num2 = 8;
							continue;
						}
						this.Dictionary = A_0;
						num2 = 5;
						continue;
					case 16:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01DF;
						default:
						{
							if (false)
							{
							}
							spr\u1DD5 spr_u1DD = this.ᜁ.ᜄ(this.Dictionary.ᜈ(PdfNamedAction.b("\udf90\uf692\uf094\uf396\ud898\ueb9a\ued9c爵삠톢쒤즦쪨캪\udeac", num))) as spr\u1DD5;
							base.NeedAppearances = spr_u1DD.ᜃ();
							base.SetAppearanceDictionary = true;
							num2 = 2;
							continue;
						}
						}
						break;
					}
					if (A_0 == null)
					{
						num2 = 7;
						continue;
					}
					num2 = 15;
					continue;
					IL_0081:
					num2 = 4;
					continue;
					IL_0115:
					num2 = 0;
					continue;
					IL_01DF:
					this.ᜄ = true;
					this.Dictionary.ᜇ(PdfNamedAction.b("즐햒풔", num));
					num2 = 12;
					continue;
					IL_0268:
					this.ᜀ();
					num2 = 9;
				}
				IL_007C:
				throw new ArgumentNullException(PdfNamedAction.b("\uf590朗\uf694\ue396\uf098\uf49a\uf39cﺞ펠\udaa2", num));
				IL_016B:
				throw new ArgumentNullException(PdfNamedAction.b("\uf290\ue192杖\ue496\uea98쾚ﲜﶞ춠욢", num));
			}
			}
		}

		// Token: 0x06000354 RID: 852 RVA: 0x0007D2AC File Offset: 0x0007C2AC
		private void ᜀ()
		{
			int num = 13;
			switch (0)
			{
			default:
				for (;;)
				{
					spr\u2077 spr_u = null;
					int num2 = 15;
					for (;;)
					{
						bool flag;
						bool flag2;
						int num3;
						Stack<PdfFormWidget.ᜀ> stack;
						switch (num2)
						{
						case 0:
						{
							spr\u2077 spr_u2;
							flag = this.ᜀ(spr_u2);
							goto IL_03C2;
						}
						case 1:
							num2 = 0;
							continue;
						case 2:
						{
							if (flag2)
							{
								num2 = 6;
								continue;
							}
							spr\u1C3E spr_u1C3E;
							this.ᜂ.Add(spr_u1C3E);
							num2 = 4;
							continue;
						}
						case 3:
						{
							spr\u1C3E spr_u1C3E;
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("춊\ud98c", num)))
							{
								num2 = 1;
								continue;
							}
							num2 = 8;
							continue;
						}
						case 4:
							goto IL_00F4;
						case 5:
							num2 = 22;
							continue;
						case 6:
						{
							PdfFormWidget.ᜀ ᜀ = new PdfFormWidget.ᜀ(spr_u, num3);
							stack.Push(ᜀ);
							num3 = -1;
							spr\u2077 spr_u2;
							spr_u = spr_u2;
							num2 = 24;
							continue;
						}
						case 7:
							return;
						case 8:
							flag = true;
							goto IL_03C2;
						case 9:
						{
							spr\u2077 spr_u2;
							if (spr_u2 == null)
							{
								num2 = 19;
								continue;
							}
							num2 = 3;
							continue;
						}
						case 10:
							goto IL_0250;
						case 11:
							num2 = 21;
							continue;
						case 12:
							if (spr_u == null)
							{
								num2 = 17;
								continue;
							}
							goto IL_033A;
						case 13:
							spr_u = this.ᜁ.ᜄ(this.Dictionary.ᜈ(PdfNamedAction.b("춊\ue48c\uea8e\ufd90\uf792\ue694", num))) as spr\u2077;
							num2 = 20;
							continue;
						case 14:
							goto IL_033A;
						case 15:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								if (!this.Dictionary.ᜆ(PdfNamedAction.b("춊\ue48c\uea8e\ufd90\uf792\ue694", num)))
								{
									goto IL_02EB;
								}
								break;
							}
							num2 = 13;
							continue;
						case 16:
							goto IL_0250;
						case 17:
							return;
						case 18:
						{
							if (num3 >= spr_u.ᜈ())
							{
								num2 = 11;
								continue;
							}
							spr\u1C3E spr_u1C3E = this.ᜁ.ᜄ(spr_u.ᜂ(num3)) as spr\u1C3E;
							spr\u2077 spr_u2 = null;
							num2 = 25;
							continue;
						}
						case 19:
							num2 = 28;
							continue;
						case 20:
							goto IL_02EB;
						case 21:
						{
							if (stack.Count == 0)
							{
								num2 = 7;
								continue;
							}
							PdfFormWidget.ᜀ ᜀ2 = stack.Pop();
							spr_u = ᜀ2.ᜁ();
							num3 = ᜀ2.ᜀ() + 1;
							num2 = 16;
							continue;
						}
						case 22:
						{
							spr\u1C3E spr_u1C3E;
							if (!this.ᜂ.Contains(spr_u1C3E))
							{
								num2 = 23;
								continue;
							}
							goto IL_00F4;
						}
						case 23:
						{
							spr\u1C3E spr_u1C3E;
							this.ᜂ.Add(spr_u1C3E);
							num2 = 26;
							continue;
						}
						case 24:
							goto IL_00F4;
						case 25:
						{
							spr\u1C3E spr_u1C3E;
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("삊\ue48c\ueb8e\ue290", num)))
							{
								num2 = 29;
								continue;
							}
							goto IL_022E;
						}
						case 26:
							goto IL_00F4;
						case 27:
							goto IL_022E;
						case 28:
						{
							spr\u1C3E spr_u1C3E;
							if (spr_u1C3E != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_00F4;
						}
						case 29:
						{
							if (true)
							{
							}
							spr\u1C3E spr_u1C3E;
							spr\u2077 spr_u2 = this.ᜁ.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("삊\ue48c\ueb8e\ue290", num))) as spr\u2077;
							num2 = 27;
							continue;
						}
						}
						break;
						IL_00F4:
						num3++;
						num2 = 14;
						continue;
						IL_022E:
						num2 = 9;
						continue;
						IL_0250:
						num2 = 12;
						continue;
						IL_02EB:
						num3 = 0;
						stack = new Stack<PdfFormWidget.ᜀ>();
						num2 = 10;
						continue;
						IL_033A:
						num2 = 18;
						continue;
						IL_03C2:
						flag2 = flag;
						num2 = 2;
					}
				}
				return;
			}
		}

		// Token: 0x06000355 RID: 853 RVA: 0x0007D6A0 File Offset: 0x0007C6A0
		private bool ᜀ(spr\u2077 A_0)
		{
			int num = 17;
			bool flag;
			for (;;)
			{
				IL_0049:
				flag = false;
				int num2 = 0;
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
							if (A_0.ᜈ() >= 1)
							{
								num2 = 3;
								continue;
							}
							goto IL_0119;
						case 1:
							flag = true;
							num2 = 6;
							continue;
						case 2:
						{
							spr\u1C3E spr_u1C3E;
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("\udc8e\ue490\uf192\ue194\uee96\ue998ﺚ", num)))
							{
								num2 = 4;
								continue;
							}
							goto IL_0119;
						}
						case 3:
						{
							spr\u1C3E spr_u1C3E = this.ᜁ.ᜄ(A_0.ᜂ(0)) as spr\u1C3E;
							goto IL_00E8;
						}
						case 4:
						{
							spr\u1C3E spr_u1C3E;
							spr\u2017 spr_u = this.ᜁ.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("\udc8e\ue490\uf192\ue194\uee96\ue998ﺚ", num))) as spr\u2017;
							num2 = 5;
							continue;
						}
						case 5:
						{
							spr\u2017 spr_u;
							if (spr_u.ᜅ() != PdfNamedAction.b("\ud88e\uf890\uf792\uf294\uf296\ued98", num))
							{
								num2 = 1;
								continue;
							}
							goto IL_0119;
						}
						case 6:
							goto IL_0073;
						}
						goto IL_0049;
					}
					IL_00E8:
					num2 = 2;
				}
			}
			IL_0073:
			IL_0119:
			if (true)
			{
			}
			return flag;
		}

		/// <summary>
		/// Export the form data to a file.
		/// </summary>
		/// <param name="fileName">Name of the document which is need to export.</param>
		/// <param name="dataFormat">The format of exported data.</param>
		/// <param name="formName"> The name of the PDF file the data is exported from.</param>
		// Token: 0x06000356 RID: 854 RVA: 0x0007D7DC File Offset: 0x0007C7DC
		public void ExportData(string fileName, DataFormat dataFormat, string formName)
		{
			if (true)
			{
			}
			FileStream fileStream = null;
			try
			{
				fileStream = new FileStream(fileName, FileMode.Create, FileAccess.Write, FileShare.None);
				this.ExportData(fileStream, dataFormat, formName);
			}
			catch
			{
				throw;
			}
			finally
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_0079;
					case 2:
						fileStream.Close();
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_007B;
						default:
							if (false)
							{
							}
							num = 1;
							continue;
						}
						break;
					}
					if (fileStream == null)
					{
						break;
					}
					num = 2;
				}
				IL_0079:
				IL_007B:;
			}
		}

		/// <summary>
		/// Export the form data to a file.
		/// </summary>
		/// <param name="fileName">The stream where form data will be exported.</param>
		/// <param name="dataFormat">The format of exported data</param>
		/// <param name="formName"> The name of the PDF file the data is exported from</param>
		// Token: 0x06000357 RID: 855 RVA: 0x0007D88C File Offset: 0x0007C88C
		public void ExportData(Stream stream, DataFormat dataFormat, string formName)
		{
			int num = 5;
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
					switch (num)
					{
					case 0:
						goto IL_00C0;
					case 1:
						return;
					case 2:
						goto IL_005D;
					case 3:
						goto IL_005B;
					case 4:
						this.ᜀ(stream, formName);
						num = 2;
						continue;
					case 6:
						if (dataFormat == DataFormat.Fdf)
						{
							num = 4;
							continue;
						}
						goto IL_005D;
					case 7:
						if (dataFormat == DataFormat.XFdf)
						{
							num = 8;
							continue;
						}
						return;
					case 8:
						this.ᜁ(stream, formName);
						num = 1;
						continue;
					}
					if (dataFormat == DataFormat.Xml)
					{
						num = 3;
						continue;
					}
					goto IL_00C0;
					IL_005D:
					num = 7;
					continue;
					IL_00C0:
					num = 6;
					continue;
				}
				IL_005B:
				if (true)
				{
				}
				this.ᜀ(stream);
				num = 0;
			}
		}

		// Token: 0x06000358 RID: 856 RVA: 0x0007D978 File Offset: 0x0007C978
		private void ᜁ(Stream A_0, string A_1)
		{
			int num = 0;
			switch (0)
			{
			default:
			{
				XFdfDocument xfdfDocument;
				for (;;)
				{
					xfdfDocument = new XFdfDocument(A_1);
					int num2 = 0;
					int num3 = 13;
					for (;;)
					{
						PdfFieldWidget pdfFieldWidget;
						spr\u2017 spr_u2;
						switch (num3)
						{
						case 0:
						{
							string text;
							if (!(text == PdfNamedAction.b("㱽\uf47f\uec81", num)))
							{
								num3 = 7;
								continue;
							}
							spr\u2017 spr_u = PdfFieldWidget.ᜀ(pdfFieldWidget.Dictionary, pdfFieldWidget.CrossTable, PdfNamedAction.b("⡽", num), true) as spr\u2017;
							num3 = 8;
							continue;
						}
						case 1:
						{
							sprᡧ sprᡧ;
							if (sprᡧ != null)
							{
								num3 = 31;
								continue;
							}
							goto IL_022C;
						}
						case 2:
						{
							string text;
							if ((text = spr_u2.ᜅ()) != null)
							{
								num3 = 34;
								continue;
							}
							goto IL_022C;
						}
						case 3:
						{
							spr\u1C3E spr_u1C3E;
							if (spr\u2017.ᜀ(spr_u1C3E.ᜈ(PdfNamedAction.b("㽽퍿", num)) as spr\u2017, null))
							{
								num3 = 5;
								continue;
							}
							goto IL_022C;
						}
						case 4:
							if (pdfFieldWidget.Export)
							{
								num3 = 9;
								continue;
							}
							goto IL_022C;
						case 5:
						{
							spr\u1C3E spr_u1C3E;
							xfdfDocument.ᜀ(pdfFieldWidget.Name, (spr_u1C3E.ᜈ(PdfNamedAction.b("㽽퍿", num)) as spr\u2017).ᜅ());
							num3 = 23;
							continue;
						}
						case 6:
							goto IL_0302;
						case 7:
							num3 = 28;
							continue;
						case 8:
						{
							spr\u2017 spr_u;
							if (spr\u2017.ᜀ(spr_u, null))
							{
								num3 = 37;
								continue;
							}
							spr\u1C3E spr_u1C3E = pdfFieldWidget.ᜁ(pdfFieldWidget.Dictionary, pdfFieldWidget.CrossTable);
							num3 = 3;
							continue;
						}
						case 9:
							goto IL_037C;
						case 10:
							goto IL_02D9;
						case 11:
						{
							spr\u2077 spr_u3;
							xfdfDocument.ᜀ(pdfFieldWidget.Name, spr_u3);
							if (true)
							{
							}
							num3 = 25;
							continue;
						}
						case 12:
						{
							spr\u2017 spr_u4;
							if (spr\u2017.ᜀ(spr_u4, null))
							{
								num3 = 19;
								continue;
							}
							sprᡧ sprᡧ2 = PdfFieldWidget.ᜀ(pdfFieldWidget.Dictionary, pdfFieldWidget.CrossTable, PdfNamedAction.b("⡽", num), true) as sprᡧ;
							num3 = 17;
							continue;
						}
						case 13:
							goto IL_02D9;
						case 14:
						{
							sprᡧ sprᡧ3;
							if (sprᡧ3 != null)
							{
								num3 = 20;
								continue;
							}
							goto IL_022C;
						}
						case 15:
							goto IL_022C;
						case 16:
							goto IL_022C;
						case 17:
						{
							sprᡧ sprᡧ2;
							if (sprᡧ2 != null)
							{
								num3 = 36;
								continue;
							}
							goto IL_022C;
						}
						case 18:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_037C;
							default:
							{
								if (false)
								{
								}
								spr\u2077 spr_u3 = PdfFieldWidget.ᜀ(pdfFieldWidget.Dictionary, pdfFieldWidget.CrossTable, PdfNamedAction.b("⡽", num), true) as spr\u2077;
								num3 = 27;
								continue;
							}
							}
							break;
						case 19:
						{
							spr\u2017 spr_u4;
							xfdfDocument.ᜀ(pdfFieldWidget.Name, spr_u4.ᜅ());
							num3 = 22;
							continue;
						}
						case 20:
						{
							sprᡧ sprᡧ3;
							xfdfDocument.ᜀ(pdfFieldWidget.Name, sprᡧ3.ᜋ());
							num3 = 35;
							continue;
						}
						case 21:
							num3 = 26;
							continue;
						case 22:
							goto IL_022C;
						case 23:
							goto IL_022C;
						case 24:
							num3 = 0;
							continue;
						case 25:
							goto IL_022C;
						case 26:
						{
							string text;
							if (!(text == PdfNamedAction.b("㵽\ue87f", num)))
							{
								num3 = 24;
								continue;
							}
							num3 = 30;
							continue;
						}
						case 27:
						{
							spr\u2077 spr_u3;
							if (spr_u3 != null)
							{
								num3 = 11;
								continue;
							}
							sprᡧ sprᡧ3 = PdfFieldWidget.ᜀ(pdfFieldWidget.Dictionary, pdfFieldWidget.CrossTable, PdfNamedAction.b("⡽", num), true) as sprᡧ;
							num3 = 14;
							continue;
						}
						case 28:
							goto IL_022C;
						case 29:
							if (num2 >= this.FieldsWidget.Count)
							{
								num3 = 6;
								continue;
							}
							pdfFieldWidget = (PdfFieldWidget)this.FieldsWidget[num2];
							num3 = 4;
							continue;
						case 30:
						{
							if (pdfFieldWidget.GetType().Name == PdfNamedAction.b("\u2e7d\ue47f\ue481좃\ue985\ue987\uee89\ue98b\uea8d\udc8fﮑ\ue793\ue295\uda97\uf599\ue49b\ud89d즟잡좣슥", num))
							{
								num3 = 18;
								continue;
							}
							spr\u2017 spr_u4 = PdfFieldWidget.ᜀ(pdfFieldWidget.Dictionary, pdfFieldWidget.CrossTable, PdfNamedAction.b("⡽", num), true) as spr\u2017;
							num3 = 12;
							continue;
						}
						case 31:
						{
							sprᡧ sprᡧ;
							xfdfDocument.ᜀ(pdfFieldWidget.Name, sprᡧ.ᜋ());
							num3 = 16;
							continue;
						}
						case 32:
							goto IL_022C;
						case 33:
						{
							string text;
							if (!(text == PdfNamedAction.b("⩽\uf87f", num)))
							{
								num3 = 21;
								continue;
							}
							sprᡧ sprᡧ = PdfFieldWidget.ᜀ(pdfFieldWidget.Dictionary, pdfFieldWidget.CrossTable, PdfNamedAction.b("⡽", num), true) as sprᡧ;
							num3 = 1;
							continue;
						}
						case 34:
							num3 = 33;
							continue;
						case 35:
							goto IL_022C;
						case 36:
						{
							sprᡧ sprᡧ2;
							xfdfDocument.ᜀ(pdfFieldWidget.Name, sprᡧ2.ᜋ());
							num3 = 32;
							continue;
						}
						case 37:
						{
							spr\u2017 spr_u;
							xfdfDocument.ᜀ(pdfFieldWidget.Name, spr_u.ᜅ());
							num3 = 15;
							continue;
						}
						}
						break;
						IL_022C:
						num2++;
						num3 = 10;
						continue;
						IL_02D9:
						num3 = 29;
						continue;
						IL_037C:
						spr_u2 = PdfFieldWidget.ᜀ(pdfFieldWidget.Dictionary, pdfFieldWidget.CrossTable, PdfNamedAction.b("㡽푿", num), true) as spr\u2017;
						num3 = 2;
					}
				}
				IL_0302:
				xfdfDocument.ᜀ(A_0);
				return;
			}
			}
		}

		// Token: 0x06000359 RID: 857 RVA: 0x0007DF80 File Offset: 0x0007CF80
		private void ᜀ(Stream A_0, string A_1)
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				byte[] array;
				int num2;
				StringBuilder stringBuilder;
				for (;;)
				{
					if (true)
					{
					}
					new BinaryWriter(A_0);
					sprᡧ sprᡧ = new sprᡧ(PdfNamedAction.b("궇첉좋좍붏ꎑ몓꒕銗", num));
					sprᡧ.ᜀ(sprᡧ.ForceEncoding.ASCII);
					array = Encoding.GetEncoding(PdfNamedAction.b("ﾇ\ue389\ue28b\uea8dﾏ\ue591\ue793뮕ꦗꢙꦛ겝", num)).GetBytes(sprᡧ.ᜋ());
					A_0.Write(array, 0, array.Length);
					num2 = 1;
					int num3 = 0;
					int num4 = 2;
					for (;;)
					{
						PdfFieldWidget pdfFieldWidget;
						int num5;
						switch (num4)
						{
						case 0:
							num4 = 15;
							continue;
						case 1:
							if (num3 < this.FieldsWidget.Count)
							{
								pdfFieldWidget = (PdfFieldWidget)this.FieldsWidget[num3];
								num4 = 9;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0130;
							default:
								if (false)
								{
								}
								num4 = 14;
								continue;
							}
							break;
						case 2:
							goto IL_01ED;
						case 3:
							goto IL_014B;
						case 4:
							goto IL_0130;
						case 5:
							goto IL_01BE;
						case 6:
						{
							PdfFieldWidget pdfFieldWidget2;
							if (pdfFieldWidget2.Export)
							{
								num4 = 0;
								continue;
							}
							goto IL_014B;
						}
						case 7:
							goto IL_01ED;
						case 8:
						{
							if (num5 >= this.FieldsWidget.Count)
							{
								num4 = 13;
								continue;
							}
							PdfFieldWidget pdfFieldWidget2 = (PdfFieldWidget)this.FieldsWidget[num5];
							num4 = 6;
							continue;
						}
						case 9:
							if (pdfFieldWidget.Export)
							{
								num4 = 4;
								continue;
							}
							goto IL_023E;
						case 10:
						{
							PdfFieldWidget pdfFieldWidget2;
							stringBuilder.AppendFormat(PdfNamedAction.b("\uf387몉\uf18b꺍ꂏ늑욓뚕", num), pdfFieldWidget2.ObjectID);
							num4 = 3;
							continue;
						}
						case 11:
							goto IL_023E;
						case 12:
							goto IL_01BE;
						case 13:
							goto IL_01E8;
						case 14:
						{
							stringBuilder = new StringBuilder();
							sprᡧ sprᡧ2 = new sprᡧ(A_1);
							sprᡧ2.ᜀ(sprᡧ.ForceEncoding.ASCII);
							array = Encoding.GetEncoding(PdfNamedAction.b("ﾇ\ue389\ue28b\uea8dﾏ\ue591\ue793뮕ꦗꢙꦛ겝", num)).GetBytes(sprᡧ2.ᜋ());
							stringBuilder.AppendFormat(PdfNamedAction.b("\uf387몉\uf18b꺍ꂏ늑ﮓ\uf495\uf297ꚙꂛ놝\ue69f芡颣\udda5馧\ud7a9銫躭邯鶱\uf2b3\udfb5\uddb7횹\ud8bb춽\ue0bf駁", num), num2, sprᡧ.ᜁ(array));
							num5 = 0;
							num4 = 5;
							continue;
						}
						case 15:
						{
							PdfFieldWidget pdfFieldWidget2;
							if (pdfFieldWidget2.ObjectID != 0)
							{
								num4 = 10;
								continue;
							}
							goto IL_014B;
						}
						}
						break;
						IL_0130:
						pdfFieldWidget.ᜀ(A_0, ref num2);
						num4 = 11;
						continue;
						IL_014B:
						num5++;
						num4 = 12;
						continue;
						IL_01BE:
						num4 = 8;
						continue;
						IL_01ED:
						num4 = 1;
						continue;
						IL_023E:
						num3++;
						num4 = 7;
					}
				}
				IL_01E8:
				stringBuilder.Append(PdfNamedAction.b("햇뒉늋\ueb8dﺏ\uf691ﮓ\uf495\uf297邙", num));
				stringBuilder.AppendFormat(PdfNamedAction.b("\uf387몉\uf18b꺍ꂏ늑ﮓ\uf495\uf297ꚙꂛ놝\uf69f잡횣향솧얩슫躭龯莱骳芵颷閹請諾蚿\ue2c1뿃\uf7c5뗇\ueac9ﳋ\ueecd苏\uecd1\uead3돕뛗뻙돛볝諟\ue8e1", num), num2 + 1, num2);
				stringBuilder.AppendFormat(PdfNamedAction.b("ﲇ\uf889\ued8b\ue78dﲏ\uf791\ue693鲕꒗ꚙ뎛첝쾟춡킣蚥펧骩톫躭肯銱\ue6b3袵蚷낹", num), num2 + 1);
				sprᡧ sprᡧ3 = new sprᡧ(stringBuilder.ToString());
				sprᡧ3.ᜀ(sprᡧ.ForceEncoding.ASCII);
				array = Encoding.GetEncoding(PdfNamedAction.b("ﾇ\ue389\ue28b\uea8dﾏ\ue591\ue793뮕ꦗꢙꦛ겝", num)).GetBytes(sprᡧ3.ᜋ());
				A_0.Write(array, 0, array.Length);
				A_0.Flush();
				return;
			}
			}
		}

		// Token: 0x0600035A RID: 858 RVA: 0x0007E2EC File Offset: 0x0007D2EC
		internal void ᜀ(Stream A_0)
		{
			int num = 8;
			XmlTextWriter xmlTextWriter;
			for (;;)
			{
				xmlTextWriter = new XmlTextWriter(A_0, new UTF8Encoding());
				xmlTextWriter.Formatting = Formatting.Indented;
				xmlTextWriter.WriteStartDocument();
				xmlTextWriter.WriteStartElement(PdfNamedAction.b("삅\ue187\uef89\ue08b\uea8d\ue38f", num), "");
				int num2 = 0;
				int num3 = 6;
				for (;;)
				{
					PdfFieldWidget pdfFieldWidget;
					switch (num3)
					{
					case 0:
						goto IL_00E0;
					case 1:
						if (true)
						{
						}
						pdfFieldWidget.ᜀ(xmlTextWriter);
						num3 = 4;
						continue;
					case 2:
						goto IL_010E;
					case 3:
						if (num2 >= this.FieldsWidget.Count)
						{
							num3 = 2;
							continue;
						}
						goto IL_008A;
					case 4:
						goto IL_006B;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_008A;
						default:
							if (false)
							{
							}
							if (pdfFieldWidget.Export)
							{
								num3 = 1;
								continue;
							}
							goto IL_006B;
						}
						break;
					case 6:
						goto IL_00E0;
					}
					break;
					IL_006B:
					num2++;
					num3 = 0;
					continue;
					IL_008A:
					pdfFieldWidget = (PdfFieldWidget)this.FieldsWidget[num2];
					num3 = 5;
					continue;
					IL_00E0:
					num3 = 3;
				}
			}
			IL_010E:
			xmlTextWriter.WriteEndElement();
			xmlTextWriter.Flush();
		}

		// Token: 0x0600035B RID: 859 RVA: 0x0007E418 File Offset: 0x0007D418
		internal void ᜀ(string A_0)
		{
			int num = 5;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					if (!char.IsNumber(A_0[0]))
					{
						num2 = 7;
						continue;
					}
					goto IL_012B;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_007A;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				case 3:
					goto IL_0057;
				case 4:
					if (!char.IsLetter(A_0[0]))
					{
						num2 = 2;
						continue;
					}
					goto IL_012B;
				case 5:
					if (A_0.StartsWith(PdfNamedAction.b("\udc82", num)))
					{
						num2 = 6;
						continue;
					}
					num2 = 4;
					continue;
				case 6:
					goto IL_00E4;
				case 7:
					goto IL_007A;
				}
				if (A_0.StartsWith(PdfNamedAction.b("\udb82좄쮆", num)))
				{
					num2 = 3;
				}
				else
				{
					num2 = 5;
				}
			}
			IL_0057:
			throw new Exception(PdfNamedAction.b("욂\ue984\ue286\ue488\uee8a\ue38cﮎ놐\ue792\uec94\ue796ﲘ뮚\uf39cﺞ철욢횤螦쒨쪪풬辮\udfb0\udcb2솴鞶쪸쾺\udcbc춾뗀\ue3c2닄껆뷈ꏊ\uedcc韎鳐鿒", num));
			IL_007A:
			throw new Exception(PdfNamedAction.b("욂\ue984\ue286\ue488\uee8a\ue38cﮎ놐\ue792\uec94\ue796ﲘ뮚\uf39cﺞ철욢횤螦쒨\udeaa\udeac\udbae醰삲솴횶쮸쾺鶼좾\ua8c0럂귄\ue7c6\ua8c8\uebcaꇌ\uaaceꗐ\ua7d2냔ꗖ律듚꿜\uffde铠跢臤苦鯨飪軬胮菰雲", num));
			IL_00E4:
			throw new Exception(PdfNamedAction.b("욂\ue984\ue286\ue488\uee8a\ue38cﮎ놐\ue792\uec94\ue796ﲘ뮚\uf39cﺞ철욢횤螦쒨\udeaa\udeac\udbae醰삲솴횶쮸쾺鶼좾\ua8c0럂귄\ue7c6\ua8c8\uebcaꇌ\uaaceꗐ\ua7d2냔ꗖ律듚꿜\uffde铠跢臤苦鯨飪軬胮菰雲", num));
			IL_012B:
			if (true)
			{
			}
		}

		// Token: 0x0600035C RID: 860 RVA: 0x0007E564 File Offset: 0x0007D564
		internal override void Dictionary_BeginSave(object sender, spr\u2353 ars)
		{
			int num = 13;
			for (;;)
			{
				int num2 = 0;
				int num3 = 30;
				for (;;)
				{
					switch (num3)
					{
					case 0:
					{
						PdfField pdfField;
						this.FieldsWidget.Remove(pdfField);
						pdfField.Draw();
						num2--;
						num3 = 6;
						continue;
					}
					case 1:
						goto IL_00BC;
					case 2:
					{
						PdfFieldWidget pdfFieldWidget;
						if (pdfFieldWidget.Dictionary.ᜆ(PdfNamedAction.b("쪊첌", num)))
						{
							num3 = 25;
							continue;
						}
						goto IL_036D;
					}
					case 3:
						goto IL_031B;
					case 4:
						goto IL_00BC;
					case 5:
					{
						PdfFieldWidget pdfFieldWidget;
						if (pdfFieldWidget != null)
						{
							num3 = 29;
							continue;
						}
						PdfField pdfField = this.FieldsWidget[num2];
						num3 = 24;
						continue;
					}
					case 6:
						goto IL_00BC;
					case 7:
						this.Dictionary.ᜀ(PdfNamedAction.b("얊\ue88c\uea8e\uf590튒\ue594\ue796ﲘ漢\uef9cﺞ쾠삢삤풦", num), this.NeedAppearances);
						num3 = 22;
						continue;
					case 8:
						num3 = 2;
						continue;
					case 9:
						this.Dictionary.ᜀ(PdfNamedAction.b("얊\ue88c\uea8e\uf590튒\ue594\ue796ﲘ漢\uef9cﺞ쾠삢삤풦", num), this.NeedAppearances);
						num3 = 3;
						continue;
					case 10:
					{
						PdfFieldWidget pdfFieldWidget;
						pdfFieldWidget.BeginSave();
						num3 = 1;
						continue;
					}
					case 11:
						goto IL_036D;
					case 12:
					{
						PdfFieldWidget pdfFieldWidget;
						if (pdfFieldWidget.Flatten)
						{
							num3 = 28;
							continue;
						}
						num3 = 31;
						continue;
					}
					case 13:
						this.NeedAppearances = false;
						goto IL_0261;
					case 14:
					{
						if (num2 >= this.FieldsWidget.Count)
						{
							num3 = 27;
							continue;
						}
						PdfFieldWidget pdfFieldWidget = this.FieldsWidget[num2] as PdfFieldWidget;
						num3 = 17;
						continue;
					}
					case 15:
						num3 = 23;
						continue;
					case 16:
						if (this.Dictionary.ᜆ(PdfNamedAction.b("얊\ue88c\uea8e\uf590튒\ue594\ue796ﲘ漢\uef9cﺞ쾠삢삤풦", num)))
						{
							num3 = 9;
							continue;
						}
						goto IL_031B;
					case 17:
					{
						PdfFieldWidget pdfFieldWidget;
						if (pdfFieldWidget != null)
						{
							num3 = 15;
							continue;
						}
						goto IL_036D;
					}
					case 18:
						goto IL_012C;
					case 19:
						if (this.ᜀ.Count == 0)
						{
							num3 = 18;
							continue;
						}
						num3 = 21;
						continue;
					case 20:
						goto IL_00BC;
					case 21:
						if (base.SetAppearanceDictionary)
						{
							num3 = 7;
							continue;
						}
						return;
					case 22:
						return;
					case 23:
					{
						PdfFieldWidget pdfFieldWidget;
						if (pdfFieldWidget.DisableAutoFormat)
						{
							num3 = 8;
							continue;
						}
						goto IL_036D;
					}
					case 24:
					{
						PdfField pdfField;
						if (pdfField.Flatten)
						{
							num3 = 0;
							continue;
						}
						pdfField.Save();
						num3 = 4;
						continue;
					}
					case 25:
					{
						PdfFieldWidget pdfFieldWidget;
						pdfFieldWidget.Dictionary.ᜇ(PdfNamedAction.b("쪊첌", num));
						pdfFieldWidget.BeginSave();
						num3 = 11;
						continue;
					}
					case 26:
						goto IL_031B;
					case 27:
						num3 = 19;
						continue;
					case 28:
					{
						PdfFieldWidget pdfFieldWidget;
						pdfFieldWidget.Draw();
						this.FieldsWidget.Remove(pdfFieldWidget);
						num2--;
						num3 = 20;
						continue;
					}
					case 29:
						num3 = 12;
						continue;
					case 30:
						if (base.SignatureFlags != SignatureFlags.None)
						{
							num3 = 13;
							continue;
						}
						goto IL_031B;
					case 31:
					{
						PdfFieldWidget pdfFieldWidget;
						if (pdfFieldWidget.Changed)
						{
							num3 = 10;
							continue;
						}
						goto IL_00BC;
					}
					}
					break;
					IL_00BC:
					num2++;
					num3 = 26;
					continue;
					IL_0261:
					num3 = 16;
					continue;
					IL_036D:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0261;
					}
					if (true)
					{
					}
					if (false)
					{
					}
					num3 = 5;
					continue;
					IL_031B:
					num3 = 14;
				}
			}
			IL_012C:
			this.Dictionary.ᜋ();
		}

		// Token: 0x0600035D RID: 861 RVA: 0x0007E960 File Offset: 0x0007D960
		internal void ᜁ(PdfField A_0)
		{
			int num = 14;
			for (;;)
			{
				IL_0009:
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (A_0 is PdfFieldWidget)
						{
							num2 = 2;
							continue;
						}
						return;
					case 1:
						return;
					case 2:
						this.ᜀ(A_0);
						this.ᜂ(A_0);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0009;
						default:
							if (false)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					case 4:
						goto IL_0095;
					case 5:
					{
						spr\u2077 spr_u = this.ᜁ.ᜄ(this.Dictionary.ᜈ(PdfNamedAction.b("쪋\ue78d\uf58fﺑ\uf093\ue595", num))) as spr\u2077;
						spr\u1736 spr_u2 = new spr\u1736(A_0.Dictionary);
						spr_u.ᜂ(spr_u2);
						spr_u.ᜇ();
						this.Dictionary.ᜁ(PdfNamedAction.b("쪋\ue78d\uf58fﺑ\uf093\ue595", num), spr_u);
						num2 = 4;
						continue;
					}
					}
					if (this.Dictionary.ᜆ(PdfNamedAction.b("쪋\ue78d\uf58fﺑ\uf093\ue595", num)))
					{
						if (true)
						{
						}
						num2 = 5;
						continue;
					}
					IL_0095:
					num2 = 0;
				}
			}
		}

		// Token: 0x0600035E RID: 862 RVA: 0x0007EA9C File Offset: 0x0007DA9C
		internal new void ᜀ(PdfField A_0)
		{
			int num = 7;
			switch (0)
			{
			default:
				for (;;)
				{
					spr\u1C3E spr_u1C3E = A_0.Dictionary;
					int num2 = 2;
					for (;;)
					{
						spr\u1A7C spr_u1A7C;
						spr\u1A7C spr_u1A7C2;
						int num3;
						spr\u1C3E spr_u1C3E3;
						spr\u1C3E spr_u1C3E4;
						switch (num2)
						{
						case 0:
						{
							spr\u1C3E spr_u1C3E2;
							spr_u1A7C = this.CrossTable.ᜃ(spr_u1C3E2.ᜈ(PdfNamedAction.b("햄", num)));
							num2 = 9;
							continue;
						}
						case 1:
							return;
						case 2:
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("캄\uee86\ued88\uf88a", num)))
							{
								num2 = 7;
								continue;
							}
							spr_u1A7C2 = null;
							num2 = 17;
							continue;
						case 3:
						{
							int num4;
							if (num3 >= num4)
							{
								num2 = 4;
								continue;
							}
							spr\u2077 spr_u2;
							spr\u1736 spr_u = spr_u2.ᜂ(num3) as spr\u1736;
							spr\u1C3E spr_u1C3E2 = this.CrossTable.ᜄ(spr_u) as spr\u1C3E;
							spr_u1A7C = null;
							num2 = 16;
							continue;
						}
						case 4:
							return;
						case 5:
							if (spr_u1C3E3.ᜆ(PdfNamedAction.b("쒄\ue986\ue788\ue48a歷ﲎ", num)))
							{
								num2 = 6;
								continue;
							}
							return;
						case 6:
						{
							spr\u2077 spr_u3 = this.CrossTable.ᜄ(spr_u1C3E3.ᜈ(PdfNamedAction.b("쒄\ue986\ue788\ue48a歷ﲎ", num))) as spr\u2077;
							spr_u3.ᜂ(new spr\u1736(spr_u1C3E));
							spr_u3.ᜇ();
							spr_u1C3E3.ᜁ(PdfNamedAction.b("쒄\ue986\ue788\ue48a歷ﲎ", num), spr_u3);
							num2 = 1;
							continue;
						}
						case 7:
						{
							spr\u2077 spr_u2 = this.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("캄\uee86\ued88\uf88a", num))) as spr\u2077;
							num3 = 0;
							int num4 = spr_u2.ᜈ();
							num2 = 15;
							continue;
						}
						case 8:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_02AC;
							default:
								if (false)
								{
								}
								spr_u1A7C = this.CrossTable.ᜃ(spr_u1C3E.ᜈ(PdfNamedAction.b("햄", num)));
								num2 = 19;
								continue;
							}
							break;
						case 9:
							goto IL_03D6;
						case 10:
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("햄", num)))
							{
								goto IL_02AC;
							}
							goto IL_03D6;
						case 11:
							if (true)
							{
							}
							spr_u1A7C2 = this.CrossTable.ᜃ(spr_u1C3E.ᜈ(PdfNamedAction.b("햄", num)));
							num2 = 13;
							continue;
						case 12:
							goto IL_00E8;
						case 13:
							goto IL_02D9;
						case 14:
							goto IL_02D9;
						case 15:
							goto IL_00E8;
						case 16:
						{
							spr\u1C3E spr_u1C3E2;
							if (spr_u1C3E2.ᜆ(PdfNamedAction.b("햄", num)))
							{
								num2 = 0;
								continue;
							}
							num2 = 10;
							continue;
						}
						case 17:
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("햄", num)))
							{
								num2 = 11;
								continue;
							}
							spr_u1A7C2 = this.CrossTable.ᜃ(A_0.Page.Dictionary);
							num2 = 14;
							continue;
						case 18:
							if (spr_u1C3E4.ᜆ(PdfNamedAction.b("쒄\ue986\ue788\ue48a歷ﲎ", num)))
							{
								num2 = 20;
								continue;
							}
							goto IL_041E;
						case 19:
							goto IL_03D6;
						case 20:
						{
							spr\u2077 spr_u4 = this.CrossTable.ᜄ(spr_u1C3E4.ᜈ(PdfNamedAction.b("쒄\ue986\ue788\ue48a歷ﲎ", num))) as spr\u2077;
							spr\u1736 spr_u;
							spr_u4.ᜂ(spr_u);
							spr_u4.ᜇ();
							spr_u1C3E4.ᜁ(PdfNamedAction.b("쒄\ue986\ue788\ue48a歷ﲎ", num), spr_u4);
							num2 = 21;
							continue;
						}
						case 21:
							goto IL_041E;
						}
						break;
						IL_00E8:
						num2 = 3;
						continue;
						IL_02AC:
						num2 = 8;
						continue;
						IL_02D9:
						spr_u1C3E3 = this.CrossTable.ᜄ(spr_u1A7C2) as spr\u1C3E;
						num2 = 5;
						continue;
						IL_03D6:
						spr_u1C3E4 = this.CrossTable.ᜄ(spr_u1A7C) as spr\u1C3E;
						num2 = 18;
						continue;
						IL_041E:
						num3++;
						num2 = 12;
					}
				}
				return;
			}
		}

		// Token: 0x0600035F RID: 863 RVA: 0x0007EEDC File Offset: 0x0007DEDC
		internal void ᜂ(PdfField A_0)
		{
			int num = 5;
			for (;;)
			{
				spr\u1C3E spr_u1C3E = A_0.Dictionary;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
				{
					if (false)
					{
					}
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							spr\u2077 spr_u = this.ᜁ.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("좂\uec84\ue386愈", num))) as spr\u2077;
							spr_u.ᜆ();
							spr_u1C3E.ᜁ(PdfNamedAction.b("좂\uec84\ue386愈", num), spr_u);
							if (true)
							{
							}
							num2 = 1;
							continue;
						}
						case 1:
							return;
						case 2:
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("좂\uec84\ue386愈", num)))
							{
								num2 = 0;
								continue;
							}
							return;
						}
						break;
					}
					break;
				}
				}
			}
		}

		// Token: 0x06000360 RID: 864 RVA: 0x0007EFB0 File Offset: 0x0007DFB0
		internal override string GetCorrectName(string name)
		{
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					if (true)
					{
					}
					List<string> list = new List<string>();
					int num = 0;
					int num2 = 5;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00F6;
						case 1:
						{
							text = name;
							int num3 = 0;
							num2 = 7;
							continue;
						}
						case 2:
							goto IL_00B3;
						case 3:
							if (num >= this.FieldsWidget.Count)
							{
								num2 = 1;
								continue;
							}
							list.Add(this.FieldsWidget[num].Name);
							num++;
							num2 = 0;
							continue;
						case 4:
							return text;
						case 5:
							goto IL_00F6;
						case 6:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
							{
								if (false)
								{
								}
								if (list.IndexOf(text) == -1)
								{
									num2 = 4;
									continue;
								}
								int num3;
								text = name + num3;
								num3++;
								num2 = 2;
								continue;
							}
							}
							break;
						case 7:
							goto IL_00B3;
						}
						break;
						IL_00B3:
						num2 = 6;
						continue;
						IL_00F6:
						num2 = 3;
					}
				}
				return text;
			}
			}
		}

		/// <summary>
		/// Imports the data.
		/// </summary>
		/// <param name="fileName">Name of the file.</param>
		/// <param name="dataFormat">The data format.</param>
		// Token: 0x06000361 RID: 865 RVA: 0x0007F0E4 File Offset: 0x0007E0E4
		public void ImportData(string fileName, DataFormat dataFormat)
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
			this.ᜀ(fileName, dataFormat, false);
		}

		/// <summary>
		/// Imports the data.
		/// </summary>
		/// <param name="fileName">Name of the file.</param>
		/// <param name="dataFormat">The data format.</param>
		/// <param name="errorFlag">if it is error flag, set to <c>true</c>.</param>
		/// <returns></returns>
		// Token: 0x06000362 RID: 866 RVA: 0x0007F12C File Offset: 0x0007E12C
		public PdfFieldWidgetImportError[] ImportData(string fileName, DataFormat dataFormat, bool errorFlag)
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
			return this.ᜀ(fileName, dataFormat, errorFlag);
		}

		// Token: 0x06000363 RID: 867 RVA: 0x0007F174 File Offset: 0x0007E174
		private PdfFieldWidgetImportError[] ᜀ(string A_0, DataFormat A_1, bool A_2)
		{
			PdfFieldWidgetImportError[] array;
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
				FileStream fileStream = null;
				array = null;
				try
				{
					fileStream = new FileStream(A_0, FileMode.Open, FileAccess.Read, FileShare.Read);
					array = this.ᜀ(fileStream, A_1, A_2);
				}
				catch
				{
					throw;
				}
				finally
				{
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 1:
							goto IL_0086;
						case 2:
							fileStream.Close();
							num = 1;
							continue;
						}
						if (fileStream == null)
						{
							break;
						}
						num = 2;
					}
					IL_0086:;
				}
				break;
			}
			}
			return array;
		}

		// Token: 0x06000364 RID: 868 RVA: 0x0007F228 File Offset: 0x0007E228
		private PdfFieldWidgetImportError[] ᜀ(Stream A_0, DataFormat A_1, bool A_2)
		{
			for (;;)
			{
				IL_0000:
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0078;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0000;
						default:
							if (false)
							{
							}
							if (A_1 == DataFormat.Fdf)
							{
								num = 0;
								continue;
							}
							goto IL_0083;
						}
						break;
					case 3:
						goto IL_002B;
					}
					if (A_1 == DataFormat.Xml)
					{
						num = 3;
					}
					else
					{
						if (true)
						{
						}
						num = 1;
					}
				}
			}
			IL_002B:
			return this.ᜀ(A_0, A_2);
			IL_0078:
			return this.ImportDataFDF(A_0, A_2);
			IL_0083:
			return null;
		}

		/// <summary>
		/// Import form data from FDF file.
		/// </summary>
		/// <param name="stream">The FDF file stream</param>
		/// <param name="continueImportOnError">False if the import should stop on the first field that generates an error, or true if the import should ignore the error and continue with the next field.</param>
		/// <returns>Document form fields filled with data which are imported from FDF.</returns>
		// Token: 0x06000365 RID: 869 RVA: 0x0007F2BC File Offset: 0x0007E2BC
		public PdfFieldWidgetImportError[] ImportDataFDF(Stream stream, bool continueImportOnError)
		{
			int num = 13;
			switch (0)
			{
			default:
				for (;;)
				{
					spr\u239C spr_u239C = new spr\u239C(stream);
					spr_u239C.ᜀ(0L);
					string text = spr_u239C.ᜂ();
					int num2 = 35;
					for (;;)
					{
						IDictionaryEnumerator enumerator;
						Hashtable hashtable;
						string text3;
						switch (num2)
						{
						case 0:
							text = spr_u239C.ᜂ();
							num2 = 32;
							continue;
						case 1:
							try
							{
								num2 = 2;
								for (;;)
								{
									switch (num2)
									{
									case 0:
									{
										if (!enumerator.MoveNext())
										{
											num2 = 1;
											continue;
										}
										DictionaryEntry dictionaryEntry = (DictionaryEntry)enumerator.Current;
										num2 = 3;
										continue;
									}
									case 1:
										goto IL_07CD;
									case 3:
										try
										{
											for (;;)
											{
												DictionaryEntry dictionaryEntry;
												string text2 = dictionaryEntry.Key.ToString();
												PdfFieldWidget pdfFieldWidget = (PdfFieldWidget)this.FieldsWidget[text2];
												num2 = 1;
												for (;;)
												{
													switch (num2)
													{
													case 0:
														goto IL_07BB;
													case 1:
														if (pdfFieldWidget != null)
														{
															num2 = 2;
															continue;
														}
														goto IL_07B2;
													case 2:
														pdfFieldWidget.ᜅ(dictionaryEntry.Value.ToString());
														num2 = 3;
														continue;
													case 3:
														goto IL_07B2;
													}
													break;
													IL_07B2:
													num2 = 0;
												}
											}
											IL_07BB:
											break;
										}
										catch
										{
											if (!continueImportOnError)
											{
												throw;
											}
											break;
										}
										goto IL_07CD;
									case 4:
										goto IL_07D9;
									}
									IL_0721:
									num2 = 0;
									continue;
									goto IL_0721;
									IL_07CD:
									num2 = 4;
								}
								IL_07D9:
								goto IL_0867;
							}
							finally
							{
								for (;;)
								{
									IL_080F:
									IDisposable disposable = enumerator as IDisposable;
									num2 = 1;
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
												disposable.Dispose();
												goto IL_0837;
											case 1:
												if (disposable != null)
												{
													num2 = 0;
													continue;
												}
												goto IL_0842;
											case 2:
												goto IL_0840;
											}
											goto IL_080F;
										}
										IL_0837:
										num2 = 2;
									}
								}
								IL_0840:
								IL_0842:;
							}
							goto IL_0843;
						case 2:
							if (text.ToUpper() == PdfNamedAction.b("춊", num))
							{
								num2 = 26;
								continue;
							}
							goto IL_0692;
						case 3:
							if (text != PdfNamedAction.b("ꊊ", num))
							{
								num2 = 34;
								continue;
							}
							goto IL_04C4;
						case 4:
							goto IL_01DA;
						case 5:
							goto IL_0571;
						case 6:
							if (!(text != string.Empty))
							{
								num2 = 13;
								continue;
							}
							num2 = 29;
							continue;
						case 7:
							num2 = 6;
							continue;
						case 8:
							if (!(text != PdfNamedAction.b("떊", num)))
							{
								num2 = 48;
								continue;
							}
							text = spr_u239C.ᜂ();
							num2 = 10;
							continue;
						case 9:
							if (text != PdfNamedAction.b("떊", num))
							{
								num2 = 46;
								continue;
							}
							goto IL_04C4;
						case 10:
							if (text != PdfNamedAction.b("떊", num))
							{
								if (true)
								{
								}
								num2 = 53;
								continue;
							}
							goto IL_01DA;
						case 11:
							goto IL_03B6;
						case 12:
							text = spr_u239C.ᜂ();
							num2 = 36;
							continue;
						case 13:
							goto IL_025E;
						case 14:
							if (this.OnlyHexInString(text))
							{
								num2 = 38;
								continue;
							}
							hashtable.Add(text3, text);
							num2 = 41;
							continue;
						case 15:
							goto IL_02CD;
						case 16:
							if (text != PdfNamedAction.b("떊", num))
							{
								num2 = 45;
								continue;
							}
							goto IL_0571;
						case 17:
							if (text != PdfNamedAction.b("ꊊ", num))
							{
								num2 = 27;
								continue;
							}
							goto IL_03B6;
						case 18:
							num2 = 33;
							continue;
						case 19:
							if (!(text != PdfNamedAction.b("ꊊ", num)))
							{
								num2 = 30;
								continue;
							}
							text = spr_u239C.ᜂ();
							num2 = 47;
							continue;
						case 20:
							goto IL_0147;
						case 21:
							if (text != null)
							{
								num2 = 7;
								continue;
							}
							goto IL_025E;
						case 22:
							num2 = 14;
							continue;
						case 23:
							num2 = 17;
							continue;
						case 24:
							goto IL_02CD;
						case 25:
						{
							sprᡧ sprᡧ = new sprᡧ();
							byte[] array = sprᡧ.ᜆ(text);
							text3 = sprᡧ.ᜂ(array);
							num2 = 5;
							continue;
						}
						case 26:
							text = spr_u239C.ᜂ();
							num2 = 4;
							continue;
						case 27:
							num2 = 44;
							continue;
						case 28:
							if (text.ToUpper() == PdfNamedAction.b("\udd8a", num))
							{
								num2 = 12;
								continue;
							}
							goto IL_0147;
						case 29:
							if (text.ToUpper() == PdfNamedAction.b("\udf8a", num))
							{
								num2 = 39;
								continue;
							}
							goto IL_0571;
						case 30:
							goto IL_0571;
						case 31:
							goto IL_05F9;
						case 32:
							if (!text.StartsWith(PdfNamedAction.b("춊즌즎벐", num)))
							{
								num2 = 37;
								continue;
							}
							goto IL_0843;
						case 33:
							if (!(text != PdfNamedAction.b("ꊊ", num)))
							{
								num2 = 52;
								continue;
							}
							num2 = 40;
							continue;
						case 34:
							goto IL_05BF;
						case 35:
							if (text.StartsWith(PdfNamedAction.b("꺊", num)))
							{
								num2 = 0;
								continue;
							}
							goto IL_0843;
						case 36:
							goto IL_05F9;
						case 37:
							goto IL_033D;
						case 38:
						{
							sprᡧ sprᡧ2 = new sprᡧ();
							byte[] array2 = sprᡧ2.ᜆ(text);
							text = sprᡧ.ᜂ(array2);
							hashtable.Add(text3, text);
							num2 = 20;
							continue;
						}
						case 39:
							text = spr_u239C.ᜂ();
							num2 = 11;
							continue;
						case 40:
							if (!(text == PdfNamedAction.b("ꒊ", num)))
							{
								num2 = 49;
								continue;
							}
							goto IL_05BF;
						case 41:
							goto IL_04C4;
						case 42:
							goto IL_01DA;
						case 43:
							if (text != PdfNamedAction.b("떊", num))
							{
								num2 = 18;
								continue;
							}
							goto IL_0147;
						case 44:
							if (this.OnlyHexInString(text))
							{
								num2 = 25;
								continue;
							}
							text3 = text;
							num2 = 51;
							continue;
						case 45:
							num2 = 19;
							continue;
						case 46:
							num2 = 50;
							continue;
						case 47:
							if (text != PdfNamedAction.b("떊", num))
							{
								num2 = 23;
								continue;
							}
							goto IL_03B6;
						case 48:
							goto IL_0692;
						case 49:
							num2 = 3;
							continue;
						case 50:
							if (text != PdfNamedAction.b("ꊊ", num))
							{
								num2 = 22;
								continue;
							}
							goto IL_04C4;
						case 51:
							goto IL_03B6;
						case 52:
							goto IL_0147;
						case 53:
						{
							sprᡧ sprᡧ3 = new sprᡧ();
							byte[] array3 = sprᡧ3.ᜆ(text);
							sprᡧ.ᜂ(array3);
							num2 = 42;
							continue;
						}
						}
						break;
						IL_0147:
						num2 = 2;
						continue;
						IL_01DA:
						num2 = 8;
						continue;
						IL_025E:
						enumerator = hashtable.GetEnumerator();
						num2 = 1;
						continue;
						IL_02CD:
						num2 = 21;
						continue;
						IL_03B6:
						num2 = 16;
						continue;
						IL_04C4:
						text = spr_u239C.ᜂ();
						num2 = 31;
						continue;
						IL_0571:
						num2 = 28;
						continue;
						IL_05BF:
						text = spr_u239C.ᜂ();
						num2 = 9;
						continue;
						IL_05F9:
						num2 = 43;
						continue;
						IL_0692:
						Console.WriteLine(text.ToString() + PdfNamedAction.b("膊", num));
						text = spr_u239C.ᜂ();
						num2 = 24;
						continue;
						IL_0843:
						hashtable = new Hashtable();
						text3 = "";
						text = spr_u239C.ᜂ();
						num2 = 15;
					}
				}
				IL_033D:
				throw new Exception(PdfNamedAction.b("\udf8a\ue58c\uea8e놐\ue092杖\ue296\ueb98\uf89a\uf89c뾞좠킢薤즦욨\udfaa趬캮醰얲풴\udbb6킸\udfba鶼料藀藂\ue5c4ꇆꃈꟊ\ua8cc\uefce돐뛒뛔뛖곘\ua8da룜\uffde裠韢엤菦蛨軪黬쿮鿰鳲致ퟶ諸迺鳼跾甀⌂爄渆紈挊⼌⨎圐園匔㨖㬘", num));
				IL_0867:
				return null;
			}
		}

		/// <summary>
		/// Sets/Resets the form field highlight option.
		/// </summary>
		// Token: 0x06000366 RID: 870 RVA: 0x0007FB50 File Offset: 0x0007EB50
		public void HighlightFields(bool highlight)
		{
			int num = 3;
			spr\u1C3E spr_u1C3E;
			for (;;)
			{
				IL_004F:
				spr_u1C3E = new spr\u1C3E();
				spr_u1C3E.ᜀ(PdfNamedAction.b("햀廒\uf584\ue286", num), new spr\u2017(PdfNamedAction.b("삀\ue082\uf184\uee86\ue688\ue58a", num)));
				spr_u1C3E.ᜀ(PdfNamedAction.b("튀", num), new spr\u2017(PdfNamedAction.b("쮀\ue282\uf384\ue686\uda88\ue88aﾌ\ue68e\ue190\ue792", num)));
				int num2 = 3;
				for (;;)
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
						switch (num2)
						{
						case 0:
							goto IL_00F0;
						case 1:
							spr_u1C3E.ᜀ(PdfNamedAction.b("쮀킂", num), new sprᡧ(PdfNamedAction.b("\ue080\uf382\uf584ꦆﮈﺊ\ue38cﮎ\uf890ﺒ\uf094\udf96\uf098ﲚ\uf59c\uf39e좠쒢춤펦覨險趬\udbae쎰욲킴貶", num)));
							num2 = 2;
							continue;
						case 2:
							goto IL_0124;
						case 3:
							goto IL_00AE;
						}
						goto IL_004F;
					}
					IL_00AE:
					if (highlight)
					{
						num2 = 1;
					}
					else
					{
						spr_u1C3E.ᜀ(PdfNamedAction.b("쮀킂", num), new sprᡧ(PdfNamedAction.b("\ue080\uf382\uf584ꦆﮈﺊ\ue38cﮎ\uf890ﺒ\uf094\udf96\uf098ﲚ\uf59c\uf39e좠쒢춤펦覨險趬즮킰\udfb2운튶芸", num)));
						num2 = 0;
					}
				}
			}
			IL_00F0:
			IL_0124:
			this.CrossTable.ᜍ().Catalog.ᜀ(PdfNamedAction.b("캀\uf382\ue084\ue986좈\ue88a歷\ue68eﺐﶒ", num), spr_u1C3E);
			this.CrossTable.ᜍ().Catalog.\u1718();
		}

		/// <summary>
		/// Called when [hex in string].
		/// </summary>
		/// <param name="test">The test.</param>
		/// <returns></returns>
		// Token: 0x06000367 RID: 871 RVA: 0x0007FCBC File Offset: 0x0007ECBC
		public bool OnlyHexInString(string test)
		{
			int num = 6;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return Regex.IsMatch(test, PdfNamedAction.b("\ud883입풇\ue889힋뺍붏ꮑ\uf593뮕ﺗ\udb99놛\ud89dﶟ覡\uf8a3쒥\uf4a7\uf0a9", num));
		}

		// Token: 0x06000368 RID: 872 RVA: 0x0007FD14 File Offset: 0x0007ED14
		private PdfFieldWidgetImportError[] ᜀ(Stream A_0, bool A_1)
		{
			int num = 2;
			if (true)
			{
			}
			ArrayList arrayList;
			for (;;)
			{
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.Load(A_0);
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
					IL_0064:
					if (xmlDocument.DocumentElement.LocalName.ToUpper() != PdfNamedAction.b("\ue67f\ueb81\ue183\uea85\uec87黎", num).ToUpper())
					{
						num2 = 3;
						continue;
					}
					arrayList = new ArrayList();
					this.ᜀ(xmlDocument.DocumentElement.ChildNodes, A_1, arrayList);
					num2 = 1;
					continue;
					IL_0033:
					if (false)
					{
					}
					switch (num2)
					{
					case 0:
						goto IL_00D4;
					case 1:
						if (arrayList.Count == 0)
						{
							num2 = 0;
							continue;
						}
						goto IL_00EA;
					case 2:
						goto IL_0064;
					case 3:
						goto IL_0099;
					}
					break;
				}
			}
			IL_0099:
			throw new ArgumentException(PdfNamedAction.b("푿\uea81\ue183ꚅ킇잉삋꺍\uf68f\ufd91\ue693ﮕ뢗ﺙﶛ\uea9d솟芡힣튥\udaa7쾩춫쎭邯\udbb1잳隵횷햹좻麽뚿ꏁ\ua8c3꿅곇", num));
			IL_00D4:
			return null;
			IL_00EA:
			return (PdfFieldWidgetImportError[])arrayList.ToArray(typeof(PdfFieldWidgetImportError));
		}

		// Token: 0x06000369 RID: 873 RVA: 0x0007FE20 File Offset: 0x0007EE20
		private void ᜀ(XmlNodeList A_0, bool A_1, ArrayList A_2)
		{
			int num = 7;
			switch (0)
			{
			default:
				for (;;)
				{
					int num2 = 0;
					int num3 = 5;
					for (;;)
					{
						XmlText xmlText;
						string text;
						XmlNode xmlNode;
						switch (num3)
						{
						case 0:
							if (xmlText != null)
							{
								num3 = 13;
								continue;
							}
							goto IL_0074;
						case 1:
							this.ᜀ(A_0[num2].ChildNodes, A_1, A_2);
							num3 = 4;
							continue;
						case 2:
							if (A_0[num2].ChildNodes != null)
							{
								num3 = 1;
								continue;
							}
							goto IL_0105;
						case 3:
							return;
						case 4:
							goto IL_0105;
						case 5:
							goto IL_013A;
						case 6:
							if (num2 >= A_0.Count)
							{
								num3 = 3;
								continue;
							}
							goto IL_027D;
						case 7:
							try
							{
								for (;;)
								{
									PdfFieldWidget pdfFieldWidget = (PdfFieldWidget)this.FieldsWidget[text];
									num3 = 0;
									for (;;)
									{
										switch (num3)
										{
										case 0:
											if (pdfFieldWidget != null)
											{
												num3 = 2;
												continue;
											}
											goto IL_024D;
										case 1:
											goto IL_0256;
										case 2:
										{
											string data;
											pdfFieldWidget.ᜅ(data);
											num3 = 3;
											continue;
										}
										case 3:
											goto IL_024D;
										}
										break;
										IL_024D:
										num3 = 1;
									}
								}
								IL_0256:
								goto IL_0074;
							}
							catch (Exception ex)
							{
								if (!A_1)
								{
									throw;
								}
								PdfFieldWidget pdfFieldWidget;
								PdfFieldWidgetImportError pdfFieldWidgetImportError = new PdfFieldWidgetImportError(pdfFieldWidget, ex);
								A_2.Add(pdfFieldWidgetImportError);
								goto IL_0074;
							}
							goto IL_027D;
						case 8:
							goto IL_013A;
						case 9:
							goto IL_0163;
						case 10:
							goto IL_0163;
						case 11:
							if (true)
							{
							}
							if (text.Length > 0)
							{
								num3 = 16;
								continue;
							}
							goto IL_02AD;
						case 12:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01A8;
							default:
							{
								if (false)
								{
								}
								PdfFieldWidget pdfFieldWidget = null;
								num3 = 7;
								continue;
							}
							}
							break;
						case 13:
						{
							string data = xmlText.Data;
							xmlNode = xmlText.ParentNode;
							text = "";
							num3 = 9;
							continue;
						}
						case 14:
							if (!(xmlNode.LocalName.ToUpper() != PdfNamedAction.b("\ue384\uee86\uec88\ue78a\ue98cﲎ", num).ToUpper()))
							{
								num3 = 12;
								continue;
							}
							num3 = 11;
							continue;
						case 15:
							goto IL_02AD;
						case 16:
							goto IL_01A8;
						}
						break;
						IL_0074:
						num3 = 2;
						continue;
						IL_0105:
						num2++;
						num3 = 8;
						continue;
						IL_013A:
						num3 = 6;
						continue;
						IL_0163:
						num3 = 14;
						continue;
						IL_01A8:
						text = PdfNamedAction.b("ꮄ", num) + text;
						num3 = 15;
						continue;
						IL_027D:
						xmlText = A_0[num2] as XmlText;
						num3 = 0;
						continue;
						IL_02AD:
						text = xmlNode.LocalName + text;
						xmlNode = xmlNode.ParentNode;
						num3 = 10;
					}
				}
				return;
			}
		}

		/// <summary>
		/// Imports XFDF Data
		/// </summary>
		/// <param name="fileName"></param>
		// Token: 0x0600036A RID: 874 RVA: 0x00080114 File Offset: 0x0007F114
		public void ImportDataXFDF(string fileName)
		{
			int num = 9;
			switch (0)
			{
			default:
			{
				int num3;
				XmlNodeList elementsByTagName;
				string[] array;
				string[] array2;
				XmlNodeList elementsByTagName2;
				Stream stream;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
				{
					IL_00B5:
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (true)
							{
							}
							goto IL_00C0;
						case 1:
						{
							if (num3 >= elementsByTagName.Count)
							{
								num2 = 2;
								continue;
							}
							array[num3] = elementsByTagName[num3].Attributes[PdfNamedAction.b("\ue986\ue888\ue68a\ue88c", num)].Value;
							PdfFieldWidget pdfFieldWidget = (PdfFieldWidget)this.FieldsWidget[array[num3]];
							array2[num3] = elementsByTagName2[num3].InnerText;
							pdfFieldWidget.ᜅ(array2[num3]);
							num3++;
							num2 = 0;
							continue;
						}
						case 2:
							goto IL_00E2;
						case 3:
							goto IL_00C0;
						}
						goto IL_0056;
						IL_00C0:
						num2 = 1;
					}
					IL_00E2:
					stream.Dispose();
					return;
				}
				default:
					if (false)
					{
					}
					break;
				}
				IL_0056:
				stream = new FileStream(fileName, FileMode.Open);
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.Load(stream);
				elementsByTagName = xmlDocument.GetElementsByTagName(PdfNamedAction.b("\ue186\ue088\uee8a\ue18c\ueb8e", num));
				elementsByTagName2 = xmlDocument.GetElementsByTagName(PdfNamedAction.b("\uf186\ue888\ue78a\uf88c\uea8e", num));
				array = new string[elementsByTagName.Count];
				array2 = new string[elementsByTagName2.Count];
				num3 = 0;
				goto IL_00B5;
			}
			}
		}

		// Token: 0x040004D4 RID: 1236
		private new PdfFormFieldWidgetCollection ᜀ;

		// Token: 0x040004D5 RID: 1237
		private spr\u202B ᜁ;

		// Token: 0x040004D6 RID: 1238
		private List<spr\u1C3E> ᜂ;

		// Token: 0x040004D7 RID: 1239
		private new bool ᜃ;

		// Token: 0x040004D8 RID: 1240
		private new bool ᜄ;

		// Token: 0x02000077 RID: 119
		private new class ᜀ
		{
			// Token: 0x06000389 RID: 905 RVA: 0x00081534 File Offset: 0x00080534
			internal spr\u2077 ᜁ()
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

			// Token: 0x0600038A RID: 906 RVA: 0x00081578 File Offset: 0x00080578
			internal void ᜀ(spr\u2077 A_0)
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
				this.ᜁ = A_0;
			}

			// Token: 0x0600038B RID: 907 RVA: 0x000815BC File Offset: 0x000805BC
			internal int ᜀ()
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
				return this.ᜀ;
			}

			// Token: 0x0600038C RID: 908 RVA: 0x00081600 File Offset: 0x00080600
			internal void ᜀ(int A_0)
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
				this.ᜀ = A_0;
			}

			// Token: 0x0600038D RID: 909 RVA: 0x00081644 File Offset: 0x00080644
			internal ᜀ(spr\u2077 A_0, int A_1)
			{
				this.ᜁ = A_0;
				this.ᜀ = A_1;
			}

			// Token: 0x040004E8 RID: 1256
			private int ᜀ;

			// Token: 0x040004E9 RID: 1257
			private spr\u2077 ᜁ;
		}
	}
}
