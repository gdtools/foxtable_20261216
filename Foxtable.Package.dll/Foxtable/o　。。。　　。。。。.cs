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
	// Token: 0x02000385 RID: 901
	[DesignerGenerated]
	internal partial class o\u3000\u3002\u3002\u3002\u3000\u3000\u3002\u3002\u3002\u3002 : System.Windows.Forms.Form
	{
		// Token: 0x060039BE RID: 14782 RVA: 0x0018F97E File Offset: 0x0018DB7E
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			if (A_0 && this.o0_OO.0. != null)
			{
				this.o0_OO.0..Dispose();
			}
			base.Dispose(A_0);
		}

		// Token: 0x060039BF RID: 14783 RVA: 0x0018F9A0 File Offset: 0x0018DBA0
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o0_OO.0. = new Container();
			this.OOo_.0.(new C1Button());
			this.O_Oo.oO0.(new C1Button());
			this.o_0o_._O0_o0O.(new C1Button());
			this.o___O._0O00_0_.(new C1Button());
			this.Ooo._0.(new C1Button());
			this.OOO0_.OoO0.(new System.Windows.Forms.ListBox());
			this.OOO0_.OoO0.(new ContextMenuStrip(this.o0_OO.0.));
			this.OOO0_.OoO0.(new ToolStripMenuItem());
			this.O0__.o0o0oO__0.(new ToolStripMenuItem());
			this.O__.Oo0__o_.(new C1Button());
			this.OOO0_.OoO0.(new O00o_o());
			((ISupportInitialize)this.oO.00oOOo_oO.()).BeginInit();
			((ISupportInitialize)this.O0oo.0oOoo.()).BeginInit();
			((ISupportInitialize)this.OO.OOO0o.()).BeginInit();
			((ISupportInitialize)this.o.__O0_.()).BeginInit();
			((ISupportInitialize)this.oO__._O00.()).BeginInit();
			this.OO.OOO0o.().SuspendLayout();
			((ISupportInitialize)this.oOO_O._.()).BeginInit();
			base.SuspendLayout();
			this.oO.00oOOo_oO.().Location = new Point(331, 416);
			this.oO.00oOOo_oO.().Name = "btnClose";
			this.oO.00oOOo_oO.().Size = new Size(75, 23);
			this.oO.00oOOo_oO.().TabIndex = 5;
			this.oO.00oOOo_oO.().Text = "关闭";
			this.oO.00oOOo_oO.().UseVisualStyleBackColor = true;
			this.O0oo.0oOoo.().Location = new Point(331, 102);
			this.O0oo.0oOoo.().Name = "btnRename";
			this.O0oo.0oOoo.().Size = new Size(75, 23);
			this.O0oo.0oOoo.().TabIndex = 4;
			this.O0oo.0oOoo.().Text = "重命名";
			this.O0oo.0oOoo.().UseVisualStyleBackColor = true;
			this.OO.OOO0o.().Location = new Point(331, 73);
			this.OO.OOO0o.().Name = "btnDelete";
			this.OO.OOO0o.().Size = new Size(75, 23);
			this.OO.OOO0o.().TabIndex = 3;
			this.OO.OOO0o.().Text = "删除";
			this.OO.OOO0o.().UseVisualStyleBackColor = true;
			this.o.__O0_.().Location = new Point(331, 44);
			this.o.__O0_.().Name = "btnEdit";
			this.o.__O0_.().Size = new Size(75, 23);
			this.o.__O0_.().TabIndex = 2;
			this.o.__O0_.().Text = "编辑";
			this.o.__O0_.().UseVisualStyleBackColor = true;
			this.oO__._O00.().Location = new Point(331, 15);
			this.oO__._O00.().Name = "btnAdd";
			this.oO__._O00.().Size = new Size(75, 23);
			this.oO__._O00.().TabIndex = 1;
			this.oO__._O00.().Text = "增加";
			this.oO__._O00.().UseVisualStyleBackColor = true;
			this.OO.OOO0o.().DrawMode = DrawMode.OwnerDrawFixed;
			this.OO.OOO0o.().FormattingEnabled = true;
			this.OO.OOO0o.().IntegralHeight = false;
			this.OO.OOO0o.().ItemHeight = 15;
			this.OO.OOO0o.().Location = new Point(12, 15);
			this.OO.OOO0o.().Name = "lstTables";
			this.OO.OOO0o.().Size = new Size(302, 424);
			this.OO.OOO0o.().TabIndex = 0;
			this.OO.OOO0o.().Items.AddRange(new ToolStripItem[]
			{
				this.OO.OOO0o.(),
				this.OO0o._o.()
			});
			this.OO.OOO0o.().Name = "ContextMenuStrip1";
			this.OO.OOO0o.().ShowImageMargin = false;
			this.OO.OOO0o.().Size = new Size(133, 48);
			this.OO.OOO0o.().Name = "JoinTableBuilder";
			this.OO.OOO0o.().Size = new Size(132, 22);
			this.OO.OOO0o.().Text = "查询表生成器...";
			this.OO0o._o.().Name = "SelectString";
			this.OO0o._o.().Size = new Size(132, 22);
			this.OO0o._o.().Text = "Select语句...";
			this.oOO_O._.().Location = new Point(331, 131);
			this.oOO_O._.().Name = "btnFilter";
			this.oOO_O._.().Size = new Size(75, 23);
			this.oOO_O._.().TabIndex = 22;
			this.oOO_O._.().Text = "查找";
			this.oOO_O._.().UseVisualStyleBackColor = true;
			this.OO.OOO0o.().OOOOO_0_.o__.(500);
			this.OO.OOO0o.().Location = new Point(12, 450);
			this.OO.OOO0o.().Name = "SearchBox1";
			this.OO.OOO0o.().Size = new Size(302, 24);
			this.OO.OOO0o.().TabIndex = 21;
			this.OO.OOO0o.().Visible = false;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(418, 455);
			base.Controls.Add(this.oOO_O._.());
			base.Controls.Add(this.OO.OOO0o.());
			base.Controls.Add(this.OO.OOO0o.());
			base.Controls.Add(this.O0oo.0oOoo.());
			base.Controls.Add(this.OO.OOO0o.());
			base.Controls.Add(this.oO.00oOOo_oO.());
			base.Controls.Add(this.o.__O0_.());
			base.Controls.Add(this.oO__._O00.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o0.o0_o0.";
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "查询表管理";
			((ISupportInitialize)this.oO.00oOOo_oO.()).EndInit();
			((ISupportInitialize)this.O0oo.0oOoo.()).EndInit();
			((ISupportInitialize)this.OO.OOO0o.()).EndInit();
			((ISupportInitialize)this.o.__O0_.()).EndInit();
			((ISupportInitialize)this.oO__._O00.()).EndInit();
			this.OO.OOO0o.().ResumeLayout(false);
			((ISupportInitialize)this.oOO_O._.()).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x060039C0 RID: 14784 RVA: 0x0018FFD5 File Offset: 0x0018E1D5
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OOO0_.OoO0.;
		}

		// Token: 0x060039C1 RID: 14785 RVA: 0x0018FFE0 File Offset: 0x0018E1E0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o.OO00_.);
			C1Button ooo0_.OoO0. = this.OOO0_.OoO0.;
			if (ooo0_.OoO0. != null)
			{
				ooo0_.OoO0..Click -= value;
			}
			this.OOO0_.OoO0. = A_0;
			ooo0_.OoO0. = this.OOO0_.OoO0.;
			if (ooo0_.OoO0. != null)
			{
				ooo0_.OoO0..Click += value;
			}
		}

		// Token: 0x060039C2 RID: 14786 RVA: 0x00190023 File Offset: 0x0018E223
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.ooo_O.o_.;
		}

		// Token: 0x060039C3 RID: 14787 RVA: 0x0019002C File Offset: 0x0018E22C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O.O_O0_.);
			C1Button c1Button = this.ooo_O.o_.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.ooo_O.o_. = A_0;
			c1Button = this.ooo_O.o_.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060039C4 RID: 14788 RVA: 0x0019006F File Offset: 0x0018E26F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0_0.o_o00.;
		}

		// Token: 0x060039C5 RID: 14789 RVA: 0x00190078 File Offset: 0x0018E278
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.Oo.0o_0.);
			C1Button c1Button = this.o0_0.o_o00.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o0_0.o_o00. = A_0;
			c1Button = this.o0_0.o_o00.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060039C6 RID: 14790 RVA: 0x001900BB File Offset: 0x0018E2BB
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0.O__oOo_0Oo.;
		}

		// Token: 0x060039C7 RID: 14791 RVA: 0x001900C4 File Offset: 0x0018E2C4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oOoOOO0.OOoO_.);
			C1Button o0.O__oOo_0Oo. = this.O0.O__oOo_0Oo.;
			if (o0.O__oOo_0Oo. != null)
			{
				o0.O__oOo_0Oo..Click -= value;
			}
			this.O0.O__oOo_0Oo. = A_0;
			o0.O__oOo_0Oo. = this.O0.O__oOo_0Oo.;
			if (o0.O__oOo_0Oo. != null)
			{
				o0.O__oOo_0Oo..Click += value;
			}
		}

		// Token: 0x060039C8 RID: 14792 RVA: 0x00190107 File Offset: 0x0018E307
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_Oo.oO0.;
		}

		// Token: 0x060039C9 RID: 14793 RVA: 0x00190110 File Offset: 0x0018E310
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o0ooO_.oO_OO.);
			C1Button o_Oo.oO0. = this.O_Oo.oO0.;
			if (o_Oo.oO0. != null)
			{
				o_Oo.oO0..Click -= value;
			}
			this.O_Oo.oO0. = A_0;
			o_Oo.oO0. = this.O_Oo.oO0.;
			if (o_Oo.oO0. != null)
			{
				o_Oo.oO0..Click += value;
			}
		}

		// Token: 0x060039CA RID: 14794 RVA: 0x00190153 File Offset: 0x0018E353
		[CompilerGenerated]
		internal virtual System.Windows.Forms.ListBox <<EMPTY_NAME>>()
		{
			return this.o0_OO.0.;
		}

		// Token: 0x060039CB RID: 14795 RVA: 0x0019015C File Offset: 0x0018E35C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(System.Windows.Forms.ListBox A_0)
		{
			DrawItemEventHandler value = new DrawItemEventHandler(this.OOo_.0.);
			System.Windows.Forms.ListBox listBox = this.o0_OO.0.;
			if (listBox != null)
			{
				listBox.DrawItem -= value;
			}
			this.o0_OO.0. = A_0;
			listBox = this.o0_OO.0.;
			if (listBox != null)
			{
				listBox.DrawItem += value;
			}
		}

		// Token: 0x060039CC RID: 14796 RVA: 0x0019019F File Offset: 0x0018E39F
		[CompilerGenerated]
		internal virtual ContextMenuStrip <<EMPTY_NAME>>()
		{
			return this.o0_OO.0.;
		}

		// Token: 0x060039CD RID: 14797 RVA: 0x001901A7 File Offset: 0x0018E3A7
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ContextMenuStrip A_0)
		{
			this.o0_OO.0. = A_0;
		}

		// Token: 0x060039CE RID: 14798 RVA: 0x001901B0 File Offset: 0x0018E3B0
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.o0_OO.0.;
		}

		// Token: 0x060039CF RID: 14799 RVA: 0x001901C4 File Offset: 0x0018E3C4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.o_0o_._O0_o0O.);
				ToolStripMenuItem toolStripMenuItem = this.o0_OO.0.;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						if (true)
						{
						}
						if (toolStripMenuItem != null)
						{
							num = 4;
							continue;
						}
						goto IL_62;
					case 2:
						goto IL_62;
					case 3:
						if (toolStripMenuItem != null)
						{
							num = 5;
							continue;
						}
						return;
					case 4:
						toolStripMenuItem.Click -= value;
						num = 2;
						continue;
					case 5:
						toolStripMenuItem.Click += value;
						num = 0;
						continue;
					}
					break;
					IL_62:
					this.o0_OO.0. = A_0;
					toolStripMenuItem = this.o0_OO.0.;
					num = 3;
				}
			}
		}

		// Token: 0x060039D0 RID: 14800 RVA: 0x00190270 File Offset: 0x0018E470
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.ooo_O.o_.;
		}

		// Token: 0x060039D1 RID: 14801 RVA: 0x00190284 File Offset: 0x0018E484
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.o___O._0O00_0_.);
				ToolStripMenuItem toolStripMenuItem = this.ooo_O.o_.;
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (toolStripMenuItem != null)
						{
							num = 3;
							continue;
						}
						return;
					case 1:
						toolStripMenuItem.Click -= value;
						num = 5;
						continue;
					case 2:
						if (toolStripMenuItem != null)
						{
							if (true)
							{
							}
							num = 1;
							continue;
						}
						goto IL_62;
					case 3:
						toolStripMenuItem.Click += value;
						num = 4;
						continue;
					case 4:
						return;
					case 5:
						goto IL_62;
					}
					break;
					IL_62:
					this.ooo_O.o_. = A_0;
					toolStripMenuItem = this.ooo_O.o_.;
					num = 0;
				}
			}
		}

		// Token: 0x060039D2 RID: 14802 RVA: 0x0019032D File Offset: 0x0018E52D
		[CompilerGenerated]
		internal virtual O00o_o <<EMPTY_NAME>>()
		{
			return this.o0_OO.0.;
		}

		// Token: 0x060039D3 RID: 14803 RVA: 0x00190338 File Offset: 0x0018E538
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(O00o_o A_0)
		{
			EventHandler a_ = new EventHandler(this.OOo_.0.);
			O00o_o o00o_o = this.o0_OO.0.;
			if (o00o_o != null)
			{
				o00o_o.OOOOO_0_.o__.(a_);
			}
			this.o0_OO.0. = A_0;
			o00o_o = this.o0_OO.0.;
			if (o00o_o != null)
			{
				o00o_o.O.0o00O0_0OO0_.(a_);
			}
		}

		// Token: 0x060039D4 RID: 14804 RVA: 0x0019037B File Offset: 0x0018E57B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o__0o0__0.0.;
		}

		// Token: 0x060039D5 RID: 14805 RVA: 0x00190384 File Offset: 0x0018E584
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oO__._O00.);
			C1Button c1Button = this.o__0o0__0.0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o__0o0__0.0. = A_0;
			c1Button = this.o__0o0__0.0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060039D6 RID: 14806 RVA: 0x001903C8 File Offset: 0x0018E5C8
		public o\u3000\u3002\u3002\u3002\u3000\u3000\u3002\u3002\u3002\u3002()
		{
			base.Load += this.oo_.o___0.;
			base.FormClosed += this.oOO0_O._0_.;
			this.O__.Oo0__o_.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x060039D7 RID: 14807 RVA: 0x0019041C File Offset: 0x0018E61C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.OO.OOO0o.().DataSource = new DataView(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.OoOoooO.oooO0o.()], "[Type] <> " + Conversions.ToString(0), "", DataViewRowState.CurrentRows);
			this.OO.OOO0o.().DisplayMember = "Name";
		}

		// Token: 0x060039D8 RID: 14808 RVA: 0x00190474 File Offset: 0x0018E674
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.OO.OOO0o.().Show(this.oO__._O00.(), new Point(0, this.oO__._O00.().Height));
		}

		// Token: 0x060039D9 RID: 14809 RVA: 0x00190498 File Offset: 0x0018E698
		private void <<EMPTY_NAME>>()
		{
			if (this.OO.OOO0o.().Visible && Operators.CompareString(this.OO.OOO0o.().Text, "", true) > 0)
			{
				this.OO.OOO0o.().Text = "";
				this.OO.OOO0o.().OO0o0O.0oO.(EventArgs.Empty);
			}
		}

		// Token: 0x060039DA RID: 14810 RVA: 0x001904EC File Offset: 0x0018E6EC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.OO.OOO0o.().SelectedItem != null)
			{
				DataRowView dataRowView = (DataRowView)this.OO.OOO0o.().SelectedItem;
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

		// Token: 0x060039DB RID: 14811 RVA: 0x001905E4 File Offset: 0x0018E7E4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.Close();
		}

		// Token: 0x060039DC RID: 14812 RVA: 0x001905EC File Offset: 0x0018E7EC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.OO.OOO0o.().SelectedItem != null)
			{
				DataRow row = ((DataRowView)this.OO.OOO0o.().SelectedItem).Row;
				if (OooOOoOOo.OoO_0_OoO_._.(row["Name"].ToString()))
				{
					if (row["Property"].ToString().StartsWith("{"))
					{
						new af(row).ShowDialog();
						return;
					}
					new o\u3000\u3000\u3000\u3002\u3002\u3002\u3000\u3000\u3000\u3000\u3002(row).ShowDialog();
				}
			}
		}

		// Token: 0x060039DD RID: 14813 RVA: 0x00190668 File Offset: 0x0018E868
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.OO.OOO0o.().SelectedItem != null)
			{
				DataRow row = ((DataRowView)this.OO.OOO0o.().SelectedItem).Row;
				string a_ = row["Name"].ToString();
				if (OooOOoOOo.OoO_0_OoO_._.(a_))
				{
					if (OO_00oOO.DataTables.Contains(""))
					{
						Foxtable.Syscmd.Table.Oo.o_0O_.(OO_00oOO.DataTables[a_]);
						return;
					}
					o\u3000\u3002\u3002\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3002 o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u = new o\u3000\u3002\u3002\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3002(a_, "");
					if (o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.ShowDialog() == DialogResult.OK)
					{
						row["Name"] = o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.o__O_.0.();
						Foxtable.Syscmd.Table.Oo.o_0O_.(a_, o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.o__O_.0.());
						OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.OoOoooO.oooO0o.()], true);
					}
				}
			}
		}

		// Token: 0x060039DE RID: 14814 RVA: 0x00190724 File Offset: 0x0018E924
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (Foxtable.Syscmd.Table.oO00.o0.())
			{
				this.oOO0_O._0_.();
				int count = this.OO.OOO0o.().Items.Count;
				DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.OoOoooO.oooO0o.()].NewRow();
				dataRow["Type"] = OtherTableTypeEnum.Query;
				new af(dataRow).ShowDialog();
				if (this.OO.OOO0o.().Items.Count > count)
				{
					this.OO.OOO0o.().SelectedIndex = this.OO.OOO0o.().Items.Count - 1;
					OO_00oOO.MainTable = OO_00oOO.Tables[dataRow["Name"].ToString()];
				}
			}
		}

		// Token: 0x060039DF RID: 14815 RVA: 0x001907D8 File Offset: 0x0018E9D8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (Foxtable.Syscmd.Table.oO00.o0.())
			{
				this.oOO0_O._0_.();
				int count = this.OO.OOO0o.().Items.Count;
				DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.OoOoooO.oooO0o.()].NewRow();
				dataRow["Type"] = OtherTableTypeEnum.Query;
				new o\u3000\u3000\u3000\u3002\u3002\u3002\u3000\u3000\u3000\u3000\u3002(dataRow).ShowDialog();
				if (this.OO.OOO0o.().Items.Count > count)
				{
					this.OO.OOO0o.().SelectedIndex = this.OO.OOO0o.().Items.Count - 1;
					OO_00oOO.MainTable = OO_00oOO.Tables[dataRow["Name"].ToString()];
				}
			}
		}

		// Token: 0x060039E0 RID: 14816 RVA: 0x0019088C File Offset: 0x0018EA8C
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x060039E1 RID: 14817 RVA: 0x001908A0 File Offset: 0x0018EAA0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (!this.OO.OOO0o.().Visible)
			{
				this.a = base.Height;
				base.Height = this.OO.OOO0o.().Bottom + 44;
				this.OO.OOO0o.().Visible = true;
				this.OO.OOO0o.().o0O_O._.().Select();
				return;
			}
			base.Height = this.a;
			this.OO.OOO0o.().Visible = false;
			this.OO.OOO0o.().Text = "";
		}

		// Token: 0x060039E2 RID: 14818 RVA: 0x00190920 File Offset: 0x0018EB20
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			DataView dataView = this.OO.OOO0o.().DataSource as DataView;
			if (string.IsNullOrWhiteSpace(this.OO.OOO0o.().Text))
			{
				dataView.RowFilter = "[Type] <> " + Conversions.ToString(0);
				return;
			}
			dataView.RowFilter = "name like '%" + this.OO.OOO0o.().Text.Trim() + "%' And [Type] <> " + Conversions.ToString(0);
		}

		// Token: 0x060039E3 RID: 14819 RVA: 0x00190994 File Offset: 0x0018EB94
		private void <<EMPTY_NAME>>(object A_0, DrawItemEventArgs A_1)
		{
			if (A_1.Index >= 0)
			{
				A_1.DrawBackground();
				A_1.DrawFocusRectangle();
				A_1.Graphics.DrawString(((DataRowView)this.OO.OOO0o.().Items[A_1.Index])[this.OO.OOO0o.().DisplayMember].ToString(), A_1.Font, new SolidBrush(A_1.ForeColor), A_1.Bounds, StringFormat.GenericDefault);
			}
		}

		// Token: 0x040017EC RID: 6124
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040017ED RID: 6125
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017EE RID: 6126
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017EF RID: 6127
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017F0 RID: 6128
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017F1 RID: 6129
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017F2 RID: 6130
		[CompilerGenerated]
		private System.Windows.Forms.ListBox <<EMPTY_NAME>>;

		// Token: 0x040017F3 RID: 6131
		[CompilerGenerated]
		private ContextMenuStrip <<EMPTY_NAME>>;

		// Token: 0x040017F4 RID: 6132
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x040017F5 RID: 6133
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x040017F6 RID: 6134
		[CompilerGenerated]
		private O00o_o <<EMPTY_NAME>>;

		// Token: 0x040017F7 RID: 6135
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017F8 RID: 6136
		private int a;
	}
}
