using System;
using System.Text;

namespace Microsoft.Web.Services3.Security.Xml
{
	// Token: 0x0200026F RID: 623
	internal abstract class CanonicalEncoder
	{
		// Token: 0x060011F2 RID: 4594 RVA: 0x0004F43D File Offset: 0x0004E43D
		protected CanonicalEncoder()
		{
			this._encoder = CanonicalEncoder.Utf8WithoutPreamble.GetEncoder();
			this._charBuf = new char[252];
			this._byteBuf = new byte[1012];
		}

		// Token: 0x060011F3 RID: 4595 RVA: 0x0004F478 File Offset: 0x0004E478
		public void Encode(char c)
		{
			if (this._count >= 252)
			{
				this.WriteBuffer(false);
			}
			this._charBuf[this._count++] = c;
		}

		// Token: 0x060011F4 RID: 4596 RVA: 0x0004F4B4 File Offset: 0x0004E4B4
		public unsafe void Encode(string str)
		{
			fixed (char* ptr = str)
			{
				char* ptr2 = ptr + str.Length;
				for (char* ptr3 = ptr; ptr3 < ptr2; ptr3++)
				{
					this.Encode(*ptr3);
				}
			}
		}

		// Token: 0x060011F5 RID: 4597 RVA: 0x0004F4F4 File Offset: 0x0004E4F4
		public unsafe void Encode(char[] buffer, int offset, int count)
		{
			CryptoHelper.ValidateBufferBounds(buffer, offset, count);
			fixed (char* ptr = buffer)
			{
				char* ptr2 = ptr + offset;
				char* ptr3 = ptr + (offset + count);
				for (char* ptr4 = ptr2; ptr4 < ptr3; ptr4++)
				{
					this.Encode(*ptr4);
				}
			}
		}

		// Token: 0x060011F6 RID: 4598 RVA: 0x0004F54D File Offset: 0x0004E54D
		public void EncodeComment(string value, XmlDocumentPosition docPosition)
		{
			if (docPosition == XmlDocumentPosition.AfterRootElement)
			{
				this.Encode('\n');
			}
			this.Encode("<!--");
			this.EncodeWithLineBreakNormalization(value);
			this.Encode("-->");
			if (docPosition == XmlDocumentPosition.BeforeRootElement)
			{
				this.Encode('\n');
			}
		}

		// Token: 0x060011F7 RID: 4599 RVA: 0x0004F584 File Offset: 0x0004E584
		public void EncodeProcessingInstruction(string name, string text, XmlDocumentPosition docPosition)
		{
			if (docPosition == XmlDocumentPosition.AfterRootElement)
			{
				this.Encode('\n');
			}
			this.Encode("<?");
			this.Encode(name);
			if (text != null && text.Length > 0)
			{
				this.Encode(' ');
				this.EncodeWithLineBreakNormalization(text);
			}
			this.Encode("?>");
			if (docPosition == XmlDocumentPosition.BeforeRootElement)
			{
				this.Encode('\n');
			}
		}

		// Token: 0x060011F8 RID: 4600 RVA: 0x0004F5E0 File Offset: 0x0004E5E0
		public unsafe void EncodeWithLineBreakNormalization(string str)
		{
			fixed (char* ptr = str)
			{
				char* ptr2 = ptr + str.Length;
				bool flag = false;
				for (char* ptr3 = ptr; ptr3 < ptr2; ptr3++)
				{
					if (*ptr3 == '\r')
					{
						this.Encode('\n');
						flag = true;
					}
					else if (*ptr3 == '\n' && flag)
					{
						flag = false;
					}
					else
					{
						this.Encode(*ptr3);
						flag = false;
					}
				}
			}
		}

		// Token: 0x060011F9 RID: 4601 RVA: 0x0004F644 File Offset: 0x0004E644
		public unsafe void EncodeWithTranslation(char[] buffer, int offset, int count, CanonicalEncoder.XmlStringType valueType)
		{
			CryptoHelper.ValidateBufferBounds(buffer, offset, count);
			fixed (char* ptr = buffer)
			{
				char* ptr2 = ptr + offset;
				char* ptr3 = ptr + (offset + count);
				this.EncodeWithTranslation(ptr2, ptr3, valueType);
			}
		}

		// Token: 0x060011FA RID: 4602 RVA: 0x0004F690 File Offset: 0x0004E690
		public unsafe void EncodeWithTranslation(string str, CanonicalEncoder.XmlStringType valueType)
		{
			fixed (char* ptr = str)
			{
				char* ptr2 = ptr + str.Length;
				this.EncodeWithTranslation(ptr, ptr2, valueType);
			}
		}

