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
	// Token: 0x0200037F RID: 895
	[DesignerGenerated]
	internal partial class o\u3000\u3000\u3000\u3000\u3000\u3000O : Form
	{
		// Token: 0x0600390B RID: 14603 RVA: 0x001893EA File Offset: 0x001875EA
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			if (A_0 && this.oO0_._0oo_. != null)
			{
				this.oO0_._0oo_..Dispose();
			}
			base.Dispose(A_0);
		}

		// Token: 0x0600390C RID: 14604 RVA: 0x0018940C File Offset: 0x0018760C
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

		// Token: 0x0600390D RID: 14605 RVA: 0x00189794 File Offset: 0x00187994
		[CompilerGenerated]
		internal virtual ListBox <<EMPTY_NAME>>()
		{
			return this.oO0_._0oo_.;
		}

		// Token: 0x0600390E RID: 14606 RVA: 0x0018979C File Offset: 0x0018799C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ListBox A_0)
		{
			this.oO0_._0oo_. = A_0;
		}

		// Token: 0x0600390F RID: 14607 RVA: 0x001897A5 File Offset: 0x001879A5
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oO0_._0oo_.;
		}

		// Token: 0x06003910 RID: 14608 RVA: 0x001897B0 File Offset: 0x001879B0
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

		// Token: 0x06003911 RID: 14609 RVA: 0x001897F3 File Offset: 0x001879F3
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0.o_o0.;
		}

		// Token: 0x06003912 RID: 14610 RVA: 0x001897FC File Offset: 0x001879FC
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

		// Token: 0x06003913 RID: 14611 RVA: 0x0018983F File Offset: 0x00187A3F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oo0O0.o__o_O.;
		}

		// Token: 0x06003914 RID: 14612 RVA: 0x00189848 File Offset: 0x00187A48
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

		// Token: 0x06003915 RID: 14613 RVA: 0x0018988B File Offset: 0x00187A8B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o.oOo.;
		}

		// Token: 0x06003916 RID: 14614 RVA: 0x00189894 File Offset: 0x00187A94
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

		// Token: 0x06003917 RID: 14615 RVA: 0x001898D7 File Offset: 0x00187AD7
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0__.oO.;
		}

		// Token: 0x06003918 RID: 14616 RVA: 0x001898E0 File Offset: 0x00187AE0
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

		// Token: 0x06003919 RID: 14617 RVA: 0x00189923 File Offset: 0x00187B23
		public o\u3000\u3000\u3000\u3000\u3000\u3000O()
		{
			base.Load += this.O_ooo_0.0.;
			this.ooOOO0_O.__.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x0600391A RID: 14618 RVA: 0x00189958 File Offset: 0x00187B58
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.ooOOO0_O.__.().DataSource = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.o_o_oOo_O_._.()];
			this.ooOOO0_O.__.().DisplayMember = "Name";
		}

		// Token: 0x0600391B RID: 14619 RVA: 0x00189989 File Offset: 0x00187B89
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.Close();
		}

		// Token: 0x0600391C RID: 14620 RVA: 0x00189994 File Offset: 0x00187B94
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

		// Token: 0x0600391D RID: 14621 RVA: 0x00189AB0 File Offset: 0x00187CB0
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

		// Token: 0x0600391E RID: 14622 RVA: 0x00189B10 File Offset: 0x00187D10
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

		// Token: 0x0600391F RID: 14623 RVA: 0x00189C3C File Offset: 0x00187E3C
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

		// Token: 0x0400179A RID: 6042
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400179B RID: 6043
		[CompilerGenerated]
		private ListBox <<EMPTY_NAME>>;

		// Token: 0x0400179C RID: 6044
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400179D RID: 6045
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400179E RID: 6046
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400179F RID: 6047
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017A0 RID: 6048
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017A1 RID: 6049
		internal bool <<EMPTY_NAME>>;
	}
}
