using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Net;
using System.Net.Mail;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace Foxtable
{
	// Token: 0x02000038 RID: 56
	[ComVisible(true)]
	public class MailSender
	{
		// Token: 0x0600007F RID: 127 RVA: 0x00004E49 File Offset: 0x00003049
		public MailSender()
		{
			this.intPort = 25;
			this._Encoding = Encoding.Default;
			this.MailMessage = new MailMessage();
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000080 RID: 128 RVA: 0x00004E6F File Offset: 0x0000306F
		// (set) Token: 0x06000081 RID: 129 RVA: 0x00004E78 File Offset: 0x00003078
		private virtual SmtpClient smtp
		{
			[CompilerGenerated]
			get
			{
				return this._smtp;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				SendCompletedEventHandler value2 = new SendCompletedEventHandler(this.smtp_SendCompleted);
				SmtpClient smtp = this._smtp;
				if (smtp != null)
				{
					smtp.SendCompleted -= value2;
				}
				this._smtp = value;
				smtp = this._smtp;
				if (smtp != null)
				{
					smtp.SendCompleted += value2;
				}
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000082 RID: 130 RVA: 0x00004EBB File Offset: 0x000030BB
		// (set) Token: 0x06000083 RID: 131 RVA: 0x00004EC3 File Offset: 0x000030C3
		public string Host
		{
			get
			{
				return this.strHost;
			}
			set
			{
				this.strHost = value;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000084 RID: 132 RVA: 0x00004ECC File Offset: 0x000030CC
		// (set) Token: 0x06000085 RID: 133 RVA: 0x00004ED4 File Offset: 0x000030D4
		public int Port
		{
			get
			{
				return this.intPort;
			}
			set
			{
				this.intPort = value;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00004EDD File Offset: 0x000030DD
		// (set) Token: 0x06000087 RID: 135 RVA: 0x00004EE5 File Offset: 0x000030E5
		public string Account
		{
			get
			{
				return this.strAccount;
			}
			set
			{
				this.strAccount = value;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000088 RID: 136 RVA: 0x00004EEE File Offset: 0x000030EE
		// (set) Token: 0x06000089 RID: 137 RVA: 0x00004EF6 File Offset: 0x000030F6
		public string Password
		{
			get
			{
				return this.strPwd;
			}
			set
			{
				this.strPwd = value;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600008A RID: 138 RVA: 0x00004EFF File Offset: 0x000030FF
		// (set) Token: 0x0600008B RID: 139 RVA: 0x00004F0C File Offset: 0x0000310C
		public string Title
		{
			get
			{
				return this.MailMessage.Subject;
			}
			set
			{
				this.MailMessage.Subject = value;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600008C RID: 140 RVA: 0x00004F1A File Offset: 0x0000311A
		// (set) Token: 0x0600008D RID: 141 RVA: 0x00004F27 File Offset: 0x00003127
		public string Content
		{
			get
			{
				return this.MailMessage.Body;
			}
			set
			{
				this.MailMessage.Body = value;
				this.MailMessage.Priority = MailPriority.High;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600008E RID: 142 RVA: 0x00004F41 File Offset: 0x00003141
		// (set) Token: 0x0600008F RID: 143 RVA: 0x00004F49 File Offset: 0x00003149
		public Encoding Encoding
		{
			get
			{
				return this._Encoding;
			}
			set
			{
				this._Encoding = value;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00004F52 File Offset: 0x00003152
		// (set) Token: 0x06000091 RID: 145 RVA: 0x00004F5A File Offset: 0x0000315A
		public bool EnableSsl
		{
			get
			{
				return this._EnableSsl;
			}
			set
			{
				this._EnableSsl = value;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000092 RID: 146 RVA: 0x00004F63 File Offset: 0x00003163
		// (set) Token: 0x06000093 RID: 147 RVA: 0x00004F70 File Offset: 0x00003170
		public MailPriority Priority
		{
			get
			{
				return this.MailMessage.Priority;
			}
			set
			{
				this.MailMessage.Priority = value;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00004F80 File Offset: 0x00003180
		// (set) Token: 0x06000095 RID: 149 RVA: 0x00004FB4 File Offset: 0x000031B4
		public string From
		{
			get
			{
				string result;
				if (this.MailMessage.From != null)
				{
					result = this.MailMessage.From.Address;
				}
				else
				{
					result = "";
				}
				return result;
			}
			set
			{
				this.MailMessage.From = new MailAddress(value);
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000096 RID: 150 RVA: 0x00004FC8 File Offset: 0x000031C8
		// (set) Token: 0x06000097 RID: 151 RVA: 0x00005008 File Offset: 0x00003208
		public string To
		{
			get
			{
				string result;
				if (this.MailMessage.To.Count > 0)
				{
					result = this.MailMessage.To[0].Address;
				}
				else
				{
					result = "";
				}
				return result;
			}
			set
			{
				this.MailMessage.To.Clear();
				this.MailMessage.To.Add(value);
			}
		}

		// Token: 0x06000098 RID: 152 RVA: 0x0000502B File Offset: 0x0000322B
		public void AddReceiver(string Address)
		{
			this.MailMessage.To.Add(Address);
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00005040 File Offset: 0x00003240
		public void AddAttachments(string FileName)
		{
			Attachment attachment = new Attachment(FileName, "application/octet-stream");
			attachment.NameEncoding = this.Encoding;
			this.MailMessage.Attachments.Add(attachment);
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00005078 File Offset: 0x00003278
		public void Send()
		{
			this.smtp = new SmtpClient();
			this.smtp.Host = this.Host;
			this.smtp.Port = this.Port;
			this.smtp.EnableSsl = this.EnableSsl;
			this.smtp.Credentials = new NetworkCredential(this.Account, this.Password);
			this.MailMessage.BodyEncoding = this.Encoding;
			this.smtp.Send(this.MailMessage);
			try
			{
				foreach (Attachment attachment in this.MailMessage.Attachments)
				{
					attachment.ContentStream.Close();
					attachment.Dispose();
				}
			}
			finally
			{
				IEnumerator<Attachment> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			this.MailMessage.Attachments.Clear();
			this.MailMessage.Dispose();
		}

		// Token: 0x0600009B RID: 155 RVA: 0x0000516C File Offset: 0x0000336C
		public void SendAsync()
		{
			this.smtp = new SmtpClient();
			this.smtp.Host = this.Host;
			this.smtp.Port = this.Port;
			this.smtp.EnableSsl = this.EnableSsl;
			this.smtp.Credentials = new NetworkCredential(this.Account, this.Password);
			this.MailMessage.BodyEncoding = this.Encoding;
			this.MailMessage.SubjectEncoding = this.Encoding;
			this.smtp.SendAsync(this.MailMessage, null);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00005208 File Offset: 0x00003408
		private void smtp_SendCompleted(object sender, AsyncCompletedEventArgs e)
		{
			try
			{
				foreach (Attachment attachment in this.MailMessage.Attachments)
				{
					attachment.ContentStream.Close();
					attachment.Dispose();
				}
			}
			finally
			{
				IEnumerator<Attachment> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			this.MailMessage.Attachments.Clear();
			this.MailMessage.Dispose();
		}

		// Token: 0x04000168 RID: 360
		private string strHost;

		// Token: 0x04000169 RID: 361
		private string strAccount;

		// Token: 0x0400016A RID: 362
		private string strPwd;

		// Token: 0x0400016B RID: 363
		private string strFrom;

		// Token: 0x0400016C RID: 364
		private int intPort;

		// Token: 0x0400016D RID: 365
		private bool _EnableSsl;

		// Token: 0x0400016E RID: 366
		private Encoding _Encoding;

		// Token: 0x0400016F RID: 367
		private MailMessage MailMessage;
	}
}
