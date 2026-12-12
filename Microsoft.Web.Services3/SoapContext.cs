using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Net;
using System.Text;
using System.Threading;
using System.Web;
using System.Xml;
using Microsoft.Web.Services3.Addressing;
using Microsoft.Web.Services3.Messaging;
using Microsoft.Web.Services3.Referral;
using Microsoft.Web.Services3.Security;
using Microsoft.Web.Services3.Security.Tokens;

namespace Microsoft.Web.Services3
{
	// Token: 0x02000043 RID: 67
	public sealed class SoapContext
	{
		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000227 RID: 551 RVA: 0x00009385 File Offset: 0x00008385
		// (set) Token: 0x06000228 RID: 552 RVA: 0x000093AD File Offset: 0x000083AD
		public static SoapContext Current
		{
			get
			{
				if (HttpContext.Current != null)
				{
					return HttpContext.Current.Items["SoapContext"] as SoapContext;
				}
				return SoapContext._current;
			}
			set
			{
				if (HttpContext.Current != null)
				{
					HttpContext.Current.Items["SoapContext"] = value;
					return;
				}
				SoapContext._current = value;
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000229 RID: 553 RVA: 0x000093D2 File Offset: 0x000083D2
		public CredentialContext Credentials
		{
			get
			{
				if (this.credentials == null)
				{
					this.credentials = new CredentialContext(this);
				}
				return this.credentials;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600022A RID: 554 RVA: 0x000093EE File Offset: 0x000083EE
		internal static Uri FallbackActor
		{
			get
			{
				if (SoapContext._fallbackActor == null)
				{
					SoapContext._fallbackActor = new Uri("http://" + DnsCache.GetHostName());
				}
				return SoapContext._fallbackActor;
			}
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0000941B File Offset: 0x0000841B
		internal SoapContext()
			: this(null)
		{
		}

		// Token: 0x0600022C RID: 556 RVA: 0x00009424 File Offset: 0x00008424
		internal SoapContext(SoapEnvelope envelope)
		{
			if (HttpContext.Current != null)
			{
				this._actor = HttpContext.Current.Request.Url;
			}
			else
			{
				this._actor = SoapContext.FallbackActor;
			}
			if (envelope != null)
			{
				this._contentType = Microsoft.Web.Services3.ContentType.Compose(envelope.CurrentSoap.ContentType, Encoding.UTF8);
			}
			else
			{
				this._contentType = Microsoft.Web.Services3.ContentType.Compose(SoapHelper.DefaultSoap.ContentType, Encoding.UTF8);
			}
			this._envelope = envelope;
			this._isInbound = false;
			this._isIntermediary = false;
			this._isOneWay = false;
			this._isRequest = true;
			this._processed = false;
		}

		// Token: 0x17000076 RID: 118
		public object this[string key]
		{
			get
			{
				return this.Objects[key];
			}
			set
			{
				if (key == null)
				{
					throw new ArgumentNullException("key");
				}
				this.Objects[key] = value;
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x0600022F RID: 559 RVA: 0x00009505 File Offset: 0x00008505
		internal Collection<XmlElement> TraceEntries
		{
			get
			{
				return this.traceEntries;
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000230 RID: 560 RVA: 0x0000950D File Offset: 0x0000850D
		public Uri Actor
		{
			get
			{
				return this._actor;
			}
		}

		// Token: 0x06000231 RID: 561 RVA: 0x00009515 File Offset: 0x00008515
		internal void SetActor(Uri actor)
		{
			if (actor == null)
			{
				throw new ArgumentNullException("actor");
			}
			this._actor = actor;
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000232 RID: 562 RVA: 0x00009532 File Offset: 0x00008532
		// (set) Token: 0x06000233 RID: 563 RVA: 0x0000953A File Offset: 0x0000853A
		public AddressingHeaders Addressing
		{
			get
			{
				return this._addressing;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("Addressing");
				}
				this._addressing = value;
			}
		}

		// Token: 0x06000234 RID: 564 RVA: 0x00009551 File Offset: 0x00008551
		public void Add(string key, object value)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this.Objects.Add(key, value);
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000235 RID: 565 RVA: 0x0000956E File Offset: 0x0000856E
		// (set) Token: 0x06000236 RID: 566 RVA: 0x00009576 File Offset: 0x00008576
		public ISoapChannel Channel
		{
			get
			{
				return this._channel;
			}
			set
			{
				this._channel = value;
			}
		}

		// Token: 0x06000237 RID: 567 RVA: 0x00009580 File Offset: 0x00008580
		public void Clear()
		{
			ArrayList arrayList = new ArrayList();
			if (this._objects != null)
			{
				foreach (object obj in this.Objects.Keys)
				{
					string text = (string)obj;
					arrayList.Add(text);
				}
				foreach (object obj2 in arrayList)
				{
					string text2 = (string)obj2;
					this.Objects.Remove(text2);
				}
			}
		}

		// Token: 0x06000238 RID: 568 RVA: 0x00009644 File Offset: 0x00008644
		public void CopyTo(SoapContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			context._actor = this._actor;
			context._contentType = this._contentType;
			context._isInbound = this._isInbound;
			context._isIntermediary = this._isIntermediary;
			context._isOneWay = this._isOneWay;
			context._isRequest = this._isRequest;
			context._referrals = this.Referrals.Clone();
			context._security = this.Security.Clone();
			context._webRequest = this._webRequest;
			context._addressing = this._addressing.Clone();
			context._addressing.SetMessageID(new Uri("urn:uuid:" + Guid.NewGuid().ToString()));
			Hashtable hashtable = context._objects;
			if (this._objects != null)
			{
				if (hashtable == null)
				{
					hashtable = context.Objects;
				}
				foreach (object obj in this._objects)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					hashtable[dictionaryEntry.Key] = dictionaryEntry.Value;
				}
			}
			context._identityToken = this.IdentityToken;
			if (this.messageState != null)
			{
				context.messageState = new StateManager(this.messageState);
			}
			if (this.operationState != null)
			{
				context.operationState = this.operationState;
			}
			if (this.sessionState != null)
			{
				context.sessionState = this.sessionState;
			}
		}

		// Token: 0x06000239 RID: 569 RVA: 0x000097DC File Offset: 0x000087DC
		public bool Contains(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			return this._objects != null && this.Objects.Contains(key);
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x0600023A RID: 570 RVA: 0x00009802 File Offset: 0x00008802
		public string ContentType
		{
			get
			{
				return this._contentType;
			}
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0000980A File Offset: 0x0000880A
		internal void SetContentType(string contentType)
		{
			if (contentType == null)
			{
				throw new ArgumentNullException("contentType");
			}
			this._contentType = contentType;
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x0600023C RID: 572 RVA: 0x00009821 File Offset: 0x00008821
		// (set) Token: 0x0600023D RID: 573 RVA: 0x00009829 File Offset: 0x00008829
		public SoapEnvelope Envelope
		{
			get
			{
				return this._envelope;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("Envelope");
				}
				this._envelope = value;
				this._envelope.SetContext(this);
			}
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0000984C File Offset: 0x0000884C
		internal void SetEnvelope(SoapEnvelope envelope)
		{
			this._envelope = envelope;
		}

		// Token: 0x0600023F RID: 575 RVA: 0x00009855 File Offset: 0x00008855
		public IDictionaryEnumerator GetEnumerator()
		{
			return this.Objects.GetEnumerator();
		}

		// Token: 0x06000240 RID: 576 RVA: 0x00009862 File Offset: 0x00008862
		internal void CopyStateTo(SoapContext other)
		{
			if (other == null)
			{
				throw new ArgumentNullException("other");
			}
			other._objects = this.Objects;
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000241 RID: 577 RVA: 0x0000987E File Offset: 0x0000887E
		// (set) Token: 0x06000242 RID: 578 RVA: 0x0000988C File Offset: 0x0000888C
		public SecurityToken IdentityToken
		{
			get
			{
				return this._identityToken as SecurityToken;
			}
			set
			{
				object obj = Interlocked.CompareExchange(ref this._identityToken, value, null);
				if (obj != null && !obj.Equals(value))
				{
					throw new InvalidOperationException(SR.GetString("WSE522"));
				}
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000243 RID: 579 RVA: 0x000098C3 File Offset: 0x000088C3
		public bool IsInbound
		{
			get
			{
				return this._isInbound;
			}
		}

		// Token: 0x06000244 RID: 580 RVA: 0x000098CB File Offset: 0x000088CB
		internal void SetIsInbound(bool isInbound)
		{
			this._isInbound = isInbound;
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000245 RID: 581 RVA: 0x000098D4 File Offset: 0x000088D4
		// (set) Token: 0x06000246 RID: 582 RVA: 0x000098DC File Offset: 0x000088DC
		internal bool IsIntermediary
		{
			get
			{
				return this._isIntermediary;
			}
			set
			{
				this._isIntermediary = value;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000247 RID: 583 RVA: 0x000098E5 File Offset: 0x000088E5
		// (set) Token: 0x06000248 RID: 584 RVA: 0x000098ED File Offset: 0x000088ED
		public bool IsOneWay
		{
			get
			{
				return this._isOneWay;
			}
			set
			{
				this._isOneWay = value;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000249 RID: 585 RVA: 0x000098F6 File Offset: 0x000088F6
		// (set) Token: 0x0600024A RID: 586 RVA: 0x000098FE File Offset: 0x000088FE
		public bool IsRequest
		{
			get
			{
				return this._isRequest;
			}
			set
			{
				this._isRequest = value;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x0600024B RID: 587 RVA: 0x00009907 File Offset: 0x00008907
		private Hashtable Objects
		{
			get
			{
				if (this._objects == null)
				{
					this._objects = new Hashtable();
				}
				return this._objects;
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x0600024C RID: 588 RVA: 0x00009922 File Offset: 0x00008922
		internal MessagePartHeaders PreProcessedHeaderNames
		{
			get
			{
				return this._headers;
			}
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0000992A File Offset: 0x0000892A
		internal void PreProcessHeaders(SoapEnvelope envelope)
		{
			if (envelope == null)
			{
				throw new ArgumentNullException("envelope");
			}
			this._headers = new MessagePartHeaders(envelope);
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x0600024E RID: 590 RVA: 0x00009946 File Offset: 0x00008946
		public bool Processed
		{
			get
			{
				return this._processed;
			}
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0000994E File Offset: 0x0000894E
		internal void SetProcessed(bool processed)
		{
			this._processed = processed;
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000250 RID: 592 RVA: 0x00009957 File Offset: 0x00008957
		public ReferralCollection Referrals
		{
			get
			{
				if (this._referrals == null)
				{
					this._referrals = new ReferralCollection();
				}
				return this._referrals;
			}
		}

		// Token: 0x06000251 RID: 593 RVA: 0x00009972 File Offset: 0x00008972
		public void Remove(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this.Objects.Remove(key);
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000252 RID: 594 RVA: 0x0000998E File Offset: 0x0000898E
		// (set) Token: 0x06000253 RID: 595 RVA: 0x000099A9 File Offset: 0x000089A9
		[Obsolete("SoapContext.Security is obsolete. Consider deriving from SendSecurityFilter or ReceiveSecurityFilter and creating a custom policy assertion that generates these filters.")]
		public Security Security
		{
			get
			{
				if (this._security == null)
				{
					this._security = new Security();
				}
				return this._security;
			}
			internal set
			{
				this._security = value;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000254 RID: 596 RVA: 0x000099B2 File Offset: 0x000089B2
		// (set) Token: 0x06000255 RID: 597 RVA: 0x000099BA File Offset: 0x000089BA
		public WebRequest WebRequest
		{
			get
			{
				return this._webRequest;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("WebRequest");
				}
				this._webRequest = value;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000256 RID: 598 RVA: 0x000099D1 File Offset: 0x000089D1
		// (set) Token: 0x06000257 RID: 599 RVA: 0x000099EC File Offset: 0x000089EC
		public StateManager MessageState
		{
			get
			{
				if (this.messageState == null)
				{
					this.messageState = new StateManager();
				}
				return this.messageState;
			}
			set
			{
				this.messageState = value;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000258 RID: 600 RVA: 0x000099F5 File Offset: 0x000089F5
		// (set) Token: 0x06000259 RID: 601 RVA: 0x00009A10 File Offset: 0x00008A10
		public StateManager OperationState
		{
			get
			{
				if (this.operationState == null)
				{
					this.operationState = new StateManager();
				}
				return this.operationState;
			}
			set
			{
				this.operationState = value;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x0600025A RID: 602 RVA: 0x00009A19 File Offset: 0x00008A19
		// (set) Token: 0x0600025B RID: 603 RVA: 0x00009A34 File Offset: 0x00008A34
		public StateManager SessionState
		{
			get
			{
				if (this.sessionState == null)
				{
					this.sessionState = new StateManager();
				}
				return this.sessionState;
			}
			set
			{
				this.sessionState = value;
			}
		}

		// Token: 0x0400039D RID: 925
		[ThreadStatic]
		private static SoapContext _current;

		// Token: 0x0400039E RID: 926
		private static Uri _fallbackActor;

		// Token: 0x0400039F RID: 927
		private CredentialContext credentials;

		// Token: 0x040003A0 RID: 928
		private Uri _actor;

		// Token: 0x040003A1 RID: 929
		private ISoapChannel _channel;

		// Token: 0x040003A2 RID: 930
		private string _contentType;

		// Token: 0x040003A3 RID: 931
		private SoapEnvelope _envelope;

		// Token: 0x040003A4 RID: 932
		private bool _isInbound;

		// Token: 0x040003A5 RID: 933
		private bool _isIntermediary;

		// Token: 0x040003A6 RID: 934
		private bool _isOneWay;

		// Token: 0x040003A7 RID: 935
		private bool _isRequest;

		// Token: 0x040003A8 RID: 936
		private Hashtable _objects;

		// Token: 0x040003A9 RID: 937
		private bool _processed;

		// Token: 0x040003AA RID: 938
		private ReferralCollection _referrals;

		// Token: 0x040003AB RID: 939
		private Security _security;

		// Token: 0x040003AC RID: 940
		private WebRequest _webRequest;

		// Token: 0x040003AD RID: 941
		private AddressingHeaders _addressing = new AddressingHeaders();

		// Token: 0x040003AE RID: 942
		private MessagePartHeaders _headers;

		// Token: 0x040003AF RID: 943
		private object _identityToken;

		// Token: 0x040003B0 RID: 944
		private StateManager messageState;

		// Token: 0x040003B1 RID: 945
		private StateManager operationState;

		// Token: 0x040003B2 RID: 946
		private StateManager sessionState;

		// Token: 0x040003B3 RID: 947
		private Collection<XmlElement> traceEntries = new Collection<XmlElement>();
	}
}
