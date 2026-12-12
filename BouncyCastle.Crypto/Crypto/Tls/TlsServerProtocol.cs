using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x020004A4 RID: 1188
	public class TlsServerProtocol : TlsProtocol
	{
		// Token: 0x06001FD0 RID: 8144 RVA: 0x000A6644 File Offset: 0x000A5644
		public TlsServerProtocol(Stream stream, SecureRandom secureRandom)
			: base(stream, secureRandom)
		{
		}

		// Token: 0x06001FD1 RID: 8145 RVA: 0x000A668C File Offset: 0x000A568C
		public TlsServerProtocol(Stream input, Stream output, SecureRandom secureRandom)
			: base(input, output, secureRandom)
		{
		}

		// Token: 0x06001FD2 RID: 8146 RVA: 0x000A66D4 File Offset: 0x000A56D4
		public TlsServerProtocol(SecureRandom secureRandom)
			: base(secureRandom)
		{
		}

		// Token: 0x06001FD3 RID: 8147 RVA: 0x000A671C File Offset: 0x000A571C
		public virtual void Accept(TlsServer tlsServer)
		{
			if (tlsServer == null)
			{
				throw new ArgumentNullException("tlsServer");
			}
			if (this.mTlsServer != null)
			{
				throw new InvalidOperationException("'Accept' can only be called once");
			}
			this.mTlsServer = tlsServer;
			this.mSecurityParameters = new SecurityParameters();
			this.mSecurityParameters.entity = 0;
			this.mTlsServerContext = new TlsServerContextImpl(this.mSecureRandom, this.mSecurityParameters);
			this.mSecurityParameters.serverRandom = TlsProtocol.CreateRandomBlock(tlsServer.ShouldUseGmtUnixTime(), this.mTlsServerContext.NonceRandomGenerator);
			this.mTlsServer.Init(this.mTlsServerContext);
			this.mRecordStream.Init(this.mTlsServerContext);
			this.mRecordStream.SetRestrictReadVersion(false);
			this.BlockForHandshake();
		}

		// Token: 0x06001FD4 RID: 8148 RVA: 0x000A67D4 File Offset: 0x000A57D4
		protected override void CleanupHandshake()
		{
			base.CleanupHandshake();
			this.mKeyExchange = null;
			this.mServerCredentials = null;
			this.mCertificateRequest = null;
			this.mPrepareFinishHash = null;
		}

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x06001FD5 RID: 8149 RVA: 0x000A6804 File Offset: 0x000A5804
		protected override TlsContext Context
		{
			get
			{
				return this.mTlsServerContext;
			}
		}

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x06001FD6 RID: 8150 RVA: 0x000A6818 File Offset: 0x000A5818
		internal override AbstractTlsContext ContextAdmin
		{
			get
			{
				return this.mTlsServerContext;
			}
		}

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x06001FD7 RID: 8151 RVA: 0x000A682C File Offset: 0x000A582C
		protected override TlsPeer Peer
		{
			get
			{
				return this.mTlsServer;
			}
		}

		// Token: 0x06001FD8 RID: 8152 RVA: 0x000A6840 File Offset: 0x000A5840
		protected override void HandleHandshakeMessage(byte type, byte[] data)
		{
			MemoryStream memoryStream = new MemoryStream(data);
			switch (type)
			{
			case 1:
			{
				short num = this.mConnectionState;
				if (num == 0)
				{
					this.ReceiveClientHelloMessage(memoryStream);
					this.mConnectionState = 1;
					this.SendServerHelloMessage();
					this.mConnectionState = 2;
					this.mRecordStream.NotifyHelloComplete();
					IList serverSupplementalData = this.mTlsServer.GetServerSupplementalData();
					if (serverSupplementalData != null)
					{
						this.SendSupplementalDataMessage(serverSupplementalData);
					}
					this.mConnectionState = 3;
					this.mKeyExchange = this.mTlsServer.GetKeyExchange();
					this.mKeyExchange.Init(this.Context);
					this.mServerCredentials = this.mTlsServer.GetCredentials();
					Certificate certificate = null;
					if (this.mServerCredentials == null)
					{
						this.mKeyExchange.SkipServerCredentials();
					}
					else
					{
						this.mKeyExchange.ProcessServerCredentials(this.mServerCredentials);
						certificate = this.mServerCredentials.Certificate;
						this.SendCertificateMessage(certificate);
					}
					this.mConnectionState = 4;
					if (certificate == null || certificate.IsEmpty)
					{
						this.mAllowCertificateStatus = false;
					}
					if (this.mAllowCertificateStatus)
					{
						CertificateStatus certificateStatus = this.mTlsServer.GetCertificateStatus();
						if (certificateStatus != null)
						{
							this.SendCertificateStatusMessage(certificateStatus);
						}
					}
					this.mConnectionState = 5;
					byte[] array = this.mKeyExchange.GenerateServerKeyExchange();
					if (array != null)
					{
						this.SendServerKeyExchangeMessage(array);
					}
					this.mConnectionState = 6;
					if (this.mServerCredentials != null)
					{
						this.mCertificateRequest = this.mTlsServer.GetCertificateRequest();
						if (this.mCertificateRequest != null)
						{
							if (TlsUtilities.IsTlsV12(this.Context) != (this.mCertificateRequest.SupportedSignatureAlgorithms != null))
							{
								throw new TlsFatalAlert(80);
							}
							this.mKeyExchange.ValidateCertificateRequest(this.mCertificateRequest);
							this.SendCertificateRequestMessage(this.mCertificateRequest);
							TlsUtilities.TrackHashAlgorithms(this.mRecordStream.HandshakeHash, this.mCertificateRequest.SupportedSignatureAlgorithms);
						}
					}
					this.mConnectionState = 7;
					this.SendServerHelloDoneMessage();
					this.mConnectionState = 8;
					this.mRecordStream.HandshakeHash.SealHashAlgorithms();
					return;
				}
				if (num != 16)
				{
					throw new TlsFatalAlert(10);
				}
				this.RefuseRenegotiation();
				return;
			}
			case 11:
				switch (this.mConnectionState)
				{
				case 8:
				case 9:
					if (this.mConnectionState < 9)
					{
						this.mTlsServer.ProcessClientSupplementalData(null);
					}
					if (this.mCertificateRequest == null)
					{
						throw new TlsFatalAlert(10);
					}
					this.ReceiveCertificateMessage(memoryStream);
					this.mConnectionState = 10;
					return;
				default:
					throw new TlsFatalAlert(10);
				}
				break;
			case 15:
			{
				short num = this.mConnectionState;
				if (num != 11)
				{
					throw new TlsFatalAlert(10);
				}
				if (!this.ExpectCertificateVerifyMessage())
				{
					throw new TlsFatalAlert(10);
				}
				this.ReceiveCertificateVerifyMessage(memoryStream);
				this.mConnectionState = 12;
				return;
			}
			case 16:
				switch (this.mConnectionState)
				{
				case 8:
				case 9:
				case 10:
					if (this.mConnectionState < 9)
					{
						this.mTlsServer.ProcessClientSupplementalData(null);
					}
					if (this.mConnectionState < 10)
					{
						if (this.mCertificateRequest == null)
						{
							this.mKeyExchange.SkipClientCredentials();
						}
						else
						{
							if (TlsUtilities.IsTlsV12(this.Context))
							{
								throw new TlsFatalAlert(10);
							}
							if (TlsUtilities.IsSsl(this.Context))
							{
								if (this.mPeerCertificate == null)
								{
									throw new TlsFatalAlert(10);
								}
							}
							else
							{
								this.NotifyClientCertificate(Certificate.EmptyChain);
							}
						}
					}
					this.ReceiveClientKeyExchangeMessage(memoryStream);
					this.mConnectionState = 11;
					return;
				default:
					throw new TlsFatalAlert(10);
				}
				break;
			case 20:
				switch (this.mConnectionState)
				{
				case 11:
				case 12:
					if (this.mConnectionState < 12 && this.ExpectCertificateVerifyMessage())
					{
						throw new TlsFatalAlert(10);
					}
					this.ProcessFinishedMessage(memoryStream);
					this.mConnectionState = 13;
					if (this.mExpectSessionTicket)
					{
						this.SendNewSessionTicketMessage(this.mTlsServer.GetNewSessionTicket());
						this.SendChangeCipherSpecMessage();
					}
					this.mConnectionState = 14;
					this.SendFinishedMessage();
					this.mConnectionState = 15;
					this.mConnectionState = 16;
					this.CompleteHandshake();
					return;
				default:
					throw new TlsFatalAlert(10);
				}
				break;
			case 23:
			{
				short num = this.mConnectionState;
				if (num == 8)
				{
					this.mTlsServer.ProcessClientSupplementalData(TlsProtocol.ReadSupplementalDataMessage(memoryStream));
					this.mConnectionState = 9;
					return;
				}
				throw new TlsFatalAlert(10);
			}
			}
			throw new TlsFatalAlert(10);
		}

		// Token: 0x06001FD9 RID: 8153 RVA: 0x000A6CA4 File Offset: 0x000A5CA4
		protected override void HandleWarningMessage(byte description)
		{
			if (description == 41)
			{
				if (TlsUtilities.IsSsl(this.Context) && this.mCertificateRequest != null)
				{
					this.NotifyClientCertificate(Certificate.EmptyChain);
					return;
				}
			}
			else
			{
				base.HandleWarningMessage(description);
			}
		}

		// Token: 0x06001FDA RID: 8154 RVA: 0x000A6CE0 File Offset: 0x000A5CE0
		protected virtual void NotifyClientCertificate(Certificate clientCertificate)
		{
			if (this.mCertificateRequest == null)
			{
				throw new InvalidOperationException();
			}
			if (this.mPeerCertificate != null)
			{
				throw new TlsFatalAlert(10);
			}
			this.mPeerCertificate = clientCertificate;
			if (clientCertificate.IsEmpty)
			{
				this.mKeyExchange.SkipClientCredentials();
			}
			else
			{
				this.mClientCertificateType = TlsUtilities.GetClientCertificateType(clientCertificate, this.mServerCredentials.Certificate);
				this.mKeyExchange.ProcessClientCertificate(clientCertificate);
			}
			this.mTlsServer.NotifyClientCertificate(clientCertificate);
		}

		// Token: 0x06001FDB RID: 8155 RVA: 0x000A6D58 File Offset: 0x000A5D58
		protected virtual void ReceiveCertificateMessage(MemoryStream buf)
		{
			Certificate certificate = Certificate.Parse(buf);
			TlsProtocol.AssertEmpty(buf);
			this.NotifyClientCertificate(certificate);
		}

		// Token: 0x06001FDC RID: 8156 RVA: 0x000A6D7C File Offset: 0x000A5D7C
		protected virtual void ReceiveCertificateVerifyMessage(MemoryStream buf)
		{
			if (this.mCertificateRequest == null)
			{
				throw new InvalidOperationException();
			}
			DigitallySigned digitallySigned = DigitallySigned.Parse(this.Context, buf);
			TlsProtocol.AssertEmpty(buf);
			try
			{
				SignatureAndHashAlgorithm algorithm = digitallySigned.Algorithm;
				byte[] array;
				if (TlsUtilities.IsTlsV12(this.Context))
				{
					TlsUtilities.VerifySupportedSignatureAlgorithm(this.mCertificateRequest.SupportedSignatureAlgorithms, algorithm);
					array = this.mPrepareFinishHash.GetFinalHash(algorithm.Hash);
				}
				else
				{
					array = this.mSecurityParameters.SessionHash;
				}
				X509CertificateStructure certificateAt = this.mPeerCertificate.GetCertificateAt(0);
				SubjectPublicKeyInfo subjectPublicKeyInfo = certificateAt.SubjectPublicKeyInfo;
				AsymmetricKeyParameter asymmetricKeyParameter = PublicKeyFactory.CreateKey(subjectPublicKeyInfo);
				TlsSigner tlsSigner = TlsUtilities.CreateTlsSigner((byte)this.mClientCertificateType);
				tlsSigner.Init(this.Context);
				if (!tlsSigner.VerifyRawSignature(algorithm, digitallySigned.Signature, asymmetricKeyParameter, array))
				{
					throw new TlsFatalAlert(51);
				}
			}
			catch (TlsFatalAlert tlsFatalAlert)
			{
				throw tlsFatalAlert;
			}
			catch (Exception ex)
			{
				throw new TlsFatalAlert(51, ex);
			}
		}

		// Token: 0x06001FDD RID: 8157 RVA: 0x000A6E8C File Offset: 0x000A5E8C
		protected virtual void ReceiveClientHelloMessage(MemoryStream buf)
		{
			ProtocolVersion protocolVersion = TlsUtilities.ReadVersion(buf);
			this.mRecordStream.SetWriteVersion(protocolVersion);
			if (protocolVersion.IsDtls)
			{
				throw new TlsFatalAlert(47);
			}
			byte[] array = TlsUtilities.ReadFully(32, buf);
			byte[] array2 = TlsUtilities.ReadOpaque8(buf);
			if (array2.Length > 32)
			{
				throw new TlsFatalAlert(47);
			}
			int num = TlsUtilities.ReadUint16(buf);
			if (num < 2 || (num & 1) != 0)
			{
				throw new TlsFatalAlert(50);
			}
			this.mOfferedCipherSuites = TlsUtilities.ReadUint16Array(num / 2, buf);
			int num2 = (int)TlsUtilities.ReadUint8(buf);
			if (num2 < 1)
			{
				throw new TlsFatalAlert(47);
			}
			this.mOfferedCompressionMethods = TlsUtilities.ReadUint8Array(num2, buf);
			this.mClientExtensions = TlsProtocol.ReadExtensions(buf);
			this.mSecurityParameters.extendedMasterSecret = TlsExtensionsUtilities.HasExtendedMasterSecretExtension(this.mClientExtensions);
			this.ContextAdmin.SetClientVersion(protocolVersion);
			this.mTlsServer.NotifyClientVersion(protocolVersion);
			this.mTlsServer.NotifyFallback(Arrays.Contains(this.mOfferedCipherSuites, 22016));
			this.mSecurityParameters.clientRandom = array;
			this.mTlsServer.NotifyOfferedCipherSuites(this.mOfferedCipherSuites);
			this.mTlsServer.NotifyOfferedCompressionMethods(this.mOfferedCompressionMethods);
			if (Arrays.Contains(this.mOfferedCipherSuites, 255))
			{
				this.mSecureRenegotiation = true;
			}
			byte[] extensionData = TlsUtilities.GetExtensionData(this.mClientExtensions, 65281);
			if (extensionData != null)
			{
				this.mSecureRenegotiation = true;
				if (!Arrays.ConstantTimeAreEqual(extensionData, TlsProtocol.CreateRenegotiationInfo(TlsUtilities.EmptyBytes)))
				{
					throw new TlsFatalAlert(40);
				}
			}
			this.mTlsServer.NotifySecureRenegotiation(this.mSecureRenegotiation);
			if (this.mClientExtensions != null)
			{
				this.mTlsServer.ProcessClientExtensions(this.mClientExtensions);
			}
		}

		// Token: 0x06001FDE RID: 8158 RVA: 0x000A7024 File Offset: 0x000A6024
		protected virtual void ReceiveClientKeyExchangeMessage(MemoryStream buf)
		{
			this.mKeyExchange.ProcessClientKeyExchange(buf);
			TlsProtocol.AssertEmpty(buf);
			this.mPrepareFinishHash = this.mRecordStream.PrepareToFinish();
			this.mSecurityParameters.sessionHash = TlsProtocol.GetCurrentPrfHash(this.Context, this.mPrepareFinishHash, null);
			TlsProtocol.EstablishMasterSecret(this.Context, this.mKeyExchange);
			this.mRecordStream.SetPendingConnectionState(this.Peer.GetCompression(), this.Peer.GetCipher());
			if (!this.mExpectSessionTicket)
			{
				this.SendChangeCipherSpecMessage();
			}
		}

		// Token: 0x06001FDF RID: 8159 RVA: 0x000A70B4 File Offset: 0x000A60B4
		protected virtual void SendCertificateRequestMessage(CertificateRequest certificateRequest)
		{
			TlsProtocol.HandshakeMessage handshakeMessage = new TlsProtocol.HandshakeMessage(13);
			certificateRequest.Encode(handshakeMessage);
			handshakeMessage.WriteToRecordStream(this);
		}

		// Token: 0x06001FE0 RID: 8160 RVA: 0x000A70D8 File Offset: 0x000A60D8
		protected virtual void SendCertificateStatusMessage(CertificateStatus certificateStatus)
		{
			TlsProtocol.HandshakeMessage handshakeMessage = new TlsProtocol.HandshakeMessage(22);
			certificateStatus.Encode(handshakeMessage);
			handshakeMessage.WriteToRecordStream(this);
		}

		// Token: 0x06001FE1 RID: 8161 RVA: 0x000A70FC File Offset: 0x000A60FC
		protected virtual void SendNewSessionTicketMessage(NewSessionTicket newSessionTicket)
		{
			if (newSessionTicket == null)
			{
				throw new TlsFatalAlert(80);
			}
			TlsProtocol.HandshakeMessage handshakeMessage = new TlsProtocol.HandshakeMessage(4);
			newSessionTicket.Encode(handshakeMessage);
			handshakeMessage.WriteToRecordStream(this);
		}

		// Token: 0x06001FE2 RID: 8162 RVA: 0x000A712C File Offset: 0x000A612C
		protected virtual void SendServerHelloMessage()
		{
			TlsProtocol.HandshakeMessage handshakeMessage = new TlsProtocol.HandshakeMessage(2);
			ProtocolVersion serverVersion = this.mTlsServer.GetServerVersion();
			if (!serverVersion.IsEqualOrEarlierVersionOf(this.Context.ClientVersion))
			{
				throw new TlsFatalAlert(80);
			}
			this.mRecordStream.ReadVersion = serverVersion;
			this.mRecordStream.SetWriteVersion(serverVersion);
			this.mRecordStream.SetRestrictReadVersion(true);
			this.ContextAdmin.SetServerVersion(serverVersion);
			TlsUtilities.WriteVersion(serverVersion, handshakeMessage);
			handshakeMessage.Write(this.mSecurityParameters.serverRandom);
			TlsUtilities.WriteOpaque8(TlsUtilities.EmptyBytes, handshakeMessage);
			int selectedCipherSuite = this.mTlsServer.GetSelectedCipherSuite();
			if (!Arrays.Contains(this.mOfferedCipherSuites, selectedCipherSuite) || selectedCipherSuite == 0 || CipherSuite.IsScsv(selectedCipherSuite) || !TlsUtilities.IsValidCipherSuiteForVersion(selectedCipherSuite, this.Context.ServerVersion))
			{
				throw new TlsFatalAlert(80);
			}
			this.mSecurityParameters.cipherSuite = selectedCipherSuite;
			byte selectedCompressionMethod = this.mTlsServer.GetSelectedCompressionMethod();
			if (!Arrays.Contains(this.mOfferedCompressionMethods, selectedCompressionMethod))
			{
				throw new TlsFatalAlert(80);
			}
			this.mSecurityParameters.compressionAlgorithm = selectedCompressionMethod;
			TlsUtilities.WriteUint16(selectedCipherSuite, handshakeMessage);
			TlsUtilities.WriteUint8(selectedCompressionMethod, handshakeMessage);
			this.mServerExtensions = this.mTlsServer.GetServerExtensions();
			if (this.mSecureRenegotiation)
			{
				byte[] extensionData = TlsUtilities.GetExtensionData(this.mServerExtensions, 65281);
				bool flag = null == extensionData;
				if (flag)
				{
					this.mServerExtensions = TlsExtensionsUtilities.EnsureExtensionsInitialised(this.mServerExtensions);
					this.mServerExtensions[65281] = TlsProtocol.CreateRenegotiationInfo(TlsUtilities.EmptyBytes);
				}
			}
			if (this.mSecurityParameters.extendedMasterSecret)
			{
				this.mServerExtensions = TlsExtensionsUtilities.EnsureExtensionsInitialised(this.mServerExtensions);
				TlsExtensionsUtilities.AddExtendedMasterSecretExtension(this.mServerExtensions);
			}
			if (this.mServerExtensions != null)
			{
				this.mSecurityParameters.encryptThenMac = TlsExtensionsUtilities.HasEncryptThenMacExtension(this.mServerExtensions);
				this.mSecurityParameters.maxFragmentLength = this.ProcessMaxFragmentLengthExtension(this.mClientExtensions, this.mServerExtensions, 80);
				this.mSecurityParameters.truncatedHMac = TlsExtensionsUtilities.HasTruncatedHMacExtension(this.mServerExtensions);
				this.mAllowCertificateStatus = !this.mResumedSession && TlsUtilities.HasExpectedEmptyExtensionData(this.mServerExtensions, 5, 80);
				this.mExpectSessionTicket = !this.mResumedSession && TlsUtilities.HasExpectedEmptyExtensionData(this.mServerExtensions, 35, 80);
				TlsProtocol.WriteExtensions(handshakeMessage, this.mServerExtensions);
			}
			this.mSecurityParameters.prfAlgorithm = TlsProtocol.GetPrfAlgorithm(this.Context, this.mSecurityParameters.CipherSuite);
			this.mSecurityParameters.verifyDataLength = 12;
			this.ApplyMaxFragmentLengthExtension();
			handshakeMessage.WriteToRecordStream(this);
		}

		// Token: 0x06001FE3 RID: 8163 RVA: 0x000A73B0 File Offset: 0x000A63B0
		protected virtual void SendServerHelloDoneMessage()
		{
			byte[] array = new byte[4];
			TlsUtilities.WriteUint8(14, array, 0);
			TlsUtilities.WriteUint24(0, array, 1);
			this.WriteHandshakeMessage(array, 0, array.Length);
		}

		// Token: 0x06001FE4 RID: 8164 RVA: 0x000A73E0 File Offset: 0x000A63E0
		protected virtual void SendServerKeyExchangeMessage(byte[] serverKeyExchange)
		{
			TlsProtocol.HandshakeMessage handshakeMessage = new TlsProtocol.HandshakeMessage(12, serverKeyExchange.Length);
			handshakeMessage.Write(serverKeyExchange);
			handshakeMessage.WriteToRecordStream(this);
		}

		// Token: 0x06001FE5 RID: 8165 RVA: 0x000A7408 File Offset: 0x000A6408
		protected virtual bool ExpectCertificateVerifyMessage()
		{
			return this.mClientCertificateType >= 0 && TlsUtilities.HasSigningCapability((byte)this.mClientCertificateType);
		}

		// Token: 0x04001463 RID: 5219
		protected TlsServer mTlsServer = null;

		// Token: 0x04001464 RID: 5220
		internal TlsServerContextImpl mTlsServerContext = null;

		// Token: 0x04001465 RID: 5221
		protected TlsKeyExchange mKeyExchange = null;

		// Token: 0x04001466 RID: 5222
		protected TlsCredentials mServerCredentials = null;

		// Token: 0x04001467 RID: 5223
		protected CertificateRequest mCertificateRequest = null;

		// Token: 0x04001468 RID: 5224
		protected short mClientCertificateType = -1;

		// Token: 0x04001469 RID: 5225
		protected TlsHandshakeHash mPrepareFinishHash = null;
	}
}
