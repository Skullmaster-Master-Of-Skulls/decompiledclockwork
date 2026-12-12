using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace System.Xml
{
	// Token: 0x020000CB RID: 203
	internal class XmlCharCheckingReader : XmlWrappingReader
	{
		// Token: 0x060007E1 RID: 2017 RVA: 0x000197C4 File Offset: 0x000179C4
		internal XmlCharCheckingReader(XmlReader reader, bool checkCharacters, bool ignoreWhitespace, bool ignoreComments, bool ignorePis, DtdProcessing dtdProcessing)
			: base(reader)
		{
			this.state = XmlCharCheckingReader.State.Initial;
			this.checkCharacters = checkCharacters;
			this.ignoreWhitespace = ignoreWhitespace;
			this.ignoreComments = ignoreComments;
			this.ignorePis = ignorePis;
			this.dtdProcessing = dtdProcessing;
			this.lastNodeType = XmlNodeType.None;
			if (checkCharacters)
			{
				this.xmlCharType = XmlCharType.Instance;
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x060007E2 RID: 2018 RVA: 0x0001981C File Offset: 0x00017A1C
		public override XmlReaderSettings Settings
		{
			get
			{
				XmlReaderSettings xmlReaderSettings = this.reader.Settings;
				if (xmlReaderSettings == null)
				{
					xmlReaderSettings = new XmlReaderSettings();
				}
				else
				{
					xmlReaderSettings = xmlReaderSettings.Clone();
				}
				if (this.checkCharacters)
				{
					xmlReaderSettings.CheckCharacters = true;
				}
				if (this.ignoreWhitespace)
				{
					xmlReaderSettings.IgnoreWhitespace = true;
				}
				if (this.ignoreComments)
				{
					xmlReaderSettings.IgnoreComments = true;
				}
				if (this.ignorePis)
				{
					xmlReaderSettings.IgnoreProcessingInstructions = true;
				}
				if (this.dtdProcessing != (DtdProcessing)(-1))
				{
					xmlReaderSettings.DtdProcessing = this.dtdProcessing;
				}
				xmlReaderSettings.ReadOnly = true;
				return xmlReaderSettings;
			}
		}

		// Token: 0x060007E3 RID: 2019 RVA: 0x000198A0 File Offset: 0x00017AA0
		public override bool MoveToAttribute(string name)
		{
			if (this.state == XmlCharCheckingReader.State.InReadBinary)
			{
				this.FinishReadBinary();
			}
			return this.reader.MoveToAttribute(name);
		}

		// Token: 0x060007E4 RID: 2020 RVA: 0x000198BD File Offset: 0x00017ABD
		public override bool MoveToAttribute(string name, string ns)
		{
			if (this.state == XmlCharCheckingReader.State.InReadBinary)
			{
				this.FinishReadBinary();
			}
			return this.reader.MoveToAttribute(name, ns);
		}

		// Token: 0x060007E5 RID: 2021 RVA: 0x000198DB File Offset: 0x00017ADB
		public override void MoveToAttribute(int i)
		{
			if (this.state == XmlCharCheckingReader.State.InReadBinary)
			{
				this.FinishReadBinary();
			}
			this.reader.MoveToAttribute(i);
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x000198F8 File Offset: 0x00017AF8
		public override bool MoveToFirstAttribute()
		{
			if (this.state == XmlCharCheckingReader.State.InReadBinary)
			{
				this.FinishReadBinary();
			}
			return this.reader.MoveToFirstAttribute();
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x00019914 File Offset: 0x00017B14
		public override bool MoveToNextAttribute()
		{
			if (this.state == XmlCharCheckingReader.State.InReadBinary)
			{
				this.FinishReadBinary();
			}
			return this.reader.MoveToNextAttribute();
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x00019930 File Offset: 0x00017B30
		public override bool MoveToElement()
		{
			if (this.state == XmlCharCheckingReader.State.InReadBinary)
			{
				this.FinishReadBinary();
			}
			return this.reader.MoveToElement();
		}

		// Token: 0x060007E9 RID: 2025 RVA: 0x0001994C File Offset: 0x00017B4C
		public override bool Read()
		{
			switch (this.state)
			{
			case XmlCharCheckingReader.State.Initial:
				this.state = XmlCharCheckingReader.State.Interactive;
				if (this.reader.ReadState != ReadState.Initial)
				{
					goto IL_0055;
				}
				break;
			case XmlCharCheckingReader.State.InReadBinary:
				this.FinishReadBinary();
				this.state = XmlCharCheckingReader.State.Interactive;
				break;
			case XmlCharCheckingReader.State.Error:
				return false;
			case XmlCharCheckingReader.State.Interactive:
				break;
			default:
				return false;
			}
			if (!this.reader.Read())
			{
				return false;
			}
			IL_0055:
			XmlNodeType nodeType = this.reader.NodeType;
			if (!this.checkCharacters)
			{
				switch (nodeType)
				{
				case XmlNodeType.ProcessingInstruction:
					if (this.ignorePis)
					{
						return this.Read();
					}
					break;
				case XmlNodeType.Comment:
					if (this.ignoreComments)
					{
						return this.Read();
					}
					break;
				case XmlNodeType.DocumentType:
					if (this.dtdProcessing == DtdProcessing.Prohibit)
					{
						this.Throw("Xml_DtdIsProhibitedEx", string.Empty);
					}
					else if (this.dtdProcessing == DtdProcessing.Ignore)
					{
						return this.Read();
					}
					break;
				case XmlNodeType.Whitespace:
					if (this.ignoreWhitespace)
					{
						return this.Read();
					}
					break;
				}
				return true;
			}
			switch (nodeType)
			{
			case XmlNodeType.Element:
				if (this.checkCharacters)
				{
					this.ValidateQName(this.reader.Prefix, this.reader.LocalName);
					if (this.reader.MoveToFirstAttribute())
					{
						do
						{
							this.ValidateQName(this.reader.Prefix, this.reader.LocalName);
							this.CheckCharacters(this.reader.Value);
						}
						while (this.reader.MoveToNextAttribute());
						this.reader.MoveToElement();
					}
				}
				break;
			case XmlNodeType.Text:
			case XmlNodeType.CDATA:
				if (this.checkCharacters)
				{
					this.CheckCharacters(this.reader.Value);
				}
				break;
			case XmlNodeType.EntityReference:
				if (this.checkCharacters)
				{
					this.ValidateQName(this.reader.Name);
				}
				break;
			case XmlNodeType.ProcessingInstruction:
				if (this.ignorePis)
				{
					return this.Read();
				}
				if (this.checkCharacters)
				{
					this.ValidateQName(this.reader.Name);
					this.CheckCharacters(this.reader.Value);
				}
				break;
			case XmlNodeType.Comment:
				if (this.ignoreComments)
				{
					return this.Read();
				}
				if (this.checkCharacters)
				{
					this.CheckCharacters(this.reader.Value);
				}
				break;
			case XmlNodeType.DocumentType:
				if (this.dtdProcessing == DtdProcessing.Prohibit)
				{
					this.Throw("Xml_DtdIsProhibitedEx", string.Empty);
				}
				else if (this.dtdProcessing == DtdProcessing.Ignore)
				{
					return this.Read();
				}
				if (this.checkCharacters)
				{
					this.ValidateQName(this.reader.Name);
					this.CheckCharacters(this.reader.Value);
					string text = this.reader.GetAttribute("SYSTEM");
					if (text != null)
					{
						this.CheckCharacters(text);
					}
					text = this.reader.GetAttribute("PUBLIC");
					int num;
					if (text != null && (num = this.xmlCharType.IsPublicId(text)) >= 0)
					{
						this.Throw("Xml_InvalidCharacter", XmlException.BuildCharExceptionArgs(text, num));
					}
				}
				break;
			case XmlNodeType.Whitespace:
				if (this.ignoreWhitespace)
				{
					return this.Read();
				}
				if (this.checkCharacters)
				{
					this.CheckWhitespace(this.reader.Value);
				}
				break;
			case XmlNodeType.SignificantWhitespace:
				if (this.checkCharacters)
				{
					this.CheckWhitespace(this.reader.Value);
				}
				break;
			case XmlNodeType.EndElement:
				if (this.checkCharacters)
				{
					this.ValidateQName(this.reader.Prefix, this.reader.LocalName);
				}
				break;
			}
			this.lastNodeType = nodeType;
			return true;
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x060007EA RID: 2026 RVA: 0x00019CE0 File Offset: 0x00017EE0
		public override ReadState ReadState
		{
			get
			{
				switch (this.state)
				{
				case XmlCharCheckingReader.State.Initial:
					if (this.reader.ReadState != ReadState.Closed)
					{
						return ReadState.Initial;
					}
					return ReadState.Closed;
				case XmlCharCheckingReader.State.Error:
					return ReadState.Error;
				}
				return this.reader.ReadState;
			}
		}

		// Token: 0x060007EB RID: 2027 RVA: 0x00019D2B File Offset: 0x00017F2B
		public override bool ReadAttributeValue()
		{
			if (this.state == XmlCharCheckingReader.State.InReadBinary)
			{
				this.FinishReadBinary();
			}
			return this.reader.ReadAttributeValue();
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x060007EC RID: 2028 RVA: 0x00019D47 File Offset: 0x00017F47
		public override bool CanReadBinaryContent
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x00019D4C File Offset: 0x00017F4C
		public override int ReadContentAsBase64(byte[] buffer, int index, int count)
		{
			if (this.ReadState != ReadState.Interactive)
			{
				return 0;
			}
			if (this.state != XmlCharCheckingReader.State.InReadBinary)
			{
				if (base.CanReadBinaryContent && !this.checkCharacters)
				{
					this.readBinaryHelper = null;
					this.state = XmlCharCheckingReader.State.InReadBinary;
					return base.ReadContentAsBase64(buffer, index, count);
				}
				this.readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this.readBinaryHelper, this);
			}
			else if (this.readBinaryHelper == null)
			{
				return base.ReadContentAsBase64(buffer, index, count);
			}
			this.state = XmlCharCheckingReader.State.Interactive;
			int num = this.readBinaryHelper.ReadContentAsBase64(buffer, index, count);
			this.state = XmlCharCheckingReader.State.InReadBinary;
			return num;
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x00019DDC File Offset: 0x00017FDC
		public override int ReadContentAsBinHex(byte[] buffer, int index, int count)
		{
			if (this.ReadState != ReadState.Interactive)
			{
				return 0;
			}
			if (this.state != XmlCharCheckingReader.State.InReadBinary)
			{
				if (base.CanReadBinaryContent && !this.checkCharacters)
				{
					this.readBinaryHelper = null;
					this.state = XmlCharCheckingReader.State.InReadBinary;
					return base.ReadContentAsBinHex(buffer, index, count);
				}
				this.readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this.readBinaryHelper, this);
			}
			else if (this.readBinaryHelper == null)
			{
				return base.ReadContentAsBinHex(buffer, index, count);
			}
			this.state = XmlCharCheckingReader.State.Interactive;
			int num = this.readBinaryHelper.ReadContentAsBinHex(buffer, index, count);
			this.state = XmlCharCheckingReader.State.InReadBinary;
			return num;
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x00019E6C File Offset: 0x0001806C
		public override int ReadElementContentAsBase64(byte[] buffer, int index, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (buffer.Length - index < count)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (this.ReadState != ReadState.Interactive)
			{
				return 0;
			}
			if (this.state != XmlCharCheckingReader.State.InReadBinary)
			{
				if (base.CanReadBinaryContent && !this.checkCharacters)
				{
					this.readBinaryHelper = null;
					this.state = XmlCharCheckingReader.State.InReadBinary;
					return base.ReadElementContentAsBase64(buffer, index, count);
				}
				this.readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this.readBinaryHelper, this);
			}
			else if (this.readBinaryHelper == null)
			{
				return base.ReadElementContentAsBase64(buffer, index, count);
			}
			this.state = XmlCharCheckingReader.State.Interactive;
			int num = this.readBinaryHelper.ReadElementContentAsBase64(buffer, index, count);
			this.state = XmlCharCheckingReader.State.InReadBinary;
			return num;
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x00019F38 File Offset: 0x00018138
		public override int ReadElementContentAsBinHex(byte[] buffer, int index, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (buffer.Length - index < count)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (this.ReadState != ReadState.Interactive)
			{
				return 0;
			}
			if (this.state != XmlCharCheckingReader.State.InReadBinary)
			{
				if (base.CanReadBinaryContent && !this.checkCharacters)
				{
					this.readBinaryHelper = null;
					this.state = XmlCharCheckingReader.State.InReadBinary;
					return base.ReadElementContentAsBinHex(buffer, index, count);
				}
				this.readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this.readBinaryHelper, this);
			}
			else if (this.readBinaryHelper == null)
			{
				return base.ReadElementContentAsBinHex(buffer, index, count);
			}
			this.state = XmlCharCheckingReader.State.Interactive;
			int num = this.readBinaryHelper.ReadElementContentAsBinHex(buffer, index, count);
			this.state = XmlCharCheckingReader.State.InReadBinary;
			return num;
		}

		// Token: 0x060007F1 RID: 2033 RVA: 0x0001A004 File Offset: 0x00018204
		private void Throw(string res, string arg)
		{
			this.state = XmlCharCheckingReader.State.Error;
			throw new XmlException(res, arg, null);
		}

		// Token: 0x060007F2 RID: 2034 RVA: 0x0001A015 File Offset: 0x00018215
		private void Throw(string res, string[] args)
		{
			this.state = XmlCharCheckingReader.State.Error;
			throw new XmlException(res, args, null);
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x0001A028 File Offset: 0x00018228
		private void CheckWhitespace(string value)
		{
			int num;
			if ((num = this.xmlCharType.IsOnlyWhitespaceWithPos(value)) != -1)
			{
				this.Throw("Xml_InvalidWhitespaceCharacter", XmlException.BuildCharExceptionArgs(value, num));
			}
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x0001A058 File Offset: 0x00018258
		private void ValidateQName(string name)
		{
			string text;
			string text2;
			ValidateNames.ParseQNameThrow(name, out text, out text2);
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x0001A070 File Offset: 0x00018270
		private void ValidateQName(string prefix, string localName)
		{
			try
			{
				if (prefix.Length > 0)
				{
					ValidateNames.ParseNCNameThrow(prefix);
				}
				ValidateNames.ParseNCNameThrow(localName);
			}
			catch
			{
				this.state = XmlCharCheckingReader.State.Error;
				throw;
			}
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x0001A0B0 File Offset: 0x000182B0
		private void CheckCharacters(string value)
		{
			XmlConvert.VerifyCharData(value, ExceptionType.ArgumentException, ExceptionType.XmlException);
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x0001A0BA File Offset: 0x000182BA
		private void FinishReadBinary()
		{
			this.state = XmlCharCheckingReader.State.Interactive;
			if (this.readBinaryHelper != null)
			{
				this.readBinaryHelper.Finish();
			}
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x0001A0D8 File Offset: 0x000182D8
		public override async Task<bool> ReadAsync()
		{
			switch (this.state)
			{
			case XmlCharCheckingReader.State.Initial:
				this.state = XmlCharCheckingReader.State.Interactive;
				if (this.reader.ReadState != ReadState.Initial)
				{
					goto IL_017A;
				}
				break;
			case XmlCharCheckingReader.State.InReadBinary:
				await this.FinishReadBinaryAsync().ConfigureAwait(false);
				this.state = XmlCharCheckingReader.State.Interactive;
				break;
			case XmlCharCheckingReader.State.Error:
				return false;
			case XmlCharCheckingReader.State.Interactive:
				break;
			default:
				return false;
			}
			ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter configuredTaskAwaiter = this.reader.ReadAsync().ConfigureAwait(false).GetAwaiter();
			if (!configuredTaskAwaiter.IsCompleted)
			{
				await configuredTaskAwaiter;
				ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter configuredTaskAwaiter2;
				configuredTaskAwaiter = configuredTaskAwaiter2;
				configuredTaskAwaiter2 = default(ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter);
			}
			if (!configuredTaskAwaiter.GetResult())
			{
				return false;
			}
			IL_017A:
			XmlNodeType nodeType = this.reader.NodeType;
			bool flag;
			if (!this.checkCharacters)
			{
				switch (nodeType)
				{
				case XmlNodeType.ProcessingInstruction:
					if (this.ignorePis)
					{
						return await this.ReadAsync().ConfigureAwait(false);
					}
					break;
				case XmlNodeType.Comment:
					if (this.ignoreComments)
					{
						return await this.ReadAsync().ConfigureAwait(false);
					}
					break;
				case XmlNodeType.DocumentType:
					if (this.dtdProcessing == DtdProcessing.Prohibit)
					{
						this.Throw("Xml_DtdIsProhibitedEx", string.Empty);
					}
					else if (this.dtdProcessing == DtdProcessing.Ignore)
					{
						return await this.ReadAsync().ConfigureAwait(false);
					}
					break;
				case XmlNodeType.Whitespace:
					if (this.ignoreWhitespace)
					{
						return await this.ReadAsync().ConfigureAwait(false);
					}
					break;
				}
				flag = true;
			}
			else
			{
				switch (nodeType)
				{
				case XmlNodeType.Element:
					if (this.checkCharacters)
					{
						this.ValidateQName(this.reader.Prefix, this.reader.LocalName);
						if (this.reader.MoveToFirstAttribute())
						{
							do
							{
								this.ValidateQName(this.reader.Prefix, this.reader.LocalName);
								this.CheckCharacters(this.reader.Value);
							}
							while (this.reader.MoveToNextAttribute());
							this.reader.MoveToElement();
						}
					}
					break;
				case XmlNodeType.Text:
				case XmlNodeType.CDATA:
					if (this.checkCharacters)
					{
						this.CheckCharacters(await this.reader.GetValueAsync().ConfigureAwait(false));
					}
					break;
				case XmlNodeType.EntityReference:
					if (this.checkCharacters)
					{
						this.ValidateQName(this.reader.Name);
					}
					break;
				case XmlNodeType.ProcessingInstruction:
					if (this.ignorePis)
					{
						return await this.ReadAsync().ConfigureAwait(false);
					}
					if (this.checkCharacters)
					{
						this.ValidateQName(this.reader.Name);
						this.CheckCharacters(this.reader.Value);
					}
					break;
				case XmlNodeType.Comment:
					if (this.ignoreComments)
					{
						return await this.ReadAsync().ConfigureAwait(false);
					}
					if (this.checkCharacters)
					{
						this.CheckCharacters(this.reader.Value);
					}
					break;
				case XmlNodeType.DocumentType:
					if (this.dtdProcessing == DtdProcessing.Prohibit)
					{
						this.Throw("Xml_DtdIsProhibitedEx", string.Empty);
					}
					else if (this.dtdProcessing == DtdProcessing.Ignore)
					{
						return await this.ReadAsync().ConfigureAwait(false);
					}
					if (this.checkCharacters)
					{
						this.ValidateQName(this.reader.Name);
						this.CheckCharacters(this.reader.Value);
						string text = this.reader.GetAttribute("SYSTEM");
						if (text != null)
						{
							this.CheckCharacters(text);
						}
						text = this.reader.GetAttribute("PUBLIC");
						if (text != null)
						{
							int num = this.xmlCharType.IsPublicId(text);
							if (num >= 0)
							{
								this.Throw("Xml_InvalidCharacter", XmlException.BuildCharExceptionArgs(text, num));
							}
						}
					}
					break;
				case XmlNodeType.Whitespace:
					if (this.ignoreWhitespace)
					{
						return await this.ReadAsync().ConfigureAwait(false);
					}
					if (this.checkCharacters)
					{
						this.CheckWhitespace(await this.reader.GetValueAsync().ConfigureAwait(false));
					}
					break;
				case XmlNodeType.SignificantWhitespace:
					if (this.checkCharacters)
					{
						this.CheckWhitespace(await this.reader.GetValueAsync().ConfigureAwait(false));
					}
					break;
				case XmlNodeType.EndElement:
					if (this.checkCharacters)
					{
						this.ValidateQName(this.reader.Prefix, this.reader.LocalName);
					}
					break;
				}
				this.lastNodeType = nodeType;
				flag = true;
			}
			return flag;
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x0001A11C File Offset: 0x0001831C
		public override async Task<int> ReadContentAsBase64Async(byte[] buffer, int index, int count)
		{
			int num;
			if (this.ReadState != ReadState.Interactive)
			{
				num = 0;
			}
			else
			{
				if (this.state != XmlCharCheckingReader.State.InReadBinary)
				{
					if (base.CanReadBinaryContent && !this.checkCharacters)
					{
						this.readBinaryHelper = null;
						this.state = XmlCharCheckingReader.State.InReadBinary;
						return await base.ReadContentAsBase64Async(buffer, index, count).ConfigureAwait(false);
					}
					this.readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this.readBinaryHelper, this);
				}
				else if (this.readBinaryHelper == null)
				{
					return await base.ReadContentAsBase64Async(buffer, index, count).ConfigureAwait(false);
				}
				this.state = XmlCharCheckingReader.State.Interactive;
				int num2 = await this.readBinaryHelper.ReadContentAsBase64Async(buffer, index, count).ConfigureAwait(false);
				this.state = XmlCharCheckingReader.State.InReadBinary;
				num = num2;
			}
			return num;
		}

		// Token: 0x060007FA RID: 2042 RVA: 0x0001A178 File Offset: 0x00018378
		public override async Task<int> ReadContentAsBinHexAsync(byte[] buffer, int index, int count)
		{
			int num;
			if (this.ReadState != ReadState.Interactive)
			{
				num = 0;
			}
			else
			{
				if (this.state != XmlCharCheckingReader.State.InReadBinary)
				{
					if (base.CanReadBinaryContent && !this.checkCharacters)
					{
						this.readBinaryHelper = null;
						this.state = XmlCharCheckingReader.State.InReadBinary;
						return await base.ReadContentAsBinHexAsync(buffer, index, count).ConfigureAwait(false);
					}
					this.readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this.readBinaryHelper, this);
				}
				else if (this.readBinaryHelper == null)
				{
					return await base.ReadContentAsBinHexAsync(buffer, index, count).ConfigureAwait(false);
				}
				this.state = XmlCharCheckingReader.State.Interactive;
				int num2 = await this.readBinaryHelper.ReadContentAsBinHexAsync(buffer, index, count).ConfigureAwait(false);
				this.state = XmlCharCheckingReader.State.InReadBinary;
				num = num2;
			}
			return num;
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x0001A1D4 File Offset: 0x000183D4
		public override async Task<int> ReadElementContentAsBase64Async(byte[] buffer, int index, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (buffer.Length - index < count)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			int num;
			if (this.ReadState != ReadState.Interactive)
			{
				num = 0;
			}
			else
			{
				if (this.state != XmlCharCheckingReader.State.InReadBinary)
				{
					if (base.CanReadBinaryContent && !this.checkCharacters)
					{
						this.readBinaryHelper = null;
						this.state = XmlCharCheckingReader.State.InReadBinary;
						return await base.ReadElementContentAsBase64Async(buffer, index, count).ConfigureAwait(false);
					}
					this.readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this.readBinaryHelper, this);
				}
				else if (this.readBinaryHelper == null)
				{
					return await base.ReadElementContentAsBase64Async(buffer, index, count).ConfigureAwait(false);
				}
				this.state = XmlCharCheckingReader.State.Interactive;
				int num2 = await this.readBinaryHelper.ReadElementContentAsBase64Async(buffer, index, count).ConfigureAwait(false);
				this.state = XmlCharCheckingReader.State.InReadBinary;
				num = num2;
			}
			return num;
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x0001A230 File Offset: 0x00018430
		public override async Task<int> ReadElementContentAsBinHexAsync(byte[] buffer, int index, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (buffer.Length - index < count)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			int num;
			if (this.ReadState != ReadState.Interactive)
			{
				num = 0;
			}
			else
			{
				if (this.state != XmlCharCheckingReader.State.InReadBinary)
				{
					if (base.CanReadBinaryContent && !this.checkCharacters)
					{
						this.readBinaryHelper = null;
						this.state = XmlCharCheckingReader.State.InReadBinary;
						return await base.ReadElementContentAsBinHexAsync(buffer, index, count).ConfigureAwait(false);
					}
					this.readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this.readBinaryHelper, this);
				}
				else if (this.readBinaryHelper == null)
				{
					return await base.ReadElementContentAsBinHexAsync(buffer, index, count).ConfigureAwait(false);
				}
				this.state = XmlCharCheckingReader.State.Interactive;
				int num2 = await this.readBinaryHelper.ReadElementContentAsBinHexAsync(buffer, index, count).ConfigureAwait(false);
				this.state = XmlCharCheckingReader.State.InReadBinary;
				num = num2;
			}
			return num;
		}

		// Token: 0x060007FD RID: 2045 RVA: 0x0001A28C File Offset: 0x0001848C
		private async Task FinishReadBinaryAsync()
		{
			this.state = XmlCharCheckingReader.State.Interactive;
			if (this.readBinaryHelper != null)
			{
				await this.readBinaryHelper.FinishAsync().ConfigureAwait(false);
			}
		}

		// Token: 0x040002E8 RID: 744
		private XmlCharCheckingReader.State state;

		// Token: 0x040002E9 RID: 745
		private bool checkCharacters;

		// Token: 0x040002EA RID: 746
		private bool ignoreWhitespace;

		// Token: 0x040002EB RID: 747
		private bool ignoreComments;

		// Token: 0x040002EC RID: 748
		private bool ignorePis;

		// Token: 0x040002ED RID: 749
		private DtdProcessing dtdProcessing;

		// Token: 0x040002EE RID: 750
		private XmlNodeType lastNodeType;

		// Token: 0x040002EF RID: 751
		private XmlCharType xmlCharType;

		// Token: 0x040002F0 RID: 752
		private ReadContentAsBinaryHelper readBinaryHelper;

		// Token: 0x02000324 RID: 804
		private enum State
		{
			// Token: 0x040014DD RID: 5341
			Initial,
			// Token: 0x040014DE RID: 5342
			InReadBinary,
			// Token: 0x040014DF RID: 5343
			Error,
			// Token: 0x040014E0 RID: 5344
			Interactive
		}
	}
}
