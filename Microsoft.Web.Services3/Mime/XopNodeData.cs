using System;
using System.IO;
using Microsoft.Web.Services3.Utilities;

namespace Microsoft.Web.Services3.Mime
{
	// Token: 0x02000102 RID: 258
	internal class XopNodeData
	{
		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000874 RID: 2164 RVA: 0x00024057 File Offset: 0x00023057
		public XopNodeData.DataType Type
		{
			get
			{
				return this._type;
			}
		}

		// Token: 0x06000875 RID: 2165 RVA: 0x0002405F File Offset: 0x0002305F
		public XopNodeData(XopContentsNode owner)
		{
			this._owner = owner;
		}

		// Token: 0x06000876 RID: 2166 RVA: 0x0002406E File Offset: 0x0002306E
		private void ClearData()
		{
			this._type = XopNodeData.DataType.None;
			this._byteData = null;
			this._contentId = null;
			this._streamData = null;
			this._stringData = null;
		}

		// Token: 0x06000877 RID: 2167 RVA: 0x00024094 File Offset: 0x00023094
		private void ConvertTo(XopNodeData.DataType typeDesired)
		{
			if (typeDesired == this._type)
			{
				return;
			}
			if (typeDesired == XopNodeData.DataType.String)
			{
				if (this._owner.Locked)
				{
					throw new XopDocumentException(SR.GetString("WSE1600"));
				}
				byte[] array = this.ConvertContentsToBytes();
				this.ClearData();
				this._stringData = Convert.ToBase64String(array);
				this._type = XopNodeData.DataType.String;
				return;
			}
			else
			{
				if (typeDesired == XopNodeData.DataType.ByteArray)
				{
					byte[] array2 = this.ConvertContentsToBytes();
					this.ClearData();
					this._byteData = array2;
					this._type = XopNodeData.DataType.ByteArray;
					return;
				}
				if (typeDesired == XopNodeData.DataType.Stream)
				{
					Stream stream = this.ConvertContentsToStream();
					this.ClearData();
					this._streamData = stream;
					this._type = XopNodeData.DataType.Stream;
					return;
				}
				throw new InvalidOperationException();
			}
		}

		// Token: 0x06000878 RID: 2168 RVA: 0x00024134 File Offset: 0x00023134
		private byte[] ConvertContentsToBytes()
		{
			byte[] array = null;
			switch (this._type)
			{
			case XopNodeData.DataType.String:
				try
				{
					return Convert.FromBase64String(this._stringData);
				}
				catch (FormatException)
				{
					throw new XopDocumentException(SR.GetString("WSE1601", new object[] { this._stringData }));
				}
				break;
			case XopNodeData.DataType.ByteArray:
				return this._byteData;
			case XopNodeData.DataType.Stream:
				break;
			case XopNodeData.DataType.DemandLoadedStream:
				this.ConvertTo(XopNodeData.DataType.Stream);
				return this.ConvertContentsToBytes();
			default:
				throw new InvalidOperationException();
			}
			array = XopNodeData.GetBufferSafelyFromStream(this._streamData);
			return array;
		}

