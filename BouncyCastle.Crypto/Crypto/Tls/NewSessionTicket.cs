using System;
using System.IO;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000467 RID: 1127
	public class NewSessionTicket
	{
		// Token: 0x06001DCE RID: 7630 RVA: 0x0009DB68 File Offset: 0x0009CB68
		public NewSessionTicket(long ticketLifetimeHint, byte[] ticket)
		{
			this.mTicketLifetimeHint = ticketLifetimeHint;
			this.mTicket = ticket;
		}

		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x06001DCF RID: 7631 RVA: 0x0009DB8C File Offset: 0x0009CB8C
		public virtual long TicketLifetimeHint
		{
			get
			{
				return this.mTicketLifetimeHint;
			}
		}

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x06001DD0 RID: 7632 RVA: 0x0009DBA0 File Offset: 0x0009CBA0
		public virtual byte[] Ticket
		{
			get
			{
				return this.mTicket;
			}
		}

		// Token: 0x06001DD1 RID: 7633 RVA: 0x0009DBB4 File Offset: 0x0009CBB4
		public virtual void Encode(Stream output)
		{
			TlsUtilities.WriteUint32(this.mTicketLifetimeHint, output);
			TlsUtilities.WriteOpaque16(this.mTicket, output);
		}

		// Token: 0x06001DD2 RID: 7634 RVA: 0x0009DBDC File Offset: 0x0009CBDC
		public static NewSessionTicket Parse(Stream input)
		{
			long num = TlsUtilities.ReadUint32(input);
			byte[] array = TlsUtilities.ReadOpaque16(input);
			return new NewSessionTicket(num, array);
		}

		// Token: 0x04001369 RID: 4969
		protected readonly long mTicketLifetimeHint;

		// Token: 0x0400136A RID: 4970
		protected readonly byte[] mTicket;
	}
}
