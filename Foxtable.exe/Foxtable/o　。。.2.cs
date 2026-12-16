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
	// Token: 0x02000352 RID: 850
	[DesignerGenerated]
	internal partial class o\u3000\u3002\u3002\u3000\u3000\u3000 : Form
	{
		// Token: 0x06003445 RID: 13381 RVA: 0x00165F68 File Offset: 0x00164168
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

		// Token: 0x06003446 RID: 13382 RVA: 0x00165FA8 File Offset: 0x001641A8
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

		// Token: 0x06003447 RID: 13383 RVA: 0x00166463 File Offset: 0x00164663
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oOoO_.o_.;
		}

		// Token: 0x06003448 RID: 13384 RVA: 0x0016646B File Offset: 0x0016466B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oOoO_.o_. = A_0;
		}

		// Token: 0x06003449 RID: 13385 RVA: 0x00166474 File Offset: 0x00164674
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oOoO_.o_.;
		}

		// Token: 0x0600344A RID: 13386 RVA: 0x0016647C File Offset: 0x0016467C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.oOoO_.o_. = A_0;
		}

		// Token: 0x0600344B RID: 13387 RVA: 0x00166485 File Offset: 0x00164685
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oO_0o.Ooo000o.;
		}

		// Token: 0x0600344C RID: 13388 RVA: 0x00166490 File Offset: 0x00164690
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

		// Token: 0x0600344D RID: 13389 RVA: 0x001664D3 File Offset: 0x001646D3
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O__O.__O0.;
		}

		// Token: 0x0600344E RID: 13390 RVA: 0x001664DC File Offset: 0x001646DC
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

		// Token: 0x0600344F RID: 13391 RVA: 0x0016651F File Offset: 0x0016471F
		[CompilerGenerated]
		internal virtual TextBox <<EMPTY_NAME>>()
		{
			return this.OO__00O.oOO.;
		}

		// Token: 0x06003450 RID: 13392 RVA: 0x00166527 File Offset: 0x00164727
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(TextBox A_0)
		{
			this.OO__00O.oOO. = A_0;
		}

		// Token: 0x06003451 RID: 13393 RVA: 0x00166530 File Offset: 0x00164730
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o000oO_0000._O.;
		}

		// Token: 0x06003452 RID: 13394 RVA: 0x00166538 File Offset: 0x00164738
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

		// Token: 0x06003453 RID: 13395 RVA: 0x0016657B File Offset: 0x0016477B
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.ooo.oO_.;
		}

		// Token: 0x06003454 RID: 13396 RVA: 0x00166583 File Offset: 0x00164783
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.ooo.oO_. = A_0;
		}

		// Token: 0x06003455 RID: 13397 RVA: 0x0016658C File Offset: 0x0016478C
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.oOoO_.o_.;
		}

		// Token: 0x06003456 RID: 13398 RVA: 0x00166594 File Offset: 0x00164794
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.oOoO_.o_. = A_0;
		}

		// Token: 0x06003457 RID: 13399 RVA: 0x001665A0 File Offset: 0x001647A0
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

		// Token: 0x06003458 RID: 13400 RVA: 0x0016664C File Offset: 0x0016484C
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

		// Token: 0x06003459 RID: 13401 RVA: 0x001666F0 File Offset: 0x001648F0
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

		// Token: 0x0600345A RID: 13402 RVA: 0x0016673C File Offset: 0x0016493C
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

		// Token: 0x0600345B RID: 13403 RVA: 0x0016677A File Offset: 0x0016497A
		public o\u3000\u3002\u3002\u3000\u3000\u3000()
		{
			base.FormClosed += this.o_o.0o__O_0oO.;
			this.OoO_.__0oo.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x0600345C RID: 13404 RVA: 0x001667AF File Offset: 0x001649AF
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04001500 RID: 5376
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001501 RID: 5377
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001502 RID: 5378
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001503 RID: 5379
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001504 RID: 5380
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001505 RID: 5381
		[CompilerGenerated]
		private TextBox <<EMPTY_NAME>>;

		// Token: 0x04001506 RID: 5382
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001507 RID: 5383
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001508 RID: 5384
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;
	}
}