		// Token: 0x06000879 RID: 2169 RVA: 0x000241D0 File Offset: 0x000231D0
		private Stream ConvertContentsToStream()
		{
			Stream stream;
			switch (this._type)
			{
			case XopNodeData.DataType.String:
			{
				byte[] array = Convert.FromBase64String(this._stringData);
				stream = new MemoryStream(array, 0, array.Length, true, true);
				break;
			}
			case XopNodeData.DataType.ByteArray:
				stream = new MemoryStream(this._byteData, 0, this._byteData.Length, true, true);
				break;
			case XopNodeData.DataType.Stream:
				stream = this._streamData;
				break;
			case XopNodeData.DataType.DemandLoadedStream:
				stream = this.LoadXopStream();
				break;
			default:
				throw new InvalidOperationException();
			}
			return stream;
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x0002424C File Offset: 0x0002324C
		private static byte[] GetBufferSafelyFromStream(Stream stream)
		{
			byte[] array = null;
			MemoryStream memoryStream = stream as MemoryStream;
			if (memoryStream != null)
			{
				byte[] array2 = null;
				try
				{
					array2 = memoryStream.GetBuffer();
				}
				catch (UnauthorizedAccessException)
				{
					array2 = null;
				}
				array = XopNodeData.GetMemoryStreamBuffer(memoryStream, array2);
			}
			if (array == null)
			{
				memoryStream = IOHelper.ReadIntoMemoryStream(stream);
				array = XopNodeData.GetBufferSafelyFromStream(memoryStream);
			}
			return array;
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x000242A0 File Offset: 0x000232A0
		private static byte[] GetMemoryStreamBuffer(MemoryStream ms, byte[] rawBuffer)
		{
			if (rawBuffer != null && ms.Position == 0L && ms.Length == (long)rawBuffer.Length)
			{
				return rawBuffer;
			}
			long num = ms.Length - ms.Position;
			byte[] array = new byte[num];
			ms.Read(array, 0, (int)num);
			return array;
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x000242EC File Offset: 0x000232EC
		private Stream LoadXopStream()
		{
			XopDocument xopDocument = (XopDocument)this._owner.OwnerDocument;
			return xopDocument.GetStreamForContentId(this._contentId);
		}

		// Token: 0x0600087D RID: 2173 RVA: 0x00024318 File Offset: 0x00023318
		public string GetString()
		{
			string text = string.Empty;
			switch (this._type)
			{
			case XopNodeData.DataType.String:
				text = this._stringData;
				break;
			case XopNodeData.DataType.ByteArray:
				text = Convert.ToBase64String(this._byteData);
				break;
			case XopNodeData.DataType.Stream:
			case XopNodeData.DataType.DemandLoadedStream:
				this.ConvertTo(XopNodeData.DataType.ByteArray);
				text = Convert.ToBase64String(this._byteData);
				break;
			default:
				throw new InvalidOperationException();
			}
			return text;
		}

		// Token: 0x0600087E RID: 2174 RVA: 0x0002437D File Offset: 0x0002337D
		public byte[] GetBinary()
		{
			this.ConvertTo(XopNodeData.DataType.ByteArray);
			return this._byteData;
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x0002438C File Offset: 0x0002338C
		public Stream GetStream()
		{
			this.ConvertTo(XopNodeData.DataType.Stream);
			return this._streamData;
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x0002439B File Offset: 0x0002339B
		public void SetAsString(string text)
		{
			this.ClearData();
			this._type = XopNodeData.DataType.String;
			this._stringData = text;
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x000243B1 File Offset: 0x000233B1
		public void SetAsBinary(byte[] octets)
		{
			this.ClearData();
			this._type = XopNodeData.DataType.ByteArray;
			this._byteData = octets;
		}

		// Token: 0x06000882 RID: 2178 RVA: 0x000243C7 File Offset: 0x000233C7
		public void SetAsStream(Stream stream)
		{
			this.ClearData();
			this._type = XopNodeData.DataType.Stream;
			this._streamData = stream;
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x000243DD File Offset: 0x000233DD
		public void SetAsXopStream(string contentId)
		{
			this.ClearData();
			this._type = XopNodeData.DataType.DemandLoadedStream;
			this._contentId = contentId;
		}

		// Token: 0x04000637 RID: 1591
		private XopNodeData.DataType _type;

		// Token: 0x04000638 RID: 1592
		private string _stringData;

		// Token: 0x04000639 RID: 1593
		private string _contentId;

		// Token: 0x0400063A RID: 1594
		private Stream _streamData;

		// Token: 0x0400063B RID: 1595
		private byte[] _byteData;

		// Token: 0x0400063C RID: 1596
		private XopContentsNode _owner;

		// Token: 0x02000103 RID: 259
		public enum DataType
		{
			// Token: 0x0400063E RID: 1598
			String,
			// Token: 0x0400063F RID: 1599
			ByteArray,
			// Token: 0x04000640 RID: 1600
			Stream,
			// Token: 0x04000641 RID: 1601
			DemandLoadedStream,
			// Token: 0x04000642 RID: 1602
			None
		}
	}
}
