using System;
using System.Collections.Generic;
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
	// Token: 0x0200038F RID: 911
	[DesignerGenerated]
	internal partial class o\u3000\u3000\u3000\u3000\u3000\u3000O : Form
	{
		// Token: 0x06003B79 RID: 15225 RVA: 0x001AEB12 File Offset: 0x001ACD12
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			if (A_0 && this.oO0_._0oo_. != null)
			{
				this.oO0_._0oo_..Dispose();
			}
			base.Dispose(A_0);
		}

		// Token: 0x06003B7A RID: 15226 RVA: 0x001AEB34 File Offset: 0x001ACD34
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.oO0_._0oo_.(new ListBox());
			this.O0O.__ooO.(new C1Button());
			this.o0_o0.000_O.(new C1Button());
			this.ooOOO0_O.__.(new C1Button());
			this.o0o_.0.(new C1Button());
			this.OOoo__.o.(new C1Button());
			base.SuspendLayout();
			this.ooOOO0_O.__.().FormattingEnabled = true;
			this.ooOOO0_O.__.().ItemHeight = 12;
			this.ooOOO0_O.__.().Location = new Point(14, 16);
			this.ooOOO0_O.__.().Name = "DataSourceList";
			this.ooOOO0_O.__.().Size = new Size(222, 280);
			this.ooOOO0_O.__.().TabIndex = 0;
			this.o_0.0_o_o_.().Location = new Point(255, 16);
			this.o_0.0_o_o_.().Name = "Add";
			this.o_0.0_o_o_.().Size = new Size(75, 23);
			this.o_0.0_o_o_.().TabIndex = 1;
			this.o_0.0_o_o_.().Text = "增加";
			this.o_0.0_o_o_.().UseVisualStyleBackColor = true;
			this.ooOOO0_O.__.().Location = new Point(255, 74);
			this.ooOOO0_O.__.().Name = "btnDelete";
			this.ooOOO0_O.__.().Size = new Size(75, 23);
			this.ooOOO0_O.__.().TabIndex = 3;
			this.ooOOO0_O.__.().Text = "删除";
			this.ooOOO0_O.__.().UseVisualStyleBackColor = true;
			this.o0_0.O.().Location = new Point(255, 273);
			this.o0_0.O.().Name = "btnClose";
			this.o0_0.O.().Size = new Size(75, 23);
			this.o0_0.O.().TabIndex = 5;
			this.o0_0.O.().Text = "关闭";
			this.o0_0.O.().UseVisualStyleBackColor = true;
			this.o0_o0.000_O.().Location = new Point(255, 45);
			this.o0_o0.000_O.().Name = "btnEdit";
			this.o0_o0.000_O.().Size = new Size(75, 23);
			this.o0_o0.000_O.().TabIndex = 2;
			this.o0_o0.000_O.().Text = "设置";
			this.o0_o0.000_O.().UseVisualStyleBackColor = true;
			this.OOoo__.o.().Location = new Point(255, 103);
			this.OOoo__.o.().Name = "Button1";
			this.OOoo__.o.().Size = new Size(75, 23);
			this.OOoo__.o.().TabIndex = 4;
			this.OOoo__.o.().Text = "预览";
			this.OOoo__.o.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(342, 311);
			base.Controls.Add(this.OOoo__.o.());
			base.Controls.Add(this.o0_o0.000_O.());
			base.Controls.Add(this.o0_0.O.());
			base.Controls.Add(this.ooOOO0_O.__.());
			base.Controls.Add(this.o_0.0_o_o_.());
			base.Controls.Add(this.ooOOO0_O.__.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "Oo.....O";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "外部数据源";
			base.ResumeLayout(false);
		}

		// Token: 0x06003B7B RID: 15227 RVA: 0x001AEEBC File Offset: 0x001AD0BC
		[CompilerGenerated]
		internal virtual ListBox <<EMPTY_NAME>>()
		{
			return this.oO0_._0oo_.;
		}

		// Token: 0x06003B7C RID: 15228 RVA: 0x001AEEC4 File Offset: 0x001AD0C4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ListBox A_0)
		{
			this.oO0_._0oo_. = A_0;
		}

		// Token: 0x06003B7D RID: 15229 RVA: 0x001AEECD File Offset: 0x001AD0CD
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oO0_._0oo_.;
		}

		// Token: 0x06003B7E RID: 15230 RVA: 0x001AEED8 File Offset: 0x001AD0D8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o_0.0_o_o_.);
			C1Button c1Button = this.oO0_._0oo_.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oO0_._0oo_. = A_0;
			c1Button = this.oO0_._0oo_.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003B7F RID: 15231 RVA: 0x001AEF1B File Offset: 0x001AD11B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0.o_o0.;
		}

		// Token: 0x06003B80 RID: 15232 RVA: 0x001AEF24 File Offset: 0x001AD124
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o0_0.O.);
			C1Button c1Button = this.o0.o_o0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o0.o_o0. = A_0;
			c1Button = this.o0.o_o0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003B81 RID: 15233 RVA: 0x001AEF67 File Offset: 0x001AD167
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oo0O0.o__o_O.;
		}

		// Token: 0x06003B82 RID: 15234 RVA: 0x001AEF70 File Offset: 0x001AD170
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O.0oo0_O.);
			C1Button c1Button = this.oo0O0.o__o_O.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oo0O0.o__o_O. = A_0;
			c1Button = this.oo0O0.o__o_O.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003B83 RID: 15235 RVA: 0x001AEFB3 File Offset: 0x001AD1B3
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o.oOo.;
		}

		// Token: 0x06003B84 RID: 15236 RVA: 0x001AEFBC File Offset: 0x001AD1BC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O0O_.o.);
			C1Button c1Button = this.o.oOo.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o.oOo. = A_0;
			c1Button = this.o.oOo.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003B85 RID: 15237 RVA: 0x001AEFFF File Offset: 0x001AD1FF
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0__.oO.;
		}

		// Token: 0x06003B86 RID: 15238 RVA: 0x001AF008 File Offset: 0x001AD208
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o0O0O.O.);
			C1Button o0__.oO. = this.O0__.oO.;
			if (o0__.oO. != null)
			{
				o0__.oO..Click -= value;
			}
			this.O0__.oO. = A_0;
			o0__.oO. = this.O0__.oO.;
			if (o0__.oO. != null)
			{
				o0__.oO..Click += value;
			}
		}

		// Token: 0x06003B87 RID: 15239 RVA: 0x001AF04B File Offset: 0x001AD24B
		public o\u3000\u3000\u3000\u3000\u3000\u3000O()
		{
			base.Load += this.O_ooo_0.0.;
			this.ooOOO0_O.__.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x06003B88 RID: 15240 RVA: 0x001AF080 File Offset: 0x001AD280
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.ooOOO0_O.__.().DataSource = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.o_o_oOo_O_._.()];
			this.ooOOO0_O.__.().DisplayMember = "Name";
		}

		// Token: 0x06003B89 RID: 15241 RVA: 0x001AF0B1 File Offset: 0x001AD2B1
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.Close();
		}

		// Token: 0x06003B8A RID: 15242 RVA: 0x001AF0BC File Offset: 0x001AD2BC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.ooOOO0_O.__.().SelectedItem != null)
			{
				DataRow row = ((DataRowView)this.ooOOO0_O.__.().SelectedItem).Row;
				string right = Conversions.ToString(row["Name"]);
				bool flag;
				try
				{
					IEnumerator<DataTable> enumerator = OO_00oOO.DataTables.GetEnumerator();
					while (enumerator.MoveNext())
					{
						if (Operators.CompareString(enumerator.Current.ConnectionName, right, true) == 0)
						{
							flag = true;
							break;
						}
					}
				}
				finally
				{
					IEnumerator<DataTable> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
				if (row.GetChildRows("OuterDataSource").Length > 0)
				{
					flag = true;
				}
				if (flag)
				{
					MessageBox.Show("请在删除该数据源之前，先删除来自该数据源的外部表！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				if (OO_00oOO.Connections.Contains(Conversions.ToString(row["Name"])))
				{
					OO_00oOO.Connections.Delete(Conversions.ToString(row["Name"]));
				}
				((DataRowView)this.ooOOO0_O.__.().SelectedItem).Delete();
				OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.o_o_oOo_O_._.()], true);
			}
		}

		// Token: 0x06003B8B RID: 15243 RVA: 0x001AF1D8 File Offset: 0x001AD3D8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (new O\u3000\u3000\u3000o\u3000(null)
			{
				Location = new Point(base.Left + 60, base.Top + 60),
				Text = "新建数据源"
			}.ShowDialog() == DialogResult.OK)
			{
				this.ooOOO0_O.__.().SelectedIndex = this.ooOOO0_O.__.().Items.Count - 1;
			}
		}

		// Token: 0x06003B8C RID: 15244 RVA: 0x001AF238 File Offset: 0x001AD438
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.ooOOO0_O.__.().SelectedItem != null)
			{
				DataRow row = ((DataRowView)this.ooOOO0_O.__.().SelectedItem).Row;
				try
				{
					IEnumerator<DataTable> enumerator = OO_00oOO.DataTables.GetEnumerator();
					while (enumerator.MoveNext())
					{
						if (Operators.CompareString(enumerator.Current.ConnectionName, Conversions.ToString(row["Name"]), true) == 0)
						{
							if (MessageBox.Show("因为已经载入该数据源中的表，修改数据源的设置会带来不可预知的后果，建议删除所有来自该数据源中的外部表，然后再修改该数据源；如果一定要现在修改，那么必须保证修改后的数据源包括所有已经加载的外部表，且表结构完全相同！\n确定要修改数据源吗?", "警告", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.No)
							{
								return;
							}
							break;
						}
					}
				}
				finally
				{
					IEnumerator<DataTable> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
				O\u3000\u3000\u3000o\u3000 o_u3000_u3000_u3000o_u = new O\u3000\u3000\u3000o\u3000(row);
				o_u3000_u3000_u3000o_u.Text = o_u3000_u3000_u3000o_u.Text + " - " + Conversions.ToString(row["Name"]);
				o_u3000_u3000_u3000o_u.O._00O0.().Value = o__Oo__OOO0_.oo00__O0_._oO.(Conversions.ToString(row["ConnectionString"]), O00O0_oo_.O.oO__o.(), o0oO0O0_0__.o_o_oOo_O_._.());
				o_u3000_u3000_u3000o_u.Location = new Point(base.Left + 60, base.Top + 60);
				o_u3000_u3000_u3000o_u.ShowDialog();
				if (o_u3000_u3000_u3000o_u.o_0.00_o_O0.)
				{
					this.oO0_._0oo_. = true;
				}
			}
		}

		// Token: 0x06003B8D RID: 15245 RVA: 0x001AF364 File Offset: 0x001AD564
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.ooOOO0_O.__.().SelectedIndex >= 0)
			{
				DataRow row = ((DataRowView)this.ooOOO0_O.__.().SelectedItem).Row;
				if (!row.IsNull("ConnectionString"))
				{
					string text = o__Oo__OOO0_.oo00__O0_._oO.(Conversions.ToString(row["ConnectionString"]), O00O0_oo_.O.oO__o.(), o0oO0O0_0__.o_o_oOo_O_._.());
					o\u3000\u30020 o_u3000_u;
					if (text.Trim().StartsWith("http://", StringComparison.OrdinalIgnoreCase) || text.Trim().StartsWith("https://", StringComparison.OrdinalIgnoreCase))
					{
						OO00OOO a_ = new OO00OOO(text);
						o_u3000_u = new o\u3000\u30020(null, a_, ((DataRowView)this.ooOOO0_O.__.().SelectedItem)["Name"].ToString());
					}
					else
					{
						OleDbConnection a_2 = new OleDbConnection(text);
						o_u3000_u = new o\u3000\u30020(a_2, null, ((DataRowView)this.ooOOO0_O.__.().SelectedItem)["Name"].ToString());
					}
					o_u3000_u.O000.o_o_O.();
					if (o_u3000_u.o_0_.O__.)
					{
						this.oO0_._0oo_. = true;
					}
				}
			}
		}

		// Token: 0x04001873 RID: 6259
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001874 RID: 6260
		[CompilerGenerated]
		private ListBox <<EMPTY_NAME>>;

		// Token: 0x04001875 RID: 6261
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001876 RID: 6262
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001877 RID: 6263
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001878 RID: 6264
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001879 RID: 6265
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400187A RID: 6266
		internal bool <<EMPTY_NAME>>;
	}
}
