using System;
using System.Collections.ObjectModel;
using System.Configuration;
using System.IO;
using System.Xml;
using Microsoft.Web.Services3.Configuration;

namespace Microsoft.Web.Services3.Diagnostics
{
	// Token: 0x0200007D RID: 125
	internal class TraceOutputFilter
	{
		// Token: 0x170000DA RID: 218
		// (get) Token: 0x0600042C RID: 1068 RVA: 0x00010F6C File Offset: 0x0000FF6C
		public static TraceOutputFilter Instance
		{
			get
			{
				if (TraceOutputFilter.instance == null)
				{
					TraceOutputFilter.instance = new TraceOutputFilter();
				}
				return TraceOutputFilter.instance;
			}
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x00010F98 File Offset: 0x0000FF98
		private string GetPath()
		{
			if (WebServicesConfiguration.DiagnosticsConfiguration.OutputFileName != null)
			{
				this._fileName = WebServicesConfiguration.DiagnosticsConfiguration.OutputFileName;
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

		// Token: 0x0600042F RID: 1071 RVA: 0x00011024 File Offset: 0x00010024
		private void OpenLoadExistingFile(string path)
		{
			this._fileStream = new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.Read);
			this._document.Load(this._fileStream);
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x00011046 File Offset: 0x00010046
		private void TryCreateFileInitDoc(string path)
		{
			this._fileStream = new FileStream(path, FileMode.Create, FileAccess.ReadWrite, FileShare.Read);
			this._document.LoadXml("<?xml version='1.0' encoding='utf-8'?><log />");
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x00011067 File Offset: 0x00010067
		private void Load(string path)
		{
			if (File.Exists(path))
			{
				this.OpenLoadExistingFile(path);
				return;
			}
			this.TryCreateFileInitDoc(path);
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x00011080 File Offset: 0x00010080
		public void TraceMessage(string messageId, Collection<XmlElement> traceEntries)
		{
			if (traceEntries == null)
			{
				throw new ArgumentNullException("traceEntries");
			}
			try
			{
				WebServicesConfiguration.DiagnosticsConfiguration.OutputLock.AcquireWriterLock(-1);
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
						string text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "OutputTrace.webinfo");
						if (path == text)
						{
							throw;
						}
						if (this._fileStream != null)
						{
							this._fileStream.Close();
							this._fileStream = null;
						}
						EventLog.WriteWarning(SR.GetString("WSE051", new object[] { path, ex.Message, text }));
						this.Load(text);
					}
				}
				XmlElement xmlElement = this._document.CreateElement("outputMessage");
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
				EventLog.WriteError(SR.GetString("WSE052", new object[] { ex2.ToString() }));
			}
			finally
			{
				if (this._fileStream != null)
				{
					this._fileStream.Close();
					this._fileStream = null;
				}
				WebServicesConfiguration.DiagnosticsConfiguration.OutputLock.ReleaseWriterLock();
			}
		}

		// Token: 0x04000431 RID: 1073
		private string _fileName = "OutputTrace.webinfo";

		// Token: 0x04000432 RID: 1074
		private FileStream _fileStream;

		// Token: 0x04000433 RID: 1075
		private XmlDocument _document;

		// Token: 0x04000434 RID: 1076
		private static TraceOutputFilter instance;
	}
}
