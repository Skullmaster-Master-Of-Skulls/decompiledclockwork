using System;
using System.Configuration;

namespace System.Net.Configuration
{
	/// <summary>Represents the <see cref="T:System.Net.HttpListener" /> timeouts element in the configuration file. This class cannot be inherited.</summary>
	// Token: 0x02000333 RID: 819
	public sealed class HttpListenerTimeoutsElement : ConfigurationElement
	{
		// Token: 0x06001D3F RID: 7487 RVA: 0x0008B544 File Offset: 0x00089744
		static HttpListenerTimeoutsElement()
		{
			HttpListenerTimeoutsElement.properties.Add(HttpListenerTimeoutsElement.entityBody);
			HttpListenerTimeoutsElement.properties.Add(HttpListenerTimeoutsElement.drainEntityBody);
			HttpListenerTimeoutsElement.properties.Add(HttpListenerTimeoutsElement.requestQueue);
			HttpListenerTimeoutsElement.properties.Add(HttpListenerTimeoutsElement.idleConnection);
			HttpListenerTimeoutsElement.properties.Add(HttpListenerTimeoutsElement.headerWait);
			HttpListenerTimeoutsElement.properties.Add(HttpListenerTimeoutsElement.minSendBytesPerSecond);
		}

		// Token: 0x06001D40 RID: 7488 RVA: 0x0008B627 File Offset: 0x00089827
		private static ConfigurationProperty CreateTimeSpanProperty(string name)
		{
			return new ConfigurationProperty(name, typeof(TimeSpan), TimeSpan.Zero, null, new HttpListenerTimeoutsElement.TimeSpanValidator(), ConfigurationPropertyOptions.None);
		}

		/// <summary>Gets the time, in seconds, allowed for the request entity body to arrive.</summary>
		/// <returns>The time, in seconds, allowed for the request entity body to arrive.</returns>
		// Token: 0x17000745 RID: 1861
		// (get) Token: 0x06001D41 RID: 7489 RVA: 0x0008B64A File Offset: 0x0008984A
		[ConfigurationProperty("entityBody", DefaultValue = 0, IsRequired = false)]
		public TimeSpan EntityBody
		{
			get
			{
				return (TimeSpan)base[HttpListenerTimeoutsElement.entityBody];
			}
		}

		/// <summary>Gets the time, in seconds, allowed for the <see cref="T:System.Net.HttpListener" /> to drain the entity body on a Keep-Alive connection.</summary>
		/// <returns>The time, in seconds, allowed for the <see cref="T:System.Net.HttpListener" /> to drain the entity body on a Keep-Alive connection.</returns>
		// Token: 0x17000746 RID: 1862
		// (get) Token: 0x06001D42 RID: 7490 RVA: 0x0008B65C File Offset: 0x0008985C
		[ConfigurationProperty("drainEntityBody", DefaultValue = 0, IsRequired = false)]
		public TimeSpan DrainEntityBody
		{
			get
			{
				return (TimeSpan)base[HttpListenerTimeoutsElement.drainEntityBody];
			}
		}

		/// <summary>Gets the time, in seconds, allowed for the request to remain in the request queue before the <see cref="T:System.Net.HttpListener" /> picks it up.</summary>
		/// <returns>The time, in seconds, allowed for the request to remain in the request queue before the <see cref="T:System.Net.HttpListener" /> picks it up.</returns>
		// Token: 0x17000747 RID: 1863
		// (get) Token: 0x06001D43 RID: 7491 RVA: 0x0008B66E File Offset: 0x0008986E
		[ConfigurationProperty("requestQueue", DefaultValue = 0, IsRequired = false)]
		public TimeSpan RequestQueue
		{
			get
			{
				return (TimeSpan)base[HttpListenerTimeoutsElement.requestQueue];
			}
		}

		/// <summary>Gets the time, in seconds, allowed for an idle connection.</summary>
		/// <returns>The time, in seconds, allowed for an idle connection.</returns>
		// Token: 0x17000748 RID: 1864
		// (get) Token: 0x06001D44 RID: 7492 RVA: 0x0008B680 File Offset: 0x00089880
		[ConfigurationProperty("idleConnection", DefaultValue = 0, IsRequired = false)]
		public TimeSpan IdleConnection
		{
			get
			{
				return (TimeSpan)base[HttpListenerTimeoutsElement.idleConnection];
			}
		}

		/// <summary>Gets the time, in seconds, allowed for the <see cref="T:System.Net.HttpListener" /> to parse the request header.</summary>
		/// <returns>The time, in seconds, allowed for the <see cref="T:System.Net.HttpListener" /> to parse the request header.</returns>
		// Token: 0x17000749 RID: 1865
		// (get) Token: 0x06001D45 RID: 7493 RVA: 0x0008B692 File Offset: 0x00089892
		[ConfigurationProperty("headerWait", DefaultValue = 0, IsRequired = false)]
		public TimeSpan HeaderWait
		{
			get
			{
				return (TimeSpan)base[HttpListenerTimeoutsElement.headerWait];
			}
		}

