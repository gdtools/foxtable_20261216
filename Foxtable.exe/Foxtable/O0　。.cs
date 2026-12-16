using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200019A RID: 410
	[DesignerGenerated]
	internal partial class O0\u3000\u3002\u3000\u3000\u3000 : Form
	{
		// Token: 0x06001355 RID: 4949 RVA: 0x00084994 File Offset: 0x00082B94
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.OO_OOo._00_O. != null)
				{
					this.OO_OOo._00_O..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06001356 RID: 4950 RVA: 0x000849D4 File Offset: 0x00082BD4
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.OO_OOo._00_O. = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(O0\u3000\u3002\u3000\u3000\u3000));
			this.O_OooO.0.(new PictureBox());
			this.o_0_0o.ooOoO.(new Label());
			this.O_OooO.0.(new Label());
			this.oo_.O_0o0Oo.(new Label());
			this.Ooo0_0.Oo.(new C1Button());
			this.O_OooO.0.(new Timer(this.OO_OOo._00_O.));
			((ISupportInitialize)this.Ooo0_0.Oo.()).BeginInit();
			base.SuspendLayout();
			this.Ooo0_0.Oo.().Image = (Image)componentResourceManager.GetObject("PictureBox1.Image");
			this.Ooo0_0.Oo.().Location = new Point(12, 12);
			this.Ooo0_0.Oo.().Name = "PictureBox1";
			this.Ooo0_0.Oo.().Size = new Size(48, 43);
			this.Ooo0_0.Oo.().TabIndex = 0;
			this.Ooo0_0.Oo.().TabStop = false;
			this.Ooo0_0.Oo.().AutoSize = true;
			this.Ooo0_0.Oo.().Location = new Point(66, 12);
			this.Ooo0_0.Oo.().Name = "Label1";
			this.Ooo0_0.Oo.().Size = new Size(95, 12);
			this.Ooo0_0.Oo.().TabIndex = 1;
			this.Ooo0_0.Oo.().Text = "OpenQQ失去连接!";
			this.o_oOO_0O_O.0_O.().AutoSize = true;
			this.o_oOO_0O_O.0_O.().Location = new Point(66, 34);
			this.o_oOO_0O_O.0_O.().Name = "Label2";
			this.o_oOO_0O_O.0_O.().Size = new Size(239, 12);
			this.o_oOO_0O_O.0_O.().TabIndex = 2;
			this.o_oOO_0O_O.0_O.().Text = "由于网络问题，OpenQQ失去和服务器的连接!";
			this.oO0Oo00_OO_.0.().AutoSize = true;
			this.oO0Oo00_OO_.0.().Location = new Point(66, 55);
			this.oO0Oo00_OO_.0.().Name = "Label3";
			this.oO0Oo00_OO_.0.().Size = new Size(119, 12);
			this.oO0Oo00_OO_.0.().TabIndex = 3;
			this.oO0Oo00_OO_.0.().Text = "正在重新连接服务器.";
			this.Ooo0_0.Oo.().Location = new Point(119, 91);
			this.Ooo0_0.Oo.().Name = "Button1";
			this.Ooo0_0.Oo.().Size = new Size(75, 23);
			this.Ooo0_0.Oo.().TabIndex = 4;
			this.Ooo0_0.Oo.().Text = "取消";
			this.Ooo0_0.Oo.().UseVisualStyleBackColor = true;
			this.Ooo0_0.Oo.().VisualStyleBaseStyle = VisualStyle.Office2007Black;
			this.Ooo0_0.Oo.().Enabled = true;
			this.Ooo0_0.Oo.().Interval = 1000;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			this.BackColor = Color.FromArgb(239, 246, 253);
			base.ClientSize = new Size(312, 126);
			base.ControlBox = false;
			base.Controls.Add(this.Ooo0_0.Oo.());
			base.Controls.Add(this.oO0Oo00_OO_.0.());
			base.Controls.Add(this.o_oOO_0O_O.0_O.());
			base.Controls.Add(this.Ooo0_0.Oo.());
			base.Controls.Add(this.Ooo0_0.Oo.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.Name = "Oo0o....";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			this.Text = "提示";
			((ISupportInitialize)this.Ooo0_0.Oo.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06001357 RID: 4951 RVA: 0x00084D52 File Offset: 0x00082F52
		[CompilerGenerated]
		internal virtual PictureBox <<EMPTY_NAME>>()
		{
			return this.O.O00__.;
		}

		// Token: 0x06001358 RID: 4952 RVA: 0x00084D5A File Offset: 0x00082F5A
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(PictureBox A_0)
		{
			this.O.O00__. = A_0;
		}

		// Token: 0x06001359 RID: 4953 RVA: 0x00084D63 File Offset: 0x00082F63
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O_OooO.0.;
		}

		// Token: 0x0600135A RID: 4954 RVA: 0x00084D6B File Offset: 0x00082F6B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O_OooO.0. = A_0;
		}

		// Token: 0x0600135B RID: 4955 RVA: 0x00084D74 File Offset: 0x00082F74
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oo_.O_0o0Oo.;
		}

		// Token: 0x0600135C RID: 4956 RVA: 0x00084D7C File Offset: 0x00082F7C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oo_.O_0o0Oo. = A_0;
		}

		// Token: 0x0600135D RID: 4957 RVA: 0x00084D85 File Offset: 0x00082F85
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o_0_0o.ooOoO.;
		}

		// Token: 0x0600135E RID: 4958 RVA: 0x00084D8D File Offset: 0x00082F8D
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o_0_0o.ooOoO. = A_0;
		}

		// Token: 0x0600135F RID: 4959 RVA: 0x00084D96 File Offset: 0x00082F96
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_OooO.0.;
		}

		// Token: 0x06001360 RID: 4960 RVA: 0x00084DA0 File Offset: 0x00082FA0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OOo00._.);
			C1Button o_OooO.0. = this.O_OooO.0.;
			if (o_OooO.0. != null)
			{
				o_OooO.0..Click -= value;
			}
			this.O_OooO.0. = A_0;
			o_OooO.0. = this.O_OooO.0.;
			if (o_OooO.0. != null)
			{
				o_OooO.0..Click += value;
			}
		}

		// Token: 0x06001361 RID: 4961 RVA: 0x00084DE3 File Offset: 0x00082FE3
		[CompilerGenerated]
		internal virtual Timer <<EMPTY_NAME>>()
		{
			return this.O.O00__.;
		}

		// Token: 0x06001362 RID: 4962 RVA: 0x00084DEC File Offset: 0x00082FEC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Timer A_0)
		{
			EventHandler value = new EventHandler(this.oo_.O_0o0Oo.);
			Timer o.O00__. = this.O.O00__.;
			if (o.O00__. != null)
			{
				o.O00__..Tick -= value;
			}
			this.O.O00__. = A_0;
			o.O00__. = this.O.O00__.;
			if (o.O00__. != null)
			{
				o.O00__..Tick += value;
			}
		}

		// Token: 0x06001363 RID: 4963 RVA: 0x00084E30 File Offset: 0x00083030
		internal O0\u3000\u3002\u3000\u3000\u3000(IMClient A_0, IPEndPoint A_1)
		{
			base.FormClosing += this.Ooo0_0.Oo.;
			base.Load += this.oO0Oo00_OO_.0.;
			this.OO_OOo._00_O. = "\u0004" + o00O_O.oo0.0o0_0.(3) + "\u0004";
			this.O_o._O_. = DateTime.Now;
			this.Ooo0_0.Oo.();
			this.OO_OOo._00_O. = A_0;
			this.OO_OOo._00_O. = A_1;
			this.OO_OOo._00_O. = new UdpClient(0);
			o0000O___0.ooo__O00.0.(this.OO_OOo._00_O.);
		}

		// Token: 0x06001364 RID: 4964
		[DllImport("user32")]
		private static extern bool AnimateWindow(IntPtr A_0, int A_1, int A_2);

		// Token: 0x06001365 RID: 4965 RVA: 0x00084EB8 File Offset: 0x000830B8
		private void <<EMPTY_NAME>>(object A_0, FormClosingEventArgs A_1)
		{
			this.Ooo0_0.Oo.().Enabled = false;
		}

		// Token: 0x06001366 RID: 4966 RVA: 0x00084EC8 File Offset: 0x000830C8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int x = Screen.PrimaryScreen.WorkingArea.Right - base.Width;
			int y = Screen.PrimaryScreen.WorkingArea.Bottom - base.Height;
			base.Location = new Point(x, y);
			O0\u3000\u3002\u3000\u3000\u3000.AnimateWindow(base.Handle, 300, 393224);
			base.TopMost = true;
		}

		// Token: 0x06001367 RID: 4967 RVA: 0x00084F34 File Offset: 0x00083134
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			string text = this.oO0Oo00_OO_.0.().Text;
			string text2 = this.oO0Oo00_OO_.0.().Text.Replace(".", "");
			if (text.Length - text2.Length >= 6)
			{
				this.oO0Oo00_OO_.0.().Text = text2 + ".";
			}
			else
			{
				this.oO0Oo00_OO_.0.().Text = text + ".";
			}
			if (!OO_00oOO.IMClients.ContainsKey(this.OO_OOo._00_O..Name))
			{
				base.Close();
				return;
			}
			if (!NetworkInterface.GetIsNetworkAvailable())
			{
				this.O_o._O_. = DateTime.Now;
				return;
			}
			try
			{
				if (this.OO_OOo._00_O.)
				{
					if ((DateTime.Now - this.OO_OOo._00_O.).TotalSeconds >= 2.0 && !this.OO_OOo._00_O..Ready && this.OO_OOo._00_O..Start(5))
					{
						base.Close();
					}
				}
				else if ((DateTime.Now - this.O_o._O_.).TotalSeconds >= 3.0)
				{
					string s = "\u0005\v\u0005";
					byte[] bytes = Encoding.Unicode.GetBytes(s);
					this.OO_OOo._00_O..Send(bytes, bytes.Length, this.OO_OOo._00_O.);
					if (this.OO_OOo._00_O..Available > 0)
					{
						IPEndPoint ipendPoint = new IPEndPoint(IPAddress.Any, 0);
						this.OO_OOo._00_O..Receive(ref ipendPoint);
						if (Operators.CompareString(ipendPoint.ToString(), this.OO_OOo._00_O..ToString(), true) == 0)
						{
							this.OO_OOo._00_O. = true;
							this.OO_OOo._00_O. = DateTime.Now;
						}
					}
				}
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
			}
		}

		// Token: 0x06001368 RID: 4968 RVA: 0x00085114 File Offset: 0x00083314
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.Close();
		}

		// Token: 0x04000796 RID: 1942
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000797 RID: 1943
		[CompilerGenerated]
		private PictureBox <<EMPTY_NAME>>;

		// Token: 0x04000798 RID: 1944
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000799 RID: 1945
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400079A RID: 1946
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400079B RID: 1947
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400079C RID: 1948
		[CompilerGenerated]
		private Timer <<EMPTY_NAME>>;

		// Token: 0x0400079D RID: 1949
		private const int <<EMPTY_NAME>> = 2;

		// Token: 0x0400079E RID: 1950
		private const int <<EMPTY_NAME>> = 4;

		// Token: 0x0400079F RID: 1951
		private const int <<EMPTY_NAME>> = 8;

		// Token: 0x040007A0 RID: 1952
		private const int <<EMPTY_NAME>> = 16;

		// Token: 0x040007A1 RID: 1953
		private const int <<EMPTY_NAME>> = 65536;

		// Token: 0x040007A2 RID: 1954
		private const int <<EMPTY_NAME>> = 131072;

		// Token: 0x040007A3 RID: 1955
		private const int <<EMPTY_NAME>> = 262144;

		// Token: 0x040007A4 RID: 1956
		private const int <<EMPTY_NAME>> = 524288;

		// Token: 0x040007A5 RID: 1957
		private IMClient <<EMPTY_NAME>>;

		// Token: 0x040007A6 RID: 1958
		private IPEndPoint <<EMPTY_NAME>>;

		// Token: 0x040007A7 RID: 1959
		private string <<EMPTY_NAME>>;

		// Token: 0x040007A8 RID: 1960
		private DateTime <<EMPTY_NAME>>;

		// Token: 0x040007A9 RID: 1961
		private DateTime <<EMPTY_NAME>>;

		// Token: 0x040007AA RID: 1962
		private bool <<EMPTY_NAME>>;

		// Token: 0x040007AB RID: 1963
		private UdpClient <<EMPTY_NAME>>;
	}
}
