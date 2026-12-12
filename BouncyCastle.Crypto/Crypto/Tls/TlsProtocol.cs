using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Crypto.Prng;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000487 RID: 1159
	public abstract class TlsProtocol
	{
		// Token: 0x06001E91 RID: 7825 RVA: 0x000A0668 File Offset: 0x0009F668
		public TlsProtocol(Stream stream, SecureRandom secureRandom)
			: this(stream, stream, secureRandom)
		{
		}

		// Token: 0x06001E92 RID: 7826 RVA: 0x000A0680 File Offset: 0x0009F680
		public TlsProtocol(Stream input, Stream output, SecureRandom secureRandom)
		{
			this.mApplicationDataQueue = new ByteQueue();
			this.mAlertQueue = new ByteQueue(2);
			this.mHandshakeQueue = new ByteQueue();
			this.mTlsStream = null;
			this.mClosed = false;
			this.mFailedWithError = false;
			this.mAppDataReady = false;
			this.mSplitApplicationDataRecords = true;
			this.mExpectedVerifyData = null;
			this.mTlsSession = null;
			this.mSessionParameters = null;
			this.mSecurityParameters = null;
			this.mPeerCertificate = null;
			this.mOfferedCipherSuites = null;
			this.mOfferedCompressionMethods = null;
			this.mClientExtensions = null;
			this.mServerExtensions = null;
			this.mConnectionState = 0;
			this.mResumedSession = false;
			this.mReceivedChangeCipherSpec = false;
			this.mSecureRenegotiation = false;
			this.mAllowCertificateStatus = false;
			this.mExpectSessionTicket = false;
			this.mBlocking = true;
			this.mInputBuffers = null;
			this.mOutputBuffer = null;
			base..ctor();
			this.mRecordStream = new RecordStream(this, input, output);
			this.mSecureRandom = secureRandom;
		}

		// Token: 0x06001E93 RID: 7827 RVA: 0x000A0774 File Offset: 0x0009F774
		public TlsProtocol(SecureRandom secureRandom)
		{
			this.mApplicationDataQueue = new ByteQueue();
			this.mAlertQueue = new ByteQueue(2);
			this.mHandshakeQueue = new ByteQueue();
			this.mTlsStream = null;
			this.mClosed = false;
			this.mFailedWithError = false;
			this.mAppDataReady = false;
			this.mSplitApplicationDataRecords = true;
			this.mExpectedVerifyData = null;
			this.mTlsSession = null;
			this.mSessionParameters = null;
			this.mSecurityParameters = null;
			this.mPeerCertificate = null;
			this.mOfferedCipherSuites = null;
			this.mOfferedCompressionMethods = null;
			this.mClientExtensions = null;
			this.mServerExtensions = null;
			this.mConnectionState = 0;
			this.mResumedSession = false;
			this.mReceivedChangeCipherSpec = false;
			this.mSecureRenegotiation = false;
			this.mAllowCertificateStatus = false;
			this.mExpectSessionTicket = false;
			this.mBlocking = true;
			this.mInputBuffers = null;
			this.mOutputBuffer = null;
			base..ctor();
			this.mBlocking = false;
			this.mInputBuffers = new ByteQueueStream();
			this.mOutputBuffer = new ByteQueueStream();
			this.mRecordStream = new RecordStream(this, this.mInputBuffers, this.mOutputBuffer);
			this.mSecureRandom = secureRandom;
		}

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x06001E94 RID: 7828
		protected abstract TlsContext Context { get; }

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x06001E95 RID: 7829
		internal abstract AbstractTlsContext ContextAdmin { get; }

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x06001E96 RID: 7830
		protected abstract TlsPeer Peer { get; }

		// Token: 0x06001E97 RID: 7831 RVA: 0x000A0890 File Offset: 0x0009F890
		protected virtual void HandleChangeCipherSpecMessage()
		{
		}

		// Token: 0x06001E98 RID: 7832
		protected abstract void HandleHandshakeMessage(byte type, byte[] buf);

		// Token: 0x06001E99 RID: 7833 RVA: 0x000A08A0 File Offset: 0x0009F8A0
		protected virtual void HandleWarningMessage(byte description)
		{
		}

		// Token: 0x06001E9A RID: 7834 RVA: 0x000A08B0 File Offset: 0x0009F8B0
		protected virtual void ApplyMaxFragmentLengthExtension()
		{
			if (this.mSecurityParameters.maxFragmentLength >= 0)
			{
				if (!MaxFragmentLength.IsValid((byte)this.mSecurityParameters.maxFragmentLength))
				{
					throw new TlsFatalAlert(80);
				}
				int num = 1 << (int)(8 + this.mSecurityParameters.maxFragmentLength);
				this.mRecordStream.SetPlaintextLimit(num);
			}
		}

		// Token: 0x06001E9B RID: 7835 RVA: 0x000A0908 File Offset: 0x0009F908
		protected virtual void CheckReceivedChangeCipherSpec(bool expected)
		{
			if (expected != this.mReceivedChangeCipherSpec)
			{
				throw new TlsFatalAlert(10);
			}
		}

		// Token: 0x06001E9C RID: 7836 RVA: 0x000A0928 File Offset: 0x0009F928
		protected virtual void CleanupHandshake()
		{
			if (this.mExpectedVerifyData != null)
			{
				Arrays.Fill(this.mExpectedVerifyData, 0);
				this.mExpectedVerifyData = null;
			}
			this.mSecurityParameters.Clear();
			this.mPeerCertificate = null;
			this.mOfferedCipherSuites = null;
			this.mOfferedCompressionMethods = null;
			this.mClientExtensions = null;
			this.mServerExtensions = null;
			this.mResumedSession = false;
			this.mReceivedChangeCipherSpec = false;
			this.mSecureRenegotiation = false;
			this.mAllowCertificateStatus = false;
			this.mExpectSessionTicket = false;
		}

		// Token: 0x06001E9D RID: 7837 RVA: 0x000A09A4 File Offset: 0x0009F9A4
		protected virtual void BlockForHandshake()
		{
			if (this.mBlocking)
			{
				while (this.mConnectionState != 16)
				{
					bool flag = this.mClosed;
					this.SafeReadRecord();
				}
			}
		}

		// Token: 0x06001E9E RID: 7838 RVA: 0x000A09D4 File Offset: 0x0009F9D4
		protected virtual void CompleteHandshake()
		{
			try
			{
				this.mRecordStream.FinaliseHandshake();
				this.mSplitApplicationDataRecords = !TlsUtilities.IsTlsV11(this.Context);
				if (!this.mAppDataReady)
				{
					this.mAppDataReady = true;
					if (this.mBlocking)
					{
						this.mTlsStream = new TlsStream(this);
					}
				}
				if (this.mTlsSession != null)
				{
					if (this.mSessionParameters == null)
					{
						this.mSessionParameters = new SessionParameters.Builder().SetCipherSuite(this.mSecurityParameters.CipherSuite).SetCompressionAlgorithm(this.mSecurityParameters.CompressionAlgorithm).SetMasterSecret(this.mSecurityParameters.MasterSecret)
							.SetPeerCertificate(this.mPeerCertificate)
							.SetPskIdentity(this.mSecurityParameters.PskIdentity)
							.SetSrpIdentity(this.mSecurityParameters.SrpIdentity)
							.SetServerExtensions(this.mServerExtensions)
							.Build();
						this.mTlsSession = new TlsSessionImpl(this.mTlsSession.SessionID, this.mSessionParameters);
					}
					this.ContextAdmin.SetResumableSession(this.mTlsSession);
				}
				this.Peer.NotifyHandshakeComplete();
			}
			finally
			{
				this.CleanupHandshake();
			}
		}

		// Token: 0x06001E9F RID: 7839 RVA: 0x000A0B14 File Offset: 0x0009FB14
		protected internal void ProcessRecord(byte protocol, byte[] buf, int offset, int len)
		{
			switch (protocol)
			{
			case 20:
				this.ProcessChangeCipherSpec(buf, offset, len);
				return;
			case 21:
				this.mAlertQueue.AddData(buf, offset, len);
				this.ProcessAlert();
				return;
			case 22:
				this.mHandshakeQueue.AddData(buf, offset, len);
				this.ProcessHandshake();
				return;
			case 23:
				if (!this.mAppDataReady)
				{
					throw new TlsFatalAlert(10);
				}
				this.mApplicationDataQueue.AddData(buf, offset, len);
				this.ProcessApplicationData();
				return;
			case 24:
				if (!this.mAppDataReady)
				{
					throw new TlsFatalAlert(10);
				}
				return;
			default:
				return;
			}
		}

		// Token: 0x06001EA0 RID: 7840 RVA: 0x000A0BB4 File Offset: 0x0009FBB4
		private void ProcessHandshake()
		{
			bool flag;
			do
			{
				flag = false;
				if (this.mHandshakeQueue.Available >= 4)
				{
					byte[] array = new byte[4];
					this.mHandshakeQueue.Read(array, 0, 4, 0);
					byte b = TlsUtilities.ReadUint8(array, 0);
					int num = TlsUtilities.ReadUint24(array, 1);
					if (this.mHandshakeQueue.Available >= num + 4)
					{
						byte[] array2 = this.mHandshakeQueue.RemoveData(num, 4);
						this.CheckReceivedChangeCipherSpec(this.mConnectionState == 16 || b == 20);
						byte b2 = b;
						if (b2 != 0)
						{
							TlsContext context = this.Context;
							if (b == 20 && this.mExpectedVerifyData == null && context.SecurityParameters.MasterSecret != null)
							{
								this.mExpectedVerifyData = this.CreateVerifyData(!context.IsServer);
							}
							this.mRecordStream.UpdateHandshakeData(array, 0, 4);
							this.mRecordStream.UpdateHandshakeData(array2, 0, num);
						}
						this.HandleHandshakeMessage(b, array2);
						flag = true;
					}
				}
			}
			while (flag);
		}

		// Token: 0x06001EA1 RID: 7841 RVA: 0x000A0CAC File Offset: 0x0009FCAC
		private void ProcessApplicationData()
		{
		}

		// Token: 0x06001EA2 RID: 7842 RVA: 0x000A0CBC File Offset: 0x0009FCBC
		private void ProcessAlert()
		{
			while (this.mAlertQueue.Available >= 2)
			{
				byte[] array = this.mAlertQueue.RemoveData(2, 0);
				byte b = array[0];
				byte b2 = array[1];
				this.Peer.NotifyAlertReceived(b, b2);
				if (b == 2)
				{
					this.InvalidateSession();
					this.mFailedWithError = true;
					this.mClosed = true;
					this.mRecordStream.SafeClose();
					throw new IOException(TlsProtocol.TLS_ERROR_MESSAGE);
				}
				if (b2 == 0)
				{
					this.HandleClose(false);
				}
				this.HandleWarningMessage(b2);
			}
		}

		// Token: 0x06001EA3 RID: 7843 RVA: 0x000A0D40 File Offset: 0x0009FD40
		private void ProcessChangeCipherSpec(byte[] buf, int off, int len)
		{
			for (int i = 0; i < len; i++)
			{
				byte b = TlsUtilities.ReadUint8(buf, off + i);
				if (b != 1)
				{
					throw new TlsFatalAlert(50);
				}
				if (this.mReceivedChangeCipherSpec || this.mAlertQueue.Available > 0 || this.mHandshakeQueue.Available > 0)
				{
					throw new TlsFatalAlert(10);
				}
				this.mRecordStream.ReceivedReadCipherSpec();
				this.mReceivedChangeCipherSpec = true;
				this.HandleChangeCipherSpecMessage();
			}
		}

		// Token: 0x06001EA4 RID: 7844 RVA: 0x000A0DB4 File Offset: 0x0009FDB4
		protected internal virtual int ApplicationDataAvailable()
		{
			return this.mApplicationDataQueue.Available;
		}

		// Token: 0x06001EA5 RID: 7845 RVA: 0x000A0DCC File Offset: 0x0009FDCC
		protected internal virtual int ReadApplicationData(byte[] buf, int offset, int len)
		{
			if (len < 1)
			{
				return 0;
			}
			while (this.mApplicationDataQueue.Available == 0)
			{
				if (this.mClosed)
				{
					if (this.mFailedWithError)
					{
						throw new IOException(TlsProtocol.TLS_ERROR_MESSAGE);
					}
					return 0;
				}
				else
				{
					this.SafeReadRecord();
				}
			}
			len = Math.Min(len, this.mApplicationDataQueue.Available);
			this.mApplicationDataQueue.RemoveData(buf, offset, len, 0);
			return len;
		}

		// Token: 0x06001EA6 RID: 7846 RVA: 0x000A0E38 File Offset: 0x0009FE38
		protected virtual void SafeReadRecord()
		{
			try
			{
				if (!this.mRecordStream.ReadRecord())
				{
					throw new EndOfStreamException();
				}
			}
			catch (TlsFatalAlert tlsFatalAlert)
			{
				if (!this.mClosed)
				{
					this.FailWithError(2, tlsFatalAlert.AlertDescription, "Failed to read record", tlsFatalAlert);
				}
				throw tlsFatalAlert;
			}
			catch (Exception ex)
			{
				if (!this.mClosed)
				{
					this.FailWithError(2, 80, "Failed to read record", ex);
				}
				throw ex;
			}
		}

		// Token: 0x06001EA7 RID: 7847 RVA: 0x000A0ECC File Offset: 0x0009FECC
		protected virtual void SafeWriteRecord(byte type, byte[] buf, int offset, int len)
		{
			try
			{
				this.mRecordStream.WriteRecord(type, buf, offset, len);
			}
			catch (TlsFatalAlert tlsFatalAlert)
			{
				if (!this.mClosed)
				{
					this.FailWithError(2, tlsFatalAlert.AlertDescription, "Failed to write record", tlsFatalAlert);
				}
				throw tlsFatalAlert;
			}
			catch (Exception ex)
			{
				if (!this.mClosed)
				{
					this.FailWithError(2, 80, "Failed to write record", ex);
				}
				throw ex;
			}
		}

		// Token: 0x06001EA8 RID: 7848 RVA: 0x000A0F5C File Offset: 0x0009FF5C
		protected internal virtual void WriteData(byte[] buf, int offset, int len)
		{
			if (!this.mClosed)
			{
				while (len > 0)
				{
					if (this.mSplitApplicationDataRecords)
					{
						this.SafeWriteRecord(23, buf, offset, 1);
						offset++;
						len--;
					}
					if (len > 0)
					{
						int num = Math.Min(len, this.mRecordStream.GetPlaintextLimit());
						this.SafeWriteRecord(23, buf, offset, num);
						offset += num;
						len -= num;
					}
				}
				return;
			}
			if (this.mFailedWithError)
			{
				throw new IOException(TlsProtocol.TLS_ERROR_MESSAGE);
			}
			throw new IOException("Sorry, connection has been closed, you cannot write more data");
		}

		// Token: 0x06001EA9 RID: 7849 RVA: 0x000A0FE4 File Offset: 0x0009FFE4
		protected virtual void WriteHandshakeMessage(byte[] buf, int off, int len)
		{
			while (len > 0)
			{
				int num = Math.Min(len, this.mRecordStream.GetPlaintextLimit());
				this.SafeWriteRecord(22, buf, off, num);
				off += num;
				len -= num;
			}
		}

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x06001EAA RID: 7850 RVA: 0x000A1020 File Offset: 0x000A0020
		public virtual Stream Stream
		{
			get
			{
				if (!this.mBlocking)
				{
					throw new InvalidOperationException("Cannot use Stream in non-blocking mode! Use OfferInput()/OfferOutput() instead.");
				}
				return this.mTlsStream;
			}
		}

		// Token: 0x06001EAB RID: 7851 RVA: 0x000A1048 File Offset: 0x000A0048
		public virtual void OfferInput(byte[] input)
		{
			if (this.mBlocking)
			{
				throw new InvalidOperationException("Cannot use OfferInput() in blocking mode! Use Stream instead.");
			}
			if (this.mClosed)
			{
				throw new IOException("Connection is closed, cannot accept any more input");
			}
			this.mInputBuffers.Write(input);
			while (this.mInputBuffers.Available >= 5)
			{
				byte[] array = new byte[5];
				this.mInputBuffers.Peek(array);
				int num = TlsUtilities.ReadUint16(array, 3) + 5;
				if (this.mInputBuffers.Available < num)
				{
					return;
				}
				this.SafeReadRecord();
			}
		}

		// Token: 0x06001EAC RID: 7852 RVA: 0x000A10CC File Offset: 0x000A00CC
		public virtual int GetAvailableInputBytes()
		{
			if (this.mBlocking)
			{
				throw new InvalidOperationException("Cannot use GetAvailableInputBytes() in blocking mode! Use ApplicationDataAvailable() instead.");
			}
			return this.ApplicationDataAvailable();
		}

		// Token: 0x06001EAD RID: 7853 RVA: 0x000A10F4 File Offset: 0x000A00F4
		public virtual int ReadInput(byte[] buffer, int offset, int length)
		{
			if (this.mBlocking)
			{
				throw new InvalidOperationException("Cannot use ReadInput() in blocking mode! Use Stream instead.");
			}
			return this.ReadApplicationData(buffer, offset, Math.Min(length, this.ApplicationDataAvailable()));
		}

		// Token: 0x06001EAE RID: 7854 RVA: 0x000A1128 File Offset: 0x000A0128
		public virtual void OfferOutput(byte[] buffer, int offset, int length)
		{
			if (this.mBlocking)
			{
				throw new InvalidOperationException("Cannot use OfferOutput() in blocking mode! Use Stream instead.");
			}
			if (!this.mAppDataReady)
			{
				throw new IOException("Application data cannot be sent until the handshake is complete!");
			}
			this.WriteData(buffer, offset, length);
		}

		// Token: 0x06001EAF RID: 7855 RVA: 0x000A1168 File Offset: 0x000A0168
		public virtual int GetAvailableOutputBytes()
		{
			if (this.mBlocking)
			{
				throw new InvalidOperationException("Cannot use GetAvailableOutputBytes() in blocking mode! Use Stream instead.");
			}
			return this.mOutputBuffer.Available;
		}

		// Token: 0x06001EB0 RID: 7856 RVA: 0x000A1194 File Offset: 0x000A0194
		public virtual int ReadOutput(byte[] buffer, int offset, int length)
		{
			if (this.mBlocking)
			{
				throw new InvalidOperationException("Cannot use ReadOutput() in blocking mode! Use Stream instead.");
			}
			return this.mOutputBuffer.Read(buffer, offset, length);
		}

		// Token: 0x06001EB1 RID: 7857 RVA: 0x000A11C4 File Offset: 0x000A01C4
		protected virtual void FailWithError(byte alertLevel, byte alertDescription, string message, Exception cause)
		{
			if (!this.mClosed)
			{
				this.mClosed = true;
				if (alertLevel == 2)
				{
					this.InvalidateSession();
					this.mFailedWithError = true;
				}
				this.RaiseAlert(alertLevel, alertDescription, message, cause);
				this.mRecordStream.SafeClose();
				if (alertLevel != 2)
				{
					return;
				}
			}
			throw new IOException(TlsProtocol.TLS_ERROR_MESSAGE);
		}

		// Token: 0x06001EB2 RID: 7858 RVA: 0x000A121C File Offset: 0x000A021C
		protected virtual void InvalidateSession()
		{
			if (this.mSessionParameters != null)
			{
				this.mSessionParameters.Clear();
				this.mSessionParameters = null;
			}
			if (this.mTlsSession != null)
			{
				this.mTlsSession.Invalidate();
				this.mTlsSession = null;
			}
		}

		// Token: 0x06001EB3 RID: 7859 RVA: 0x000A1260 File Offset: 0x000A0260
		protected virtual void ProcessFinishedMessage(MemoryStream buf)
		{
			if (this.mExpectedVerifyData == null)
			{
				throw new TlsFatalAlert(80);
			}
			byte[] array = TlsUtilities.ReadFully(this.mExpectedVerifyData.Length, buf);
			TlsProtocol.AssertEmpty(buf);
			if (!Arrays.ConstantTimeAreEqual(this.mExpectedVerifyData, array))
			{
				throw new TlsFatalAlert(51);
			}
		}

		// Token: 0x06001EB4 RID: 7860 RVA: 0x000A12A8 File Offset: 0x000A02A8
		protected virtual void RaiseAlert(byte alertLevel, byte alertDescription, string message, Exception cause)
		{
			this.Peer.NotifyAlertRaised(alertLevel, alertDescription, message, cause);
			byte[] array = new byte[] { alertLevel, alertDescription };
			this.SafeWriteRecord(21, array, 0, 2);
		}

		// Token: 0x06001EB5 RID: 7861 RVA: 0x000A12E4 File Offset: 0x000A02E4
		protected virtual void RaiseWarning(byte alertDescription, string message)
		{
			this.RaiseAlert(1, alertDescription, message, null);
		}

		// Token: 0x06001EB6 RID: 7862 RVA: 0x000A12FC File Offset: 0x000A02FC
		protected virtual void SendCertificateMessage(Certificate certificate)
		{
			if (certificate == null)
			{
				certificate = Certificate.EmptyChain;
			}
			if (certificate.IsEmpty)
			{
				TlsContext context = this.Context;
				if (!context.IsServer)
				{
					ProtocolVersion serverVersion = this.Context.ServerVersion;
					if (serverVersion.IsSsl)
					{
						string text = serverVersion.ToString() + " client didn't provide credentials";
						this.RaiseWarning(41, text);
						return;
					}
				}
			}
			TlsProtocol.HandshakeMessage handshakeMessage = new TlsProtocol.HandshakeMessage(11);
			certificate.Encode(handshakeMessage);
			handshakeMessage.WriteToRecordStream(this);
		}

		// Token: 0x06001EB7 RID: 7863 RVA: 0x000A1370 File Offset: 0x000A0370
		protected virtual void SendChangeCipherSpecMessage()
		{
			byte[] array = new byte[] { 1 };
			this.SafeWriteRecord(20, array, 0, array.Length);
			this.mRecordStream.SentWriteCipherSpec();
		}

		// Token: 0x06001EB8 RID: 7864 RVA: 0x000A13A4 File Offset: 0x000A03A4
		protected virtual void SendFinishedMessage()
		{
			byte[] array = this.CreateVerifyData(this.Context.IsServer);
			TlsProtocol.HandshakeMessage handshakeMessage = new TlsProtocol.HandshakeMessage(20, array.Length);
			handshakeMessage.Write(array, 0, array.Length);
			handshakeMessage.WriteToRecordStream(this);
		}

		// Token: 0x06001EB9 RID: 7865 RVA: 0x000A13E0 File Offset: 0x000A03E0
		protected virtual void SendSupplementalDataMessage(IList supplementalData)
		{
			TlsProtocol.HandshakeMessage handshakeMessage = new TlsProtocol.HandshakeMessage(23);
			TlsProtocol.WriteSupplementalData(handshakeMessage, supplementalData);
			handshakeMessage.WriteToRecordStream(this);
		}

		// Token: 0x06001EBA RID: 7866 RVA: 0x000A1404 File Offset: 0x000A0404
		protected virtual byte[] CreateVerifyData(bool isServer)
		{
			TlsContext context = this.Context;
			string text = (isServer ? "server finished" : "client finished");
			byte[] array = (isServer ? TlsUtilities.SSL_SERVER : TlsUtilities.SSL_CLIENT);
			byte[] currentPrfHash = TlsProtocol.GetCurrentPrfHash(context, this.mRecordStream.HandshakeHash, array);
			return TlsUtilities.CalculateVerifyData(context, text, currentPrfHash);
		}

		// Token: 0x06001EBB RID: 7867 RVA: 0x000A1454 File Offset: 0x000A0454
		public virtual void Close()
		{
			this.HandleClose(true);
		}

		// Token: 0x06001EBC RID: 7868 RVA: 0x000A1468 File Offset: 0x000A0468
		protected virtual void HandleClose(bool user_canceled)
		{
			if (!this.mClosed)
			{
				if (user_canceled && !this.mAppDataReady)
				{
					this.RaiseWarning(90, "User canceled handshake");
				}
				this.FailWithError(1, 0, "Connection closed", null);
			}
		}

		// Token: 0x06001EBD RID: 7869 RVA: 0x000A14A8 File Offset: 0x000A04A8
		protected internal virtual void Flush()
		{
			this.mRecordStream.Flush();
		}

		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x06001EBE RID: 7870 RVA: 0x000A14C0 File Offset: 0x000A04C0
		public virtual bool IsClosed
		{
			get
			{
				return this.mClosed;
			}
		}

		// Token: 0x06001EBF RID: 7871 RVA: 0x000A14D8 File Offset: 0x000A04D8
		protected virtual short ProcessMaxFragmentLengthExtension(IDictionary clientExtensions, IDictionary serverExtensions, byte alertDescription)
		{
			short maxFragmentLengthExtension = TlsExtensionsUtilities.GetMaxFragmentLengthExtension(serverExtensions);
			if (maxFragmentLengthExtension >= 0 && (!MaxFragmentLength.IsValid((byte)maxFragmentLengthExtension) || (!this.mResumedSession && maxFragmentLengthExtension != TlsExtensionsUtilities.GetMaxFragmentLengthExtension(clientExtensions))))
			{
				throw new TlsFatalAlert(alertDescription);
			}
			return maxFragmentLengthExtension;
		}

		// Token: 0x06001EC0 RID: 7872 RVA: 0x000A1514 File Offset: 0x000A0514
		protected virtual void RefuseRenegotiation()
		{
			if (TlsUtilities.IsSsl(this.Context))
			{
				throw new TlsFatalAlert(40);
			}
			this.RaiseWarning(100, "Renegotiation not supported");
		}

		// Token: 0x06001EC1 RID: 7873 RVA: 0x000A1544 File Offset: 0x000A0544
		protected internal static void AssertEmpty(MemoryStream buf)
		{
			if (buf.Position < buf.Length)
			{
				throw new TlsFatalAlert(50);
			}
		}

		// Token: 0x06001EC2 RID: 7874 RVA: 0x000A1568 File Offset: 0x000A0568
		protected internal static byte[] CreateRandomBlock(bool useGmtUnixTime, IRandomGenerator randomGenerator)
		{
			byte[] array = new byte[32];
			randomGenerator.NextBytes(array);
			if (useGmtUnixTime)
			{
				TlsUtilities.WriteGmtUnixTime(array, 0);
			}
			return array;
		}

		// Token: 0x06001EC3 RID: 7875 RVA: 0x000A1590 File Offset: 0x000A0590
		protected internal static byte[] CreateRenegotiationInfo(byte[] renegotiated_connection)
		{
			return TlsUtilities.EncodeOpaque8(renegotiated_connection);
		}

		// Token: 0x06001EC4 RID: 7876 RVA: 0x000A15A4 File Offset: 0x000A05A4
		protected internal static void EstablishMasterSecret(TlsContext context, TlsKeyExchange keyExchange)
		{
			byte[] array = keyExchange.GeneratePremasterSecret();
			try
			{
				context.SecurityParameters.masterSecret = TlsUtilities.CalculateMasterSecret(context, array);
			}
			finally
			{
				if (array != null)
				{
					Arrays.Fill(array, 0);
				}
			}
		}

		// Token: 0x06001EC5 RID: 7877 RVA: 0x000A15F4 File Offset: 0x000A05F4
		protected internal static byte[] GetCurrentPrfHash(TlsContext context, TlsHandshakeHash handshakeHash, byte[] sslSender)
		{
			IDigest digest = handshakeHash.ForkPrfHash();
			if (sslSender != null && TlsUtilities.IsSsl(context))
			{
				digest.BlockUpdate(sslSender, 0, sslSender.Length);
			}
			return DigestUtilities.DoFinal(digest);
		}

		// Token: 0x06001EC6 RID: 7878 RVA: 0x000A1624 File Offset: 0x000A0624
		protected internal static IDictionary ReadExtensions(MemoryStream input)
		{
			if (input.Position >= input.Length)
			{
				return null;
			}
			byte[] array = TlsUtilities.ReadOpaque16(input);
			TlsProtocol.AssertEmpty(input);
			MemoryStream memoryStream = new MemoryStream(array, false);
			IDictionary dictionary = Platform.CreateHashtable();
			while (memoryStream.Position < memoryStream.Length)
			{
				int num = TlsUtilities.ReadUint16(memoryStream);
				byte[] array2 = TlsUtilities.ReadOpaque16(memoryStream);
				if (dictionary.Contains(num))
				{
					throw new TlsFatalAlert(47);
				}
				dictionary.Add(num, array2);
			}
			return dictionary;
		}

		// Token: 0x06001EC7 RID: 7879 RVA: 0x000A16A0 File Offset: 0x000A06A0
		protected internal static IList ReadSupplementalDataMessage(MemoryStream input)
		{
			byte[] array = TlsUtilities.ReadOpaque24(input);
			TlsProtocol.AssertEmpty(input);
			MemoryStream memoryStream = new MemoryStream(array, false);
			IList list = Platform.CreateArrayList();
			while (memoryStream.Position < memoryStream.Length)
			{
				int num = TlsUtilities.ReadUint16(memoryStream);
				byte[] array2 = TlsUtilities.ReadOpaque16(memoryStream);
				list.Add(new SupplementalDataEntry(num, array2));
			}
			return list;
		}

		// Token: 0x06001EC8 RID: 7880 RVA: 0x000A16F8 File Offset: 0x000A06F8
		protected internal static void WriteExtensions(Stream output, IDictionary extensions)
		{
			MemoryStream memoryStream = new MemoryStream();
			foreach (object obj in extensions.Keys)
			{
				int num = (int)obj;
				byte[] array = (byte[])extensions[num];
				TlsUtilities.CheckUint16(num);
				TlsUtilities.WriteUint16(num, memoryStream);
				TlsUtilities.WriteOpaque16(array, memoryStream);
			}
			byte[] array2 = memoryStream.ToArray();
			TlsUtilities.WriteOpaque16(array2, output);
		}

		// Token: 0x06001EC9 RID: 7881 RVA: 0x000A1798 File Offset: 0x000A0798
		protected internal static void WriteSupplementalData(Stream output, IList supplementalData)
		{
			MemoryStream memoryStream = new MemoryStream();
			foreach (object obj in supplementalData)
			{
				SupplementalDataEntry supplementalDataEntry = (SupplementalDataEntry)obj;
				int dataType = supplementalDataEntry.DataType;
				TlsUtilities.CheckUint16(dataType);
				TlsUtilities.WriteUint16(dataType, memoryStream);
				TlsUtilities.WriteOpaque16(supplementalDataEntry.Data, memoryStream);
			}
			byte[] array = memoryStream.ToArray();
			TlsUtilities.WriteOpaque24(array, output);
		}

		// Token: 0x06001ECA RID: 7882 RVA: 0x000A182C File Offset: 0x000A082C
		protected internal static int GetPrfAlgorithm(TlsContext context, int ciphersuite)
		{
			bool flag = TlsUtilities.IsTlsV12(context);
			if (ciphersuite <= 107)
			{
				switch (ciphersuite)
				{
				case 59:
				case 60:
				case 61:
				case 62:
				case 63:
				case 64:
					break;
				default:
					switch (ciphersuite)
					{
					case 103:
					case 104:
					case 105:
					case 106:
					case 107:
						break;
					default:
						goto IL_0380;
					}
					break;
				}
			}
			else
			{
				switch (ciphersuite)
				{
				case 156:
				case 158:
				case 160:
				case 162:
				case 164:
				case 168:
				case 170:
				case 172:
				case 186:
				case 187:
				case 188:
				case 189:
				case 190:
				case 191:
				case 192:
				case 193:
				case 194:
				case 195:
				case 196:
				case 197:
					goto IL_035F;
				case 157:
				case 159:
				case 161:
				case 163:
				case 165:
				case 169:
				case 171:
				case 173:
					break;
				case 166:
				case 167:
				case 174:
				case 176:
				case 178:
				case 180:
				case 182:
				case 184:
					goto IL_0380;
				case 175:
				case 177:
				case 179:
				case 181:
				case 183:
				case 185:
					goto IL_0379;
				default:
					switch (ciphersuite)
					{
					case 49187:
					case 49189:
					case 49191:
					case 49193:
					case 49195:
					case 49197:
					case 49199:
					case 49201:
					case 49266:
					case 49268:
					case 49270:
					case 49272:
					case 49274:
					case 49276:
					case 49278:
					case 49280:
					case 49282:
					case 49284:
					case 49286:
					case 49288:
					case 49290:
					case 49292:
					case 49294:
					case 49296:
					case 49298:
					case 49308:
					case 49309:
					case 49310:
					case 49311:
					case 49312:
					case 49313:
					case 49314:
					case 49315:
					case 49316:
					case 49317:
					case 49318:
					case 49319:
					case 49320:
					case 49321:
					case 49322:
					case 49323:
					case 49324:
					case 49325:
					case 49326:
					case 49327:
						goto IL_035F;
					case 49188:
					case 49190:
					case 49192:
					case 49194:
					case 49196:
					case 49198:
					case 49200:
					case 49202:
					case 49267:
					case 49269:
					case 49271:
					case 49273:
					case 49275:
					case 49277:
					case 49279:
					case 49281:
					case 49283:
					case 49285:
					case 49287:
					case 49289:
					case 49291:
					case 49293:
					case 49295:
					case 49297:
					case 49299:
						break;
					case 49203:
					case 49204:
					case 49205:
					case 49206:
					case 49207:
					case 49209:
					case 49210:
					case 49212:
					case 49213:
					case 49214:
					case 49215:
					case 49216:
					case 49217:
					case 49218:
					case 49219:
					case 49220:
					case 49221:
					case 49222:
					case 49223:
					case 49224:
					case 49225:
					case 49226:
					case 49227:
					case 49228:
					case 49229:
					case 49230:
					case 49231:
					case 49232:
					case 49233:
					case 49234:
					case 49235:
					case 49236:
					case 49237:
					case 49238:
					case 49239:
					case 49240:
					case 49241:
					case 49242:
					case 49243:
					case 49244:
					case 49245:
					case 49246:
					case 49247:
					case 49248:
					case 49249:
					case 49250:
					case 49251:
					case 49252:
					case 49253:
					case 49254:
					case 49255:
					case 49256:
					case 49257:
					case 49258:
					case 49259:
					case 49260:
					case 49261:
					case 49262:
					case 49263:
					case 49264:
					case 49265:
					case 49300:
					case 49302:
					case 49304:
					case 49306:
						goto IL_0380;
					case 49208:
					case 49211:
					case 49301:
					case 49303:
					case 49305:
					case 49307:
						goto IL_0379;
					default:
						switch (ciphersuite)
						{
						case 52243:
						case 52244:
						case 52245:
							goto IL_035F;
						default:
							goto IL_0380;
						}
						break;
					}
					break;
				}
				if (flag)
				{
					return 2;
				}
				throw new TlsFatalAlert(47);
				IL_0379:
				if (flag)
				{
					return 2;
				}
				return 0;
			}
			IL_035F:
			if (flag)
			{
				return 1;
			}
			throw new TlsFatalAlert(47);
			IL_0380:
			if (flag)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x040013E6 RID: 5094
		protected const short CS_START = 0;

		// Token: 0x040013E7 RID: 5095
		protected const short CS_CLIENT_HELLO = 1;

		// Token: 0x040013E8 RID: 5096
		protected const short CS_SERVER_HELLO = 2;

		// Token: 0x040013E9 RID: 5097
		protected const short CS_SERVER_SUPPLEMENTAL_DATA = 3;

		// Token: 0x040013EA RID: 5098
		protected const short CS_SERVER_CERTIFICATE = 4;

		// Token: 0x040013EB RID: 5099
		protected const short CS_CERTIFICATE_STATUS = 5;

		// Token: 0x040013EC RID: 5100
		protected const short CS_SERVER_KEY_EXCHANGE = 6;

		// Token: 0x040013ED RID: 5101
		protected const short CS_CERTIFICATE_REQUEST = 7;

		// Token: 0x040013EE RID: 5102
		protected const short CS_SERVER_HELLO_DONE = 8;

		// Token: 0x040013EF RID: 5103
		protected const short CS_CLIENT_SUPPLEMENTAL_DATA = 9;

		// Token: 0x040013F0 RID: 5104
		protected const short CS_CLIENT_CERTIFICATE = 10;

		// Token: 0x040013F1 RID: 5105
		protected const short CS_CLIENT_KEY_EXCHANGE = 11;

		// Token: 0x040013F2 RID: 5106
		protected const short CS_CERTIFICATE_VERIFY = 12;

		// Token: 0x040013F3 RID: 5107
		protected const short CS_CLIENT_FINISHED = 13;

		// Token: 0x040013F4 RID: 5108
		protected const short CS_SERVER_SESSION_TICKET = 14;

		// Token: 0x040013F5 RID: 5109
		protected const short CS_SERVER_FINISHED = 15;

		// Token: 0x040013F6 RID: 5110
		protected const short CS_END = 16;

		// Token: 0x040013F7 RID: 5111
		private static readonly string TLS_ERROR_MESSAGE = "Internal TLS error, this could be an attack";

		// Token: 0x040013F8 RID: 5112
		private ByteQueue mApplicationDataQueue;

		// Token: 0x040013F9 RID: 5113
		private ByteQueue mAlertQueue;

		// Token: 0x040013FA RID: 5114
		private ByteQueue mHandshakeQueue;

		// Token: 0x040013FB RID: 5115
		internal RecordStream mRecordStream;

		// Token: 0x040013FC RID: 5116
		protected SecureRandom mSecureRandom;

		// Token: 0x040013FD RID: 5117
		private TlsStream mTlsStream;

		// Token: 0x040013FE RID: 5118
		private volatile bool mClosed;

		// Token: 0x040013FF RID: 5119
		private volatile bool mFailedWithError;

		// Token: 0x04001400 RID: 5120
		private volatile bool mAppDataReady;

		// Token: 0x04001401 RID: 5121
		private volatile bool mSplitApplicationDataRecords;

		// Token: 0x04001402 RID: 5122
		private byte[] mExpectedVerifyData;

		// Token: 0x04001403 RID: 5123
		protected TlsSession mTlsSession;

		// Token: 0x04001404 RID: 5124
		protected SessionParameters mSessionParameters;

		// Token: 0x04001405 RID: 5125
		protected SecurityParameters mSecurityParameters;

		// Token: 0x04001406 RID: 5126
		protected Certificate mPeerCertificate;

		// Token: 0x04001407 RID: 5127
		protected int[] mOfferedCipherSuites;

		// Token: 0x04001408 RID: 5128
		protected byte[] mOfferedCompressionMethods;

		// Token: 0x04001409 RID: 5129
		protected IDictionary mClientExtensions;

		// Token: 0x0400140A RID: 5130
		protected IDictionary mServerExtensions;

		// Token: 0x0400140B RID: 5131
		protected short mConnectionState;

		// Token: 0x0400140C RID: 5132
		protected bool mResumedSession;

		// Token: 0x0400140D RID: 5133
		protected bool mReceivedChangeCipherSpec;

		// Token: 0x0400140E RID: 5134
		protected bool mSecureRenegotiation;

		// Token: 0x0400140F RID: 5135
		protected bool mAllowCertificateStatus;

		// Token: 0x04001410 RID: 5136
		protected bool mExpectSessionTicket;

		// Token: 0x04001411 RID: 5137
		protected bool mBlocking;

		// Token: 0x04001412 RID: 5138
		protected ByteQueueStream mInputBuffers;

		// Token: 0x04001413 RID: 5139
		protected ByteQueueStream mOutputBuffer;

		// Token: 0x02000488 RID: 1160
		internal class HandshakeMessage : MemoryStream
		{
			// Token: 0x06001ECC RID: 7884 RVA: 0x000A1BD8 File Offset: 0x000A0BD8
			internal HandshakeMessage(byte handshakeType)
				: this(handshakeType, 60)
			{
			}

			// Token: 0x06001ECD RID: 7885 RVA: 0x000A1BF0 File Offset: 0x000A0BF0
			internal HandshakeMessage(byte handshakeType, int length)
				: base(length + 4)
			{
				TlsUtilities.WriteUint8(handshakeType, this);
				TlsUtilities.WriteUint24(0, this);
			}

			// Token: 0x06001ECE RID: 7886 RVA: 0x000A1C14 File Offset: 0x000A0C14
			internal void Write(byte[] data)
			{
				this.Write(data, 0, data.Length);
			}

			// Token: 0x06001ECF RID: 7887 RVA: 0x000A1C2C File Offset: 0x000A0C2C
			internal void WriteToRecordStream(TlsProtocol protocol)
			{
				long num = this.Length - 4L;
				TlsUtilities.CheckUint24(num);
				this.Position = 1L;
				TlsUtilities.WriteUint24((int)num, this);
				byte[] buffer = this.GetBuffer();
				int num2 = (int)this.Length;
				protocol.WriteHandshakeMessage(buffer, 0, num2);
				Platform.Dispose(this);
			}
		}
	}
}
