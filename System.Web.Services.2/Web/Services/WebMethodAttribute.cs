using System;
using System.EnterpriseServices;

namespace System.Web.Services
{
	/// <summary>Adding this attribute to a method within an XML Web service created using ASP.NET makes the method callable from remote Web clients. This class cannot be inherited.</summary>
	// Token: 0x02000008 RID: 8
	[AttributeUsage(AttributeTargets.Method)]
	public sealed class WebMethodAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.WebMethodAttribute" /> class.</summary>
		// Token: 0x0600000F RID: 15 RVA: 0x00002143 File Offset: 0x00000343
		public WebMethodAttribute()
		{
			this.enableSession = false;
			this.transactionOption = 0;
			this.cacheDuration = 0;
			this.bufferResponse = true;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.WebMethodAttribute" /> class.</summary>
		/// <param name="enableSession">Initializes whether session state is enabled for the XML Web service method. </param>
		// Token: 0x06000010 RID: 16 RVA: 0x00002167 File Offset: 0x00000367
		public WebMethodAttribute(bool enableSession)
			: this()
		{
			this.EnableSession = enableSession;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.WebMethodAttribute" /> class.</summary>
		/// <param name="enableSession">Initializes whether session state is enabled for the XML Web service method. </param>
		/// <param name="transactionOption">Initializes the transaction support of an XML Web service method. </param>
		// Token: 0x06000011 RID: 17 RVA: 0x00002176 File Offset: 0x00000376
		public WebMethodAttribute(bool enableSession, TransactionOption transactionOption)
			: this()
		{
			this.EnableSession = enableSession;
			this.transactionOption = (int)transactionOption;
			this.transactionOptionSpecified = true;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.WebMethodAttribute" /> class.</summary>
		/// <param name="enableSession">Initializes whether session state is enabled for the XML Web service method. </param>
		/// <param name="transactionOption">Initializes the transaction support of an XML Web service method. </param>
		/// <param name="cacheDuration">Initializes the number of seconds the response is cached. </param>
		// Token: 0x06000012 RID: 18 RVA: 0x00002193 File Offset: 0x00000393
		public WebMethodAttribute(bool enableSession, TransactionOption transactionOption, int cacheDuration)
		{
			this.EnableSession = enableSession;
			this.transactionOption = (int)transactionOption;
			this.transactionOptionSpecified = true;
			this.CacheDuration = cacheDuration;
			this.BufferResponse = true;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.WebMethodAttribute" /> class.</summary>
		/// <param name="enableSession">Initializes whether session state is enabled for the XML Web service method. </param>
		/// <param name="transactionOption">Initializes the transaction support of an XML Web service method. </param>
		/// <param name="cacheDuration">Initializes the number of seconds the response is cached. </param>
		/// <param name="bufferResponse">Initializes whether the response for this request is buffered. </param>
		// Token: 0x06000013 RID: 19 RVA: 0x000021BE File Offset: 0x000003BE
		public WebMethodAttribute(bool enableSession, TransactionOption transactionOption, int cacheDuration, bool bufferResponse)
		{
			this.EnableSession = enableSession;
			this.transactionOption = (int)transactionOption;
			this.transactionOptionSpecified = true;
			this.CacheDuration = cacheDuration;
			this.BufferResponse = bufferResponse;
		}

		/// <summary>A descriptive message describing the XML Web service method.</summary>
		/// <returns>A descriptive message describing the XML Web service method. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000014 RID: 20 RVA: 0x000021EA File Offset: 0x000003EA
		// (set) Token: 0x06000015 RID: 21 RVA: 0x00002200 File Offset: 0x00000400
		public string Description
		{
			get
			{
				if (this.description != null)
				{
					return this.description;
				}
				return string.Empty;
			}
			set
			{
				this.description = value;
				this.descriptionSpecified = true;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000016 RID: 22 RVA: 0x00002210 File Offset: 0x00000410
		internal bool DescriptionSpecified
		{
			get
			{
				return this.descriptionSpecified;
			}
		}

		/// <summary>Indicates whether session state is enabled for an XML Web service method.</summary>
		/// <returns>
		///     <see langword="true" /> if session state is enabled for an XML Web service method. The default is <see langword="false" />.</returns>
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000017 RID: 23 RVA: 0x00002218 File Offset: 0x00000418
		// (set) Token: 0x06000018 RID: 24 RVA: 0x00002220 File Offset: 0x00000420
		public bool EnableSession
		{
			get
			{
				return this.enableSession;
			}
			set
			{
				this.enableSession = value;
				this.enableSessionSpecified = true;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000019 RID: 25 RVA: 0x00002230 File Offset: 0x00000430
		internal bool EnableSessionSpecified
		{
			get
			{
				return this.enableSessionSpecified;
			}
		}

		/// <summary>Gets or sets the number of seconds the response should be held in the cache.</summary>
		/// <returns>The number of seconds the response should be held in the cache. The default is 0, which means the response is not cached.</returns>
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002238 File Offset: 0x00000438
		// (set) Token: 0x0600001B RID: 27 RVA: 0x00002240 File Offset: 0x00000440
		public int CacheDuration
		{
			get
			{
				return this.cacheDuration;
			}
			set
			{
				this.cacheDuration = value;
				this.cacheDurationSpecified = true;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002250 File Offset: 0x00000450
		internal bool CacheDurationSpecified
		{
			get
			{
				return this.cacheDurationSpecified;
			}
		}

		/// <summary>Gets or sets whether the response for this request is buffered.</summary>
		/// <returns>
		///     <see langword="true" /> if the response for this request is buffered; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600001D RID: 29 RVA: 0x00002258 File Offset: 0x00000458
		// (set) Token: 0x0600001E RID: 30 RVA: 0x00002260 File Offset: 0x00000460
		public bool BufferResponse
		{
			get
			{
				return this.bufferResponse;
			}
			set
			{
				this.bufferResponse = value;
				this.bufferResponseSpecified = true;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600001F RID: 31 RVA: 0x00002270 File Offset: 0x00000470
		internal bool BufferResponseSpecified
		{
			get
			{
				return this.bufferResponseSpecified;
			}
		}

		/// <summary>Indicates the transaction support of an XML Web service method.</summary>
		/// <returns>The transaction support of an XML Web service method. The default is <see cref="F:System.EnterpriseServices.TransactionOption.Disabled" />.</returns>
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002278 File Offset: 0x00000478
		// (set) Token: 0x06000021 RID: 33 RVA: 0x00002280 File Offset: 0x00000480
		public TransactionOption TransactionOption
		{
			get
			{
				return (TransactionOption)this.transactionOption;
			}
			set
			{
				this.transactionOption = (int)value;
				this.transactionOptionSpecified = true;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00002290 File Offset: 0x00000490
		internal bool TransactionOptionSpecified
		{
			get
			{
				return this.transactionOptionSpecified;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000023 RID: 35 RVA: 0x00002298 File Offset: 0x00000498
		internal bool TransactionEnabled
		{
			get
			{
				return this.transactionOption != 0;
			}
		}

		/// <summary>The name used for the XML Web service method in the data passed to and returned from an XML Web service method.</summary>
		/// <returns>The name used for the XML Web service method in the data passed to and from an XML Web service method. The default is the name of the XML Web service method.</returns>
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000024 RID: 36 RVA: 0x000022A3 File Offset: 0x000004A3
		// (set) Token: 0x06000025 RID: 37 RVA: 0x000022B9 File Offset: 0x000004B9
		public string MessageName
		{
			get
			{
				if (this.messageName != null)
				{
					return this.messageName;
				}
				return string.Empty;
			}
			set
			{
				this.messageName = value;
				this.messageNameSpecified = true;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000026 RID: 38 RVA: 0x000022C9 File Offset: 0x000004C9
		internal bool MessageNameSpecified
		{
			get
			{
				return this.messageNameSpecified;
			}
		}

		// Token: 0x0400003A RID: 58
		private int transactionOption;

		// Token: 0x0400003B RID: 59
		private bool enableSession;

		// Token: 0x0400003C RID: 60
		private int cacheDuration;

		// Token: 0x0400003D RID: 61
		private bool bufferResponse;

		// Token: 0x0400003E RID: 62
		private string description;

		// Token: 0x0400003F RID: 63
		private string messageName;

		// Token: 0x04000040 RID: 64
		private bool transactionOptionSpecified;

		// Token: 0x04000041 RID: 65
		private bool enableSessionSpecified;

		// Token: 0x04000042 RID: 66
		private bool cacheDurationSpecified;

		// Token: 0x04000043 RID: 67
		private bool bufferResponseSpecified;

		// Token: 0x04000044 RID: 68
		private bool descriptionSpecified;

		// Token: 0x04000045 RID: 69
		private bool messageNameSpecified;
	}
}
