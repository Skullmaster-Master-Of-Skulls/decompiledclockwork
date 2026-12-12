using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Widget
{
	/// <summary>
	/// Represents base class of XFDF.
	/// </summary>
	// Token: 0x02000085 RID: 133
	public class XFdfDocument
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="filename">The filename.</param>
		// Token: 0x06000450 RID: 1104 RVA: 0x00089090 File Offset: 0x00088090
		public XFdfDocument(string filename)
		{
			this.ᜁ = filename;
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x000890C0 File Offset: 0x000880C0
		internal void ᜀ(object A_0, object A_1)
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
			this.ᜀ.Add(A_0, A_1);
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x00089108 File Offset: 0x00088108
		internal void ᜀ(Stream A_0)
		{
			int num = 19;
			switch (0)
			{
			default:
			{
				if (true)
				{
				}
				XmlTextWriter xmlTextWriter = new XmlTextWriter(A_0, new UTF8Encoding());
				xmlTextWriter.Formatting = Formatting.Indented;
				xmlTextWriter.WriteStartDocument();
				xmlTextWriter.WriteStartElement(PdfNamedAction.b("\ue990\uf592\uf194\uf196", num).ToLower());
				xmlTextWriter.WriteAttributeString(PdfNamedAction.b("\ue990ﺒ璉練\uea98", num), null, null, PdfNamedAction.b("戀\ue792\ue194\ue796ꎘ뒚늜\uf19e튠趢쒤쎦욨즪좬膮튰\udcb2\ud8b4颶솸\uddba\ud9bc\ud9be\ueec0", num));
				xmlTextWriter.WriteAttributeString(PdfNamedAction.b("\ue990ﺒ璉", num), PdfNamedAction.b("\ue290\ue392\uf494\uf496ﲘ", num), null, PdfNamedAction.b("\ue190\ue192\uf094\ue496ﲘ\ue99a\ueb9c爵", num));
				xmlTextWriter.WriteStartElement(PdfNamedAction.b("힐朗\uf094ﮖﶘ\ue89a", num).ToLower());
				using (Dictionary<object, object>.Enumerator enumerator = this.ᜀ.GetEnumerator())
				{
					int num2 = 8;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							KeyValuePair<object, object> keyValuePair;
							spr\u2077 spr_u = keyValuePair.Value as spr\u2077;
							IEnumerator enumerator2 = spr_u.ᜀ();
							num2 = 4;
							continue;
						}
						case 1:
							goto IL_0332;
						case 2:
							goto IL_0136;
						case 3:
						{
							if (!enumerator.MoveNext())
							{
								num2 = 1;
								continue;
							}
							KeyValuePair<object, object> keyValuePair = enumerator.Current;
							xmlTextWriter.WriteStartElement(PdfNamedAction.b("\uf790朗\uf094ﮖﶘ", num));
							xmlTextWriter.WriteAttributeString(PdfNamedAction.b("\udf90\uf292\uf894\uf296", num).ToLower(), keyValuePair.Key.ToString());
							num2 = 7;
							continue;
						}
						case 4:
							try
							{
								num2 = 2;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											continue;
										default:
											if (false)
											{
											}
											break;
										}
										break;
									case 1:
									{
										IEnumerator enumerator2;
										if (!enumerator2.MoveNext())
										{
											num2 = 3;
											continue;
										}
										sprᡧ sprᡧ = (sprᡧ)enumerator2.Current;
										xmlTextWriter.WriteStartElement(PdfNamedAction.b("\ue790\uf292璉\ue296ﲘ", num));
										xmlTextWriter.WriteString(sprᡧ.ᜋ().ToString());
										xmlTextWriter.WriteEndElement();
										num2 = 0;
										continue;
									}
									case 3:
										num2 = 4;
										continue;
									case 4:
										goto IL_02E4;
									}
									IL_025C:
									num2 = 1;
									continue;
									goto IL_025C;
								}
								IL_02E4:
								goto IL_0136;
							}
							finally
							{
								for (;;)
								{
									IEnumerator enumerator2;
									IDisposable disposable = enumerator2 as IDisposable;
									num2 = 2;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											goto IL_032F;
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
											goto IL_0331;
										}
										break;
									}
								}
								IL_032F:
								IL_0331:;
							}
							goto IL_0332;
						case 6:
							goto IL_033E;
						case 7:
						{
							KeyValuePair<object, object> keyValuePair;
							if (keyValuePair.Value.GetType().Name == PdfNamedAction.b("손\uf792\uf394횖\ueb98\ue99aﲜ\ue69e", num))
							{
								num2 = 0;
								continue;
							}
							xmlTextWriter.WriteStartElement(PdfNamedAction.b("\ue790\uf292璉\ue296ﲘ", num));
							xmlTextWriter.WriteString(keyValuePair.Value.ToString());
							xmlTextWriter.WriteEndElement();
							num2 = 2;
							continue;
						}
						}
						goto IL_010E;
						IL_0136:
						xmlTextWriter.WriteEndElement();
						num2 = 5;
						continue;
						IL_020B:
						num2 = 3;
						continue;
						IL_010E:
						goto IL_020B;
						IL_0332:
						num2 = 6;
					}
					IL_033E:;
				}
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteStartElement(PdfNamedAction.b("\uf790", num));
				xmlTextWriter.WriteAttributeString(PdfNamedAction.b("戀\ue192\uf094\uf196", num), this.ᜁ);
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteEndDocument();
				xmlTextWriter.Flush();
				return;
			}
			}
		}

		// Token: 0x0400051A RID: 1306
		private long \u25D8\u009B\u009E\u00A3;

		// Token: 0x0400051B RID: 1307
		private Dictionary<object, object> ᜀ = new Dictionary<object, object>();

		// Token: 0x0400051C RID: 1308
		private string ᜁ = "";
	}
}
