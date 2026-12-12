using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Drawing.Design;
using System.IO;
using System.Security.Permissions;
using System.Web.UI.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Spire.DataExport.CollectionEditors;

namespace Spire.DataExport.PropEditors
{
	/// <summary>
	///
	/// </summary>
	// Token: 0x0200021C RID: 540
	[SecurityPermission(SecurityAction.Demand)]
	public class ImageFileNameEditor : UITypeEditor
	{
		// Token: 0x0600100A RID: 4106 RVA: 0x000AD790 File Offset: 0x000AC790
		protected void InitializeDialog(OpenFileDialog openFileDialog)
		{
			int num = 12;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			openFileDialog.CheckFileExists = false;
			openFileDialog.DefaultExt = HyperlinksCollectionEditor.b("䨧䜩尫", num);
			openFileDialog.Filter = HyperlinksCollectionEditor.b("椧䘩䀫อ礯弱唳儵崷䤹᰻ᘽ樿汁♃⭅㡇煉晋恍❏㽑㉓浕牗瑙㥛㍝\u065f奡乣䡥ɧ\u1a69୫啭婯山ṳٵᵷᵹ䝻命깿\uf281\uea83\ue185뎇ꂉꊋ\ue98d憐\uf491붓\uea95늗뒙ﺛ\uf39d킟馡躣袥\udfa7잩쪫閭骯鲱톳\udbb5\udeb7膹隻邽\uaabf닁ꏃﷅ\ue2c7\ue4c9ꛋ뻍뗏뗑\uefd3ﳕ\uf6d7\uaad9닛망\udbdf죡쫣臥臧賩郫곭駯蛱駳韵裷觹\udcfb훽⫿Ⰱ昃欅砇⌉瀋␍㸏瀑礓昕搗圙礛樝䄟䐡䴣䨥䴧天ఫحᨯ\u1c31䌳嬵帷ጹ䀻ᐽ渿㕁⥃⁅㑇ཉ≋♍ㅏ㱑㝓㍕㱗穙ᅛ㭝ᑟ\u0361ɣཥѧཀྵὫ乭塯塱婳፵ᕷᱹ啻ɽꩿ겁\ue183\ueb85\uee87\uf689욋\ude8d햏햑뒓\udf95\uf597ﮙﮛﮝ肟\ue4a1춣쪥춧誩蒫蒭麯\ud8b1쒳통醷욹隻邽\uaabf닁ꏃ뫅苇髉觋觍\uf0cf鯑맓럕뿗뿙ﳛ飝觟軡臣웥샧샩싫蓭胯韱鏳\udff5蓷탹틻铽烿朁挃稅堇䐉䬋⸍夏缑甓焕紗㨙㐛㐝ฟ刡䨣䄥ħ嘩ث-䀯就匳䨵缷猹稻ḽ\u093f⽁╃ⅅⵇ橉摋摍繏㕑㵓さ煗♙癛灝ݟୡɣ", num);
		}

		// Token: 0x0600100B RID: 4107 RVA: 0x000AD804 File Offset: 0x000AC804
		public override bool GetPaintValueSupported(ITypeDescriptorContext context)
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
			return true;
		}

