using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Spire.DataExport.CollectionEditors;
using Spire.DataExport.Utils;

namespace Spire.DataExport.Forms
{
	/// <summary>
	/// Summary description for AboutDataExport.
	/// </summary>
	// Token: 0x020001A0 RID: 416
	public class AboutDataExport : Form
	{
		// Token: 0x06000B64 RID: 2916 RVA: 0x00078460 File Offset: 0x00077460
		public AboutDataExport()
		{
			this.ᜀ();
		}

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		// Token: 0x06000B65 RID: 2917 RVA: 0x0007847C File Offset: 0x0007747C
		protected override void Dispose(bool disposing)
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					goto IL_007C;
				case 2:
					num = 1;
					continue;
				case 3:
					this.ᜎ.Dispose();
					num = 4;
					continue;
				case 4:
					goto IL_0072;
				}
				if (!disposing)
				{
					break;
				}
				if (true)
				{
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
					num = 2;
					continue;
				}
				IL_007C:
				if (this.ᜎ == null)
				{
					break;
				}
				num = 3;
			}
			IL_0072:
			base.Dispose(disposing);
		}

		// Token: 0x06000B66 RID: 2918 RVA: 0x00078520 File Offset: 0x00077520
		private void ᜀ()
		{
			int num = 15;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜁ = new sprᯅ();
			this.ᜂ = new Label();
			this.ᜃ = new Label();
			this.ᜄ = new LinkLabel();
			this.ᜅ = new GroupBox();
			this.ᜆ = new Label();
			this.ᜇ = new LinkLabel();
			this.ᜈ = new Panel();
			this.ᜉ = new Label();
			this.ᜊ = new Label();
			this.ᜋ = new Label();
			this.ᜌ = new sprᯅ();
			this.ᜍ = new LinkLabel();
			this.ᜅ.SuspendLayout();
			base.SuspendLayout();
			this.ᜁ.ᜀ(new Point(0, 0));
			this.ᜁ.BackColor = SystemColors.Control;
			this.ᜁ.ᜀ(emunType.BtnShape.Rectangle);
			this.ᜁ.ᜀ(emunType.XPStyle.Default);
			this.ᜁ.DialogResult = DialogResult.OK;
			this.ᜁ.Location = new Point(344, 184);
			this.ᜁ.Name = HyperlinksCollectionEditor.b("䤪夬䄮縰砲", num);
			this.ᜁ.Size = new Size(90, 25);
			this.ᜁ.TabIndex = 1;
			this.ᜁ.Text = HyperlinksCollectionEditor.b("搪昬", num);
			this.ᜂ.AutoSize = true;
			this.ᜂ.Location = new Point(8, 8);
			this.ᜂ.Name = HyperlinksCollectionEditor.b("䜪伬礮吰䄲簴夶弸吺", num);
			this.ᜂ.Size = new Size(400, 14);
			this.ᜂ.TabIndex = 2;
			this.ᜂ.Text = HyperlinksCollectionEditor.b("砪崬䘮䌰嘲\u1b34猶堸伺尼稾㥀㍂⩄㕆㵈歊\u0e4c⁎㱐⍒㩔㥖㱘㕚⥜罞㉠ᙢ\u0c64፦౨䭪୬nͰ卲㡴Ṷ\u1a78ॺቼ౾\uee80\ue582\uf184Ꞇ\udf88\ue28aﺌ搜\uf090ﾒ떔쒖\ued98\uee9a列\uf69e캠趢\ueba4\ue2a6ﶨ", num);
			this.ᜃ.AutoSize = true;
			this.ᜃ.Location = new Point(8, 24);
			this.ᜃ.Name = HyperlinksCollectionEditor.b("䜪伬氮帰䌲䰴收倸尺唼䬾", num);
			this.ᜃ.Size = new Size(345, 14);
			this.ᜃ.TabIndex = 4;
			this.ᜃ.Text = HyperlinksCollectionEditor.b("个,䘮到嘲圴嬶䰸帺ᴼ尾⹀⹂㕄♆❈㉊浌\u034e═㝒答睖歘歚浜浞䱠兢啤坦彨䭪䵬佮ばὲᥴ坶\u0b78ቺ\u1a7c\u177e\uf580\uf082ꖄ\uf586\uec88\uf88a\ue88cﶎ\ue790\uf692\uf194릖", num);
			this.ᜄ.Location = new Point(80, 56);
			this.ᜄ.Name = HyperlinksCollectionEditor.b("䜪伬氮帰帲䔴嘶圸䈺甼倾ⱀ♂ᕄ♆⹈⹊", num);
			this.ᜄ.Size = new Size(200, 17);
			this.ᜄ.TabIndex = 7;
			this.ᜄ.TabStop = true;
			this.ᜄ.Text = HyperlinksCollectionEditor.b("䌪夬嬮䄰लᨴᠶ丸䰺䨼ᄾ⑀湂ⱄ⑆ⱈ⥊⅌㩎㑐絒㙔㡖㑘", num);
			this.ᜄ.LinkClicked += this.ᜅ;
			this.ᜅ.Controls.AddRange(new Control[] { this.ᜆ });
			this.ᜅ.FlatStyle = FlatStyle.Flat;
			this.ᜅ.Location = new Point(8, 104);
			this.ᜅ.Name = HyperlinksCollectionEditor.b("䰪弬䀮䐰䌲眴堶䄸\u0a3a", num);
			this.ᜅ.Size = new Size(392, 64);
			this.ᜅ.TabIndex = 10;
			this.ᜅ.TabStop = false;
			this.ᜆ.ForeColor = Color.Red;
			this.ᜆ.Location = new Point(16, 24);
			this.ᜆ.Name = HyperlinksCollectionEditor.b("䜪伬礮吰䄲䘴帶嘸唺", num);
			this.ᜆ.Size = new Size(224, 32);
			this.ᜆ.TabIndex = 0;
			this.ᜆ.Text = HyperlinksCollectionEditor.b("渪嬬丮崰䘲吴䌶倸吺匼Ἶ㝀♂㝄㑆⁈⑊⍌", num);
			this.ᜇ.AutoSize = true;
			this.ᜇ.Location = new Point(16, 176);
			this.ᜇ.Name = HyperlinksCollectionEditor.b("䜪伬紮吰吲尴䐶䴸帺似焾⹀㑂", num);
			this.ᜇ.Size = new Size(48, 14);
			this.ᜇ.TabIndex = 1;
			this.ᜇ.TabStop = true;
			this.ᜇ.Text = HyperlinksCollectionEditor.b("椪堬嘮ᄰ娲䄴ᘶ", num);
			this.ᜇ.LinkClicked += this.ᜂ;
			this.ᜈ.BorderStyle = BorderStyle.Fixed3D;
			this.ᜈ.Location = new Point(8, 216);
			this.ᜈ.Name = HyperlinksCollectionEditor.b("嬪䰬䄮吰弲д", num);
			this.ᜈ.Size = new Size(593, 4);
			this.ᜈ.TabIndex = 12;
			this.ᜉ.Location = new Point(8, 232);
			this.ᜉ.Name = HyperlinksCollectionEditor.b("䜪䰬砮倰䄲嬴", num);
			this.ᜉ.Size = new Size(424, 72);
			this.ᜉ.TabIndex = 13;
			this.ᜉ.Text = HyperlinksCollectionEditor.b("簪䰬崮弰娲嬴倶\u0338\u1b3a椼圾⡀あ敄⑆♈♊㵌㩎═㙒❔睖⥘⥚㉜㡞፠ɢࡤ䝦hᡪ䵬ὮͰᱲŴቶ\u1a78\u0f7a\u187c᭾ꆀ\ue182ﲄꞆ\uea88\ue48aﶌ\uf68e\ue390朗\uf294ﾖ\ued98뮚\uf19cﺞ횠莢쒤즦춨讪쒬솮얰횲잴\ud9b6\ud8b8쾺풼킾꿀ꋂ꧄\ue7c6뷈맊\ua8cc껎ꗐ뫒냔ꓖ\uf7d8ﯚ補뇞胠離釤迦蛨駪蓬问铰韲헴藶鳸诺迼郾攀瘂昄猆怈搊挌⼎縐愒㔔猖瀘栚検洞䠠䄢値匦䀨䐪䌬༮帰唲ᔴ䌶儸刺丼Ἶㅀㅂ⩄⁆㭈⩊⁌潎結獒㩔╖祘㩚㍜♞䅠።\u0a64ᕦᵨɪɬŮ兰\u1a72Ŵ坶啸孺ၼṾ\uf880ꎂ\uf784\ue286愈ﺊ\ue18cﮎ놐朗ﮔ랖\uea98ﺚ\ueb9c爵펠욢薤쒦삨\uddaa쒬쎮醰튲\udbb4펶馸\ud8ba쾼횾곀ꫂꯄꛆꗈ\uebca뷌\uaace뿐닒맔ꏖ냘뻚껜\uf3de쇠苢诤菦짨鳪蓬菮鷰폲韴鋶\ud9f8诺迼郾爀昂昄爆紈渊椌⼎攐簒㔔挖焘縚㴜爞䀠嬢䰤䨦尨䘪ബ䨮䤰䜲倴夶䴸\u1b3a䴼倾㉀あⱄ╆╈⹊浌㩎㽐㝒ご╖祘⽚㕜㩞䅠རѤၦ䝨", num);
			this.ᜊ.Location = new Point(11, 56);
			this.ᜊ.Name = HyperlinksCollectionEditor.b("䜪伬䌮礰娲嬴䌶", num);
			this.ᜊ.Size = new Size(64, 16);
			this.ᜊ.TabIndex = 14;
			this.ᜊ.Text = HyperlinksCollectionEditor.b("紪䐬尮堰䜲倴匶\u0338", num);
			this.ᜋ.Location = new Point(8, 80);
			this.ᜋ.Name = HyperlinksCollectionEditor.b("䜪伬䌮爰尲䔴丶", num);
			this.ᜋ.Size = new Size(280, 16);
			this.ᜋ.TabIndex = 15;
			this.ᜋ.Text = HyperlinksCollectionEditor.b("缪䔬䘮䈰ጲ嘴堶䤸䈺ᴼ倾❀捂ᙄ㝆⁈㥊⡌慎ᕐ㉒⅔㙖᱘⍚ⵜぞ፠ᝢ䕤୦hᡪ\u086cŮɰᙲᅴ坶൸ᑺ嵼䕾", num);
			this.ᜌ.ᜀ(new Point(0, 0));
			this.ᜌ.ᜀ(emunType.BtnShape.Rectangle);
			this.ᜌ.ᜀ(emunType.XPStyle.Default);
			this.ᜌ.Location = new Point(248, 184);
			this.ᜌ.Name = HyperlinksCollectionEditor.b("䤪夬䄮挰嘲刴帶䨸伺堼䴾", num);
			this.ᜌ.Size = new Size(90, 25);
			this.ᜌ.TabIndex = 16;
			this.ᜌ.Text = HyperlinksCollectionEditor.b("礪䠬䠮堰䀲䄴制䬸", num);
			this.ᜌ.Click += this.ᜀ;
			this.ᜍ.Location = new Point(88, 176);
			this.ᜍ.Name = HyperlinksCollectionEditor.b("䜪伬䌮爰尲嬴䌶堸堺䤼", num);
			this.ᜍ.Size = new Size(100, 16);
			this.ᜍ.TabIndex = 17;
			this.ᜍ.TabStop = true;
			this.ᜍ.Text = HyperlinksCollectionEditor.b("株䈬䄮䔰刲嘴䌶\u1938为丼Ḿ", num);
			this.ᜍ.LinkClicked += this.ᜀ;
			base.AcceptButton = this.ᜁ;
			this.AutoScaleBaseSize = new Size(6, 14);
			base.ClientSize = new Size(442, 328);
			base.Controls.AddRange(new Control[]
			{
				this.ᜍ, this.ᜌ, this.ᜋ, this.ᜊ, this.ᜉ, this.ᜃ, this.ᜂ, this.ᜅ, this.ᜄ, this.ᜁ,
				this.ᜈ, this.ᜇ
			});
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = HyperlinksCollectionEditor.b("横伬䀮䐰䜲焴嘶䴸娺砼䜾ㅀⱂ㝄㍆", num);
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = HyperlinksCollectionEditor.b("横伬䀮䐰䜲ᔴ搶䤸刺似娾潀\u0742⑄㍆⡈\u0e4a㕌㽎㹐⅒⅔", num);
			base.Load += this.ᜁ;
			this.ᜅ.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x06000B67 RID: 2919
		[DllImport("shell32")]
		private static extern int ShellExecute(IntPtr A_0, string A_1, string A_2, string A_3, string A_4, int A_5);

		// Token: 0x06000B68 RID: 2920 RVA: 0x00078DC8 File Offset: 0x00077DC8
		public static bool ShowAbout(bool DesignMode)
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
			return true;
		}

		// Token: 0x06000B69 RID: 2921 RVA: 0x00078E04 File Offset: 0x00077E04
		private void ᜁ(object A_0, EventArgs A_1)
		{
			int num = 0;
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
				this.ᜃ.Text = this.ᜃ.Text.Replace(HyperlinksCollectionEditor.b("⸛⸝ဟᐡ", num), DateTime.Now.Year.ToString());
				string text = spr\u2561.ᜀ(spr\u1C2B.ᡘ, HyperlinksCollectionEditor.b("伛焝䘟嘡匣䜥娧伩瀫䬭ᴯ嬱圳匵娷嘹䤻嬽᰿ᅁ㑃⽅㩇⽉手\u0a4dㅏ♑㕓ፕ⁗⩙㍛ⱝᑟ㹡噣䡥塧孩に", num));
				if (spr\u2561.ᜃ(text))
				{
					if (true)
					{
					}
					this.ᜆ.ForeColor = Color.Black;
					this.ᜆ.Text = string.Format(HyperlinksCollectionEditor.b("䤛洝䔟倡У栥䤧䜩䤫ᐭ\u102fሱ伳ص䔷", num), spr\u2561.ᜂ(text));
					this.ᜇ.Visible = false;
					this.ᜌ.Visible = false;
					return;
				}
				break;
			}
			}
			this.ᜆ.ForeColor = Color.Red;
			this.ᜆ.Text = string.Format(HyperlinksCollectionEditor.b("夛栝䄟両儣䜥尧䌩䌫䀭\u102f䐱儳䐵䬷匹医倽怿", num), new object[0]);
			this.ᜌ.Visible = this.ᜏ;
		}

		// Token: 0x06000B6A RID: 2922 RVA: 0x00078F3C File Offset: 0x00077F3C
		private void ᜅ(object A_0, LinkLabelLinkClickedEventArgs A_1)
		{
			int num = 17;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			AboutDataExport.ShellExecute(base.Handle, HyperlinksCollectionEditor.b("䈬弮吰崲", num), (A_0 as LinkLabel).Text, null, null, 1);
		}

		// Token: 0x06000B6B RID: 2923 RVA: 0x00078FA8 File Offset: 0x00077FA8
		private void ᜄ(object A_0, LinkLabelLinkClickedEventArgs A_1)
		{
			int num = 1;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			AboutDataExport.ShellExecute(base.Handle, HyperlinksCollectionEditor.b("爜漞䐠䴢", num), (A_0 as LinkLabel).Text, null, null, 1);
		}

		// Token: 0x06000B6C RID: 2924 RVA: 0x00079014 File Offset: 0x00078014
		private void ᜃ(object A_0, LinkLabelLinkClickedEventArgs A_1)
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
			AboutDataExport.ShellExecute(base.Handle, HyperlinksCollectionEditor.b("䴡吣䌥䘧", num), (A_0 as LinkLabel).Text, null, null, 1);
		}

		// Token: 0x06000B6D RID: 2925 RVA: 0x00079080 File Offset: 0x00078080
		private void ᜂ(object A_0, LinkLabelLinkClickedEventArgs A_1)
		{
			int num = 17;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			AboutDataExport.ShellExecute(base.Handle, HyperlinksCollectionEditor.b("䈬弮吰崲", num), HyperlinksCollectionEditor.b("䔬嬮䔰䌲༴ᠶᘸ䰺䨼䠾潀♂桄⹆⩈⹊⽌⍎\u2450㙒答㑖㙘㙚牜㭞`ᝢѤɦᅨ᭪ɬᵮհ嵲ᵴͶᑸ", num), null, null, 1);
		}

		// Token: 0x06000B6E RID: 2926 RVA: 0x000790F0 File Offset: 0x000780F0
		private void ᜁ(object A_0, LinkLabelLinkClickedEventArgs A_1)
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

		// Token: 0x06000B6F RID: 2927 RVA: 0x0007912C File Offset: 0x0007812C
		private void ᜀ(object A_0, EventArgs A_1)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					this.ᜁ(null, null);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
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
				if (new frmRegister().ShowDialog() != DialogResult.OK)
				{
					break;
				}
				num = 1;
			}
		}

		// Token: 0x06000B70 RID: 2928 RVA: 0x000791AC File Offset: 0x000781AC
		private void ᜀ(object A_0, LinkLabelLinkClickedEventArgs A_1)
		{
			int num = 16;
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			AboutDataExport.ShellExecute(base.Handle, HyperlinksCollectionEditor.b("䌫席唯就", num), HyperlinksCollectionEditor.b("䄫伭夯帱䀳夵ȷ䤹䤻丽〿ⵁ㙃㉅ࡇ⽉態❍㍏㝑㙓㩕ⵗ㽙牛㵝ཟཡ", num), null, null, 1);
		}

		// Token: 0x040008B8 RID: 2232
		private const int ᜀ = 1;

		// Token: 0x040008B9 RID: 2233
		private sprᯅ ᜁ;

		// Token: 0x040008BA RID: 2234
		private Label ᜂ;

		// Token: 0x040008BB RID: 2235
		private Label ᜃ;

		// Token: 0x040008BC RID: 2236
		private byte \u2609\u00A6\u0096\u00AF;

		// Token: 0x040008BD RID: 2237
		private LinkLabel ᜄ;

		// Token: 0x040008BE RID: 2238
		private GroupBox ᜅ;

		// Token: 0x040008BF RID: 2239
		private Label ᜆ;

		// Token: 0x040008C0 RID: 2240
		private float[] \u2609\u0081\u00A4\u0099;

		// Token: 0x040008C1 RID: 2241
		private LinkLabel ᜇ;

		// Token: 0x040008C2 RID: 2242
		private Panel ᜈ;

		// Token: 0x040008C3 RID: 2243
		private Label ᜉ;

		// Token: 0x040008C4 RID: 2244
		private Label ᜊ;

		// Token: 0x040008C5 RID: 2245
		private Label ᜋ;

		// Token: 0x040008C6 RID: 2246
		private sprᯅ ᜌ;

		// Token: 0x040008C7 RID: 2247
		private LinkLabel ᜍ;

		// Token: 0x040008C8 RID: 2248
		private Container ᜎ;

		// Token: 0x040008C9 RID: 2249
		private float[] \u25D8\u00AC\u00AE\u0086;

		// Token: 0x040008CA RID: 2250
		private bool ᜏ;
	}
}
