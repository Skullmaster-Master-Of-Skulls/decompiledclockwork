using System;
using System.ComponentModel;
using System.Drawing.Design;
using Spire.DataExport.CollectionEditors;
using Spire.DataExport.Collections;
using Spire.DataExport.Utils;

namespace Spire.DataExport.Common
{
	/// <summary>
	///
	/// </summary>
	// Token: 0x0200015F RID: 351
	public abstract class AdvancedTextExport : TextExport
	{
		// Token: 0x060008E8 RID: 2280 RVA: 0x00058A78 File Offset: 0x00057A78
		protected override void SaveProperties(XMLFile File)
		{
			int num = 5;
			for (;;)
			{
				base.SaveProperties(File);
				File.RemoveSection(HyperlinksCollectionEditor.b("椠昢搤挦氨礪", num));
				int num2 = 0;
				int num3 = 1;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_0140;
					case 1:
						goto IL_0060;
					case 2:
						if (num2 >= this.Header.Count)
						{
							num3 = 6;
							continue;
						}
						File.WriteValue(HyperlinksCollectionEditor.b("椠昢搤挦氨礪", num), string.Format(HyperlinksCollectionEditor.b("娠ጢ堤尦ᠨ嘪", num), HyperlinksCollectionEditor.b("䴠䨢䬤䈦", num), num2), this.Header[num2]);
						num2++;
						num3 = 5;
						continue;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0060;
						default:
						{
							if (false)
							{
							}
							int num4;
							if (num4 >= this.Footer.Count)
							{
								num3 = 4;
								continue;
							}
							File.WriteValue(HyperlinksCollectionEditor.b("朠氢樤猦氨礪", num), string.Format(HyperlinksCollectionEditor.b("娠ጢ堤尦ᠨ嘪", num), HyperlinksCollectionEditor.b("䴠䨢䬤䈦", num), num4), this.Footer[num4]);
							num4++;
							if (true)
							{
							}
							num3 = 7;
							continue;
						}
						}
						break;
					case 4:
						return;
					case 5:
						goto IL_0185;
					case 6:
					{
						File.RemoveSection(HyperlinksCollectionEditor.b("朠氢樤猦氨礪", num));
						int num4 = 0;
						num3 = 0;
						continue;
					}
					case 7:
						goto IL_0140;
					}
					break;
					IL_0140:
					num3 = 3;
					continue;
					IL_0185:
					num3 = 2;
					continue;
					IL_0060:
					goto IL_0185;
				}
			}
		}

		// Token: 0x060008E9 RID: 2281 RVA: 0x00058C38 File Offset: 0x00057C38
		protected override void LoadProperties(XMLFile File)
		{
			int num = 9;
			for (;;)
			{
				base.LoadProperties(File);
				Array array = null;
				this.Header.Clear();
				File.ReadValues(HyperlinksCollectionEditor.b("洤戦栨漪栬紮", num), ref array);
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						int num3;
						if (num3 >= this.Header.Count)
						{
							goto IL_0205;
						}
						this.Header[num3] = File.ReadValue(HyperlinksCollectionEditor.b("洤戦栨漪栬紮", num), this.Header[num3], string.Empty);
						num3++;
						num2 = 10;
						continue;
					}
					case 1:
					{
						this.Header.SetStrings(array as string[]);
						int num3 = 0;
						num2 = 9;
						continue;
					}
					case 2:
						goto IL_00B0;
					case 3:
						goto IL_015B;
					case 4:
					{
						int num4;
						if (num4 >= this.Footer.Count)
						{
							num2 = 11;
							continue;
						}
						this.Footer[num4] = File.ReadValue(HyperlinksCollectionEditor.b("挤栦昨缪栬紮", num), this.Footer[num4], string.Empty);
						num4++;
						num2 = 3;
						continue;
					}
					case 5:
						if (array != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_00B0;
					case 6:
						goto IL_015B;
					case 7:
						if (array != null)
						{
							num2 = 8;
							continue;
						}
						return;
					case 8:
					{
						this.Footer.SetStrings(array as string[]);
						int num4 = 0;
						num2 = 6;
						continue;
					}
					case 9:
						goto IL_01E9;
					case 10:
						goto IL_01E9;
					case 11:
						return;
					}
					break;
					IL_00B0:
					if (true)
					{
					}
					this.Footer.Clear();
					File.ReadValues(HyperlinksCollectionEditor.b("挤栦昨缪栬紮", num), ref array);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0205:
						num2 = 2;
						continue;
					default:
						if (false)
						{
						}
						num2 = 7;
						continue;
					}
					IL_015B:
					num2 = 4;
					continue;
					IL_01E9:
					num2 = 0;
				}
			}
		}

		/// <summary>
		/// Gets or sets the text placed before the exproted data.
		/// </summary>
		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060008EA RID: 2282 RVA: 0x00058E5C File Offset: 0x00057E5C
		// (set) Token: 0x060008EB RID: 2283 RVA: 0x00058EA0 File Offset: 0x00057EA0
		[Editor("System.Windows.Forms.Design.StringCollectionEditor, System.Design", typeof(UITypeEditor))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Browsable(true)]
		public new StringListCollection Header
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
				return base.Header;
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
				base.Header = value;
			}
		}

		/// <summary>
		/// Gets or sets the text placed after the exproted data.
		/// </summary>
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060008EC RID: 2284 RVA: 0x00058EE4 File Offset: 0x00057EE4
		// (set) Token: 0x060008ED RID: 2285 RVA: 0x00058F28 File Offset: 0x00057F28
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Browsable(true)]
		[Editor("System.Windows.Forms.Design.StringCollectionEditor, System.Design", typeof(UITypeEditor))]
		public new StringListCollection Footer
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
				return base.Footer;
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
				base.Footer = value;
			}
		}
	}
}
