using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;
using System.Xml;
using Microsoft.Web.Services3.Security.Tokens;

namespace Microsoft.Web.Services3.Design
{
	// Token: 0x02000149 RID: 329
	public class X509TokenProvider : TokenProvider<X509SecurityToken>
	{
		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000A50 RID: 2640 RVA: 0x0002C454 File Offset: 0x0002B454
		// (set) Token: 0x06000A51 RID: 2641 RVA: 0x0002C45C File Offset: 0x0002B45C
		public StoreLocation StoreLocation
		{
			get
			{
				return this.storeLocation;
			}
			set
			{
				this.storeLocation = value;
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000A52 RID: 2642 RVA: 0x0002C465 File Offset: 0x0002B465
		// (set) Token: 0x06000A53 RID: 2643 RVA: 0x0002C46D File Offset: 0x0002B46D
		public StoreName StoreName
		{
			get
			{
				return this.storeName;
			}
			set
			{
				this.storeName = value;
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000A54 RID: 2644 RVA: 0x0002C476 File Offset: 0x0002B476
		// (set) Token: 0x06000A55 RID: 2645 RVA: 0x0002C47E File Offset: 0x0002B47E
		public string FindValue
		{
			get
			{
				return this.findValue;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.findValue = value;
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000A56 RID: 2646 RVA: 0x0002C495 File Offset: 0x0002B495
		// (set) Token: 0x06000A57 RID: 2647 RVA: 0x0002C49D File Offset: 0x0002B49D
		public X509FindType FindType
		{
			get
			{
				return this.findType;
			}
			set
			{
				this.findType = value;
			}
		}

		// Token: 0x06000A58 RID: 2648 RVA: 0x0002C4A8 File Offset: 0x0002B4A8
		public X509TokenProvider()
			: this(StoreLocation.LocalMachine, StoreName.My, string.Format(CultureInfo.InvariantCulture, "CN={0}", new object[] { DnsCache.GetHostName() }))
		{
		}

		// Token: 0x06000A59 RID: 2649 RVA: 0x0002C4DC File Offset: 0x0002B4DC
		public X509TokenProvider(StoreLocation location, StoreName storeName, string subjectName)
			: this(location, storeName, subjectName, X509FindType.FindBySubjectDistinguishedName)
		{
		}

		// Token: 0x06000A5A RID: 2650 RVA: 0x0002C4E8 File Offset: 0x0002B4E8
		public X509TokenProvider(StoreLocation location, StoreName storeName, string findValue, X509FindType findType)
		{
			this.StoreLocation = location;
			this.StoreName = storeName;
			this.FindValue = findValue;
			this.FindType = findType;
		}

		// Token: 0x06000A5B RID: 2651 RVA: 0x0002C524 File Offset: 0x0002B524
		public override IEnumerable<KeyValuePair<string, Type>> GetExtensions()
		{
			return new KeyValuePair<string, Type>[]
			{
				new KeyValuePair<string, Type>("x509", base.GetType())
			};
		}

		// Token: 0x06000A5C RID: 2652 RVA: 0x0002C555 File Offset: 0x0002B555
		public override X509SecurityToken GetToken()
		{
			return X509TokenProvider.CreateToken(this.storeLocation, this.storeName, this.findValue, this.findType);
		}

		// Token: 0x06000A5D RID: 2653 RVA: 0x0002C574 File Offset: 0x0002B574
		public static X509SecurityToken CreateToken(StoreLocation location, StoreName storeName, string subjectName)
		{
			return X509TokenProvider.CreateToken(location, storeName, subjectName, X509FindType.FindBySubjectDistinguishedName);
		}

		// Token: 0x06000A5E RID: 2654 RVA: 0x0002C580 File Offset: 0x0002B580
		public static X509SecurityToken CreateToken(StoreLocation location, StoreName storeName, string findValue, X509FindType findType)
		{
			X509Certificate2 x509Certificate = null;
			X509Certificate2Collection x509Certificate2Collection = null;
			X509Store x509Store = new X509Store(storeName, location);
			try
			{
				x509Store.Open(OpenFlags.ReadOnly);
				x509Certificate2Collection = x509Store.Certificates;
				X509Certificate2Collection x509Certificate2Collection2 = x509Certificate2Collection.Find(findType, findValue, false);
				if (x509Certificate2Collection2.Count == 1)
				{
					x509Certificate = x509Certificate2Collection2[0];
				}
				else
				{
					if (x509Certificate2Collection2.Count > 1)
					{
						throw new ArgumentException(SR.GetString("WSE2012", new object[] { findValue }));
					}
					throw new ArgumentException(SR.GetString("WSE2013", new object[] { findValue }));
				}
			}
			finally
			{
				foreach (X509Certificate2 x509Certificate2 in x509Certificate2Collection)
				{
					if (x509Certificate != null && !object.ReferenceEquals(x509Certificate2, x509Certificate))
					{
						x509Certificate2.Reset();
					}
				}
				x509Store.Close();
			}
			return new X509SecurityToken(x509Certificate);
		}

		// Token: 0x06000A5F RID: 2655 RVA: 0x0002C65C File Offset: 0x0002B65C
		public override void WriteXml(XmlWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			writer.WriteStartElement("x509");
			writer.WriteAttributeString("storeLocation", this.storeLocation.ToString());
			writer.WriteAttributeString("storeName", this.storeName.ToString());
			writer.WriteAttributeString("findValue", this.findValue);
			writer.WriteAttributeString("findType", this.findType.ToString());
			writer.WriteEndElement();
		}

		// Token: 0x06000A60 RID: 2656 RVA: 0x0002C6EC File Offset: 0x0002B6EC
		public override void ReadXml(XmlReader reader, IDictionary<string, Type> extensions)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			if (extensions == null)
			{
				throw new ArgumentNullException("extensions");
			}
			bool isEmptyElement = reader.IsEmptyElement;
			PolicyAssertion.TryGetAttribute<StoreLocation>(reader, "storeLocation", ref this.storeLocation);
			PolicyAssertion.TryGetAttribute<StoreName>(reader, "storeName", ref this.storeName);
			PolicyAssertion.TryGetAttribute<string>(reader, "findValue", ref this.findValue);
			PolicyAssertion.TryGetAttribute<X509FindType>(reader, "findType", ref this.findType);
			reader.ReadStartElement("x509");
			if (!isEmptyElement)
			{
				reader.ReadEndElement();
			}
		}

		// Token: 0x040006C4 RID: 1732
		private StoreLocation storeLocation = StoreLocation.LocalMachine;

		// Token: 0x040006C5 RID: 1733
		private StoreName storeName = StoreName.My;

		// Token: 0x040006C6 RID: 1734
		private string findValue;

		// Token: 0x040006C7 RID: 1735
		private X509FindType findType = X509FindType.FindBySubjectDistinguishedName;
	}
}
