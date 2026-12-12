using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using AutoComboBox.InputDialogControls;
using AutoComboBox.MyControls.ExtendedRichTextBox;
using Common.Compression;
using SpellCheckerEx;
using TechnoPro.Common.Compression.Entity;
using TechnoPro.Common.UI.ClientManager.ClientCaching.cs;
using TechnoPro.Common.Win32;
using UnivOleDb;

namespace AutoComboBox.MyControls
{
	// Token: 0x02000074 RID: 116
	public partial class MyRichText : UserControl, MyDynamicControl
	{
		// Token: 0x06000464 RID: 1124 RVA: 0x00023FC4 File Offset: 0x00022FC4
		public MyRichText()
		{
			this.InitializeComponent();
			this.rtf.KeyPress += this.MyRichText_KeyPress;
			this.rtf.KeyUp += this.MyRichText_KeyUp;
			this.rtf.OnShowClockWorkDocumentRequested += this.rtf_OnShowClockWorkDocumentRequested;
			this.rtf.ParentMyRichText = this;
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x00024058 File Offset: 0x00023058
		private void rtf_OnShowClockWorkDocumentRequested(object sender, ClockWorkDocumentEventArgs e)
		{
			if (e.DocumentId > 0)
			{
				if (this.textFromDatabase.IndexOf("http://click here to open doc#" + e.DocumentId + ">") >= 0 || this.textFromDatabase.IndexOf("http://click_here_to_open_doc#" + e.DocumentId + ">") >= 0)
				{
					MyRichText.ShowFile(e.DocumentId);
				}
			}
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x000240E0 File Offset: 0x000230E0
		public static void ShowFile(int fileId)
		{
			UnivDataAdapter da = ClientCache.CurrentInstance.da;
			if (da != null)
			{
				da.SelectCommand.CommandText = "SELECT fileid,filebytes,filename,isencrypted FROM files WHERE fileid=@fileid";
				da.SelectCommand.Parameters.Clear();
				da.SelectCommand.Parameters.Add("@fileid", fileId);
				DataTable dataTable = new DataTable();
				da.Fill(dataTable);
				if (dataTable.Rows.Count >= 1)
				{
					string text = Path.GetFileName(dataTable.Rows[0]["filename"].ToString().Trim());
					string text2 = Path.GetExtension(text);
					if (text.Length < 1 || text2.Length < 1 || dataTable.Rows[0]["filebytes"] is DBNull)
					{
						MessageBox.Show("Can't find file with id=" + fileId.ToString());
					}
					else
					{
						byte[] array = (byte[])dataTable.Rows[0]["filebytes"];
						if (text2 == ".zipcw")
						{
							CompressionBinaryFile compressionBinaryFile = new CompressionBinaryFile
							{
								FileName = text,
								FileBytes = array
							};
							IList<CompressionBinaryFile> list = CompressDataAdapter.UncompressFirstLevelFiles(compressionBinaryFile);
							if (list.Count > 0)
							{
								text = list[0].FileName;
								array = list[0].FileBytes;
								text2 = Path.GetExtension(text);
							}
						}
						string tempFileName = FileSystem.GetTempFileName(text2);
						File.WriteAllBytes(tempFileName, array);
						Process.Start(tempFileName);
					}
				}
			}
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x000242A4 File Offset: 0x000232A4
		~MyRichText()
		{
			if (this.rtf != null)
			{
				this.rtf.KeyPress -= this.MyRichText_KeyPress;
				this.rtf.KeyUp -= this.MyRichText_KeyUp;
				this.rtf.OnShowClockWorkDocumentRequested -= this.rtf_OnShowClockWorkDocumentRequested;
				this.rtf.ParentMyRichText = null;
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000468 RID: 1128 RVA: 0x00024334 File Offset: 0x00023334
		public object ReportObject
		{
			get
			{
				return this.rtf.Rtf;
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000469 RID: 1129 RVA: 0x00024354 File Offset: 0x00023354
		public bool FilledIn
		{
			get
			{
				return !this.IsEmpty;
			}
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x00024370 File Offset: 0x00023370
		public new string ToString()
		{
			return this.rtf.Rtf;
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x00024390 File Offset: 0x00023390
		public void FromString(string s)
		{
			try
			{
				this.rtf.Rtf = s;
			}
			catch
			{
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x0600046C RID: 1132 RVA: 0x000243C8 File Offset: 0x000233C8
		// (set) Token: 0x0600046D RID: 1133 RVA: 0x000243E5 File Offset: 0x000233E5
		public bool OnlyAllowAdding
		{
			get
			{
				return this.rtf.OnlyAllowAdding;
			}
			set
			{
				this.rtf.OnlyAllowAdding = value;
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x0600046E RID: 1134 RVA: 0x000243F8 File Offset: 0x000233F8
		// (set) Token: 0x0600046F RID: 1135 RVA: 0x00024415 File Offset: 0x00023415
		public string WhoAmIName
		{
			get
			{
				return this.rtf.WhoAmIName;
			}
			set
			{
				this.rtf.WhoAmIName = value;
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000470 RID: 1136 RVA: 0x00024428 File Offset: 0x00023428
		// (set) Token: 0x06000471 RID: 1137 RVA: 0x00024445 File Offset: 0x00023445
		public string PlainText
		{
			get
			{
				return this.rtf.PlainText;
			}
			set
			{
				this.rtf.Text = value;
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000472 RID: 1138 RVA: 0x00024458 File Offset: 0x00023458
		public bool IsEmpty
		{
			get
			{
				return this.rtf.IsEmpty;
			}
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x00024475 File Offset: 0x00023475
		public void SetTextFromDatabase(string rtfText, DataRow dr)
		{
			this.rtf.SetTextFromDatabase(rtfText, dr);
			this.textFromDatabase = this.rtf.Text;
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000474 RID: 1140 RVA: 0x00024498 File Offset: 0x00023498
		// (set) Token: 0x06000475 RID: 1141 RVA: 0x000244B5 File Offset: 0x000234B5
		public bool BaseReadOnly
		{
			get
			{
				return this.rtf.ReadOnly;
			}
			set
			{
				this.rtf.ReadOnly = value;
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000476 RID: 1142 RVA: 0x000244C8 File Offset: 0x000234C8
		// (set) Token: 0x06000477 RID: 1143 RVA: 0x000244E8 File Offset: 0x000234E8
		public override string Text
		{
			get
			{
				return this.rtf.Rtf;
			}
			set
			{
				try
				{
					this.rtf.Rtf = value;
				}
				catch
				{
					this.rtf.Text = value;
				}
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000478 RID: 1144 RVA: 0x0002452C File Offset: 0x0002352C
		// (set) Token: 0x06000479 RID: 1145 RVA: 0x00024544 File Offset: 0x00023544
		public bool ReadOnly
		{
			get
			{
				return this.readOnly;
			}
			set
			{
				this.readOnly = value;
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x00024550 File Offset: 0x00023550
		// (set) Token: 0x0600047B RID: 1147 RVA: 0x0002456D File Offset: 0x0002356D
		public RichTextBoxScrollBars ScrollBars
		{
			get
			{
				return this.rtf.ScrollBars;
			}
			set
			{
				this.rtf.ScrollBars = value;
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x0600047C RID: 1148 RVA: 0x00024580 File Offset: 0x00023580
		// (set) Token: 0x0600047D RID: 1149 RVA: 0x000245B4 File Offset: 0x000235B4
		public string Caption
		{
			get
			{
				return this.lbl.Visible ? this.lbl.Text : "";
			}
			set
			{
				if (value.Length > 0)
				{
					this.lbl.Text = value;
				}
				else
				{
					this.lbl.Visible = false;
				}
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x0600047E RID: 1150 RVA: 0x000245F0 File Offset: 0x000235F0
		public RichTextBox RichTextBox
		{
			get
			{
				return this.rtf;
			}
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x00024608 File Offset: 0x00023608
		public void EnableSpellCheck()
		{
			if (this.sharpSpell == null)
			{
				try
				{
					string dictionaryPath = this.GetDictionaryPath();
					this.sharpSpell = new SpellCheckEx(this.rtf, dictionaryPath, ClientCache.CurrentInstance.DefaultDictionaryFile);
					this.sharpSpell.UnderlineMisSpelledEnabled = true;
				}
				catch
				{
				}
			}
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x00024674 File Offset: 0x00023674
		private string GetDictionaryPath()
		{
			string text = Path.Combine(global::System.Environment.GetFolderPath(global::System.Environment.SpecialFolder.LocalApplicationData), "TechnoPro\\ClockWork\\Dictionaries");
			string text2;
			if (Directory.Exists(text))
			{
				text2 = text;
			}
			else
			{
				text = Path.Combine(Directory.GetCurrentDirectory(), "Dictionaries");
				if (Directory.Exists(text))
				{
					text2 = text;
				}
				else
				{
					text2 = "";
				}
			}
			return text2;
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000481 RID: 1153 RVA: 0x000246D0 File Offset: 0x000236D0
		public SpellCheckEx SharpSpell
		{
			get
			{
				return this.sharpSpell;
			}
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x000246E8 File Offset: 0x000236E8
		private void btn_alignLeft_Click(object sender, EventArgs e)
		{
			this.rtf.SelectionAlignment = HorizontalAlignment.Left;
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x000246F8 File Offset: 0x000236F8
		private void btn_alignCenter_Click(object sender, EventArgs e)
		{
			this.rtf.SelectionAlignment = HorizontalAlignment.Center;
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x00024708 File Offset: 0x00023708
		private void btn_alignRight_Click(object sender, EventArgs e)
		{
			this.rtf.SelectionAlignment = HorizontalAlignment.Right;
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x00024718 File Offset: 0x00023718
		private void ChangeFontStyle(FontStyle fs)
		{
			try
			{
				if (this.rtf.SelectionFont != null)
				{
					Font selectionFont = this.rtf.SelectionFont;
					FontStyle fontStyle;
					if ((this.rtf.SelectionFont.Style & fs) == fs)
					{
						fontStyle = this.rtf.SelectionFont.Style ^ fs;
					}
					else
					{
						fontStyle = this.rtf.SelectionFont.Style ^ fs;
					}
					this.rtf.SelectionFont = new Font(selectionFont.FontFamily, selectionFont.Size, fontStyle);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message.ToString(), "Error");
			}
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x000247D8 File Offset: 0x000237D8
		private void txt_fontBold_Click(object sender, EventArgs e)
		{
			this.ChangeFontStyle(FontStyle.Bold);
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x000247E3 File Offset: 0x000237E3
		private void txt_fontItalic_Click(object sender, EventArgs e)
		{
			this.ChangeFontStyle(FontStyle.Italic);
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x000247EE File Offset: 0x000237EE
		private void txt_fontUnderline_Click(object sender, EventArgs e)
		{
			this.ChangeFontStyle(FontStyle.Underline);
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x000247F9 File Offset: 0x000237F9
		private void btn_fontStrikeout_Click(object sender, EventArgs e)
		{
			this.ChangeFontStyle(FontStyle.Strikeout);
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00024804 File Offset: 0x00023804
		private void btn_bullets_Click(object sender, EventArgs e)
		{
			this.ToggleBullets();
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x00024810 File Offset: 0x00023810
		private void ToggleBullets()
		{
			try
			{
				if (this.rtf.SelectionBullet)
				{
					this.rtf.SelectionBullet = false;
				}
				else
				{
					this.rtf.BulletIndent = 10;
					this.rtf.SelectionBullet = true;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message.ToString(), "Error");
			}
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x0002488C File Offset: 0x0002388C
		public void SetHeight(Control parent, int numLines, out AnchorStyles anchorStyles)
		{
			anchorStyles = this.Anchor;
			bool flag = false;
			if (numLines == -1)
			{
				if (parent != null)
				{
					base.Height = parent.Height - base.Top;
					anchorStyles = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
					flag = true;
				}
				else
				{
					numLines = 5;
				}
			}
			if (!flag)
			{
				if (numLines < 1)
				{
					numLines = 1;
				}
				int num = numLines - 1;
				if (num < 0)
				{
					num++;
				}
				base.Height += this.rtf.Height * numLines;
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x0600048D RID: 1165 RVA: 0x00024920 File Offset: 0x00023920
		public bool Empty
		{
			get
			{
				return this.rtf.Text.Trim().Length < 1;
			}
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x0002494C File Offset: 0x0002394C
		private void MyRichText_KeyPress(object sender, KeyPressEventArgs e)
		{
			bool flag = (Control.ModifierKeys & Keys.Control) == Keys.Control;
			if (flag)
			{
				char keyChar = e.KeyChar;
				if (keyChar <= 'Z')
				{
					switch (keyChar)
					{
					case 'A':
						goto IL_0181;
					case 'B':
						break;
					case 'C':
					case 'F':
					case 'G':
					case 'H':
						goto IL_01CB;
					case 'D':
						goto IL_019C;
					case 'E':
						goto IL_019E;
					case 'I':
						goto IL_0127;
					default:
						switch (keyChar)
						{
						case 'L':
							goto IL_01AD;
						case 'M':
						case 'N':
						case 'O':
						case 'Q':
						case 'S':
						case 'W':
						case 'X':
							goto IL_01CB;
						case 'P':
							goto IL_0191;
						case 'R':
							goto IL_01BC;
						case 'T':
							goto IL_0193;
						case 'U':
							goto IL_0134;
						case 'V':
							goto IL_018F;
						case 'Y':
							goto IL_0161;
						case 'Z':
							goto IL_0141;
						default:
							goto IL_01CB;
						}
						break;
					}
				}
				else
				{
					switch (keyChar)
					{
					case 'a':
						goto IL_0181;
					case 'b':
						break;
					case 'c':
					case 'f':
					case 'g':
					case 'h':
						goto IL_01CB;
					case 'd':
						goto IL_019C;
					case 'e':
						goto IL_019E;
					case 'i':
						goto IL_0127;
					default:
						switch (keyChar)
						{
						case 'l':
							goto IL_01AD;
						case 'm':
						case 'n':
						case 'o':
						case 'q':
						case 's':
						case 'w':
						case 'x':
							goto IL_01CB;
						case 'p':
							goto IL_0191;
						case 'r':
							goto IL_01BC;
						case 't':
							goto IL_0193;
						case 'u':
							goto IL_0134;
						case 'v':
							goto IL_018F;
						case 'y':
							goto IL_0161;
						case 'z':
							goto IL_0141;
						default:
							goto IL_01CB;
						}
						break;
					}
				}
				this.ChangeFontStyle(FontStyle.Bold);
				goto IL_01CB;
				IL_0127:
				this.ChangeFontStyle(FontStyle.Italic);
				goto IL_01CB;
				IL_0134:
				this.ChangeFontStyle(FontStyle.Underline);
				goto IL_01CB;
				IL_0141:
				if (this.rtf.CanUndo)
				{
					this.rtf.Undo();
				}
				goto IL_01CB;
				IL_0161:
				if (this.rtf.CanRedo)
				{
					this.rtf.Redo();
				}
				goto IL_01CB;
				IL_0181:
				this.rtf.SelectAll();
				IL_018F:
				IL_0191:
				goto IL_01CB;
				IL_0193:
				this.ToggleBullets();
				IL_019C:
				goto IL_01CB;
				IL_019E:
				this.rtf.SelectionAlignment = HorizontalAlignment.Center;
				goto IL_01CB;
				IL_01AD:
				this.rtf.SelectionAlignment = HorizontalAlignment.Left;
				goto IL_01CB;
				IL_01BC:
				this.rtf.SelectionAlignment = HorizontalAlignment.Right;
				IL_01CB:;
			}
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x00024B28 File Offset: 0x00023B28
		public void ShowSpellChecker()
		{
			if (!this.NotesAreLocked)
			{
				this.sharpSpell.SpellCheck();
			}
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x00024B50 File Offset: 0x00023B50
		public void Zoom()
		{
			NotesZoom2 notesZoom = new NotesZoom2(this.ReadOnly || !base.Enabled);
			notesZoom.TextEntered = this.Text;
			DialogResult dialogResult = notesZoom.ShowDialog(this);
			if (dialogResult == DialogResult.OK)
			{
				this.Text = notesZoom.TextEntered;
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000491 RID: 1169 RVA: 0x00024BA8 File Offset: 0x00023BA8
		public bool NotesAreLocked
		{
			get
			{
				return this.rtf.ReadOnly || !this.rtf.Enabled;
			}
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x00024BD8 File Offset: 0x00023BD8
		private void MyRichText_KeyUp(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.F7)
			{
				if (!this.NotesAreLocked)
				{
					this.ShowSpellChecker();
				}
			}
			else if (e.KeyCode == Keys.F10)
			{
				if (!this.NotesAreLocked)
				{
					this.Zoom();
				}
			}
			else
			{
				base.OnKeyUp(e);
			}
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x00024C3C File Offset: 0x00023C3C
		public bool AmIEnabled()
		{
			Control control = this;
			while (control.Parent != null && !(control is MyPanel))
			{
				control = control.Parent;
			}
			bool flag;
			if (control is MyPanel)
			{
				flag = ((MyPanel)control).IsEnabled;
			}
			else
			{
				flag = control.Enabled;
			}
			return flag;
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x00024C98 File Offset: 0x00023C98
		private void rtf_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Control)
			{
				if (e.KeyValue == 187)
				{
					this.rtf.Font = new Font(this.rtf.Font.FontFamily, this.rtf.Font.Size + 2f);
				}
				else if (e.KeyValue == 189)
				{
					this.rtf.Font = new Font(this.rtf.Font.FontFamily, this.rtf.Font.Size - 2f);
				}
			}
		}

		// Token: 0x040003E2 RID: 994
		private string textFromDatabase = "";

		// Token: 0x040003E3 RID: 995
		private bool readOnly = false;
	}
}
