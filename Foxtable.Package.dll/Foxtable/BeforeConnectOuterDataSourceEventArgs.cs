using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x020002E8 RID: 744
	[o_00__("0682")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class BeforeConnectOuterDataSourceEventArgs
	{
		// Token: 0x06002758 RID: 10072 RVA: 0x0010BB12 File Offset: 0x00109D12
		public BeforeConnectOuterDataSourceEventArgs(string A_0, string A_1, string A_2, UserInfo A_3)
		{
			this.ooo_0_0._oo. = A_0;
			this.oO0_o._O. = A_3;
			this.oO0_o._O. = A_1;
			this.oOO_0o__.0_. = A_2;
		}

		// Token: 0x170008CF RID: 2255
		// (get) Token: 0x06002759 RID: 10073 RVA: 0x0010BB37 File Offset: 0x00109D37
		// (set) Token: 0x0600275A RID: 10074 RVA: 0x0010BB3F File Offset: 0x00109D3F
		public string ConnectionString
		{
			get
			{
				return this.oO0_o._O.;
			}
			set
			{
				this.oO0_o._O. = value;
			}
		}

		// Token: 0x170008D0 RID: 2256
		// (get) Token: 0x0600275B RID: 10075 RVA: 0x0010BB48 File Offset: 0x00109D48
		public string Name
		{
			get
			{
				return this.ooo_0_0._oo.;
			}
		}

		// Token: 0x170008D1 RID: 2257
		// (get) Token: 0x0600275C RID: 10076 RVA: 0x0010BB50 File Offset: 0x00109D50
		public UserInfo User
		{
			get
			{
				return this.oO0_o._O.;
			}
		}

		// Token: 0x170008D2 RID: 2258
		// (get) Token: 0x0600275D RID: 10077 RVA: 0x0010BB58 File Offset: 0x00109D58
		public string ProjectFile
		{
			get
			{
				return this.oOO_0o__.0_.;
			}
		}

		// Token: 0x170008D3 RID: 2259
		// (get) Token: 0x0600275E RID: 10078 RVA: 0x0010BB60 File Offset: 0x00109D60
		public string ProjectPath
		{
			get
			{
				return OO_00oOO.FileSys.GetParentPath(this.oOO_0o__.0_.) + "\\";
			}
		}

		// Token: 0x170008D4 RID: 2260
		// (set) Token: 0x0600275F RID: 10079 RVA: 0x0010BB7C File Offset: 0x00109D7C
		public bool HideSplashForm
		{
			set
			{
				if (value)
				{
					OO_00oOO.CloseSplashForm();
				}
			}
		}

		// Token: 0x06002760 RID: 10080 RVA: 0x0010BB88 File Offset: 0x00109D88
		public void EditConnectionString()
		{
			bool visible = Main.ProcessForm.Visible;
			o\u3000\u3002\u3002\u3000\u3000\u3000 o_u3000_u3002_u3002_u3000_u3000_u = new o\u3000\u3002\u3002\u3000\u3000\u3000();
			o_u3000_u3002_u3002_u3000_u3000_u.OoO_.__0oo.().Text = this.ConnectionString;
			Main.ProcessForm.Hide();
			Main.O0.oOO00. = SplashFormStateEnum.Hide;
			if (o_u3000_u3002_u3002_u3000_u3000_u.ShowDialog() == DialogResult.OK)
			{
				this.ConnectionString = o_u3000_u3002_u3002_u3000_u3000_u.OoO_.__0oo.().Text;
			}
			Main.ProcessForm.Show();
		}

		// Token: 0x0400104E RID: 4174
		private string <<EMPTY_NAME>>;

		// Token: 0x0400104F RID: 4175
		private string <<EMPTY_NAME>>;

		// Token: 0x04001050 RID: 4176
		private UserInfo <<EMPTY_NAME>>;

		// Token: 0x04001051 RID: 4177
		private string <<EMPTY_NAME>>;
	}
}
