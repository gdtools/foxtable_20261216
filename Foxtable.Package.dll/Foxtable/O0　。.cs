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
	// Token: 0x0200018D RID: 397
	[DesignerGenerated]
	internal partial class O0\u3000\u3002\u3000\u3000\u3000 : Form
	{
		// Token: 0x0600124F RID: 4687 RVA: 0x0006F560 File Offset: 0x0006D760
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

		// Token: 0x06001250 RID: 4688 RVA: 0x0006F5A0 File Offset: 0x0006D7A0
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

		// Token: 0x06001251 RID: 4689 RVA: 0x0006F91E File Offset: 0x0006DB1E
		[CompilerGenerated]
		internal virtual PictureBox <<EMPTY_NAME>>()
		{
			return this.O.O00__.;
		}

		// Token: 0x06001252 RID: 4690 RVA: 0x0006F926 File Offset: 0x0006DB26
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(PictureBox A_0)
		{
			this.O.O00__. = A_0;
		}

		// Token: 0x06001253 RID: 4691 RVA: 0x0006F92F File Offset: 0x0006DB2F
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O_OooO.0.;
		}

		// Token: 0x06001254 RID: 4692 RVA: 0x0006F937 File Offset: 0x0006DB37
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O_OooO.0. = A_0;
		}

		// Token: 0x06001255 RID: 4693 RVA: 0x0006F940 File Offset: 0x0006DB40
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oo_.O_0o0Oo.;
		}

		// Token: 0x06001256 RID: 4694 RVA: 0x0006F948 File Offset: 0x0006DB48
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oo_.O_0o0Oo. = A_0;
		}

		// Token: 0x06001257 RID: 4695 RVA: 0x0006F951 File Offset: 0x0006DB51
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o_0_0o.ooOoO.;
		}

		// Token: 0x06001258 RID: 4696 RVA: 0x0006F959 File Offset: 0x0006DB59
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o_0_0o.ooOoO. = A_0;
		}

		// Token: 0x06001259 RID: 4697 RVA: 0x0006F962 File Offset: 0x0006DB62
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_OooO.0.;
		}

		// Token: 0x0600125A RID: 4698 RVA: 0x0006F96C File Offset: 0x0006DB6C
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

		// Token: 0x0600125B RID: 4699 RVA: 0x0006F9AF File Offset: 0x0006DBAF
		[CompilerGenerated]
		internal virtual Timer <<EMPTY_NAME>>()
		{
			return this.O.O00__.;
		}

		// Token: 0x0600125C RID: 4700 RVA: 0x0006F9B8 File Offset: 0x0006DBB8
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

		// Token: 0x0600125D RID: 4701 RVA: 0x0006F9FC File Offset: 0x0006DBFC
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

		// Token: 0x0600125E RID: 4702
		[DllImport("user32")]
		private static extern bool AnimateWindow(IntPtr A_0, int A_1, int A_2);

		// Token: 0x0600125F RID: 4703 RVA: 0x0006FA84 File Offset: 0x0006DC84
		private void <<EMPTY_NAME>>(object A_0, FormClosingEventArgs A_1)
		{
			this.Ooo0_0.Oo.().Enabled = false;
		}

		// Token: 0x06001260 RID: 4704 RVA: 0x0006FA94 File Offset: 0x0006DC94
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int x = Screen.PrimaryScreen.WorkingArea.Right - base.Width;
			int y = Screen.PrimaryScreen.WorkingArea.Bottom - base.Height;
			base.Location = new Point(x, y);
			O0\u3000\u3002\u3000\u3000\u3000.AnimateWindow(base.Handle, 300, 393224);
			base.TopMost = true;
		}

		// Token: 0x06001261 RID: 4705 RVA: 0x0006FB00 File Offset: 0x0006DD00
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

		// Token: 0x06001262 RID: 4706 RVA: 0x0006FCE0 File Offset: 0x0006DEE0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.Close();
		}

		// Token: 0x04000722 RID: 1826
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000723 RID: 1827
		[CompilerGenerated]
		private PictureBox <<EMPTY_NAME>>;

		// Token: 0x04000724 RID: 1828
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000725 RID: 1829
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000726 RID: 1830
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000727 RID: 1831
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000728 RID: 1832
		[CompilerGenerated]
		private Timer <<EMPTY_NAME>>;

		// Token: 0x04000729 RID: 1833
		private const int <<EMPTY_NAME>> = 2;

		// Token: 0x0400072A RID: 1834
		private const int <<EMPTY_NAME>> = 4;

		// Token: 0x0400072B RID: 1835
		private const int <<EMPTY_NAME>> = 8;

		// Token: 0x0400072C RID: 1836
		private const int <<EMPTY_NAME>> = 16;

		// Token: 0x0400072D RID: 1837
		private const int <<EMPTY_NAME>> = 65536;

		// Token: 0x0400072E RID: 1838
		private const int <<EMPTY_NAME>> = 131072;

		// Token: 0x0400072F RID: 1839
		private const int <<EMPTY_NAME>> = 262144;

		// Token: 0x04000730 RID: 1840
		private const int <<EMPTY_NAME>> = 524288;

		// Token: 0x04000731 RID: 1841
		private IMClient <<EMPTY_NAME>>;

		// Token: 0x04000732 RID: 1842
		private IPEndPoint <<EMPTY_NAME>>;

		// Token: 0x04000733 RID: 1843
		private string <<EMPTY_NAME>>;

		// Token: 0x04000734 RID: 1844
		private DateTime <<EMPTY_NAME>>;

		// Token: 0x04000735 RID: 1845
		private DateTime <<EMPTY_NAME>>;

		// Token: 0x04000736 RID: 1846
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000737 RID: 1847
		private UdpClient <<EMPTY_NAME>>;
	}
}
