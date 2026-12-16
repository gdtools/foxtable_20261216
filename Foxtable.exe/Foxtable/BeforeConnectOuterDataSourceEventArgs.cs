using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x020002F7 RID: 759
	[o_00__("0682")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class BeforeConnectOuterDataSourceEventArgs
	{
		// Token: 0x06002977 RID: 10615 RVA: 0x0012AFB6 File Offset: 0x001291B6
		public BeforeConnectOuterDataSourceEventArgs(string A_0, string A_1, string A_2, UserInfo A_3)
		{
			this.ooo_0_0._oo. = A_0;
			this.oO0_o._O. = A_3;
			this.oO0_o._O. = A_1;
			this.oOO_0o__.0_. = A_2;
		}

		/// <summary>
		/// 返回或设置连接字符串
		/// </summary>
		// Token: 0x170008D4 RID: 2260
		// (get) Token: 0x06002978 RID: 10616 RVA: 0x0012AFDB File Offset: 0x001291DB
		// (set) Token: 0x06002979 RID: 10617 RVA: 0x0012AFE3 File Offset: 0x001291E3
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

		/// <summary>
		/// 外部数据源名称
		/// </summary>
		// Token: 0x170008D5 RID: 2261
		// (get) Token: 0x0600297A RID: 10618 RVA: 0x0012AFEC File Offset: 0x001291EC
		public string Name
		{
			get
			{
				return this.ooo_0_0._oo.;
			}
		}

		/// <summary>
		/// 登录用户
		/// </summary>
		// Token: 0x170008D6 RID: 2262
		// (get) Token: 0x0600297B RID: 10619 RVA: 0x0012AFF4 File Offset: 0x001291F4
		public UserInfo User
		{
			get
			{
				return this.oO0_o._O.;
			}
		}

		/// <summary>
		/// 项目文件名，含路径
		/// </summary>
		// Token: 0x170008D7 RID: 2263
		// (get) Token: 0x0600297C RID: 10620 RVA: 0x0012AFFC File Offset: 0x001291FC
		public string ProjectFile
		{
			get
			{
				return this.oOO_0o__.0_.;
			}
		}

		/// <summary>
		/// 返回项目文件所在目录
		/// </summary>
		// Token: 0x170008D8 RID: 2264
		// (get) Token: 0x0600297D RID: 10621 RVA: 0x0012B004 File Offset: 0x00129204
		public string ProjectPath
		{
			get
			{
				return OO_00oOO.FileSys.GetParentPath(this.oOO_0o__.0_.) + "\\";
			}
		}

		/// <summary>
		/// 逻辑型，设为True，关闭Foxtable的启动封面
		/// </summary>
		// Token: 0x170008D9 RID: 2265
		// (set) Token: 0x0600297E RID: 10622 RVA: 0x0012B020 File Offset: 0x00129220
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

		/// <summary>
		/// 打开数据源设置窗口
		/// </summary>
		// Token: 0x0600297F RID: 10623 RVA: 0x0012B02C File Offset: 0x0012922C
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

		// Token: 0x0400111E RID: 4382
		private string <<EMPTY_NAME>>;

		// Token: 0x0400111F RID: 4383
		private string <<EMPTY_NAME>>;

		// Token: 0x04001120 RID: 4384
		private UserInfo <<EMPTY_NAME>>;

		// Token: 0x04001121 RID: 4385
		private string <<EMPTY_NAME>>;
	}
}
