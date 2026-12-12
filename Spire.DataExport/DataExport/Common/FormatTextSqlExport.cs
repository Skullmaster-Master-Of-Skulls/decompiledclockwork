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
	// Token: 0x0200016B RID: 363
	public abstract class FormatTextSqlExport : AdvancedTextExport
	{
		// Token: 0x06000987 RID: 2439 RVA: 0x00060B90 File Offset: 0x0005FB90
		protected override void SaveProperties(XMLFile File)
		{
			int num = 12;
			for (;;)
			{
				base.SaveProperties(File);
				File.WriteValue(HyperlinksCollectionEditor.b("渧攩縫挭焯昱朳", num), HyperlinksCollectionEditor.b("愧䐩堫䬭圯圱䘳", num), this.DataFormats.Integer);
				File.WriteValue(HyperlinksCollectionEditor.b("渧攩縫挭焯昱朳", num), HyperlinksCollectionEditor.b("渧䘩䌫伭䐯", num), this.DataFormats.Float);
				File.WriteValue(HyperlinksCollectionEditor.b("渧攩縫挭焯昱朳", num), HyperlinksCollectionEditor.b("簧䌩䄫䬭", num), this.DataFormats.Time);
				File.WriteValue(HyperlinksCollectionEditor.b("渧攩縫挭焯昱朳", num), HyperlinksCollectionEditor.b("氧䬩堫䬭搯嬱夳匵", num), this.DataFormats.DateTime);
				File.WriteValue(HyperlinksCollectionEditor.b("渧攩縫挭焯昱朳", num), HyperlinksCollectionEditor.b("欧弩師尭唯就圳伵", num), this.DataFormats.Currency);
				File.WriteValue(HyperlinksCollectionEditor.b("渧攩縫挭焯昱朳", num), HyperlinksCollectionEditor.b("樧䔩䌫䈭唯匱娳戵䨷伹夻", num), this.DataFormats.BooleanTrue);
				File.WriteValue(HyperlinksCollectionEditor.b("渧攩縫挭焯昱朳", num), HyperlinksCollectionEditor.b("樧䔩䌫䈭唯匱娳瀵夷嘹伻嬽", num), this.DataFormats.BooleanFalse);
				File.WriteValue(HyperlinksCollectionEditor.b("渧攩縫挭焯昱朳", num), HyperlinksCollectionEditor.b("昧弩䀫䈭振䘱䘳張嘷崹", num), this.DataFormats.NullString);
				File.RemoveSection(HyperlinksCollectionEditor.b("欧缩缫稭缯缱欳瀵眷根焻缽ᐿᅁ", num));
				int num2 = 0;
				int num3 = 2;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_01BB;
					case 1:
						return;
					case 2:
						if (true)
						{
						}
						goto IL_01BB;
					case 3:
						if (num2 >= this.CustomFormats.Count)
						{
							num3 = 1;
							continue;
						}
						File.WriteValue(HyperlinksCollectionEditor.b("欧缩缫稭缯缱欳瀵眷根焻缽ᐿᅁ", num), string.Format(HyperlinksCollectionEditor.b("匧ᨩ儫唭į伱", num), HyperlinksCollectionEditor.b("䐧䌩䈫䬭", num), num2), this.CustomFormats[num2]);
						num2++;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							if (false)
							{
							}
							num3 = 0;
							continue;
						}
						break;
					}
					break;
					IL_01BB:
					num3 = 3;
				}
			}
		}

		// Token: 0x06000988 RID: 2440 RVA: 0x00060E00 File Offset: 0x0005FE00
		protected override void LoadProperties(XMLFile File)
		{
			int num = 13;
			for (;;)
			{
				base.LoadProperties(File);
				this.DataFormats.Integer = File.ReadValue(HyperlinksCollectionEditor.b("漨搪缬戮瀰朲昴", num), HyperlinksCollectionEditor.b("怨䔪夬䨮嘰嘲䜴", num), this.DataFormats.Integer);
				this.DataFormats.Float = File.ReadValue(HyperlinksCollectionEditor.b("漨搪缬戮瀰朲昴", num), HyperlinksCollectionEditor.b("漨䜪䈬丮䔰", num), this.DataFormats.Float);
				this.DataFormats.Time = File.ReadValue(HyperlinksCollectionEditor.b("漨搪缬戮瀰朲昴", num), HyperlinksCollectionEditor.b("紨䈪䀬䨮", num), this.DataFormats.Time);
				this.DataFormats.DateTime = File.ReadValue(HyperlinksCollectionEditor.b("漨搪缬戮瀰朲昴", num), HyperlinksCollectionEditor.b("洨䨪夬䨮攰娲場制", num), this.DataFormats.DateTime);
				this.DataFormats.Currency = File.ReadValue(HyperlinksCollectionEditor.b("漨搪缬戮瀰朲昴", num), HyperlinksCollectionEditor.b("樨帪弬崮吰崲嘴丶", num), this.DataFormats.Currency);
				this.DataFormats.BooleanTrue = File.ReadValue(HyperlinksCollectionEditor.b("漨搪缬戮瀰朲昴", num), HyperlinksCollectionEditor.b("欨䐪䈬䌮吰刲嬴挶䬸为堼", num), this.DataFormats.BooleanTrue);
				this.DataFormats.BooleanFalse = File.ReadValue(HyperlinksCollectionEditor.b("漨搪缬戮瀰朲昴", num), HyperlinksCollectionEditor.b("欨䐪䈬䌮吰刲嬴然堸场丼娾", num), this.DataFormats.BooleanFalse);
				this.DataFormats.NullString = File.ReadValue(HyperlinksCollectionEditor.b("漨搪缬戮瀰朲昴", num), HyperlinksCollectionEditor.b("木帪䄬䌮戰䜲䜴帶圸尺", num), this.DataFormats.NullString);
				Array array = null;
				this.CustomFormats.Clear();
				File.ReadValues(HyperlinksCollectionEditor.b("樨縪縬笮縰縲樴然瘸椺瀼績ᕀ၂", num), ref array);
				int num2 = 5;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
						return;
					case 1:
						goto IL_025F;
					case 2:
						goto IL_025F;
					case 3:
						goto IL_026A;
					case 4:
						this.CustomFormats.SetStrings(array as string[]);
						num3 = 0;
						num2 = 1;
						continue;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_026A;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							if (array != null)
							{
								num2 = 4;
								continue;
							}
							return;
						}
						break;
					}
					break;
					IL_025F:
					num2 = 3;
					continue;
					IL_026A:
					if (num3 >= this.CustomFormats.Count)
					{
						num2 = 0;
					}
					else
					{
						this.CustomFormats[num3] = File.ReadValue(HyperlinksCollectionEditor.b("樨縪縬笮縰縲樴然瘸椺瀼績ᕀ၂", num), this.CustomFormats[num3], string.Empty);
						num3++;
						num2 = 2;
					}
				}
			}
		}

		/// <summary>
		/// Gets or sets data format for data exported.
		/// </summary>
		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000989 RID: 2441 RVA: 0x000610F8 File Offset: 0x000600F8
		// (set) Token: 0x0600098A RID: 2442 RVA: 0x0006113C File Offset: 0x0006013C
		[Browsable(true)]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public new FormatsExport DataFormats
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
				return base.DataFormats;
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
				base.DataFormats = value;
			}
		}

		/// <summary>
		/// Gets or sets a special format for data exported.
		/// </summary>
		// Token: 0x17000059 RID: 89
		// (get) Token: 0x0600098B RID: 2443 RVA: 0x00061180 File Offset: 0x00060180
		// (set) Token: 0x0600098C RID: 2444 RVA: 0x000611C4 File Offset: 0x000601C4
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
				if (true)
				{
				}
				if (false)
				{
				}
				base.CustomFormats = value;
			}
		}
	}
}
