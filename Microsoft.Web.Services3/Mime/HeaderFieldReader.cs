using System;
using System.IO;

namespace Microsoft.Web.Services3.Mime
{
	// Token: 0x020000E3 RID: 227
	internal class HeaderFieldReader
	{
		// Token: 0x0600073D RID: 1853 RVA: 0x0001F86C File Offset: 0x0001E86C
		public HeaderFieldReader(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			this._stream = stream;
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x0600073E RID: 1854 RVA: 0x0001F899 File Offset: 0x0001E899
		public string Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x0600073F RID: 1855 RVA: 0x0001F8A1 File Offset: 0x0001E8A1
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x0001F8A9 File Offset: 0x0001E8A9
		public void Close()
		{
			this._stream.Close();
			this._readState = HeaderFieldReader.ReadState.EOF;
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x0001F8C0 File Offset: 0x0001E8C0
		private unsafe bool ProcessBuffer()
		{
			fixed (byte* buffer = this._buffer)
			{
				byte* ptr = buffer + this._offset;
				byte* ptr2 = buffer + this._length;
				byte* ptr3 = ptr;
				switch (this._readState)
				{
				case HeaderFieldReader.ReadState.ReadName:
					while (ptr3 < ptr2)
					{
						if (*ptr3 == 58)
						{
							this.AppendName(new string((sbyte*)ptr, 0, (int)((long)(ptr3 - ptr))));
							ptr3++;
							goto IL_00FF;
						}
						if (*ptr3 >= 65 && *ptr3 <= 90)
						{
							byte* ptr4 = ptr3;
							*ptr4 += 32;
						}
						else if (*ptr3 < 33 || *ptr3 > 126)
						{
							if (this._name != null || *ptr3 != 13)
							{
								throw new FormatException(SR.GetString("WSE2163"));
							}
							goto IL_01DA;
						}
						ptr3++;
					}
					this.AppendName(new string((sbyte*)ptr, 0, (int)((long)(ptr3 - ptr))));
					this._readState = HeaderFieldReader.ReadState.ReadName;
					goto IL_01F4;
				case HeaderFieldReader.ReadState.SkipWS:
					break;
				case HeaderFieldReader.ReadState.ReadValue:
					goto IL_010F;
				case HeaderFieldReader.ReadState.ReadLF:
					goto IL_0173;
				case HeaderFieldReader.ReadState.ReadWS:
					goto IL_019D;
				case HeaderFieldReader.ReadState.EOF:
					goto IL_01DA;
				default:
					goto IL_01F4;
				}
				IL_00FF:
				while (ptr3 < ptr2)
				{
					if (*ptr3 != 9 && *ptr3 != 32)
					{
						goto IL_010F;
					}
					ptr3++;
				}
				this._readState = HeaderFieldReader.ReadState.SkipWS;
				goto IL_01F4;
				IL_010F:
				ptr = ptr3;
				while (ptr3 < ptr2)
				{
					if (*ptr3 == 13)
					{
						this.AppendValue(new string((sbyte*)ptr, 0, (int)((long)(ptr3 - ptr))));
						ptr3++;
						goto IL_0173;
					}
					if (*ptr3 == 10)
					{
						throw new FormatException(SR.GetString("WSE2199"));
					}
					ptr3++;
				}
				this.AppendValue(new string((sbyte*)ptr, 0, (int)((long)(ptr3 - ptr))));
				this._readState = HeaderFieldReader.ReadState.ReadValue;
				goto IL_01F4;
				IL_0173:
				if (ptr3 >= ptr2)
				{
					this._readState = HeaderFieldReader.ReadState.ReadLF;
					goto IL_01F4;
				}
				if (*ptr3 != 10)
				{
					throw new FormatException(SR.GetString("WSE2199"));
				}
				ptr3++;
				IL_019D:
				if (ptr3 >= ptr2)
				{
					this._readState = HeaderFieldReader.ReadState.ReadWS;
					goto IL_01F4;
				}
				if (*ptr3 != 32 && *ptr3 != 9)
				{
					this._readState = HeaderFieldReader.ReadState.ReadName;
					this._offset = (int)((long)(ptr3 - buffer));
					return true;
				}
				ptr3++;
				goto IL_010F;
				IL_01DA:
				this._readState = HeaderFieldReader.ReadState.EOF;
				this._offset = (int)((long)(ptr3 - buffer));
				return true;
				IL_01F4:
				this._offset = (int)((long)(ptr3 - buffer));
			}
			return false;
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x0001FAD6 File Offset: 0x0001EAD6
		private bool BufferEnd()
		{
			if (this._length != 0)
			{
				return false;
			}
			if (this._readState != HeaderFieldReader.ReadState.ReadWS && this._readState != HeaderFieldReader.ReadState.ReadValue)
			{
				throw new FormatException(SR.GetString("WSE2199"));
			}
			this._readState = HeaderFieldReader.ReadState.EOF;
			return true;
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x0001FB0C File Offset: 0x0001EB0C
		public bool Read()
		{
			this._name = null;
			this._value = null;
			while (this._readState != HeaderFieldReader.ReadState.EOF)
			{
				if (this._offset == this._length)
				{
					this._length = this._stream.Read(this._buffer, 0, this._buffer.Length);
					this._offset = 0;
					if (this.BufferEnd())
					{
						break;
					}
				}
				if (this.ProcessBuffer())
				{
					break;
				}
			}
			return this._value != null;
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x0001FB84 File Offset: 0x0001EB84
		public void Reset(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			if (this._readState != HeaderFieldReader.ReadState.EOF)
			{
				throw new InvalidOperationException(SR.GetString("WSE2200"));
			}
			this._stream = stream;
			this._readState = HeaderFieldReader.ReadState.ReadName;
			this._length = 0;
			this._offset = 0;
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x0001FBD4 File Offset: 0x0001EBD4
		private void AppendValue(string value)
		{
			if (this._value == null)
			{
				this._value = value;
				return;
			}
			this._value += value;
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x0001FBF8 File Offset: 0x0001EBF8
		private void AppendName(string value)
		{
			if (this._name == null)
			{
				this._name = value;
				return;
			}
			this._name += value;
		}

		// Token: 0x040005B4 RID: 1460
		private string _value;

		// Token: 0x040005B5 RID: 1461
		private byte[] _buffer = new byte[1024];

		// Token: 0x040005B6 RID: 1462
		private int _length;

		// Token: 0x040005B7 RID: 1463
		private string _name;

		// Token: 0x040005B8 RID: 1464
		private int _offset;

		// Token: 0x040005B9 RID: 1465
		private HeaderFieldReader.ReadState _readState;

		// Token: 0x040005BA RID: 1466
		private Stream _stream;

		// Token: 0x020000E4 RID: 228
		private enum ReadState
		{
			// Token: 0x040005BC RID: 1468
			ReadName,
			// Token: 0x040005BD RID: 1469
			SkipWS,
			// Token: 0x040005BE RID: 1470
			ReadValue,
			// Token: 0x040005BF RID: 1471
			ReadLF,
			// Token: 0x040005C0 RID: 1472
			ReadWS,
			// Token: 0x040005C1 RID: 1473
			EOF
		}
	}
}
