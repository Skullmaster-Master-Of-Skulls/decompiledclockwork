using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Security.Permissions;
using System.Security.Principal;

namespace System.Web.Configuration
{
	// Token: 0x02000742 RID: 1858
	[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
	internal class RemoteWebConfigurationHostStream : Stream
	{
		// Token: 0x06005982 RID: 22914 RVA: 0x00138BB4 File Offset: 0x00136DB4
		internal RemoteWebConfigurationHostStream(bool streamForWrite, string serverName, string streamName, string templateStreamName, string username, string domain, string password, WindowsIdentity identity)
		{
			this._Server = serverName;
			this._FileName = streamName;
			this._TemplateFileName = templateStreamName;
			this._Username = username;
			this._Domain = domain;
			this._Password = password;
			this._Identity = identity;
			this._streamForWrite = streamForWrite;
		}

		// Token: 0x06005983 RID: 22915 RVA: 0x00138C04 File Offset: 0x00136E04
		private void Init()
		{
			if (this._MemoryStream != null)
			{
				return;
			}
			byte[] array = null;
			WindowsImpersonationContext windowsImpersonationContext = null;
			try
			{
				if (this._Identity != null)
				{
					windowsImpersonationContext = this._Identity.Impersonate();
				}
				try
				{
					IRemoteWebConfigurationHostServer remoteWebConfigurationHostServer = RemoteWebConfigurationHost.CreateRemoteObject(this._Server, this._Username, this._Domain, this._Password);
					try
					{
						array = remoteWebConfigurationHostServer.GetData(this._FileName, this._streamForWrite, out this._ReadTime);
					}
					finally
					{
						while (Marshal.ReleaseComObject(remoteWebConfigurationHostServer) > 0)
						{
						}
					}
				}
				catch
				{
					throw;
				}
				finally
				{
					if (windowsImpersonationContext != null)
					{
						windowsImpersonationContext.Undo();
					}
				}
			}
			catch
			{
				throw;
			}
			if (array == null || array.Length < 1)
			{
				this._MemoryStream = new MemoryStream();
				return;
			}
			this._MemoryStream = new MemoryStream(array.Length);
			this._MemoryStream.Write(array, 0, array.Length);
			this._MemoryStream.Position = 0L;
		}

		// Token: 0x170019E5 RID: 6629
		// (get) Token: 0x06005984 RID: 22916 RVA: 0x000097B7 File Offset: 0x000079B7
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170019E6 RID: 6630
		// (get) Token: 0x06005985 RID: 22917 RVA: 0x000097B7 File Offset: 0x000079B7
		public override bool CanSeek
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170019E7 RID: 6631
		// (get) Token: 0x06005986 RID: 22918 RVA: 0x000097B7 File Offset: 0x000079B7
		public override bool CanWrite
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170019E8 RID: 6632
		// (get) Token: 0x06005987 RID: 22919 RVA: 0x00138D00 File Offset: 0x00136F00
		public override long Length
		{
			get
			{
				this.Init();
				return this._MemoryStream.Length;
			}
		}

		// Token: 0x170019E9 RID: 6633
		// (get) Token: 0x06005988 RID: 22920 RVA: 0x00138D13 File Offset: 0x00136F13
		// (set) Token: 0x06005989 RID: 22921 RVA: 0x00138D26 File Offset: 0x00136F26
		public override long Position
		{
			get
			{
				this.Init();
				return this._MemoryStream.Position;
			}
			set
			{
				this.Init();
				this._MemoryStream.Position = value;
			}
		}

		// Token: 0x0600598A RID: 22922 RVA: 0x00138D3A File Offset: 0x00136F3A
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			this.Init();
			return this._MemoryStream.BeginRead(buffer, offset, count, callback, state);
		}

		// Token: 0x0600598B RID: 22923 RVA: 0x00138D54 File Offset: 0x00136F54
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			this._IsDirty = true;
			this.Init();
			if ((long)(offset + count) > this._MemoryStream.Length)
			{
				this._MemoryStream.SetLength((long)(offset + count));
			}
			return this._MemoryStream.BeginWrite(buffer, offset, count, callback, state);
		}

