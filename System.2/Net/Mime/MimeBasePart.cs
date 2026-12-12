using System;
using System.Collections.Specialized;
using System.Net.Mail;
using System.Text;

namespace System.Net.Mime
{
	// Token: 0x02000249 RID: 585
	internal class MimeBasePart
	{
		// Token: 0x06001615 RID: 5653 RVA: 0x00072A96 File Offset: 0x00070C96
		internal MimeBasePart()
		{
		}

		// Token: 0x06001616 RID: 5654 RVA: 0x00072A9E File Offset: 0x00070C9E
		internal static bool ShouldUseBase64Encoding(Encoding encoding)
		{
			return encoding == Encoding.Unicode || encoding == Encoding.UTF8 || encoding == Encoding.UTF32 || encoding == Encoding.BigEndianUnicode;
		}

		// Token: 0x06001617 RID: 5655 RVA: 0x00072AC3 File Offset: 0x00070CC3
		internal static string EncodeHeaderValue(string value, Encoding encoding, bool base64Encoding)
		{
			return MimeBasePart.EncodeHeaderValue(value, encoding, base64Encoding, 0);
		}

		// Token: 0x06001618 RID: 5656 RVA: 0x00072AD0 File Offset: 0x00070CD0
		internal static string EncodeHeaderValue(string value, Encoding encoding, bool base64Encoding, int headerLength)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (MimeBasePart.IsAscii(value, false))
			{
				return value;
			}
			if (encoding == null)
			{
				encoding = Encoding.GetEncoding("utf-8");
			}
			EncodedStreamFactory encodedStreamFactory = new EncodedStreamFactory();
			IEncodableStream encoderForHeader = encodedStreamFactory.GetEncoderForHeader(encoding, base64Encoding, headerLength);
			byte[] bytes = encoding.GetBytes(value);
			encoderForHeader.EncodeBytes(bytes, 0, bytes.Length);
			return encoderForHeader.GetEncodedString();
		}

		// Token: 0x06001619 RID: 5657 RVA: 0x00072B28 File Offset: 0x00070D28
		internal static string DecodeHeaderValue(string value)
		{
			if (value == null || value.Length == 0)
			{
				return string.Empty;
			}
			string text = string.Empty;
			string[] array = value.Split(new char[] { '\r', '\n', ' ' }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string text2 in array)
			{
				string[] array3 = text2.Split(new char[] { '?' });
				if (array3.Length != 5 || array3[0] != "=" || array3[4] != "=")
				{
					return value;
				}
				string text3 = array3[1];
				bool flag = array3[2] == "B";
				byte[] bytes = Encoding.ASCII.GetBytes(array3[3]);
				EncodedStreamFactory encodedStreamFactory = new EncodedStreamFactory();
				IEncodableStream encoderForHeader = encodedStreamFactory.GetEncoderForHeader(Encoding.GetEncoding(text3), flag, 0);
				int num = encoderForHeader.DecodeBytes(bytes, 0, bytes.Length);
				Encoding encoding = Encoding.GetEncoding(text3);
				text += encoding.GetString(bytes, 0, num);
			}
			return text;
		}

		// Token: 0x0600161A RID: 5658 RVA: 0x00072C2C File Offset: 0x00070E2C
		internal static Encoding DecodeEncoding(string value)
		{
			if (value == null || value.Length == 0)
			{
				return null;
			}
			string[] array = value.Split(new char[] { '?', '\r', '\n' });
			if (array.Length < 5 || array[0] != "=" || array[4] != "=")
			{
				return null;
			}
			string text = array[1];
			return Encoding.GetEncoding(text);
		}

