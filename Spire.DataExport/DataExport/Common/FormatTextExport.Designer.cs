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
	// Token: 0x02000160 RID: 352
	public abstract class FormatTextExport : AdvancedTextExport
	{
		// Token: 0x060008EF RID: 2287 RVA: 0x00058F80 File Offset: 0x00057F80
		protected override void SaveProperties(XMLFile File)
		{
			int num = 13;
			for (;;)
			{
				base.SaveProperties(File);
				File.WriteValue(HyperlinksCollectionEditor.b("渨渪挬樮挰爲礴", num), HyperlinksCollectionEditor.b("栨䜪䄬䀮䘰朲尴䌶唸帺丼", num), this.AddTitles.ToString());
				File.RemoveSection(HyperlinksCollectionEditor.b("紨截礬挮琰怲", num));
				int num2 = 0;
				int num3 = 0;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_0331;
					case 1:
					{
						int num4;
						if (num4 >= this.CustomFormats.Count)
						{
							goto IL_0324;
						}
						File.WriteValue(HyperlinksCollectionEditor.b("樨縪縬笮縰縲樴然瘸椺瀼績ᕀ၂", num), string.Format(HyperlinksCollectionEditor.b("刨ᬪ倬吮0串", num), HyperlinksCollectionEditor.b("䔨䈪䌬䨮", num), num4), this.CustomFormats[num4]);
						num4++;
						if (true)
						{
						}
						num3 = 7;
						continue;
					}
					case 2:
						goto IL_0331;
					case 3:
						if (num2 >= this.Titles.Count)
						{
							num3 = 5;
							continue;
						}
						File.WriteValue(HyperlinksCollectionEditor.b("紨截礬挮琰怲", num), string.Format(HyperlinksCollectionEditor.b("刨ᬪ倬吮0串", num), HyperlinksCollectionEditor.b("䔨䈪䌬䨮", num), num2), this.Titles[num2]);
						num2++;
						num3 = 2;
						continue;
					case 4:
						goto IL_0308;
					case 5:
					{
						File.WriteValue(HyperlinksCollectionEditor.b("漨搪缬戮瀰朲昴", num), HyperlinksCollectionEditor.b("怨䔪夬䨮嘰嘲䜴", num), this.DataFormats.Integer);
						File.WriteValue(HyperlinksCollectionEditor.b("漨搪缬戮瀰朲昴", num), HyperlinksCollectionEditor.b("漨䜪䈬丮䔰", num), this.DataFormats.Float);
						File.WriteValue(HyperlinksCollectionEditor.b("漨搪缬戮瀰朲昴", num), HyperlinksCollectionEditor.b("紨䈪䀬䨮", num), this.DataFormats.Time);
						File.WriteValue(HyperlinksCollectionEditor.b("漨搪缬戮瀰朲昴", num), HyperlinksCollectionEditor.b("洨䨪夬䨮攰娲場制", num), this.DataFormats.DateTime);
						File.WriteValue(HyperlinksCollectionEditor.b("漨搪缬戮瀰朲昴", num), HyperlinksCollectionEditor.b("樨帪弬崮吰崲嘴丶", num), this.DataFormats.Currency);
						File.WriteValue(HyperlinksCollectionEditor.b("漨搪缬戮瀰朲昴", num), HyperlinksCollectionEditor.b("欨䐪䈬䌮吰刲嬴挶䬸为堼", num), this.DataFormats.BooleanTrue);
						File.WriteValue(HyperlinksCollectionEditor.b("漨搪缬戮瀰朲昴", num), HyperlinksCollectionEditor.b("欨䐪䈬䌮吰刲嬴然堸场丼娾", num), this.DataFormats.BooleanFalse);
						File.WriteValue(HyperlinksCollectionEditor.b("漨搪缬戮瀰朲昴", num), HyperlinksCollectionEditor.b("木帪䄬䌮戰䜲䜴帶圸尺", num), this.DataFormats.NullString);
						File.WriteValue(HyperlinksCollectionEditor.b("漨搪缬戮瀰朲昴", num), HyperlinksCollectionEditor.b("樨帪䄬嬮䐰䄲倴礶堸嘺堼", num), this.DataFormats.CultureName);
						File.RemoveSection(HyperlinksCollectionEditor.b("樨縪縬笮縰縲樴然瘸椺瀼績ᕀ၂", num));
						int num4 = 0;
						num3 = 4;
						continue;
					}
					case 6:
						return;
					case 7:
						goto IL_0308;
					}
					break;
					IL_0308:
					num3 = 1;
					continue;
					IL_0324:
					num3 = 6;
					continue;
					IL_0331:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0324;
					default:
						if (false)
						{
						}
						num3 = 3;
						break;
					}
				}
			}
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x00059308 File Offset: 0x00058308
		protected override void LoadProperties(XMLFile File)
		{
			int num = 9;
			switch (0)
			{
			default:
				for (;;)
				{
					base.LoadProperties(File);
					this.AddTitles = Convert.ToBoolean(File.ReadValue(HyperlinksCollectionEditor.b("戤戦木渪缬渮細", num), HyperlinksCollectionEditor.b("搤䬦䔨䐪娬笮堰䜲头制䨸", num), this.AddTitles.ToString()));
					Array array = null;
					this.Titles.Clear();
					File.ReadValues(HyperlinksCollectionEditor.b("焤渦紨未栬簮", num), ref array);
					int num2 = 9;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_043B;
						case 1:
						{
							this.CustomFormats.SetStrings(array as string[]);
							int num3 = 0;
							num2 = 7;
							continue;
						}
						case 2:
							goto IL_0464;
						case 3:
							goto IL_0383;
						case 4:
							goto IL_043B;
						case 5:
							return;
						case 6:
						{
							int num3;
							if (num3 >= this.CustomFormats.Count)
							{
								num2 = 5;
								continue;
							}
							this.CustomFormats[num3] = File.ReadValue(HyperlinksCollectionEditor.b("昤爦稨缪戬戮渰甲稴收琸稺椼氾", num), this.CustomFormats[num3], string.Empty);
							num3++;
							num2 = 3;
							continue;
						}
						case 7:
							goto IL_0383;
						case 8:
							if (array != null)
							{
								num2 = 1;
								continue;
							}
							return;
						case 9:
							if (array != null)
							{
								num2 = 11;
								continue;
							}
							goto IL_00F9;
						case 10:
						{
							int num4;
							if (num4 >= this.Titles.Count)
							{
								num2 = 2;
								continue;
							}
							this.Titles[num4] = File.ReadValue(HyperlinksCollectionEditor.b("焤渦紨未栬簮", num), this.Titles[num4], string.Empty);
							num4++;
							num2 = 4;
							continue;
						}
						case 11:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0464;
							default:
							{
								if (false)
								{
								}
								this.Titles.SetStrings(array as string[]);
								int num4 = 0;
								num2 = 0;
								continue;
							}
							}
							break;
						}
						break;
						IL_00F9:
						if (true)
						{
						}
						this.DataFormats.Integer = File.ReadValue(HyperlinksCollectionEditor.b("挤栦笨昪氬笮戰", num), HyperlinksCollectionEditor.b("氤䤦崨个䨬䨮䌰", num), this.DataFormats.Integer);
						this.DataFormats.Float = File.ReadValue(HyperlinksCollectionEditor.b("挤栦笨昪氬笮戰", num), HyperlinksCollectionEditor.b("挤䬦䘨䨪夬", num), this.DataFormats.Float);
						this.DataFormats.Time = File.ReadValue(HyperlinksCollectionEditor.b("挤栦笨昪氬笮戰", num), HyperlinksCollectionEditor.b("焤並䐨个", num), this.DataFormats.Time);
						this.DataFormats.DateTime = File.ReadValue(HyperlinksCollectionEditor.b("挤栦笨昪氬笮戰", num), HyperlinksCollectionEditor.b("愤䘦崨个礬䘮尰嘲", num), this.DataFormats.DateTime);
						this.DataFormats.Currency = File.ReadValue(HyperlinksCollectionEditor.b("挤栦笨昪氬笮戰", num), HyperlinksCollectionEditor.b("昤刦嬨太䠬䄮到䨲", num), this.DataFormats.Currency);
						this.DataFormats.BooleanTrue = File.ReadValue(HyperlinksCollectionEditor.b("挤栦笨昪氬笮戰", num), HyperlinksCollectionEditor.b("朤䠦䘨䜪䠬丮弰朲䜴䈶尸", num), this.DataFormats.BooleanTrue);
						this.DataFormats.BooleanFalse = File.ReadValue(HyperlinksCollectionEditor.b("挤栦笨昪氬笮戰", num), HyperlinksCollectionEditor.b("朤䠦䘨䜪䠬丮弰甲吴嬶䨸帺", num), this.DataFormats.BooleanFalse);
						this.DataFormats.NullString = File.ReadValue(HyperlinksCollectionEditor.b("挤栦笨昪氬笮戰", num), HyperlinksCollectionEditor.b("欤刦䔨䜪縬嬮䌰娲嬴倶", num), this.DataFormats.NullString);
						this.DataFormats.CultureName = File.ReadValue(HyperlinksCollectionEditor.b("挤栦笨昪氬笮戰", num), HyperlinksCollectionEditor.b("昤刦䔨弪堬崮吰紲吴娶尸", num), this.DataFormats.CultureName);
						this.CustomFormats.Clear();
						File.ReadValues(HyperlinksCollectionEditor.b("昤爦稨缪戬戮渰甲稴收琸稺椼氾", num), ref array);
						num2 = 8;
						continue;
						IL_0464:
						goto IL_00F9;
						IL_0383:
						num2 = 6;
						continue;
						IL_043B:
						num2 = 10;
					}
				}
				return;
			}
		}

		/// <summary>
		/// Gets of sets titles are added in the result file.
		/// </summary>
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060008F1 RID: 2289 RVA: 0x00059780 File Offset: 0x00058780
		// (set) Token: 0x060008F2 RID: 2290 RVA: 0x000597C4 File Offset: 0x000587C4
		[DefaultValue(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		public new bool AddTitles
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
				return base.AddTitles;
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
				base.AddTitles = value;
			}
		}

		/// <summary>
		/// Gets or sets the column titles in the result file.
		/// </summary>
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060008F3 RID: 2291 RVA: 0x00059808 File Offset: 0x00058808
		// (set) Token: 0x060008F4 RID: 2292 RVA: 0x0005984C File Offset: 0x0005884C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Editor("System.Windows.Forms.Design.StringCollectionEditor, System.Design", typeof(UITypeEditor))]
		[Browsable(true)]
		public new StringListCollection Titles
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
				return base.Titles;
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
				base.Titles = value;
			}
		}

		/// <summary>
		/// Gets or sets data format for data exported.
		/// </summary>
		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060008F5 RID: 2293 RVA: 0x00059890 File Offset: 0x00058890
		// (set) Token: 0x060008F6 RID: 2294 RVA: 0x000598D4 File Offset: 0x000588D4
		[Browsable(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		public new FormatsExport DataFormats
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
				return base.DataFormats;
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
				base.DataFormats = value;
			}
		}

		/// <summary>
		/// Gets or sets a special format for data exported.
		/// </summary>
		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060008F7 RID: 2295 RVA: 0x00059918 File Offset: 0x00058918
		// (set) Token: 0x060008F8 RID: 2296 RVA: 0x0005995C File Offset: 0x0005895C
		[Browsable(true)]
		[Editor("System.Windows.Forms.Design.StringCollectionEditor, System.Design", typeof(UITypeEditor))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public new StringListCollection CustomFormats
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
				return base.CustomFormats;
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
				base.CustomFormats = value;
			}
		}
	}
}
