using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using Spire.DataExport.CollectionEditors;
using Spire.DataExport.TXT;

namespace Spire.DataExport.PropEditors
{
	/// <summary>
	///
	/// </summary>
	// Token: 0x02000218 RID: 536
	public class TXTFileNameEditor : UITypeEditor
	{
		// Token: 0x06000FFF RID: 4095 RVA: 0x000ACBF0 File Offset: 0x000ABBF0
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return UITypeEditorEditStyle.Modal;
				case 2:
					num = 3;
					continue;
				case 3:
					if (context.Instance != null)
					{
						num = 0;
						continue;
					}
					goto IL_005B;
				}
				if (true)
				{
				}
				if (context != null)
				{
					num = 2;
					continue;
				}
				IL_005B:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0071;
				}
			}
			return UITypeEditorEditStyle.Modal;
			IL_0071:
			if (false)
			{
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x06001000 RID: 4096 RVA: 0x000ACC7C File Offset: 0x000ABC7C
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			int num = 16;
			for (;;)
			{
				TXTExport txtexport = null;
				int num2 = 9;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0091;
					case 1:
						if (txtexport != null)
						{
							num2 = 7;
							continue;
						}
						return value;
					case 2:
						try
						{
							for (;;)
							{
								OpenFileDialog openFileDialog;
								openFileDialog.CheckFileExists = false;
								TextExportType exportType = txtexport.ExportType;
								num2 = 10;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										openFileDialog.DefaultExt = HyperlinksCollectionEditor.b("堫嘭䐯", num);
										openFileDialog.Filter = HyperlinksCollectionEditor.b("砫䬭䠯䘱ᐳ倵儷嘹夻䴽怿橁湃桅㱇㉉㡋杍ⱏ硑穓≕⁗⹙", num);
										num2 = 7;
										continue;
									case 1:
										value = openFileDialog.FileName;
										num2 = 3;
										continue;
									case 2:
										if (openFileDialog.ShowDialog() == DialogResult.OK)
										{
											num2 = 1;
											continue;
										}
										goto IL_02C0;
									case 3:
										goto IL_02C0;
									case 4:
										num2 = 0;
										continue;
									case 5:
										goto IL_01EA;
									case 6:
										goto IL_01EA;
									case 7:
										goto IL_01EA;
									case 8:
										goto IL_01EA;
									case 9:
										goto IL_01EA;
									case 10:
										switch (exportType)
										{
										case TextExportType.TXT:
											openFileDialog.DefaultExt = HyperlinksCollectionEditor.b("堫嘭䐯", num);
											openFileDialog.Filter = HyperlinksCollectionEditor.b("砫䬭䠯䘱ᐳ倵儷嘹夻䴽怿橁湃桅㱇㉉㡋杍ⱏ硑穓≕⁗⹙", num);
											num2 = 6;
											continue;
										case TextExportType.CSV:
											openFileDialog.DefaultExt = HyperlinksCollectionEditor.b("伫崭䘯", num);
											openFileDialog.Filter = HyperlinksCollectionEditor.b("漫紭是ሱ刳張吷弹伻ḽ栿桁橃╅㭇㱉敋㉍穏籑㝓╕⹗", num);
											num2 = 8;
											continue;
										case TextExportType.DIF:
											openFileDialog.DefaultExt = HyperlinksCollectionEditor.b("䠫䜭嘯", num);
											openFileDialog.Filter = HyperlinksCollectionEditor.b("栫札瘯ሱ刳張吷弹伻ḽ栿桁橃≅ⅇⱉ敋㉍穏籑こ㽕㹗", num);
											num2 = 9;
											continue;
										case TextExportType.SYLK:
											openFileDialog.DefaultExt = HyperlinksCollectionEditor.b("弫䈭嬯", num);
											openFileDialog.Filter = HyperlinksCollectionEditor.b("缫眭簯礱ᐳ倵儷嘹夻䴽怿橁湃桅㭇♉❋杍ⱏ硑穓╕㑗ㅙ", num);
											num2 = 5;
											continue;
										default:
											num2 = 4;
											continue;
										}
										break;
									case 11:
										goto IL_02CB;
									}
									break;
									IL_01EA:
									num2 = 2;
									continue;
									IL_02C0:
									num2 = 11;
								}
							}
							IL_02CB:
							return value;
						}
						finally
						{
							num2 = 2;
							for (;;)
							{
								OpenFileDialog openFileDialog;
								switch (num2)
								{
								case 0:
									((IDisposable)openFileDialog).Dispose();
									num2 = 1;
									continue;
								case 1:
									goto IL_0304;
								}
								if (openFileDialog == null)
								{
									break;
								}
								num2 = 0;
							}
							IL_0304:;
						}
						goto IL_0307;
					case 3:
						num2 = 5;
						continue;
					case 4:
						if (context.Instance != null)
						{
							num2 = 3;
							continue;
						}
						goto IL_0091;
					case 5:
						if (context.Instance is TXTExport)
						{
							num2 = 6;
							continue;
						}
						goto IL_0091;
					case 6:
						goto IL_0307;
					case 7:
					{
						OpenFileDialog openFileDialog = new OpenFileDialog();
						num2 = 2;
						continue;
					}
					case 8:
						if (true)
						{
						}
						num2 = 4;
						continue;
					case 9:
						if (context == null)
						{
							goto IL_0091;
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
							num2 = 8;
							continue;
						}
						break;
					}
					break;
					IL_0091:
					num2 = 1;
					continue;
					IL_0307:
					txtexport = context.Instance as TXTExport;
					num2 = 0;
				}
			}
			return value;
		}
	}
}
