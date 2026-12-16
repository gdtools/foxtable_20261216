using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200034A RID: 842
	[DesignerGenerated]
	internal partial class o\u3002\u3002\u3000\u3002\u3000\u3002 : Form
	{
		// Token: 0x0600333A RID: 13114 RVA: 0x0014F6C4 File Offset: 0x0014D8C4
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o.OO0oOoO0___. != null)
				{
					this.o.OO0oOoO0___..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x0600333B RID: 13115 RVA: 0x0014F704 File Offset: 0x0014D904
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.O0O._Oooo_O_.(new C1ComboBox());
			this.oo0OoO0.__Ooo.(new Label());
			this.O0O._Oooo_O_.(new C1Button());
			this.O0O._Oooo_O_.(new Label());
			this.o00oO_o0._OO00.(new Label());
			this.O0O._Oooo_O_.(new O__OO_OOO_());
			((ISupportInitialize)this.oO0O0.oOooo.()).BeginInit();
			((ISupportInitialize)this.oO0O0.oOooo.()).BeginInit();
			base.SuspendLayout();
			this.oO0O0.oOooo.().AllowSpinLoop = false;
			this.oO0O0.oOooo.().Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.oO0O0.oOooo.().Cursor = Cursors.Arrow;
			this.oO0O0.oOooo.().DropDownStyle = DropDownStyle.DropDownList;
			this.oO0O0.oOooo.().GapHeight = 0;
			this.oO0O0.oOooo.().ImagePadding = new Padding(0);
			this.oO0O0.oOooo.().ItemsDisplayMember = "";
			this.oO0O0.oOooo.().ItemsValueMember = "";
			this.oO0O0.oOooo.().Location = new Point(12, 30);
			this.oO0O0.oOooo.().Name = "cmbDataSource";
			this.oO0O0.oOooo.().Size = new Size(503, 19);
			this.oO0O0.oOooo.().TabIndex = 1;
			this.oO0O0.oOooo.().Tag = null;
			this.oO0O0.oOooo.().AutoSize = true;
			this.oO0O0.oOooo.().Location = new Point(12, 9);
			this.oO0O0.oOooo.().Name = "Label1";
			this.oO0O0.oOooo.().Size = new Size(83, 12);
			this.oO0O0.oOooo.().TabIndex = 11;
			this.oO0O0.oOooo.().Text = "请选择数据源:";
			this.oO0O0.oOooo.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.oO0O0.oOooo.().Location = new Point(440, 322);
			this.oO0O0.oOooo.().Name = "btnPreview";
			this.oO0O0.oOooo.().Size = new Size(75, 24);
			this.oO0O0.oOooo.().TabIndex = 2;
			this.oO0O0.oOooo.().Text = "执行";
			this.oO0O0.oOooo.().UseVisualStyleBackColor = true;
			this.O._o0o00_0oOo.().AutoSize = true;
			this.O._o0o00_0oOo.().Location = new Point(12, 59);
			this.O._o0o00_0oOo.().Name = "Label2";
			this.O._o0o00_0oOo.().Size = new Size(89, 12);
			this.O._o0o00_0oOo.().TabIndex = 9;
			this.O._o0o00_0oOo.().Text = "请输入SQL语句:";
			this.O00_Oo.O000.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.O00_Oo.O000.().Location = new Point(12, 317);
			this.O00_Oo.O000.().Name = "Label3";
			this.O00_Oo.O000.().Size = new Size(410, 23);
			this.O00_Oo.O000.().TabIndex = 13;
			this.O00_Oo.O000.().Text = "提示：表的名称必须用大括号括起来，例如：Select * From {订单}";
			this.oO0O0.oOooo.().Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.oO0O0.oOooo.().Location = new Point(12, 80);
			this.oO0O0.oOooo.().Name = "txtSql";
			this.oO0O0.oOooo.().Size = new Size(503, 230);
			this.oO0O0.oOooo.().TabIndex = 0;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(527, 357);
			base.Controls.Add(this.oO0O0.oOooo.());
			base.Controls.Add(this.O00_Oo.O000.());
			base.Controls.Add(this.oO0O0.oOooo.());
			base.Controls.Add(this.oO0O0.oOooo.());
			base.Controls.Add(this.oO0O0.oOooo.());
			base.Controls.Add(this.O._o0o00_0oOo.());
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o0.0_...o";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterParent;
			this.Text = "SQL Excuter";
			((ISupportInitialize)this.oO0O0.oOooo.()).EndInit();
			((ISupportInitialize)this.oO0O0.oOooo.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0600333C RID: 13116 RVA: 0x0014FB1A File Offset: 0x0014DD1A
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.O0O._Oooo_O_.;
		}

		// Token: 0x0600333D RID: 13117 RVA: 0x0014FB22 File Offset: 0x0014DD22
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.O0O._Oooo_O_. = A_0;
		}

		// Token: 0x0600333E RID: 13118 RVA: 0x0014FB2B File Offset: 0x0014DD2B
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O0O._Oooo_O_.;
		}

		// Token: 0x0600333F RID: 13119 RVA: 0x0014FB33 File Offset: 0x0014DD33
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O0O._Oooo_O_. = A_0;
		}

		// Token: 0x06003340 RID: 13120 RVA: 0x0014FB3C File Offset: 0x0014DD3C
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0O._Oooo_O_.;
		}

		// Token: 0x06003341 RID: 13121 RVA: 0x0014FB44 File Offset: 0x0014DD44
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oO0O0.oOooo.);
			C1Button o0O._Oooo_O_. = this.O0O._Oooo_O_.;
			if (o0O._Oooo_O_. != null)
			{
				o0O._Oooo_O_..Click -= value;
			}
			this.O0O._Oooo_O_. = A_0;
			o0O._Oooo_O_. = this.O0O._Oooo_O_.;
			if (o0O._Oooo_O_. != null)
			{
				o0O._Oooo_O_..Click += value;
			}
		}

		// Token: 0x06003342 RID: 13122 RVA: 0x0014FB87 File Offset: 0x0014DD87
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O._0oOoo_.;
		}

		// Token: 0x06003343 RID: 13123 RVA: 0x0014FB8F File Offset: 0x0014DD8F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O._0oOoo_. = A_0;
		}

		// Token: 0x06003344 RID: 13124 RVA: 0x0014FB98 File Offset: 0x0014DD98
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.ooo0_oO.0ooooo.;
		}

		// Token: 0x06003345 RID: 13125 RVA: 0x0014FBA0 File Offset: 0x0014DDA0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.ooo0_oO.0ooooo. = A_0;
		}

		// Token: 0x06003346 RID: 13126 RVA: 0x0014FBA9 File Offset: 0x0014DDA9
		[CompilerGenerated]
		internal virtual O__OO_OOO_ <<EMPTY_NAME>>()
		{
			return this.o.OO0oOoO0___.;
		}

		// Token: 0x06003347 RID: 13127 RVA: 0x0014FBB1 File Offset: 0x0014DDB1
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(O__OO_OOO_ A_0)
		{
			this.o.OO0oOoO0___. = A_0;
		}

		// Token: 0x06003348 RID: 13128 RVA: 0x0014FBBC File Offset: 0x0014DDBC
		public o\u3002\u3002\u3000\u3002\u3000\u3002()
		{
			base.Load += this.O._o0o00_0oOo.;
			base.FormClosed += this.oO0O0.oOooo.;
			this.O0O._Oooo_O_.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x06003349 RID: 13129 RVA: 0x0014FC10 File Offset: 0x0014DE10
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oO0O0.oOooo.().Items.Add("内部数据源");
			try
			{
				foreach (object obj in O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.o_o_oOo_O_._.()].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (!dataRow.IsNull("Name") && Operators.CompareString(Conversions.ToString(dataRow["Name"]), "", true) > 0)
					{
						this.oO0O0.oOooo.().Items.Add(Conversions.ToString(dataRow["Name"]));
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			this.oO0O0.oOooo.().SelectedIndex = 0;
		}

		// Token: 0x0600334A RID: 13130 RVA: 0x0014FCE8 File Offset: 0x0014DEE8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (Operators.CompareString(this.oO0O0.oOooo.().Text, "", true) > 0)
			{
				this.oO0O0.oOooo.().Text = this.oO0O0.oOooo.().Text.Trim(new char[]
				{
					' ',
					'\r',
					'\n'
				});
			}
			if (!this.oO0O0.oOooo.().Text.ToLower().StartsWith("select") && !this.oO0O0.oOooo.().Text.ToLower().StartsWith("transform") && !this.oO0O0.oOooo.().Text.ToLower().StartsWith("exec"))
			{
				SQLCommand sqlcommand = new SQLCommand();
				if (this.oO0O0.oOooo.().SelectedIndex > 0)
				{
					sqlcommand.ConnectionName = this.oO0O0.oOooo.().SelectedItem.ToString();
				}
				sqlcommand.CommandText = this.oO0O0.oOooo.().Text;
				sqlcommand.ExecuteNonQuery();
				return;
			}
			if (this.oO0O0.oOooo.().SelectedIndex == 0)
			{
				new O\u3000\u3002\u3002\u3000\u3000O\u3000O\u3000(O00O0_oo_.O_._0o_Oo0.(), this.oO0O0.oOooo.().Text, null).ShowDialog();
				return;
			}
			OleDbConnection a_ = null;
			OO00OOO a_2 = null;
			if (O00O0_oo_.O.o0o_.().ContainsKey(this.oO0O0.oOooo.().Text))
			{
				a_ = O00O0_oo_.O.o0o_.()[this.oO0O0.oOooo.().Text];
			}
			else
			{
				a_2 = O00O0_oo_.oo___O0OO.0.()[this.oO0O0.oOooo.().Text];
			}
			new O\u3000\u3002\u3002\u3000\u3000O\u3000O\u3000(a_, this.oO0O0.oOooo.().Text, a_2).ShowDialog();
		}

		// Token: 0x0600334B RID: 13131 RVA: 0x0014FE5F File Offset: 0x0014E05F
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x040014B8 RID: 5304
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040014B9 RID: 5305
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x040014BA RID: 5306
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040014BB RID: 5307
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040014BC RID: 5308
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040014BD RID: 5309
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040014BE RID: 5310
		[CompilerGenerated]
		private O__OO_OOO_ <<EMPTY_NAME>>;
	}
}
