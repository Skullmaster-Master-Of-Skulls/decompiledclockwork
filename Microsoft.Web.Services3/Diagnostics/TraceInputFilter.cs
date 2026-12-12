using System;
using System.Collections.ObjectModel;
using System.Configuration;
using System.IO;
using System.Xml;
using Microsoft.Web.Services3.Configuration;

namespace Microsoft.Web.Services3.Diagnostics
{
	// Token: 0x0200007C RID: 124
	internal class TraceInputFilter
	{
		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000425 RID: 1061 RVA: 0x00010C16 File Offset: 0x0000FC16
		public static TraceInputFilter Instance
		{
			get
			{
				if (TraceInputFilter.instance == null)
				{
					TraceInputFilter.instance = new TraceInputFilter();
				}
				return TraceInputFilter.instance;
			}
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x00010C44 File Offset: 0x0000FC44
		private string GetPath()
		{
			if (WebServicesConfiguration.DiagnosticsConfiguration.InputFileName != null)
			{
				this._fileName = WebServicesConfiguration.DiagnosticsConfiguration.InputFileName;
			}
			if (!Path.IsPathRooted(this._fileName))
			{
				string text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, this._fileName);
				return Path.GetFullPath(text);
			}
			if (Utility.IsLocalPath(Path.GetPathRoot(this._fileName)))
			{
				return this._fileName;
			}
			throw new ConfigurationErrorsException(SR.GetString("WSE024", new object[] { this._fileName }));
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x00010CD0 File Offset: 0x0000FCD0
		private void OpenLoadExistingFile(string path)
		{
			this._fileStream = new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.Read);
			this._document.Load(this._fileStream);
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x00010CF2 File Offset: 0x0000FCF2
		private void TryCreateFileInitDoc(string path)
		{
			this._fileStream = new FileStream(path, FileMode.Create, FileAccess.ReadWrite, FileShare.Read);
			this._document.LoadXml("<?xml version='1.0' encoding='utf-8'?><log />");
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x00010D13 File Offset: 0x0000FD13
		private void Load(string path)
		{
			if (File.Exists(path))
			{
				this.OpenLoadExistingFile(path);
				return;
			}
			this.TryCreateFileInitDoc(path);
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x00010D2C File Offset: 0x0000FD2C
		public void TraceMessage(string messageId, Collection<XmlElement> traceEntries)
		{
			if (traceEntries == null)
			{
				throw new ArgumentNullException("traceEntries");
			}
			try
			{
				WebServicesConfiguration.DiagnosticsConfiguration.InputLock.AcquireWriterLock(-1);
				if (this._fileStream == null)
				{
					string path = this.GetPath();
					this._document = new XmlDocument();
					try
					{
						this.Load(path);
					}
					catch (Exception ex)
					{
						string text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "InputTrace.webinfo");
						if (path == text)
						{
							throw;
						}
						if (this._fileStream != null)
						{
							this._fileStream.Close();
							this._fileStream = null;
						}
						EventLog.WriteWarning(SR.GetString("WSE053", new object[] { path, ex.Message, text }));
						this.Load(text);
					}
				}
				XmlElement xmlElement = this._document.CreateElement("inputMessage");
				xmlElement.SetAttribute("utc", DateTime.Now.ToUniversalTime().ToString());
				if (messageId != null)
				{
					xmlElement.SetAttribute("messageId", messageId);
				}
				foreach (XmlElement xmlElement2 in traceEntries)
				{
					xmlElement.AppendChild(this._document.ImportNode(xmlElement2, true));
				}
				this._document.DocumentElement.AppendChild(xmlElement);
				this._fileStream.Position = 0L;
				this._document.Save(this._fileStream);
				this._fileStream.Flush();
			}
			catch (Exception ex2)
			{
				EventLog.WriteError(SR.GetString("WSE054", new object[] { ex2.ToString() }));
			}
			finally
			{
				if (this._fileStream != null)
				{
					this._fileStream.Close();
					this._fileStream = null;
				}
				WebServicesConfiguration.DiagnosticsConfiguration.InputLock.ReleaseWriterLock();
			}
		}

		// Token: 0x0400042D RID: 1069
		private string _fileName = "InputTrace.webinfo";

		// Token: 0x0400042E RID: 1070
		private FileStream _fileStream;

		// Token: 0x0400042F RID: 1071
		private XmlDocument _document;

		// Token: 0x04000430 RID: 1072
		private static TraceInputFilter instance;
	}
}