		/// <summary>Gets the minimum send rate, in bytes-per-second, for the response.</summary>
		/// <returns>The minimum send rate, in bytes-per-second, for the response.</returns>
		// Token: 0x1700074A RID: 1866
		// (get) Token: 0x06001D46 RID: 7494 RVA: 0x0008B6A4 File Offset: 0x000898A4
		[ConfigurationProperty("minSendBytesPerSecond", DefaultValue = 0L, IsRequired = false)]
		public long MinSendBytesPerSecond
		{
			get
			{
				return (long)base[HttpListenerTimeoutsElement.minSendBytesPerSecond];
			}
		}

		// Token: 0x1700074B RID: 1867
		// (get) Token: 0x06001D47 RID: 7495 RVA: 0x0008B6B6 File Offset: 0x000898B6
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return HttpListenerTimeoutsElement.properties;
			}
		}

		// Token: 0x06001D48 RID: 7496 RVA: 0x0008B6C0 File Offset: 0x000898C0
		internal long[] GetTimeouts()
		{
			return new long[]
			{
				Convert.ToInt64(this.EntityBody.TotalSeconds),
				Convert.ToInt64(this.DrainEntityBody.TotalSeconds),
				Convert.ToInt64(this.RequestQueue.TotalSeconds),
				Convert.ToInt64(this.IdleConnection.TotalSeconds),
				Convert.ToInt64(this.HeaderWait.TotalSeconds),
				this.MinSendBytesPerSecond
			};
		}

		// Token: 0x04001C22 RID: 7202
		private static ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04001C23 RID: 7203
		private static readonly ConfigurationProperty entityBody = HttpListenerTimeoutsElement.CreateTimeSpanProperty("entityBody");

		// Token: 0x04001C24 RID: 7204
		private static readonly ConfigurationProperty drainEntityBody = HttpListenerTimeoutsElement.CreateTimeSpanProperty("drainEntityBody");

		// Token: 0x04001C25 RID: 7205
		private static readonly ConfigurationProperty requestQueue = HttpListenerTimeoutsElement.CreateTimeSpanProperty("requestQueue");

		// Token: 0x04001C26 RID: 7206
		private static readonly ConfigurationProperty idleConnection = HttpListenerTimeoutsElement.CreateTimeSpanProperty("idleConnection");

		// Token: 0x04001C27 RID: 7207
		private static readonly ConfigurationProperty headerWait = HttpListenerTimeoutsElement.CreateTimeSpanProperty("headerWait");

		// Token: 0x04001C28 RID: 7208
		private static readonly ConfigurationProperty minSendBytesPerSecond = new ConfigurationProperty("minSendBytesPerSecond", typeof(long), 0L, null, new HttpListenerTimeoutsElement.LongValidator(), ConfigurationPropertyOptions.None);

		// Token: 0x020007BE RID: 1982
		private class TimeSpanValidator : ConfigurationValidatorBase
		{
			// Token: 0x06004359 RID: 17241 RVA: 0x0011BF78 File Offset: 0x0011A178
			public override bool CanValidate(Type type)
			{
				return type == typeof(TimeSpan);
			}

			// Token: 0x0600435A RID: 17242 RVA: 0x0011BF8C File Offset: 0x0011A18C
			public override void Validate(object value)
			{
				TimeSpan timeSpan = (TimeSpan)value;
				long num = Convert.ToInt64(timeSpan.TotalSeconds);
				if (num < 0L || num > 65535L)
				{
					throw new ArgumentOutOfRangeException("value", timeSpan, SR.GetString("ArgumentOutOfRange_Bounds_Lower_Upper", new object[] { "0:0:0", "18:12:15" }));
				}
			}
		}

		// Token: 0x020007BF RID: 1983
		private class LongValidator : ConfigurationValidatorBase
		{
			// Token: 0x0600435C RID: 17244 RVA: 0x0011BFF4 File Offset: 0x0011A1F4
			public override bool CanValidate(Type type)
			{
				return type == typeof(long);
			}

			// Token: 0x0600435D RID: 17245 RVA: 0x0011C008 File Offset: 0x0011A208
			public override void Validate(object value)
			{
				long num = (long)value;
				if (num < 0L || num > (long)((ulong)(-1)))
				{
					throw new ArgumentOutOfRangeException("value", num, SR.GetString("ArgumentOutOfRange_Bounds_Lower_Upper", new object[] { 0, uint.MaxValue }));
				}
			}
		}
	}
}
