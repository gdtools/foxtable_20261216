using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x0200003B RID: 59
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ProjectInfo
	{
		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x00005394 File Offset: 0x00003594
		// (set) Token: 0x060000B9 RID: 185 RVA: 0x0000539C File Offset: 0x0000359C
		[DisplayName("名称")]
		public string Project
		{
			get
			{
				return this._Project;
			}
			set
			{
				this._Project = value;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000BA RID: 186 RVA: 0x000053A5 File Offset: 0x000035A5
		// (set) Token: 0x060000BB RID: 187 RVA: 0x000053AD File Offset: 0x000035AD
		[DisplayName("版本")]
		public double Vertion
		{
			get
			{
				return this._Vertion;
			}
			set
			{
				this._Vertion = value;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060000BC RID: 188 RVA: 0x000053B6 File Offset: 0x000035B6
		// (set) Token: 0x060000BD RID: 189 RVA: 0x000053BE File Offset: 0x000035BE
		[DisplayName("作者")]
		public string Author
		{
			get
			{
				return this._Author;
			}
			set
			{
				this._Author = value;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060000BE RID: 190 RVA: 0x000053C7 File Offset: 0x000035C7
		// (set) Token: 0x060000BF RID: 191 RVA: 0x000053CF File Offset: 0x000035CF
		[DisplayName("公司")]
		public string Company
		{
			get
			{
				return this._Company;
			}
			set
			{
				this._Company = value;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x000053D8 File Offset: 0x000035D8
		// (set) Token: 0x060000C1 RID: 193 RVA: 0x000053E0 File Offset: 0x000035E0
		[DisplayName("版权")]
		public string CopyRight
		{
			get
			{
				return this._CopyRight;
			}
			set
			{
				this._CopyRight = value;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x000053E9 File Offset: 0x000035E9
		// (set) Token: 0x060000C3 RID: 195 RVA: 0x000053F1 File Offset: 0x000035F1
		[DisplayName("电话")]
		public string Tel
		{
			get
			{
				return this._Tel;
			}
			set
			{
				this._Tel = value;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x000053FA File Offset: 0x000035FA
		// (set) Token: 0x060000C5 RID: 197 RVA: 0x00005402 File Offset: 0x00003602
		[DisplayName("传真")]
		public string Fax
		{
			get
			{
				return this._Fax;
			}
			set
			{
				this._Fax = value;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x0000540B File Offset: 0x0000360B
		// (set) Token: 0x060000C7 RID: 199 RVA: 0x00005413 File Offset: 0x00003613
		[DisplayName("邮箱")]
		public string Email
		{
			get
			{
				return this._Email;
			}
			set
			{
				this._Email = value;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x0000541C File Offset: 0x0000361C
		// (set) Token: 0x060000C9 RID: 201 RVA: 0x00005424 File Offset: 0x00003624
		public string QQ
		{
			get
			{
				return this._QQ;
			}
			set
			{
				this._QQ = value;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060000CA RID: 202 RVA: 0x0000542D File Offset: 0x0000362D
		// (set) Token: 0x060000CB RID: 203 RVA: 0x00005435 File Offset: 0x00003635
		public string MSN
		{
			get
			{
				return this._MSN;
			}
			set
			{
				this._MSN = value;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060000CC RID: 204 RVA: 0x0000543E File Offset: 0x0000363E
		// (set) Token: 0x060000CD RID: 205 RVA: 0x00005446 File Offset: 0x00003646
		[DisplayName("备注一")]
		public string Memo1
		{
			get
			{
				return this._Memo1;
			}
			set
			{
				this._Memo1 = value;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060000CE RID: 206 RVA: 0x0000544F File Offset: 0x0000364F
		// (set) Token: 0x060000CF RID: 207 RVA: 0x00005457 File Offset: 0x00003657
		[DisplayName("备注二")]
		public string Memo2
		{
			get
			{
				return this._Memo2;
			}
			set
			{
				this._Memo2 = value;
			}
		}

		// Token: 0x04000181 RID: 385
		private string _Author;

		// Token: 0x04000182 RID: 386
		private string _Company;

		// Token: 0x04000183 RID: 387
		private string _Project;

		// Token: 0x04000184 RID: 388
		private double _Vertion;

		// Token: 0x04000185 RID: 389
		private string _CopyRight;

		// Token: 0x04000186 RID: 390
		private string _Email;

		// Token: 0x04000187 RID: 391
		private string _QQ;

		// Token: 0x04000188 RID: 392
		private string _Fax;

		// Token: 0x04000189 RID: 393
		private string _MSN;

		// Token: 0x0400018A RID: 394
		private string _Tel;

		// Token: 0x0400018B RID: 395
		private string _Memo1;

		// Token: 0x0400018C RID: 396
		private string _Memo2;
	}
}