		// Token: 0x0600161B RID: 5659 RVA: 0x00072C90 File Offset: 0x00070E90
		internal static bool IsAscii(string value, bool permitCROrLF)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			foreach (char c in value)
			{
				if (c > '\u007f')
				{
					return false;
				}
				if (!permitCROrLF && (c == '\r' || c == '\n'))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600161C RID: 5660 RVA: 0x00072CE0 File Offset: 0x00070EE0
		internal static bool IsAnsi(string value, bool permitCROrLF)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			foreach (char c in value)
			{
				if (c > 'ÿ')
				{
					return false;
				}
				if (!permitCROrLF && (c == '\r' || c == '\n'))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x0600161D RID: 5661 RVA: 0x00072D30 File Offset: 0x00070F30
		// (set) Token: 0x0600161E RID: 5662 RVA: 0x00072D43 File Offset: 0x00070F43
		internal string ContentID
		{
			get
			{
				return this.Headers[MailHeaderInfo.GetString(MailHeaderID.ContentID)];
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					this.Headers.Remove(MailHeaderInfo.GetString(MailHeaderID.ContentID));
					return;
				}
				this.Headers[MailHeaderInfo.GetString(MailHeaderID.ContentID)] = value;
			}
		}

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x0600161F RID: 5663 RVA: 0x00072D71 File Offset: 0x00070F71
		// (set) Token: 0x06001620 RID: 5664 RVA: 0x00072D84 File Offset: 0x00070F84
		internal string ContentLocation
		{
			get
			{
				return this.Headers[MailHeaderInfo.GetString(MailHeaderID.ContentLocation)];
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					this.Headers.Remove(MailHeaderInfo.GetString(MailHeaderID.ContentLocation));
					return;
				}
				this.Headers[MailHeaderInfo.GetString(MailHeaderID.ContentLocation)] = value;
			}
		}

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x06001621 RID: 5665 RVA: 0x00072DB4 File Offset: 0x00070FB4
		internal NameValueCollection Headers
		{
			get
			{
				if (this.headers == null)
				{
					this.headers = new HeaderCollection();
				}
				if (this.contentType == null)
				{
					this.contentType = new ContentType();
				}
				this.contentType.PersistIfNeeded(this.headers, false);
				if (this.contentDisposition != null)
				{
					this.contentDisposition.PersistIfNeeded(this.headers, false);
				}
				return this.headers;
			}
		}

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x06001622 RID: 5666 RVA: 0x00072E19 File Offset: 0x00071019
		// (set) Token: 0x06001623 RID: 5667 RVA: 0x00072E34 File Offset: 0x00071034
		internal ContentType ContentType
		{
			get
			{
				if (this.contentType == null)
				{
					this.contentType = new ContentType();
				}
				return this.contentType;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.contentType = value;
				this.contentType.PersistIfNeeded((HeaderCollection)this.Headers, true);
			}
		}

		// Token: 0x06001624 RID: 5668 RVA: 0x00072E64 File Offset: 0x00071064
		internal void PrepareHeaders(bool allowUnicode)
		{
			this.contentType.PersistIfNeeded((HeaderCollection)this.Headers, false);
			this.headers.InternalSet(MailHeaderInfo.GetString(MailHeaderID.ContentType), this.contentType.Encode(allowUnicode));
			if (this.contentDisposition != null)
			{
				this.contentDisposition.PersistIfNeeded((HeaderCollection)this.Headers, false);
				this.headers.InternalSet(MailHeaderInfo.GetString(MailHeaderID.ContentDisposition), this.contentDisposition.Encode(allowUnicode));
			}
		}

		// Token: 0x06001625 RID: 5669 RVA: 0x00072EE1 File Offset: 0x000710E1
		internal virtual void Send(BaseWriter writer, bool allowUnicode)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001626 RID: 5670 RVA: 0x00072EE8 File Offset: 0x000710E8
		internal virtual IAsyncResult BeginSend(BaseWriter writer, AsyncCallback callback, bool allowUnicode, object state)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001627 RID: 5671 RVA: 0x00072EF0 File Offset: 0x000710F0
		internal void EndSend(IAsyncResult asyncResult)
		{
			if (asyncResult == null)
			{
				throw new ArgumentNullException("asyncResult");
			}
			LazyAsyncResult lazyAsyncResult = asyncResult as MimeBasePart.MimePartAsyncResult;
			if (lazyAsyncResult == null || lazyAsyncResult.AsyncObject != this)
			{
				throw new ArgumentException(SR.GetString("net_io_invalidasyncresult"), "asyncResult");
			}
			if (lazyAsyncResult.EndCalled)
			{
				throw new InvalidOperationException(SR.GetString("net_io_invalidendcall", new object[] { "EndSend" }));
			}
			lazyAsyncResult.InternalWaitForCompletion();
			lazyAsyncResult.EndCalled = true;
			if (lazyAsyncResult.Result is Exception)
			{
				throw (Exception)lazyAsyncResult.Result;
			}
		}

		// Token: 0x0400170E RID: 5902
		protected ContentType contentType;

		// Token: 0x0400170F RID: 5903
		protected ContentDisposition contentDisposition;

		// Token: 0x04001710 RID: 5904
		private HeaderCollection headers;

		// Token: 0x04001711 RID: 5905
		internal const string defaultCharSet = "utf-8";

		// Token: 0x02000794 RID: 1940
		internal class MimePartAsyncResult : LazyAsyncResult
		{
			// Token: 0x060042AE RID: 17070 RVA: 0x001171F4 File Offset: 0x001153F4
			internal MimePartAsyncResult(MimeBasePart part, object state, AsyncCallback callback)
				: base(part, state, callback)
			{
			}
		}
	}
}
