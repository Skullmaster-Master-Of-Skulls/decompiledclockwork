using System;
using System.Collections;
using a.b;
using MailBee.Mime;

namespace MailBee.Outlook
{
	/// <summary>
	/// Represents a Contact item.
	/// </summary>
	/// <remarks>Use <see cref="T:MailBee.Outlook.PstReader" /> class to parse .PST files and extract data from them.</remarks>
	// Token: 0x020005AF RID: 1455
	public class PstContact : PstItem
	{
		// Token: 0x060030F0 RID: 12528 RVA: 0x000E5874 File Offset: 0x000E4874
		internal PstContact(fo A_0)
			: base(A_0)
		{
			this.c = "X-Contact-";
			this.b["Account"] = A_0.t();
			this.b["CallbackTelephoneNumber"] = A_0.a8();
			this.b["Generation"] = A_0.aj();
			this.b["GivenName"] = A_0.bw();
			this.b["GovernmentIdNumber"] = A_0.az();
			this.b["BusinessTelephoneNumber"] = A_0.s();
			this.b["HomeTelephoneNumber"] = A_0.bm();
			this.b["Initials"] = A_0.k();
			this.b["Keyword"] = A_0.a6();
			this.b["Language"] = A_0.ap();
			this.b["Location"] = A_0.a();
			this.b["MhsCommonName"] = A_0.o();
			this.b["OrganizationalIdNumber"] = A_0.ai();
			this.b["Surname"] = A_0.l();
			this.b["OriginalDisplayName"] = A_0.b1();
			this.b["PostalAddress"] = A_0.v();
			this.b["CompanyName"] = A_0.a4();
			this.b["Title"] = A_0.b3();
			this.b["DepartmentName"] = A_0.ax();
			this.b["OfficeLocation"] = A_0.af();
			this.b["PrimaryTelephoneNumber"] = A_0.bk();
			this.b["Business2TelephoneNumber"] = A_0.av();
			this.b["MobileTelephoneNumber"] = A_0.cb();
			this.b["RadioTelephoneNumber"] = A_0.ci();
			this.b["CarTelephoneNumber"] = A_0.by();
			this.b["OtherTelephoneNumber"] = A_0.a2();
			this.b["TransmittableDisplayName"] = A_0.y();
			this.b["PagerTelephoneNumber"] = A_0.g();
			this.b["PrimaryFaxNumber"] = A_0.w();
			this.b["BusinessFaxNumber"] = A_0.i();
			this.b["HomeFaxNumber"] = A_0.u();
			this.b["BusinessAddressCountry"] = A_0.bt();
			this.b["BusinessAddressCity"] = A_0.ag();
			this.b["BusinessAddressStateOrProvince"] = A_0.b5();
			this.b["BusinessAddressStreet"] = A_0.al();
			this.b["BusinessPostalCode"] = A_0.ar();
			this.b["BusinessPoBox"] = A_0.an();
			this.b["TelexNumber"] = A_0.cc();
			this.b["IsdnNumber"] = A_0.m();
			this.b["AssistantTelephoneNumber"] = A_0.r();
			this.b["Home2TelephoneNumber"] = A_0.at();
			this.b["Assistant"] = A_0.b();
			this.b["Hobbies"] = A_0.bo();
			this.b["MiddleName"] = A_0.a5();
			this.b["DisplayNamePrefix"] = A_0.bx();
			this.b["Profession"] = A_0.au();
			this.b["PreferredByName"] = A_0.n();
			this.b["SpouseName"] = A_0.bf();
			this.b["ComputerNetworkName"] = A_0.@as();
			this.b["CustomerId"] = A_0.cl();
			this.b["TtytddPhoneNumber"] = A_0.bb();
			this.b["FtpSite"] = A_0.b2();
			this.b["ManagerName"] = A_0.ah();
			this.b["Nickname"] = A_0.aw();
			this.b["PersonalHomePage"] = A_0.be();
			this.b["BusinessHomePage"] = A_0.ae();
			this.b["CompanyMainPhoneNumber"] = A_0.bg();
			this.b["ChildrensNames"] = A_0.ab();
			this.b["HomeAddressCity"] = A_0.ak();
			this.b["HomeAddressCountry"] = A_0.bd();
			this.b["HomeAddressPostalCode"] = A_0.aq();
			this.b["HomeAddressStateOrProvince"] = A_0.a7();
			this.b["HomeAddressStreet"] = A_0.aa();
			this.b["HomeAddressPostOfficeBox"] = A_0.bl();
			this.b["OtherAddressCity"] = A_0.a1();
			this.b["OtherAddressCountry"] = A_0.bp();
			this.b["OtherAddressPostalCode"] = A_0.bi();
			this.b["OtherAddressStateOrProvince"] = A_0.b8();
			this.b["OtherAddressStreet"] = A_0.cj();
			this.b["OtherAddressPostOfficeBox"] = A_0.b0();
			this.b["FileUnder"] = A_0.h();
			this.b["HomeAddress"] = A_0.e();
			this.b["WorkAddress"] = A_0.bz();
			this.b["OtherAddress"] = A_0.ck();
			this.b["PostalAddressId"] = A_0.a0();
			this.b["Html"] = A_0.ao();
			this.b["WorkAddressStreet"] = A_0.b4();
			this.b["WorkAddressState"] = A_0.p();
			this.b["WorkAddressPostalCode"] = A_0.bs();
			this.b["WorkAddressCountry"] = A_0.ch();
			this.b["InstantMessagingAddress"] = A_0.f();
			this.b["Email1DisplayName"] = A_0.ba();
			this.b["Email1AddressType"] = A_0.ac();
			this.b["Email1EmailAddress"] = A_0.ay();
			this.b["Email1OriginalDisplayName"] = A_0.d();
			this.b["Email1EmailType"] = A_0.b7();
			this.b["Email2DisplayName"] = A_0.cd();
			this.b["Email2AddressType"] = A_0.x();
			this.b["Email2EmailAddress"] = A_0.bn();
			this.b["Email2OriginalDisplayName"] = A_0.bq();
			this.b["Email3DisplayName"] = A_0.c();
			this.b["Email3AddressType"] = A_0.cf();
			this.b["Email3EmailAddress"] = A_0.b9();
			this.b["Email3OriginalDisplayName"] = A_0.am();
			this.b["Fax1AddressType"] = A_0.bj();
			this.b["Fax1EmailAddress"] = A_0.q();
			this.b["Fax1OriginalDisplayName"] = A_0.br();
			this.b["Fax2AddressType"] = A_0.ad();
			this.b["Fax2EmailAddress"] = A_0.bu();
			this.b["Fax2OriginalDisplayName"] = A_0.z();
			this.b["Fax3AddressType"] = A_0.ca();
			this.b["Fax3EmailAddress"] = A_0.j();
			this.b["Fax3OriginalDisplayName"] = A_0.a3();
			this.b["Note"] = A_0.bh();
		}

