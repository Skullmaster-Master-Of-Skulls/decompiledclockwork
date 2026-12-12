using System;
using System.IO;
using System.Net;
using System.Runtime.Remoting.Messaging;

namespace Microsoft.Web.Services3
{
	// Token: 0x02000030 RID: 48
	internal class NonHttpSoapWebRequest : WebRequest
	{
		// Token: 0x06000197 RID: 407 RVA: 0x000075DC File Offset: 0x000065DC
		public NonHttpSoapWebRequest(string uri)
			: this(new Uri(uri))
		{
		}

		// Token: 0x06000198 RID: 408 RVA: 0x000075EA File Offset: 0x000065EA
		public NonHttpSoapWebRequest(Uri uri)
		{
			this._requestUri = uri;
		}

		// Token: 0x06000199 RID: 409 RVA: 0x000075F9 File Offset: 0x000065F9
		public override IAsyncResult BeginGetRequestStream(AsyncCallback cb, object state)
		{
			return new NonHttpSoapWebRequest.GetRequestStreamDelegate(this.GetRequestStream).BeginInvoke(cb, state);
		}

		// Token: 0x0600019A RID: 410 RVA: 0x0000760F File Offset: 0x0000660F
		public override IAsyncResult BeginGetResponse(AsyncCallback cb, object state)
		{
			return new NonHttpSoapWebRequest.GetResponseDelegate(this.GetResponse).BeginInvoke(cb, state);
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00007625 File Offset: 0x00006625
		public override Stream EndGetRequestStream(IAsyncResult asyncResult)
		{
			if (asyncResult == null)
			{
				throw new ArgumentNullException("asyncResult");
			}
			return ((NonHttpSoapWebRequest.GetRequestStreamDelegate)((AsyncResult)asyncResult).AsyncDelegate).EndInvoke(asyncResult);
		}

		// Token: 0x0600019C RID: 412 RVA: 0x0000764B File Offset: 0x0000664B
		public override WebResponse EndGetResponse(IAsyncResult asyncResult)
		{
			if (asyncResult == null)
			{
				throw new ArgumentNullException("asyncResult");
			}
			return ((NonHttpSoapWebRequest.GetResponseDelegate)((AsyncResult)asyncResult).AsyncDelegate).EndInvoke(asyncResult);
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600019D RID: 413 RVA: 0x00007671 File Offset: 0x00006671
		public override Uri RequestUri
		{
			get
			{
				return this._requestUri;
			}
		}

		// Token: 0x0600019E RID: 414 RVA: 0x00007679 File Offset: 0x00006679
		public override void Abort()
		{
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600019F RID: 415 RVA: 0x0000767B File Offset: 0x0000667B
		// (set) Token: 0x060001A0 RID: 416 RVA: 0x00007682 File Offset: 0x00006682
		public override string ConnectionGroupName
		{
			get
			{
				return string.Empty;
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x00007689 File Offset: 0x00006689
		// (set) Token: 0x060001A2 RID: 418 RVA: 0x00007691 File Offset: 0x00006691
		public override string ContentType
		{
			get
			{
				return this._contentType;
			}
			set
			{
				this._contentType = value;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x0000769A File Offset: 0x0000669A
		// (set) Token: 0x060001A4 RID: 420 RVA: 0x0000769D File Offset: 0x0000669D
		public override ICredentials Credentials
		{
			get
			{
				return null;
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x000076A4 File Offset: 0x000066A4
		public override Stream GetRequestStream()
		{
			return NonHttpSoapWebRequest._stream;
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x000076AC File Offset: 0x000066AC
		public override WebResponse GetResponse()
		{
			return new NonHttpSoapWebResponse();
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x000076C0 File Offset: 0x000066C0
		public override WebHeaderCollection Headers
		{
			get
			{
				return new WebHeaderCollection();
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x000076C7 File Offset: 0x000066C7
		// (set) Token: 0x060001A9 RID: 425 RVA: 0x000076CF File Offset: 0x000066CF
		public override string Method
		{
			get
			{
				return this._method;
			}
			set
			{
				this._method = value;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060001AA RID: 426 RVA: 0x000076D8 File Offset: 0x000066D8
		// (set) Token: 0x060001AB RID: 427 RVA: 0x000076DB File Offset: 0x000066DB
		public override bool PreAuthenticate
		{
			get
			{
				return false;
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060001AC RID: 428 RVA: 0x000076E2 File Offset: 0x000066E2
		// (set) Token: 0x060001AD RID: 429 RVA: 0x000076E5 File Offset: 0x000066E5
		public override int Timeout
		{
			get
			{
				return -1;
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x04000361 RID: 865
		private Uri _requestUri;

		// Token: 0x04000362 RID: 866
		private string _method;

		// Token: 0x04000363 RID: 867
		private string _contentType;

		// Token: 0x04000364 RID: 868
		private static NoOpStream _stream = new NoOpStream();

		// Token: 0x02000031 RID: 49
		// (Invoke) Token: 0x060001B0 RID: 432
		private delegate Stream GetRequestStreamDelegate();

		// Token: 0x02000032 RID: 50
		// (Invoke) Token: 0x060001B4 RID: 436
		private delegate WebResponse GetResponseDelegate();
	}
}