		// Token: 0x0600598C RID: 22924 RVA: 0x00138DA0 File Offset: 0x00136FA0
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && this._MemoryStream != null)
				{
					this.Flush();
					this._MemoryStream.Close();
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x0600598D RID: 22925 RVA: 0x00138DE4 File Offset: 0x00136FE4
		public override ObjRef CreateObjRef(Type requestedType)
		{
			throw new RemotingException();
		}

		// Token: 0x0600598E RID: 22926 RVA: 0x00138DEB File Offset: 0x00136FEB
		public override int EndRead(IAsyncResult asyncResult)
		{
			this.Init();
			return this._MemoryStream.EndRead(asyncResult);
		}

		// Token: 0x0600598F RID: 22927 RVA: 0x00138DFF File Offset: 0x00136FFF
		public override void EndWrite(IAsyncResult asyncResult)
		{
			this.Init();
			this._MemoryStream.EndWrite(asyncResult);
		}

		// Token: 0x06005990 RID: 22928 RVA: 0x00006164 File Offset: 0x00004364
		public override void Flush()
		{
		}

		// Token: 0x06005991 RID: 22929 RVA: 0x00138E14 File Offset: 0x00137014
		internal void FlushForWriteCompleted()
		{
			if (this._IsDirty && this._MemoryStream != null)
			{
				WindowsImpersonationContext windowsImpersonationContext = null;
				try
				{
					if (this._Identity != null)
					{
						windowsImpersonationContext = this._Identity.Impersonate();
					}
					try
					{
						IRemoteWebConfigurationHostServer remoteWebConfigurationHostServer = RemoteWebConfigurationHost.CreateRemoteObject(this._Server, this._Username, this._Domain, this._Password);
						try
						{
							remoteWebConfigurationHostServer.WriteData(this._FileName, this._TemplateFileName, this._MemoryStream.ToArray(), ref this._ReadTime);
						}
						catch
						{
							throw;
						}
						finally
						{
							while (Marshal.ReleaseComObject(remoteWebConfigurationHostServer) > 0)
							{
							}
						}
					}
					catch
					{
						throw;
					}
					finally
					{
						if (windowsImpersonationContext != null)
						{
							windowsImpersonationContext.Undo();
						}
					}
				}
				catch
				{
					throw;
				}
				this._MemoryStream.Flush();
				this._IsDirty = false;
			}
		}

		// Token: 0x06005992 RID: 22930 RVA: 0x00138F08 File Offset: 0x00137108
		public override object InitializeLifetimeService()
		{
			this.Init();
			return this._MemoryStream.InitializeLifetimeService();
		}

		// Token: 0x06005993 RID: 22931 RVA: 0x00138F1B File Offset: 0x0013711B
		public override int Read(byte[] buffer, int offset, int count)
		{
			this.Init();
			return this._MemoryStream.Read(buffer, offset, count);
		}

		// Token: 0x06005994 RID: 22932 RVA: 0x00138F31 File Offset: 0x00137131
		public override int ReadByte()
		{
			this.Init();
			return this._MemoryStream.ReadByte();
		}

		// Token: 0x06005995 RID: 22933 RVA: 0x00138F44 File Offset: 0x00137144
		public override long Seek(long offset, SeekOrigin origin)
		{
			this.Init();
			return this._MemoryStream.Seek(offset, origin);
		}

		// Token: 0x06005996 RID: 22934 RVA: 0x00138F59 File Offset: 0x00137159
		public override void SetLength(long val)
		{
			this._IsDirty = true;
			this.Init();
			this._MemoryStream.SetLength(val);
		}

		// Token: 0x06005997 RID: 22935 RVA: 0x00138F74 File Offset: 0x00137174
		public override void Write(byte[] buffer, int offset, int count)
		{
			this._IsDirty = true;
			this.Init();
			if ((long)(offset + count) > this._MemoryStream.Length)
			{
				this._MemoryStream.SetLength((long)(offset + count));
			}
			this._MemoryStream.Write(buffer, offset, count);
		}

		// Token: 0x06005998 RID: 22936 RVA: 0x00138FB1 File Offset: 0x001371B1
		public override void WriteByte(byte val)
		{
			this._IsDirty = true;
			this.Init();
			this._MemoryStream.WriteByte(val);
		}

		// Token: 0x04002F6F RID: 12143
		private string _FileName;

		// Token: 0x04002F70 RID: 12144
		private string _TemplateFileName;

		// Token: 0x04002F71 RID: 12145
		private string _Server;

		// Token: 0x04002F72 RID: 12146
		private MemoryStream _MemoryStream;

		// Token: 0x04002F73 RID: 12147
		private bool _IsDirty;

		// Token: 0x04002F74 RID: 12148
		private long _ReadTime;

		// Token: 0x04002F75 RID: 12149
		private WindowsIdentity _Identity;

		// Token: 0x04002F76 RID: 12150
		private string _Username;

		// Token: 0x04002F77 RID: 12151
		private string _Domain;

		// Token: 0x04002F78 RID: 12152
		private string _Password;

		// Token: 0x04002F79 RID: 12153
		private bool _streamForWrite;
	}
}
