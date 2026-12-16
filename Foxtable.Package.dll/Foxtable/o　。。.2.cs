using System;
using System.ComponentModel;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using ADODB;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;
using MSDASC;

namespace Foxtable
{
	// Token: 0x02000342 RID: 834
	[DesignerGenerated]
	internal partial class o\u3000\u3002\u3002\u3000\u3000\u3000 : Form
	{
		// Token: 0x06003213 RID: 12819 RVA: 0x00145990 File Offset: 0x00143B90
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.OO__00O.oOO. != null)
				{
					this.OO__00O.oOO..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06003214 RID: 12820 RVA: 0x001459D0 File Offset: 0x00143BD0
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.oO_0o.Ooo000o.(new Label());
			this.o00.00o_OO.(new C1Button());
			this.OoO_.__0oo.(new C1Button());
			this.o_._O0____O.(new C1Button());
			this.oOoO_.o_.(new TextBox());
			this.o0_0.oo_OOo0.(new C1Button());
			this.oOoO_.o_.(new Label());
			this.OoO_.__0oo.(new C1CheckBox());
			base.SuspendLayout();
			this.OoO_.__0oo.().AutoSize = true;
			this.OoO_.__0oo.().Location = new Point(10, 16);
			this.OoO_.__0oo.().Name = "Label1";
			this.OoO_.__0oo.().Size = new Size(107, 12);
			this.OoO_.__0oo.().TabIndex = 11;
			this.OoO_.__0oo.().Text = "请修改连接字符串:";
			this.O.oo0o_oO.().DialogResult = DialogResult.Cancel;
			this.O.oo0o_oO.().Location = new Point(488, 282);
			this.O.oo0o_oO.().Name = "btnCancel";
			this.O.oo0o_oO.().Size = new Size(75, 23);
			this.O.oo0o_oO.().TabIndex = 10;
			this.O.oo0o_oO.().Text = "取消";
			this.O.oo0o_oO.().UseVisualStyleBackColor = true;
			this.o_o.0o__O_0oO.().Location = new Point(407, 282);
			this.o_o.0o__O_0oO.().Name = "btnOK";
			this.o_o.0o__O_0oO.().Size = new Size(75, 23);
			this.o_o.0o__O_0oO.().TabIndex = 9;
			this.o_o.0o__O_0oO.().Text = "确定";
			this.o_o.0o__O_0oO.().UseVisualStyleBackColor = true;
			this.O.__0ooo.().Location = new Point(12, 282);
			this.O.__0ooo.().Name = "btnCreator";
			this.O.__0ooo.().Size = new Size(75, 23);
			this.O.__0ooo.().TabIndex = 7;
			this.O.__0ooo.().Text = "生成器";
			this.O.__0ooo.().UseVisualStyleBackColor = true;
			this.OoO_.__0oo.().Location = new Point(12, 38);
			this.OoO_.__0oo.().Multiline = true;
			this.OoO_.__0oo.().Name = "TextBox1";
			this.OoO_.__0oo.().ScrollBars = ScrollBars.Vertical;
			this.OoO_.__0oo.().Size = new Size(551, 196);
			this.OoO_.__0oo.().TabIndex = 6;
			this.Ooo._0oo00.().Location = new Point(93, 282);
			this.Ooo._0oo00.().Name = "btnTest";
			this.Ooo._0oo00.().Size = new Size(75, 23);
			this.Ooo._0oo00.().TabIndex = 12;
			this.Ooo._0oo00.().Text = "测试";
			this.Ooo._0oo00.().UseVisualStyleBackColor = true;
			this.o0_0.oo_OOo0.().AutoSize = true;
			this.o0_0.oo_OOo0.().Location = new Point(10, 246);
			this.o0_0.oo_OOo0.().Name = "Label2";
			this.o0_0.oo_OOo0.().Size = new Size(413, 12);
			this.o0_0.oo_OOo0.().TabIndex = 13;
			this.o0_0.oo_OOo0.().Text = "提示：此处默认是临时修改，请在启动项目后，按常规操作修改链接字符串。";
			this.OoO_.__0oo.().AutoSize = true;
			this.OoO_.__0oo.().Location = new Point(488, 246);
			this.OoO_.__0oo.().Name = "CheckBox1";
			this.OoO_.__0oo.().Size = new Size(72, 16);
			this.OoO_.__0oo.().TabIndex = 14;
			this.OoO_.__0oo.().Text = "保存设置";
			this.OoO_.__0oo.().UseVisualStyleBackColor = true;
			this.OoO_.__0oo.().Visible = false;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(577, 315);
			base.Controls.Add(this.OoO_.__0oo.());
			base.Controls.Add(this.o0_0.oo_OOo0.());
			base.Controls.Add(this.Ooo._0oo00.());
			base.Controls.Add(this.OoO_.__0oo.());
			base.Controls.Add(this.O.oo0o_oO.());
			base.Controls.Add(this.o_o.0o__O_0oO.());
			base.Controls.Add(this.O.__0ooo.());
			base.Controls.Add(this.OoO_.__0oo.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "oo0.....";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "链接数据源";
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06003215 RID: 12821 RVA: 0x00145E8B File Offset: 0x0014408B
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oOoO_.o_.;
		}

		// Token: 0x06003216 RID: 12822 RVA: 0x00145E93 File Offset: 0x00144093
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oOoO_.o_. = A_0;
		}