		// Token: 0x0600100C RID: 4108 RVA: 0x000AD840 File Offset: 0x000AC840
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			int num = 13;
			for (;;)
			{
				IL_005D:
				IComponent component = null;
				for (;;)
				{
					int num2 = 10;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							return value;
						case 1:
							if (provider != null)
							{
								num2 = 6;
								continue;
							}
							return value;
						case 2:
							goto IL_0097;
						case 3:
							if (this.ᜃ.ShowDialog() == DialogResult.OK)
							{
								num2 = 5;
								continue;
							}
							return value;
						case 4:
							if (value is string)
							{
								num2 = 18;
								continue;
							}
							goto IL_00E3;
						case 5:
							value = this.ᜃ.FileName;
							num2 = 0;
							continue;
						case 6:
							num2 = 13;
							continue;
						case 7:
							goto IL_030D;
						case 8:
							this.ᜃ = new OpenFileDialog();
							this.InitializeDialog(this.ᜃ);
							num2 = 16;
							continue;
						case 9:
						{
							string text = (string)value;
							text = UrlBuilder.BuildUrl(component, null, (string)value, HyperlinksCollectionEditor.b("稨个䄬䨮到䜲ᔴ縶吸娺娼娾", num), HyperlinksCollectionEditor.b("怨䘪䰬䠮吰ጲ猴帶唸帺丼\u173e歀浂≄⹆⽈灊杌慎㭐⍒㉔汖獘畚㝜⽞ѠѢ幤䵦䝨४lὮ䩰奲孴vᑸᵺ䙼啾꾀\uf382\ueb84\ue086ꂈ\uf78aꞌꆎ\uf690朗\uf394겖뎘떚\uf79c\uef9e욠颢辤覦쎨\udbaa좬좮誰馲鮴햶풸쮺蚼閾\uefc0듂\ua8c4ꇆ\uf2c8\ue1ca\ue3cc뿎뿐듒꧔", num), UrlBuilderOptions.None);
							num2 = 17;
							continue;
						}
						case 10:
							try
							{
								num2 = 2;
								for (;;)
								{
									switch (num2)
									{
									case 0:
									{
										IDesignerHost designerHost;
										if (designerHost.RootComponent != null)
										{
											num2 = 8;
											continue;
										}
										goto IL_02F7;
									}
									case 1:
										num2 = 0;
										continue;
									case 3:
									{
										IDesignerHost designerHost = (IDesignerHost)context.GetService(typeof(IDesignerHost));
										num2 = 4;
										continue;
									}
									case 4:
									{
										IDesignerHost designerHost;
										if (designerHost != null)
										{
											num2 = 1;
											continue;
										}
										goto IL_02F7;
									}
									case 5:
									{
										IDesignerHost designerHost;
										component = designerHost.RootComponent;
										this.ᜂ = true;
										num2 = 9;
										continue;
									}
									case 6:
									{
										IDesignerHost designerHost;
										if (!(designerHost.RootComponent is Form))
										{
											num2 = 5;
											continue;
										}
										goto IL_02F7;
									}
									case 7:
										goto IL_0302;
									case 8:
										num2 = 6;
										continue;
									case 9:
										goto IL_02F7;
									}
									if (context != null)
									{
										num2 = 3;
										continue;
									}
									IL_02F7:
									num2 = 7;
								}
								IL_0302:
								goto IL_00C2;
							}
							catch (Exception)
							{
								goto IL_00C2;
							}
							goto IL_030D;
							IL_00C2:
							num2 = 1;
							continue;
						case 11:
							if (this.ᜂ)
							{
								num2 = 9;
								continue;
							}
							num2 = 14;
							continue;
						case 12:
							goto IL_00E3;
						case 13:
							if ((IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService)) != null)
							{
								num2 = 7;
								continue;
							}
							return value;
						case 14:
							if (true)
							{
							}
							if (this.ᜃ == null)
							{
								num2 = 8;
								continue;
							}
							goto IL_006C;
						case 15:
						{
							string text;
							value = text;
							num2 = 2;
							continue;
						}
						case 16:
							goto IL_006C;
						case 17:
						{
							string text;
							if (text != null)
							{
								num2 = 15;
								continue;
							}
							return value;
						}
						case 18:
							this.ᜃ.FileName = (string)value;
							num2 = 12;
							continue;
						}
						goto IL_005D;
						IL_006C:
						num2 = 4;
						continue;
						IL_00E3:
						num2 = 3;
						continue;
						IL_030D:
						num2 = 11;
					}
					IL_0097:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					goto Block_2;
				}
			}
			Block_2:
			if (false)
			{
			}
			return value;
		}

		// Token: 0x0600100D RID: 4109 RVA: 0x000ADB94 File Offset: 0x000ACB94
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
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
			return UITypeEditorEditStyle.Modal;
		}

		// Token: 0x0600100E RID: 4110 RVA: 0x000ADBD0 File Offset: 0x000ACBD0
		public override void PaintValue(PaintValueEventArgs e)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					IL_0023:
					Image image = null;
					for (;;)
					{
						IL_0025:
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (File.Exists(e.Value.ToString()))
								{
									num = 2;
									continue;
								}
								return;
							case 1:
								try
								{
									if (true)
									{
									}
									int width = image.Width;
									int height = image.Height;
									e.Graphics.DrawImage(image, new Rectangle(e.Bounds.Left, e.Bounds.Top, e.Bounds.Width - 1, e.Bounds.Height - 1), 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, null);
									return;
								}
								finally
								{
									image.Dispose();
								}
								goto IL_00F1;
							case 2:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0025;
								default:
									if (false)
									{
									}
									goto IL_00F1;
								}
								break;
							}
							goto IL_0023;
							IL_00F1:
							image = Image.FromFile(e.Value.ToString());
							num = 1;
						}
					}
				}
				return;
			}
		}

		// Token: 0x04000B9F RID: 2975
		private const string ᜀ = "Select Image";

		// Token: 0x04000BA0 RID: 2976
		private const string ᜁ = "Image Files(*.gif;*.jpg;*.jpeg;*.bmp;*.wmf;*.png)|*.gif;*.jpg;*.jpeg;*.bmp;*.wmf;*.png|";

		// Token: 0x04000BA1 RID: 2977
		private byte \u2593\u0094\u008E\u00A0;

		// Token: 0x04000BA2 RID: 2978
		private bool ᜂ;

		// Token: 0x04000BA3 RID: 2979
		private OpenFileDialog ᜃ;
	}
}