		/// <summary>
		/// Gets the PST type of this object.
		/// </summary>
		/// <value>Returns <see cref="F:MailBee.Outlook.PstItemType.Contact" />.</value>
		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x060030F1 RID: 12529 RVA: 0x000E6188 File Offset: 0x000E5188
		public override PstItemType PstType
		{
			get
			{
				return base.PstType;
			}
		}

		/// <summary>
		/// Gets PST object fields collection.
		/// </summary>
		/// <remarks>
		/// <para>The below are PST fields keys for Contact items. Each key represents a particular property of this PST item. Most values
		/// are optional so that you need to check if the particular key exists with <see cref="M:System.Collections.Hashtable.ContainsKey(System.Object)" /> method (<c>Hashtable.ContainsKey</c>).</para>
		/// <para><list type="table">
		/// <listheader><term>Name</term><term>Type</term></listheader>
		/// <item><description>Account</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>CallbackTelephoneNumber</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>Generation</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>GivenName</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>GovernmentIdNumber</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>BusinessTelephoneNumber</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>HomeTelephoneNumber</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>Initials</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>Keyword</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>Language</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>Location</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>MhsCommonName</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>OrganizationalIdNumber</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>Surname</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>OriginalDisplayName</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>PostalAddress</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>CompanyName</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>Title</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>DepartmentName</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>OfficeLocation</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>PrimaryTelephoneNumber</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>Business2TelephoneNumber</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>MobileTelephoneNumber</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>RadioTelephoneNumber</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>CarTelephoneNumber</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>OtherTelephoneNumber</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>TransmittableDisplayName</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>PagerTelephoneNumber</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>PrimaryFaxNumber</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>BusinessFaxNumber</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>HomeFaxNumber</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>BusinessAddressCountry</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>BusinessAddressCity</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>BusinessAddressStateOrProvince</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>BusinessAddressStreet</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>BusinessPostalCode</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>BusinessPoBox</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>TelexNumber</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>IsdnNumber</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>AssistantTelephoneNumber</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>Home2TelephoneNumber</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>Assistant</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>Hobbies</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>MiddleName</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>DisplayNamePrefix</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>Profession</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>PreferredByName</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>SpouseName</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>ComputerNetworkName</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>CustomerId</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>TtytddPhoneNumber</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>FtpSite</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>ManagerName</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>Nickname</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>PersonalHomePage</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>BusinessHomePage</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>CompanyMainPhoneNumber</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>ChildrensNames</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>HomeAddressCity</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>HomeAddressCountry</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>HomeAddressPostalCode</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>HomeAddressStateOrProvince</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>HomeAddressStreet</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>HomeAddressPostOfficeBox</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>OtherAddressCity</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>OtherAddressCountry</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>OtherAddressPostalCode</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>OtherAddressStateOrProvince</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>OtherAddressStreet</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>OtherAddressPostOfficeBox</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>FileUnder</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>HomeAddress</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>WorkAddress</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>OtherAddress</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>PostalAddressId</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>Html</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>WorkAddressStreet</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>WorkAddressState</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>WorkAddressPostalCode</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>WorkAddressCountry</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>InstantMessagingAddress</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>Email1DisplayName</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>Email1AddressType</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>Email1EmailAddress</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>Email1OriginalDisplayName</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>Email1EmailType</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>Email2DisplayName</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>Email2AddressType</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>Email2EmailAddress</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>Email2OriginalDisplayName</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>Email3DisplayName</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>Email3AddressType</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>Email3EmailAddress</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>Email3OriginalDisplayName</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>Fax1AddressType</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>Fax1EmailAddress</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>Fax1OriginalDisplayName</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>Fax2AddressType</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>Fax2EmailAddress</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>Fax2OriginalDisplayName</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>Fax3AddressType</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>Fax3EmailAddress</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>Fax3OriginalDisplayName</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>Note</description><description><see cref="T:System.String" /></description></item>
		/// </list></para>
		/// <para>When you get this PST object as <see cref="T:MailBee.Mime.MailMessage" /> using <see cref="M:MailBee.Outlook.PstContact.GetAsMailMessage" /> method,
		/// these fields will be added to the resulting message as "X-Contact-" + PstFieldName headers. Example is "X-Contact-CallbackTelephoneNumber".
		/// Each field value will be converted into a string.</para>
		/// </remarks>
		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x060030F2 RID: 12530 RVA: 0x000E6190 File Offset: 0x000E5190
		public override Hashtable PstFields
		{
			get
			{
				return this.b;
			}
		}

