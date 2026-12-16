using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Foxtable.Syscmd;
using Foxtable.WinForm;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000382 RID: 898
	[DesignerGenerated]
	internal partial class O\u3002\u3000\u3000\u3002\u3000\u3002 : System.Windows.Forms.Form
	{
		// Token: 0x0600397C RID: 14716 RVA: 0x0018D7D4 File Offset: 0x0018B9D4
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			if (A_0 && this.O.__oOo. != null)
			{
				this.O.__oOo..Dispose();
			}
			base.Dispose(A_0);
		}

		// Token: 0x0600397D RID: 14717 RVA: 0x0018D7F4 File Offset: 0x0018B9F4
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o000_O__.0.(new C1Button());
			this.oo0o_.00_O_.(new C1Button());
			this.OOo_0_o.0__o__.(new C1Button());
			this.o_o.O0000oo__.(new C1Button());
			this.o0.oOOOoOOOoo.(new C1Button());
			this.O0_0o.oOOO_.(new System.Windows.Forms.ListBox());
			this.O.o_0_.(new C1Button());
			this.O0_0o.oOOO_.(new O00o_o());
			((ISupportInitialize)this.O._0oO_oo.()).BeginInit();
			((ISupportInitialize)this.o0OoO0O.0OOOo.()).BeginInit();
			((ISupportInitialize)this.oO0O._O.()).BeginInit();
			((ISupportInitialize)this.oo.O_0OO00.()).BeginInit();
			((ISupportInitialize)this.oooo_o_.__.()).BeginInit();
			((ISupportInitialize)this.o0oOO.oooO_oOo.()).BeginInit();
			base.SuspendLayout();
			this.O._0oO_oo.().Location = new Point(348, 401);
			this.O._0oO_oo.().Name = "btnClose";
			this.O._0oO_oo.().Size = new Size(75, 23);
			this.O._0oO_oo.().TabIndex = 19;
			this.O._0oO_oo.().Text = "关闭";
			this.O._0oO_oo.().UseVisualStyleBackColor = true;
			this.o0OoO0O.0OOOo.().Location = new Point(348, 105);
			this.o0OoO0O.0OOOo.().Name = "btnRename";
			this.o0OoO0O.0OOOo.().Size = new Size(75, 23);
			this.o0OoO0O.0OOOo.().TabIndex = 18;
			this.o0OoO0O.0OOOo.().Text = "重命名";
			this.o0OoO0O.0OOOo.().UseVisualStyleBackColor = true;
			this.oO0O._O.().Location = new Point(348, 74);
			this.oO0O._O.().Name = "btnDelete";
			this.oO0O._O.().Size = new Size(75, 23);
			this.oO0O._O.().TabIndex = 17;
			this.oO0O._O.().Text = "删除";
			this.oO0O._O.().UseVisualStyleBackColor = true;
			this.oo.O_0OO00.().Location = new Point(348, 43);
			this.oo.O_0OO00.().Name = "btnEdit";
			this.oo.O_0OO00.().Size = new Size(75, 23);
			this.oo.O_0OO00.().TabIndex = 16;
			this.oo.O_0OO00.().Text = "编辑";
			this.oo.O_0OO00.().UseVisualStyleBackColor = true;
			this.oooo_o_.__.().Location = new Point(348, 12);
			this.oooo_o_.__.().Name = "btnAdd";
			this.oooo_o_.__.().Size = new Size(75, 23);
			this.oooo_o_.__.().TabIndex = 15;
			this.oooo_o_.__.().Text = "增加";
			this.oooo_o_.__.().UseVisualStyleBackColor = true;
			this.o000_O__.0.().DrawMode = DrawMode.OwnerDrawFixed;
			this.o000_O__.0.().FormattingEnabled = true;
			this.o000_O__.0.().IntegralHeight = false;
			this.o000_O__.0.().ItemHeight = 15;
			this.o000_O__.0.().Location = new Point(14, 12);
			this.o000_O__.0.().Name = "lstTables";
			this.o000_O__.0.().Size = new Size(315, 412);
			this.o000_O__.0.().TabIndex = 14;
			this.o0oOO.oooO_oOo.().Location = new Point(348, 136);
			this.o0oOO.oooO_oOo.().Name = "btnFilter";
			this.o0oOO.oooO_oOo.().Size = new Size(75, 23);
			this.o0oOO.oooO_oOo.().TabIndex = 21;
			this.o0oOO.oooO_oOo.().Text = "查找";
			this.o0oOO.oooO_oOo.().UseVisualStyleBackColor = true;
			this.o000_O__.0.().OOOOO_0_.o__.(500);
			this.o000_O__.0.().Location = new Point(14, 435);
			this.o000_O__.0.().Name = "SearchBox1";
			this.o000_O__.0.().Size = new Size(315, 24);
			this.o000_O__.0.().TabIndex = 20;
			this.o000_O__.0.().Visible = false;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(436, 436);
			base.Controls.Add(this.o0oOO.oooO_oOo.());
			base.Controls.Add(this.o000_O__.0.());
			base.Controls.Add(this.O._0oO_oo.());
			base.Controls.Add(this.o0OoO0O.0OOOo.());
			base.Controls.Add(this.oO0O._O.());
			base.Controls.Add(this.oo.O_0OO00.());
			base.Controls.Add(this.oooo_o_.__.());
			base.Controls.Add(this.o000_O__.0.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o.o0O.0.OO.";
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "外部表管理";
			((ISupportInitialize)this.O._0oO_oo.()).EndInit();
			((ISupportInitialize)this.o0OoO0O.0OOOo.()).EndInit();
			((ISupportInitialize)this.oO0O._O.()).EndInit();
			((ISupportInitialize)this.oo.O_0OO00.()).EndInit();
			((ISupportInitialize)this.oooo_o_.__.()).EndInit();
			((ISupportInitialize)this.o0oOO.oooO_oOo.()).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x0600397E RID: 14718 RVA: 0x0018DD1D File Offset: 0x0018BF1D
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0_0o.oOOO_.;
		}

		// Token: 0x0600397F RID: 14719 RVA: 0x0018DD28 File Offset: 0x0018BF28
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.Oo0ooO.o.);
			C1Button o0_0o.oOOO_. = this.O0_0o.oOOO_.;
			if (o0_0o.oOOO_. != null)
			{
				o0_0o.oOOO_..Click -= value;
			}
			this.O0_0o.oOOO_. = A_0;
			o0_0o.oOOO_. = this.O0_0o.oOOO_.;
			if (o0_0o.oOOO_. != null)
			{
				o0_0o.oOOO_..Click += value;
			}
		}

		// Token: 0x06003980 RID: 14720 RVA: 0x0018DD6B File Offset: 0x0018BF6B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O.OO0.;
		}

		// Token: 0x06003981 RID: 14721 RVA: 0x0018DD74 File Offset: 0x0018BF74
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oo.O_0OO00.);
			C1Button o.OO0. = this.O.OO0.;
			if (o.OO0. != null)
			{
				o.OO0..Click -= value;
			}
			this.O.OO0. = A_0;
			o.OO0. = this.O.OO0.;
			if (o.OO0. != null)
			{
				o.OO0..Click += value;
			}
		}

		// Token: 0x06003982 RID: 14722 RVA: 0x0018DDB7 File Offset: 0x0018BFB7
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O__0.ooO_.;
		}

		// Token: 0x06003983 RID: 14723 RVA: 0x0018DDC0 File Offset: 0x0018BFC0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.Oo000o_0.00o_o.);
			C1Button o__0.ooO_. = this.O__0.ooO_.;
			if (o__0.ooO_. != null)
			{
				o__0.ooO_..Click -= value;
			}
			this.O__0.ooO_. = A_0;
			o__0.ooO_. = this.O__0.ooO_.;
			if (o__0.ooO_. != null)
			{
				o__0.ooO_..Click += value;
			}
		}

		// Token: 0x06003984 RID: 14724 RVA: 0x0018DE03 File Offset: 0x0018C003
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0_o0OO0oo.O.;
		}

		// Token: 0x06003985 RID: 14725 RVA: 0x0018DE0C File Offset: 0x0018C00C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O_OOo0__._0_.);
			C1Button c1Button = this.o0_o0OO0oo.O.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o0_o0OO0oo.O. = A_0;
			c1Button = this.o0_o0OO0oo.O.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003986 RID: 14726 RVA: 0x0018DE4F File Offset: 0x0018C04F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oo0o_.00_O_.;
		}

		// Token: 0x06003987 RID: 14727 RVA: 0x0018DE58 File Offset: 0x0018C058
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oOO_OOo_._.);
			C1Button c1Button = this.oo0o_.00_O_.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oo0o_.00_O_. = A_0;
			c1Button = this.oo0o_.00_O_.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003988 RID: 14728 RVA: 0x0018DE9B File Offset: 0x0018C09B
		[CompilerGenerated]
		internal virtual System.Windows.Forms.ListBox <<EMPTY_NAME>>()
		{
			return this.O.__oOo.;
		}

		// Token: 0x06003989 RID: 14729 RVA: 0x0018DEA4 File Offset: 0x0018C0A4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(System.Windows.Forms.ListBox A_0)
		{
			DrawItemEventHandler value = new DrawItemEventHandler(this.o000_O__.0.);
			System.Windows.Forms.ListBox o.__oOo. = this.O.__oOo.;
			if (o.__oOo. != null)
			{
				o.__oOo..DrawItem -= value;
			}
			this.O.__oOo. = A_0;
			o.__oOo. = this.O.__oOo.;
			if (o.__oOo. != null)
			{
				o.__oOo..DrawItem += value;
			}
		}

		// Token: 0x0600398A RID: 14730 RVA: 0x0018DEE7 File Offset: 0x0018C0E7
		[CompilerGenerated]
		internal virtual O00o_o <<EMPTY_NAME>>()
		{
			return this.O.__oOo.;
		}

		// Token: 0x0600398B RID: 14731 RVA: 0x0018DEF0 File Offset: 0x0018C0F0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(O00o_o A_0)
		{
			EventHandler a_ = new EventHandler(this.o000_O__.0.);
			O00o_o o.__oOo. = this.O.__oOo.;
			if (o.__oOo. != null)
			{
				o.__oOo..OOOOO_0_.o__.(a_);
			}
			this.O.__oOo. = A_0;
			o.__oOo. = this.O.__oOo.;
			if (o.__oOo. != null)
			{
				o.__oOo..O.0o00O0_0OO0_.(a_);
			}
		}

		// Token: 0x0600398C RID: 14732 RVA: 0x0018DF33 File Offset: 0x0018C133
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_0_O_o_.00O.;
		}

		// Token: 0x0600398D RID: 14733 RVA: 0x0018DF3C File Offset: 0x0018C13C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oO00OO0.o.);
			C1Button c1Button = this.o_0_O_o_.00O.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o_0_O_o_.00O. = A_0;
			c1Button = this.o_0_O_o_.00O.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x0600398E RID: 14734 RVA: 0x0018DF80 File Offset: 0x0018C180
		public O\u3002\u3000\u3000\u3002\u3000\u3002()
		{
			base.Load += this.Oo.O_00.;
			base.FormClosed += this.oO0O._O.;
			this.o000_O__.0.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x0600398F RID: 14735 RVA: 0x0018DFD4 File Offset: 0x0018C1D4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o000_O__.0.().DataSource = new DataView(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.OoOoooO.oooO0o.()], "[Type] = " + Conversions.ToString(0), "", DataViewRowState.CurrentRows);
			this.o000_O__.0.().DisplayMember = "Name";
		}

		// Token: 0x06003990 RID: 14736 RVA: 0x0018E02C File Offset: 0x0018C22C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (Foxtable.Syscmd.Table.oO00.o0.())
			{
				if (this.o000_O__.0.().Visible && Operators.CompareString(this.o000_O__.0.().Text, "", true) > 0)
				{
					this.o000_O__.0.().Text = "";
					this.o000_O__.0.().OO0o0O.0oO.(EventArgs.Empty);
				}
				int count = this.o000_O__.0.().Items.Count;
				DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.OoOoooO.oooO0o.()].NewRow();
				dataRow["Type"] = OtherTableTypeEnum.Table;
				new O\u3000\u3000\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3002(dataRow).ShowDialog();
				if (this.o000_O__.0.().Items.Count > count)
				{
					this.o000_O__.0.().SelectedIndex = this.o000_O__.0.().Items.Count - 1;
					OO_00oOO.MainTable = OO_00oOO.Tables[dataRow["Name"].ToString()];
				}
			}
		}

		// Token: 0x06003991 RID: 14737 RVA: 0x0018E120 File Offset: 0x0018C320
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o000_O__.0.().SelectedItem != null)
			{
				DataRowView dataRowView = (DataRowView)this.o000_O__.0.().SelectedItem;
				string text = Conversions.ToString(dataRowView["Name"]);
				if (OooOOoOOo.OoO_0_OoO_._.(text))
				{
					try
					{
						IEnumerator<Foxtable.WinForm.Form> enumerator = OO_00oOO.Forms.GetEnumerator();
						while (enumerator.MoveNext())
						{
							if (Operators.CompareString(enumerator.Current.TableName, text, true) == 0)
							{
								MessageBox.Show("请在删除表之前，先删除此表的窗口！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
								return;
							}
						}
					}
					finally
					{
						IEnumerator<Foxtable.WinForm.Form> enumerator;
						if (enumerator != null)
						{
							enumerator.Dispose();
						}
					}
					if (O00O0_oo_.o0._OO.().Tables.Contains(text))
					{
						OO_00oOO.DataTables.oO._Oo.(text, true);
						return;
					}
					dataRowView.Row.Delete();
					OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.OoOoooO.oooO0o.()], true);
					OO_00oOO.DataTables.oO._Oo.(text);
				}
			}
		}

		// Token: 0x06003992 RID: 14738 RVA: 0x0018E218 File Offset: 0x0018C418
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.Close();
		}

		// Token: 0x06003993 RID: 14739 RVA: 0x0018E220 File Offset: 0x0018C420
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o000_O__.0.().SelectedItem != null)
			{
				DataRow row = ((DataRowView)this.o000_O__.0.().SelectedItem).Row;
				if (OooOOoOOo.OoO_0_OoO_._.(row["Name"].ToString()))
				{
					new O\u3000\u3000\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3002(row).ShowDialog();
				}
			}
		}

		// Token: 0x06003994 RID: 14740 RVA: 0x0018E274 File Offset: 0x0018C474
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o000_O__.0.().SelectedItem != null)
			{
				DataRow row = ((DataRowView)this.o000_O__.0.().SelectedItem).Row;
				string text = row["Name"].ToString();
				if (OooOOoOOo.OoO_0_OoO_._.(text))
				{
					if (OO_00oOO.DataTables.Contains(text))
					{
						Foxtable.Syscmd.Table.Oo.o_0O_.(OO_00oOO.DataTables[text]);
						return;
					}
					o\u3000\u3002\u3002\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3002 o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u = new o\u3000\u3002\u3002\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3002(text, "");
					if (o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.ShowDialog() == DialogResult.OK)
					{
						row["Name"] = o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.o__O_.0.();
						Foxtable.Syscmd.Table.Oo.o_0O_.(text, o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.o__O_.0.());
						OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.OoOoooO.oooO0o.()], true);
					}
				}
			}
		}

		// Token: 0x06003995 RID: 14741 RVA: 0x0018E32A File Offset: 0x0018C52A
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x06003996 RID: 14742 RVA: 0x0018E33C File Offset: 0x0018C53C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (!this.o000_O__.0.().Visible)
			{
				this.a = base.Height;
				base.Height = this.o000_O__.0.().Bottom + 44;
				this.o000_O__.0.().Visible = true;
				this.o000_O__.0.().o0O_O._.().Select();
				return;
			}
			base.Height = this.a;
			this.o000_O__.0.().Visible = false;
			this.o000_O__.0.().Text = "";
		}

		// Token: 0x06003997 RID: 14743 RVA: 0x0018E3BC File Offset: 0x0018C5BC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			DataView dataView = this.o000_O__.0.().DataSource as DataView;
			if (string.IsNullOrWhiteSpace(this.o000_O__.0.().Text))
			{
				dataView.RowFilter = "[Type] = " + Conversions.ToString(0);
				return;
			}
			dataView.RowFilter = "name like '%" + this.o000_O__.0.().Text.Trim() + "%' And [Type] = " + Conversions.ToString(0);
		}

		// Token: 0x06003998 RID: 14744 RVA: 0x0018E430 File Offset: 0x0018C630
		private void <<EMPTY_NAME>>(object A_0, DrawItemEventArgs A_1)
		{
			if (A_1.Index >= 0)
			{
				A_1.DrawBackground();
				A_1.DrawFocusRectangle();
				A_1.Graphics.DrawString(((DataRowView)this.o000_O__.0.().Items[A_1.Index])[this.o000_O__.0.().DisplayMember].ToString(), A_1.Font, new SolidBrush(A_1.ForeColor), A_1.Bounds, StringFormat.GenericDefault);
			}
		}

		// Token: 0x040017D1 RID: 6097
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040017D2 RID: 6098
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017D3 RID: 6099
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017D4 RID: 6100
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017D5 RID: 6101
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017D6 RID: 6102
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017D7 RID: 6103
		[CompilerGenerated]
		private System.Windows.Forms.ListBox <<EMPTY_NAME>>;

		// Token: 0x040017D8 RID: 6104
		[CompilerGenerated]
		private O00o_o <<EMPTY_NAME>>;

		// Token: 0x040017D9 RID: 6105
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017DA RID: 6106
		private int a;
	}
}
