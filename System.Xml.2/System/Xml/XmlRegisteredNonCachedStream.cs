using System;
using System.IO;

namespace System.Xml
{
	// Token: 0x02000080 RID: 128
	internal class XmlRegisteredNonCachedStream : Stream
	{
		// Token: 0x060004B5 RID: 1205 RVA: 0x00012298 File Offset: 0x00010498
		internal XmlRegisteredNonCachedStream(Stream stream, XmlDownloadManager downloadManager, string host)
		{
			this.stream = stream;
			this.downloadManager = downloadManager;
			this.host = host;
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x000122B8 File Offset: 0x000104B8
		~XmlRegisteredNonCachedStream()
		{
			if (this.downloadManager != null)
			{
				this.downloadManager.Remove(this.host);
			}
			this.stream = null;
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x00012300 File Offset: 0x00010500
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && this.stream != null)
				{
					if (this.downloadManager != null)
					{
						this.downloadManager.Remove(this.host);
					}
					this.stream.Close();
				}
				this.stream = null;
				GC.SuppressFinalize(this);
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x00012364 File Offset: 0x00010564
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return this.stream.BeginRead(buffer, offset, count, callback, state);
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x00012378 File Offset: 0x00010578
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return this.stream.BeginWrite(buffer, offset, count, callback, state);
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x0001238C File Offset: 0x0001058C
		public override int EndRead(IAsyncResult asyncResult)
		{
			return this.stream.EndRead(asyncResult);
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x0001239A File Offset: 0x0001059A
		public override void EndWrite(IAsyncResult asyncResult)
		{
			this.stream.EndWrite(asyncResult);
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x000123A8 File Offset: 0x000105A8
		public override void Flush()
		{
			this.stream.Flush();
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x000123B5 File Offset: 0x000105B5
		public override int Read(byte[] buffer, int offset, int count)
		{
			return this.stream.Read(buffer, offset, count);
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x000123C5 File Offset: 0x000105C5
		public override int ReadByte()
		{
			return this.stream.ReadByte();
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x000123D2 File Offset: 0x000105D2
		public override long Seek(long offset, SeekOrigin origin)
		{
			return this.stream.Seek(offset, origin);
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x000123E1 File Offset: 0x000105E1
		public override void SetLength(long value)
		{
			this.stream.SetLength(value);
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x000123EF File Offset: 0x000105EF
		public override void Write(byte[] buffer, int offset, int count)
		{
			this.stream.Write(buffer, offset, count);
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x000123FF File Offset: 0x000105FF
		public override void WriteByte(byte value)
		{
			this.stream.WriteByte(value);
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060004C3 RID: 1219 RVA: 0x0001240D File Offset: 0x0001060D
		public override bool CanRead
		{
			get
			{
				return this.stream.CanRead;
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060004C4 RID: 1220 RVA: 0x0001241A File Offset: 0x0001061A
		public override bool CanSeek
		{
			get
			{
				return this.stream.CanSeek;
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060004C5 RID: 1221 RVA: 0x00012427 File Offset: 0x00010627
		public override bool CanWrite
		{
			get
			{
				return this.stream.CanWrite;
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060004C6 RID: 1222 RVA: 0x00012434 File Offset: 0x00010634
		public override long Length
		{
			get
			{
				return this.stream.Length;
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060004C7 RID: 1223 RVA: 0x00012441 File Offset: 0x00010641
		// (set) Token: 0x060004C8 RID: 1224 RVA: 0x0001244E File Offset: 0x0001064E
		public override long Position
		{
			get
			{
				return this.stream.Position;
			}
			set
			{
				this.stream.Position = value;
			}
		}

		// Token: 0x040001EF RID: 495
		protected Stream stream;

		// Token: 0x040001F0 RID: 496
		private XmlDownloadManager downloadManager;

		// Token: 0x040001F1 RID: 497
		private string host;
	}
}