		/// <summary>
		/// Gets this PST object as <see cref="T:MailBee.Mime.MailMessage" /> object.
		/// </summary>
		/// <returns>A <see cref="T:MailBee.Mime.MailMessage" /> object with "X-Contact" headers set.</returns>
		/// <remarks>This method is useful if you want to work with this Contact item as a <see cref="T:MailBee.Mime.MailMessage" /> object
		/// (for instance, if you want to save it into an .EML file). This method produces an empty mail message and adds all the
		/// <see cref="P:MailBee.Outlook.PstContact.PstFields" /> as the message headers.</remarks>
		// Token: 0x060030F3 RID: 12531 RVA: 0x000E6198 File Offset: 0x000E5198
		public override MailMessage GetAsMailMessage()
		{
			MailMessage mailMessage = new MailMessage();
			return base.a(mailMessage);
		}

		/// <summary>
		/// Gets the PST ID of this item.
		/// </summary>
		/// <value>The integer value which uniquely identifies this item in the .PST file.</value>
		/// <remarks>You can use <see cref="M:MailBee.Outlook.PstReader.GetItemByID(System.Int32)" /> method to directly access this item via ID.</remarks>
		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x060030F4 RID: 12532 RVA: 0x000E61B2 File Offset: 0x000E51B2
		public override int PstID
		{
			get
			{
				return base.PstID;
			}
		}
	}
}