		// Token: 0x060011FB RID: 4603 RVA: 0x0004F6C4 File Offset: 0x0004E6C4
		private unsafe void EncodeWithTranslation(char* start, char* end, CanonicalEncoder.XmlStringType valueType)
		{
			bool flag = false;
			char* ptr = start;
			while (ptr < end)
			{
				char c = *ptr;
				if (c <= '"')
				{
					switch (c)
					{
					case '\t':
						if (valueType == CanonicalEncoder.XmlStringType.AttributeValue)
						{
							this.Encode("&#x9;");
						}
						else
						{
							this.Encode(*ptr);
						}
						break;
					case '\n':
						if (valueType == CanonicalEncoder.XmlStringType.AttributeValue)
						{
							this.Encode("&#xA;");
						}
						else if (valueType != CanonicalEncoder.XmlStringType.TextContent || !flag)
						{
							this.Encode(*ptr);
						}
						break;
					case '\v':
					case '\f':
						goto IL_0107;
					case '\r':
						if (valueType == CanonicalEncoder.XmlStringType.TextContent)
						{
							this.Encode('\n');
						}
						else
						{
							this.Encode("&#xD;");
						}
						break;
					default:
						if (c != '"')
						{
							goto IL_0107;
						}
						if (valueType == CanonicalEncoder.XmlStringType.AttributeValue)
						{
							this.Encode("&quot;");
						}
						else
						{
							this.Encode(*ptr);
						}
						break;
					}
				}
				else if (c != '&')
				{
					switch (c)
					{
					case '<':
						this.Encode("&lt;");
						break;
					case '=':
						goto IL_0107;
					case '>':
						if (valueType != CanonicalEncoder.XmlStringType.AttributeValue)
						{
							this.Encode("&gt;");
						}
						else
						{
							this.Encode(*ptr);
						}
						break;
					default:
						goto IL_0107;
					}
				}
				else
				{
					this.Encode("&amp;");
				}
				IL_010F:
				flag = *ptr == '\r';
				ptr++;
				continue;
				IL_0107:
				this.Encode(*ptr);
				goto IL_010F;
			}
		}

		// Token: 0x060011FC RID: 4604 RVA: 0x0004F7F3 File Offset: 0x0004E7F3
		public void Flush()
		{
			this.WriteBuffer(true);
		}

		// Token: 0x060011FD RID: 4605 RVA: 0x0004F7FC File Offset: 0x0004E7FC
		protected virtual void ResetCore()
		{
		}

		// Token: 0x060011FE RID: 4606 RVA: 0x0004F800 File Offset: 0x0004E800
		private void WriteBuffer(bool flush)
		{
			if (this._count > 0)
			{
				int bytes = this._encoder.GetBytes(this._charBuf, 0, this._count, this._byteBuf, 0, flush);
				this.WriteBufferCore(this._byteBuf, 0, bytes, flush);
				this._count = 0;
			}
		}

		// Token: 0x060011FF RID: 4607
		protected abstract void WriteBufferCore(byte[] buffer, int offset, int count, bool flush);

		// Token: 0x04000ACE RID: 2766
		public const char Char10 = '\n';

		// Token: 0x04000ACF RID: 2767
		public const char Char13 = '\r';

		// Token: 0x04000AD0 RID: 2768
		public const char Char9 = '\t';

		// Token: 0x04000AD1 RID: 2769
		public const char Char32 = ' ';

		// Token: 0x04000AD2 RID: 2770
		private const int charBufSize = 252;

		// Token: 0x04000AD3 RID: 2771
		private const int byteBufSize = 1012;

		// Token: 0x04000AD4 RID: 2772
		private static readonly UTF8Encoding Utf8WithoutPreamble = new UTF8Encoding(false);

		// Token: 0x04000AD5 RID: 2773
		private readonly Encoder _encoder;

		// Token: 0x04000AD6 RID: 2774
		private readonly byte[] _byteBuf;

		// Token: 0x04000AD7 RID: 2775
		private readonly char[] _charBuf;

		// Token: 0x04000AD8 RID: 2776
		private int _count;

		// Token: 0x02000270 RID: 624
		public enum XmlStringType
		{
			// Token: 0x04000ADA RID: 2778
			AttributeValue,
			// Token: 0x04000ADB RID: 2779
			CDataContent,
			// Token: 0x04000ADC RID: 2780
			TextContent
		}
	}
}