		// Token: 0x06003217 RID: 12823 RVA: 0x00145E9C File Offset: 0x0014409C
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oOoO_.o_.;
		}

		// Token: 0x06003218 RID: 12824 RVA: 0x00145EA4 File Offset: 0x001440A4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.oOoO_.o_. = A_0;
		}

		// Token: 0x06003219 RID: 12825 RVA: 0x00145EAD File Offset: 0x001440AD
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oO_0o.Ooo000o.;
		}

		// Token: 0x0600321A RID: 12826 RVA: 0x00145EB8 File Offset: 0x001440B8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o_o.0o__O_0oO.);
			C1Button c1Button = this.oO_0o.Ooo000o.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oO_0o.Ooo000o. = A_0;
			c1Button = this.oO_0o.Ooo000o.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x0600321B RID: 12827 RVA: 0x00145EFB File Offset: 0x001440FB
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O__O.__O0.;
		}

		// Token: 0x0600321C RID: 12828 RVA: 0x00145F04 File Offset: 0x00144104
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O.oo0o_oO.);
			C1Button o__O.__O0. = this.O__O.__O0.;
			if (o__O.__O0. != null)
			{
				o__O.__O0..Click -= value;
			}
			this.O__O.__O0. = A_0;
			o__O.__O0. = this.O__O.__O0.;
			if (o__O.__O0. != null)
			{
				o__O.__O0..Click += value;
			}
		}

		// Token: 0x0600321D RID: 12829 RVA: 0x00145F47 File Offset: 0x00144147
		[CompilerGenerated]
		internal virtual TextBox <<EMPTY_NAME>>()
		{
			return this.OO__00O.oOO.;
		}

		// Token: 0x0600321E RID: 12830 RVA: 0x00145F4F File Offset: 0x0014414F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(TextBox A_0)
		{
			this.OO__00O.oOO. = A_0;
		}

		// Token: 0x0600321F RID: 12831 RVA: 0x00145F58 File Offset: 0x00144158
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o000oO_0000._O.;
		}

		// Token: 0x06003220 RID: 12832 RVA: 0x00145F60 File Offset: 0x00144160
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O.__0ooo.);
			C1Button c1Button = this.o000oO_0000._O.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o000oO_0000._O. = A_0;
			c1Button = this.o000oO_0000._O.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003221 RID: 12833 RVA: 0x00145FA3 File Offset: 0x001441A3
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.ooo.oO_.;
		}

		// Token: 0x06003222 RID: 12834 RVA: 0x00145FAB File Offset: 0x001441AB
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.ooo.oO_. = A_0;
		}

		// Token: 0x06003223 RID: 12835 RVA: 0x00145FB4 File Offset: 0x001441B4
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.oOoO_.o_.;
		}

		// Token: 0x06003224 RID: 12836 RVA: 0x00145FBC File Offset: 0x001441BC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.oOoO_.o_. = A_0;
		}

		// Token: 0x06003225 RID: 12837 RVA: 0x00145FC8 File Offset: 0x001441C8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Connection connection = new ConnectionClass();
			DataLinks dataLinks = new DataLinksClass();
			if (Operators.CompareString(this.OoO_.__0oo.().Text, "", true) > 0)
			{
				connection.ConnectionString = this.OoO_.__0oo.().Text;
			}
			else
			{
				connection.ConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;";
			}
			try
			{
				IDataSourceLocator dataSourceLocator = dataLinks;
				object obj = connection;
				if (dataSourceLocator.PromptEdit(ref obj) && Operators.CompareString(connection.ConnectionString, "Provider=Microsoft.Jet.OLEDB.4.0;", true) != 0)
				{
					this.OoO_.__0oo.().Text = connection.ConnectionString;
				}
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
			}
		}

		// Token: 0x06003226 RID: 12838 RVA: 0x00146074 File Offset: 0x00144274
		private bool <<EMPTY_NAME>>(ref string A_0)
		{
			string text = this.OoO_.__0oo.().Text.Trim();
			bool result;
			if (Operators.CompareString(text, "", true) == 0)
			{
				result = false;
			}
			else
			{
				try
				{
					if (text.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || text.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
					{
						return new OO00OOO(text).o_oo0O.0.();
					}
					OleDbConnection oleDbConnection = new OleDbConnection(this.OoO_.__0oo.().Text);
					oleDbConnection.Open();
					oleDbConnection.Close();
					return true;
				}
				catch (Exception ex)
				{
					A_0 = ex.Message;
				}
				result = false;
			}
			return result;
		}

		// Token: 0x06003227 RID: 12839 RVA: 0x00146118 File Offset: 0x00144318
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			string str = "";
			if (this.oOoO_.o_.(ref str))
			{
				MessageBox.Show("链接测试成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			MessageBox.Show("链接测试失败！错误：\r\n" + str, "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}

		// Token: 0x06003228 RID: 12840 RVA: 0x00146164 File Offset: 0x00144364
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			string str = "";
			if (this.oOoO_.o_.(ref str))
			{
				base.DialogResult = DialogResult.OK;
				return;
			}
			MessageBox.Show("链接无效！ 错误:\r\n" + str, "提示", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}

		// Token: 0x06003229 RID: 12841 RVA: 0x001461A2 File Offset: 0x001443A2
		public o\u3000\u3002\u3002\u3000\u3000\u3000()
		{
			base.FormClosed += this.o_o.0o__O_0oO.;
			this.OoO_.__0oo.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x0600322A RID: 12842 RVA: 0x001461D7 File Offset: 0x001443D7
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04001428 RID: 5160
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001429 RID: 5161
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400142A RID: 5162
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400142B RID: 5163
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400142C RID: 5164
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400142D RID: 5165
		[CompilerGenerated]
		private TextBox <<EMPTY_NAME>>;

		// Token: 0x0400142E RID: 5166
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400142F RID: 5167
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001430 RID: 5168
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;
	}
}
